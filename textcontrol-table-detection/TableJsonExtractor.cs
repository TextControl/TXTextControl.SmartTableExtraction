using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using TXTextControl;

namespace TextControl.TableDetection
{
    public sealed class TableJsonExtractor
    {
        public ExtractedTableData Extract(Table table, TableSemanticAnalysisResult analysis, TableSemanticAnalysisOptions options)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            if (analysis == null) throw new ArgumentNullException(nameof(analysis));
            if (options == null) throw new ArgumentNullException(nameof(options));

            var result = new ExtractedTableData
            {
                TableId = analysis.TableId,
                TableName = analysis.DetectedTableName
            };

            int headerRow = analysis.HeaderRowNumbers.FirstOrDefault();
            if (headerRow <= 0)
                headerRow = table.Rows.Count > 1 ? 2 : 1;

            if (table.Rows.Count >= 1)
            {
                var firstRowTexts = GetDirectRowTexts(table, 1)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (firstRowTexts.Count == 1 && !string.IsNullOrWhiteSpace(firstRowTexts[0]))
                {
                    result.InternalTitle = firstRowTexts[0];
                }
            }

            foreach (var column in analysis.Columns.OrderBy(c => c.ColumnNumber))
            {
                result.HeaderRow.Add(column.HeaderText);
                result.Columns.Add(new ExtractedColumn
                {
                    SourceName = column.HeaderText,
                    Name = column.CanonicalName,
                    Type = column.SemanticType
                });
            }

            int dataStartRow = headerRow + 1;

            for (int row = dataStartRow; row <= table.Rows.Count; row++)
            {
                var rowValues = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                string? totalRowType = null;
                bool hasAnyNonEmptyValue = false;

                foreach (var column in analysis.Columns.OrderBy(c => c.ColumnNumber))
                {
                    string raw = GetReadableCellText(table, row, column.ColumnNumber);

                    if (!string.IsNullOrWhiteSpace(raw))
                        hasAnyNonEmptyValue = true;

                    // Check ANY column for total row keywords (not just column 1)
                    if (totalRowType == null)
                    {
                        string cellText = GetStrictCellText(table, row, column.ColumnNumber);
                        if (!string.IsNullOrWhiteSpace(cellText) && 
                            options.Domain.TotalRowKeywords.Contains(cellText))
                        {
                            totalRowType = cellText.ToLowerInvariant();
                        }
                    }

                    rowValues[column.CanonicalName] = ConvertValue(raw, column.SemanticType);
                }

                if (!hasAnyNonEmptyValue)
                    continue;

                if (totalRowType != null)
                    result.AddTotalRow(totalRowType, rowValues);
                else
                    result.Rows.Add(rowValues);
            }

            return result;
        }

        private static List<string> GetDirectRowTexts(Table table, int rowNumber)
        {
            var values = new List<string>();

            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row == rowNumber)
                {
                    string text = Normalize(SafeGetCellText(cell));
                    if (!string.IsNullOrWhiteSpace(text))
                        values.Add(text);
                }
            }

            return values;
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

        private static string GetStrictCellText(Table table, int rowNumber, int columnNumber)
        {
            var cell = FindDirectCell(table, rowNumber, columnNumber);
            return Normalize(SafeGetCellText(cell));
        }

        private static string GetReadableCellText(Table table, int rowNumber, int columnNumber)
        {
            TableCell? direct = FindDirectCell(table, rowNumber, columnNumber);
            if (direct != null)
            {
                // Cell exists at this position (even if empty or merged but is the anchor)
                // Return its text, don't search backwards
                string directText = SafeGetCellText(direct);
                return Normalize(directText);
            }

            // Cell doesn't exist - it's part of a merged range
            // Search backwards to find the anchor cell

            // Try horizontally merged cells first (same row, earlier columns)
            for (int c = columnNumber - 1; c >= 1; c--)
            {
                TableCell? left = FindDirectCell(table, rowNumber, c);
                if (left != null)
                {
                    string leftText = SafeGetCellText(left);
                    if (!string.IsNullOrEmpty(leftText))
                        return Normalize(leftText);
                }
            }

            // Try vertically merged cells (earlier rows, same or earlier columns)
            for (int r = rowNumber - 1; r >= 1; r--)
            {
                for (int c = columnNumber; c >= 1; c--)
                {
                    TableCell? candidate = FindDirectCell(table, r, c);
                    if (candidate != null)
                    {
                        string candidateText = SafeGetCellText(candidate);
                        if (!string.IsNullOrEmpty(candidateText))
                            return Normalize(candidateText);
                    }
                }
            }

            return string.Empty;
        }

        private static object? ConvertValue(string raw, string semanticType)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            switch (semanticType)
            {
                case "amount":
                    if (TryParseDecimal(raw, out decimal amount))
                        return amount;
                    return raw;

                case "percentage":
                    raw = raw.Replace("%", "", StringComparison.Ordinal).Trim();
                    if (TryParseDecimal(raw, out decimal percentage))
                        return percentage;
                    return raw;

                case "date":
                    if (DateTime.TryParse(raw, out DateTime dt))
                        return dt.ToString("yyyy-MM-dd");
                    return raw;

                default:
                    return raw;
            }
        }

        private static bool TryParseDecimal(string value, out decimal number)
        {
            string cleaned = value
                .Replace("€", "", StringComparison.Ordinal)
                .Replace("$", "", StringComparison.Ordinal)
                .Replace("£", "", StringComparison.Ordinal)
                .Replace("%", "", StringComparison.Ordinal)
                .Trim();

            return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("en-US"), out number) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("de-DE"), out number) ||
                   decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out number);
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
                // Cell is part of a merged range but not the anchor cell
                return null;
            }
        }

        private static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            return Regex.Replace(value.Trim(), @"\s+", " ");
        }
    }
}