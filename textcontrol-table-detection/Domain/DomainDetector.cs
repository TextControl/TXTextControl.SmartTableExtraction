using System;
using System.Collections.Generic;
using System.Linq;
using TXTextControl;

namespace TextControl.TableDetection.Domain
{
    /// <summary>
    /// Automatically detects the most appropriate domain configuration for a table.
    /// </summary>
    public static class DomainDetector
    {
        private static readonly List<(string Name, IDomainConfiguration Config)> AvailableDomains = new()
        {
            ("Financial", new FinancialDomainConfiguration()),
            ("Healthcare", new HealthcareDomainConfiguration()),
            ("Manufacturing", new ManufacturingDomainConfiguration()),
            ("Generic", new GenericDomainConfiguration())
        };

        /// <summary>
        /// Detects the best matching domain for the given table.
        /// </summary>
        public static (string DomainName, IDomainConfiguration Config, double Confidence) DetectDomain(Table table)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));

            var scores = new List<(string Name, IDomainConfiguration Config, double Score)>();

            foreach (var (name, config) in AvailableDomains)
            {
                double score = ScoreDomain(table, config);
                scores.Add((name, config, score));
            }

            var best = scores.OrderByDescending(s => s.Score).First();
            
            // Normalize confidence to 0-1 range
            double maxScore = scores.Max(s => s.Score);
            double confidence = maxScore > 0 ? best.Score / maxScore : 0.0;
            
            return (best.Name, best.Config, confidence);
        }

        private static double ScoreDomain(Table table, IDomainConfiguration domain)
        {
            double score = 0.0;
            int cellsAnalyzed = 0;

            // Analyze header rows (first few rows likely contain headers)
            int maxRowsToCheck = Math.Min(3, table.Rows.Count);
            
            foreach (TableCell cell in table.Cells)
            {
                if (cell.Row > maxRowsToCheck)
                    continue;

                string? cellText = SafeGetCellText(cell);
                if (string.IsNullOrWhiteSpace(cellText))
                    continue;

                cellsAnalyzed++;

                // Check if cell text matches any header keywords
                if (domain.HeaderKeywords.Contains(cellText))
                {
                    score += 10.0; // Strong match
                }
                
                // Check if cell text contains any header keywords (partial match)
                foreach (var keyword in domain.HeaderKeywords)
                {
                    if (cellText.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 3.0; // Partial match
                        break;
                    }
                }

                // Check identifier headers (stronger signal)
                if (domain.IdentifierHeaders.Contains(cellText))
                {
                    score += 15.0; // Very strong match
                }
            }

            // Normalize by number of cells analyzed to avoid bias toward tables with more cells
            return cellsAnalyzed > 0 ? score / cellsAnalyzed : 0.0;
        }

        private static string? SafeGetCellText(TableCell? cell)
        {
            if (cell == null)
                return null;

            try
            {
                return cell.Text?.Trim();
            }
            catch (TXTextControl.TextEditorException)
            {
                return null;
            }
        }
    }
}
