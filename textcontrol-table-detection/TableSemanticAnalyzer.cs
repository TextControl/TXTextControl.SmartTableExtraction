using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TextControl.TableDetection.Domain;
using TXTextControl;

namespace TextControl.TableDetection
{
    public sealed class TableSemanticAnalyzer
    {
        private readonly TableSemanticAnalysisOptions _options;

        public TableSemanticAnalyzer(TableSemanticAnalysisOptions? options = null)
        {
            _options = options ?? new TableSemanticAnalysisOptions();
        }

        public TableSemanticAnalysisResult Analyze(Table table)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));

            var diagnostics = new List<string>();

            // Auto-detect domain if not explicitly configured
            string detectedDomain;
            double domainConfidence;
            IDomainConfiguration activeDomain;

            if (_options.AutoDetectDomain && _options.Domain == null)
            {
                var detection = DomainDetector.DetectDomain(table);
                detectedDomain = detection.DomainName;
                domainConfidence = detection.Confidence;
                activeDomain = detection.Config;
                diagnostics.Add($"Auto-detected domain: {detectedDomain} (confidence: {domainConfidence:F2})");
                
                // Temporarily set the detected domain in options for downstream processing
                _options.Domain = activeDomain;
            }
            else if (_options.Domain != null)
            {
                activeDomain = _options.Domain;
                detectedDomain = GetDomainName(activeDomain);
                domainConfidence = 1.0;
                diagnostics.Add($"Using explicit domain: {detectedDomain}");
            }
            else
            {
                activeDomain = new GenericDomainConfiguration();
                detectedDomain = "Generic";
                domainConfidence = 0.5;
                diagnostics.Add("Fallback to Generic domain");
                _options.Domain = activeDomain;
            }

            var headerRows = DetectHeaderRows(table, diagnostics);
            var detectedName = DetectTableName(table, headerRows, diagnostics);
            var keyColumn = DetectKeyColumn(table, headerRows, diagnostics);
            var columns = DetectColumns(table, headerRows, diagnostics);

            return new TableSemanticAnalysisResult
            {
                TableId = table.ID,
                NestedLevel = table.NestedLevel,
                DetectedTableName = detectedName.Name,
                NameSource = detectedName.Source,
                NameConfidence = detectedName.Confidence,
                HeaderRowNumbers = headerRows,
                KeyColumnNumber = keyColumn,
                Columns = columns,
                Diagnostics = diagnostics,
                DetectedDomain = detectedDomain,
                DomainConfidence = domainConfidence
            };
        }

        private static string GetDomainName(IDomainConfiguration domain)
        {
            return domain switch
            {
                FinancialDomainConfiguration => "Financial",
                HealthcareDomainConfiguration => "Healthcare",
                ManufacturingDomainConfiguration => "Manufacturing",
                GenericDomainConfiguration => "Generic",
                _ => "Custom"
            };
        }

        private (string Name, string Source, double Confidence) DetectTableName(
            Table table,
            int[] headerRows,
            List<string> diagnostics)
        {
            if (!string.IsNullOrWhiteSpace(table.DescriptiveText))
            {
                diagnostics.Add("Used Table.DescriptiveText.");
                return (TextHelper.NormalizeWhitespace(table.DescriptiveText), "DescriptiveText", 0.99);
            }

            if (headerRows.Length > 0)
            {
                string explicitHeaderText = string.Join(" | ",
                    headerRows
                        .Select(r => BuildRowTextStrict(table, r))
                        .Where(t => !string.IsNullOrWhiteSpace(t))
                        .Distinct(StringComparer.OrdinalIgnoreCase));

                if (!string.IsNullOrWhiteSpace(explicitHeaderText))
                {
                    diagnostics.Add("Used text from explicit header rows.");
                    return (TextHelper.TrimCompositeTitle(explicitHeaderText), "ExplicitHeaderRows", 0.88);
                }
            }

            string firstRowText = BuildRowTextStrict(table, 1);
            if (!string.IsNullOrWhiteSpace(firstRowText))
            {
                diagnostics.Add("Used first row as fallback table title.");
                return (TextHelper.TrimCompositeTitle(firstRowText), "FirstRowFallback", 0.60);
            }

            diagnostics.Add("No strong table name found. Falling back to table id.");
            return ($"Table {table.ID}", "Fallback", 0.20);
        }

        private int[] DetectHeaderRows(Table table, List<string> diagnostics)
        {
            var explicitHeaderRows = new List<int>();

            foreach (TableRow row in table.Rows)
            {
                if (row.IsHeader)
                    explicitHeaderRows.Add(row.Row);
            }

            if (explicitHeaderRows.Count > 0)
            {
                diagnostics.Add($"Found explicit header rows: {string.Join(", ", explicitHeaderRows)}.");
                return explicitHeaderRows.ToArray();
            }

            int bestRow = -1;
            double bestScore = double.MinValue;

            int maxRowsToInspect = Math.Min(_options.MaxHeaderRowsToInspect, table.Rows.Count);
            for (int row = 1; row <= maxRowsToInspect; row++)
            {
                double score = ScoreHeaderRow(table, row);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestRow = row;
                }
            }

            if (bestRow > 0)
            {
                diagnostics.Add($"Detected header row heuristically: {bestRow}.");
                return [bestRow];
            }

            diagnostics.Add("No reliable header row detected.");
            return [];
        }

        private IReadOnlyList<ColumnSemanticInfo> DetectColumns(
            Table table,
            int[] headerRows,
            List<string> diagnostics)
        {
            int headerRow = headerRows.FirstOrDefault();
            if (headerRow <= 0)
                headerRow = table.Rows.Count > 1 ? 2 : 1;

            var columns = new List<ColumnSemanticInfo>();

            foreach (TableColumn column in table.Columns)
            {
                string headerText = GetStrictCellText(table, headerRow, column.Column);

                if (string.IsNullOrWhiteSpace(headerText) && headerRows.Length > 0)
                {
                    foreach (int row in headerRows)
                    {
                        headerText = GetStrictCellText(table, row, column.Column);
                        if (!string.IsNullOrWhiteSpace(headerText))
                            break;
                    }
                }

                if (string.IsNullOrWhiteSpace(headerText))
                    headerText = $"Column {column.Column}";

                string canonicalName = CanonicalizeHeader(headerText);
                string semanticType = InferColumnType(table, column.Column, headerRow, headerText, canonicalName);
                double confidence = ScoreColumnConfidence(headerText, semanticType);

                columns.Add(new ColumnSemanticInfo
                {
                    ColumnNumber = column.Column,
                    HeaderText = headerText,
                    CanonicalName = canonicalName,
                    SemanticType = semanticType,
                    Confidence = confidence
                });
            }

            diagnostics.Add($"Detected {columns.Count} columns.");
            return columns;
        }

        private int? DetectKeyColumn(Table table, int[] headerRows, List<string> diagnostics)
        {
            if (table.Columns.Count == 0 || table.Rows.Count == 0)
                return null;

            int dataStartRow = headerRows.Length > 0 ? headerRows.Max() + 1 : 2;

            int? bestColumn = null;
            double bestScore = double.MinValue;

            foreach (TableColumn column in table.Columns)
            {
                int headerRowNumber = headerRows.Length > 0 ? headerRows[0] : 1;
                string headerText = GetStrictCellText(table, headerRowNumber, column.Column);

                var values = GetCellsInColumn(table, column.Column)
                    .Where(c => c.Row >= dataStartRow)
                    .Select(c => NormalizeWhitespace(c.Text))
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Where(v => !_options.Domain.TotalRowKeywords.Contains(v))
                    .ToList();

                if (values.Count == 0)
                    continue;

                double textRatio = values.Count(v => !IsMostlyNumeric(v)) / (double)values.Count;
                double uniqueRatio = values.Distinct(StringComparer.OrdinalIgnoreCase).Count() / (double)values.Count;
                double leftBias = column.Column == 1 ? 0.20 : column.Column == 2 ? 0.10 : 0.0;
                double semanticBoost = IsIdentifierHeaderForDomain(headerText) ? 0.25 : 0.0;

                double score = textRatio * 0.45 + uniqueRatio * 0.30 + leftBias + semanticBoost;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestColumn = column.Column;
                }
            }

            if (bestColumn.HasValue)
                diagnostics.Add($"Detected key column: {bestColumn.Value}.");

            return bestColumn;
        }

        private double ScoreHeaderRow(Table table, int rowNumber)
        {
            var cells = GetCellsInRow(table, rowNumber).ToList();
            if (cells.Count == 0)
                return 0;

            var texts = cells.Select(c => NormalizeWhitespace(SafeGetCellText(c)))
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();

            if (texts.Count == 0)
                return 0;

            // If only 1 cell has text but the table has multiple columns,
            // this is likely a title row (merged cell spanning all columns), not a header row
            if (texts.Count == 1 && table.Columns.Count > 1)
                return 0.10;

            if (texts.Any(t => _options.Domain.TotalRowKeywords.Contains(t)))
                return 0.10;

            double alphaLikeRatio = texts.Count(t => Regex.IsMatch(t, "[A-Za-z]")) / (double)texts.Count;
            double numericLikeRatio = texts.Count(IsMostlyNumeric) / (double)texts.Count;
            double keywordHits = texts.Count(t =>
                _options.Domain.HeaderKeywords.Contains(t) ||
                _options.Domain.HeaderKeywords.Any(k => t.Contains(k, StringComparison.OrdinalIgnoreCase)));

            double shadedRatio = cells.Count(c => !IsDefaultColor(c.CellFormat.BackColor)) / (double)cells.Count;
            double borderedRatio = cells.Count(c =>
                c.CellFormat.BottomBorderWidth > 0 ||
                c.CellFormat.TopBorderWidth > 0 ||
                c.CellFormat.LeftBorderWidth > 0 ||
                c.CellFormat.RightBorderWidth > 0) / (double)cells.Count;

            double firstRowsBias = rowNumber == 1 ? 0.10 : rowNumber == 2 ? 0.05 : 0.0;

            double score =
                alphaLikeRatio * 0.25 +
                (1.0 - numericLikeRatio) * 0.20 +
                Math.Min(0.25, keywordHits * 0.08) +
                shadedRatio * 0.15 +
                borderedRatio * 0.05 +
                firstRowsBias;

            return Math.Min(1.0, score);
        }

        private string BuildRowTextStrict(Table table, int rowNumber)
        {
            var parts = GetCellsInRow(table, rowNumber)
                .Select(c => NormalizeWhitespace(SafeGetCellText(c)))
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Where(t => !_options.Domain.TotalRowKeywords.Contains(t))
                .ToList();

            return string.Join(" | ", parts);
        }

        private string BuildCompositeHeaderTextStrict(Table table, int columnNumber, int maxRows)
        {
            var parts = new List<string>();

            for (int row = 1; row <= maxRows; row++)
            {
                string text = GetStrictCellText(table, row, columnNumber);
                if (!string.IsNullOrWhiteSpace(text) && !_options.Domain.TotalRowKeywords.Contains(text))
                    parts.Add(text);
            }

            return string.Join(" ", parts.Distinct(StringComparer.OrdinalIgnoreCase));
        }

        private string CanonicalizeHeader(string headerText)
        {
            string canonical = Domain.HeaderCanonicalizer.Canonicalize(headerText);
            return Domain.HeaderCanonicalizer.ApplySynonym(canonical, _options.Domain);
        }

        private string InferColumnType(Table table, int columnNumber, int headerRow, string headerText, string canonicalName)
        {
            if (IsIdentifierHeaderForDomain(headerText) || IsIdentifierHeaderForDomain(canonicalName))
                return "identifier";

            if (headerText.Contains("%", StringComparison.OrdinalIgnoreCase) ||
                canonicalName.Contains("percent", StringComparison.OrdinalIgnoreCase))
                return "percentage";

            if (headerText.Contains("rating", StringComparison.OrdinalIgnoreCase) ||
                canonicalName.Equals("rating", StringComparison.OrdinalIgnoreCase))
                return "rating";

            if (headerText.Contains("date", StringComparison.OrdinalIgnoreCase) ||
                headerText.Contains("maturity", StringComparison.OrdinalIgnoreCase) ||
                canonicalName.Contains("date", StringComparison.OrdinalIgnoreCase))
                return "date";

            var sampleValues = GetCellsInColumn(table, columnNumber)
                .Where(c => c.Row > Math.Max(0, headerRow))
                .Select(c => NormalizeWhitespace(c.Text))
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Take(10)
                .ToList();

            if (sampleValues.Count == 0)
                return "unknown";

            if (sampleValues.All(IsPercentLike))
                return "percentage";

            if (sampleValues.All(IsDateLike))
                return "date";

            if (sampleValues.Count(v => IsMostlyNumeric(v) || IsMoneyLike(v)) >= Math.Max(1, sampleValues.Count / 2))
                return "amount";

            return "text";
        }

        private double ScoreColumnConfidence(string headerText, string semanticType)
        {
            double score = 0.40;

            if (!string.IsNullOrWhiteSpace(headerText))
                score += 0.20;

            if (semanticType != "unknown")
                score += 0.20;

            if (semanticType is "identifier" or "amount" or "percentage")
                score += 0.10;

            return Math.Min(0.95, score);
        }

        private static bool IsIdentifierHeader(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string v = NormalizeForKey(value);
            return v is "counterparty" or "borrower" or "client" or "obligor" or "issuer" or "asset" or "isin" or "cusip" or "ticker" or "portfolio";
        }

        private bool IsIdentifierHeaderForDomain(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return _options.Domain.IdentifierHeaders.Contains(value);
        }

        private static IEnumerable<TableCell> GetCellsInRow(Table table, int rowNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row == rowNumber)
                    yield return cell;
            }
        }

        private static IEnumerable<TableCell> GetCellsInColumn(Table table, int columnNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Column == columnNumber)
                    yield return cell;
            }
        }

        private static TableCell? FindDirectCell(Table table, int rowNumber, int columnNumber)
        {
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row == rowNumber && cell.Column == columnNumber)
                    return cell;
            }

            return null;
        }

        private static string? SafeGetCellText(TableCell? cell)
        {
            if (cell == null)
                return null;

            try
            {
                return cell.Text;
            }
            catch (TXTextControl.TextEditorException)
            {
                return null;
            }
        }

        private static string GetStrictCellText(Table table, int rowNumber, int columnNumber)
        {
            var cell = FindDirectCell(table, rowNumber, columnNumber);
            return NormalizeWhitespace(SafeGetCellText(cell));
        }

        private static string NormalizeWhitespace(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return Regex.Replace(text.Trim(), @"\s+", " ");
        }

        private static string NormalizeForKey(string? text)
        {
            string value = NormalizeWhitespace(text).ToLowerInvariant();
            value = value.Replace("€", " eur ");
            value = value.Replace("%", " percent ");
            value = Regex.Replace(value, @"[^\p{L}\p{Nd}\s]", " ");
            value = Regex.Replace(value, @"\s+", " ").Trim();
            return value;
        }

        private static string TrimCompositeTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            value = value.Trim();
            return value.Length <= 120 ? value : value[..120].Trim();
        }

        private static bool IsMostlyNumeric(string value)
        {
            string cleaned = value
                .Replace("€", "", StringComparison.Ordinal)
                .Replace("$", "", StringComparison.Ordinal)
                .Replace("£", "", StringComparison.Ordinal)
                .Replace("%", "", StringComparison.Ordinal)
                .Replace(",", "", StringComparison.Ordinal)
                .Trim();

            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out _) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out _) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out _);
        }

        private static bool IsMoneyLike(string value)
        {
            return value.Contains("€", StringComparison.Ordinal) ||
                   value.Contains("$", StringComparison.Ordinal) ||
                   value.Contains("£", StringComparison.Ordinal);
        }

        private static bool IsPercentLike(string value)
        {
            return value.Contains("%", StringComparison.Ordinal) ||
                   Regex.IsMatch(value, @"^\s*\d+([.,]\d+)?\s*$");
        }

        private static bool IsDateLike(string value)
        {
            return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
                   DateTime.TryParse(value, CultureInfo.GetCultureInfo("de-DE"), DateTimeStyles.None, out _);
        }

        private static bool IsDefaultColor(Color color)
        {
            return color == Color.Empty || color.ToArgb() == Color.White.ToArgb();
        }
    }
}