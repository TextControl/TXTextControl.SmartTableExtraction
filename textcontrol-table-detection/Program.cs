using System;
using TextControl.TableDetection.Domain;
using TXTextControl;

namespace TextControl.TableDetection
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            string fileName = args.Length > 0
                ? args[0]
                : "documents/sample_healthcare_table_detection.tx";

            using ServerTextControl tx = new ServerTextControl();
            tx.Create();
            tx.Load(fileName, StreamType.InternalUnicodeFormat);

            Console.WriteLine($"Tables detected: {tx.Tables.Count}");

            if (tx.Tables.Count == 0)
            {
                Console.WriteLine("No tables found.");
                return;
            }

            // Mode 1: Auto-detect domain (recommended)
            var options = new TableSemanticAnalysisOptions
            {
                SkipNestedTables = true,
                MaxHeaderRowsToInspect = 3,
                AutoDetectDomain = true,
                Domain = null  // Let it auto-detect
            };

            // Mode 2: Explicit domain (uncomment to use)
            // var options = new TableSemanticAnalysisOptions
            // {
            //     AutoDetectDomain = false,
            //     Domain = new FinancialDomainConfiguration()
            // };

            var analyzer = new TableSemanticAnalyzer(options);
            var extractor = new TableJsonExtractor();

            foreach (Table table in tx.Tables)
            {
                var analysis = analyzer.Analyze(table);
                var result = extractor.Extract(table, analysis, options);

                Console.WriteLine(new string('=', 80));
                Console.WriteLine($"Table ID: {result.TableId}");
                Console.WriteLine($"Detected Domain: {analysis.DetectedDomain} (Confidence: {analysis.DomainConfidence:P0})");
                Console.WriteLine();
                Console.WriteLine(result.ToJson());
                Console.WriteLine();
            }
        }
    }
}