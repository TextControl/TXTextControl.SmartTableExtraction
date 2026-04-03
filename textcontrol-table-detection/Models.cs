using System;
using System.Collections.Generic;
using System.Text.Json;
using TextControl.TableDetection.Domain;

namespace TextControl.TableDetection
{
    public sealed class TableSemanticAnalysisOptions
    {
        public bool SkipNestedTables { get; set; } = true;
        public int MaxHeaderRowsToInspect { get; set; } = 3;

        /// <summary>
        /// Domain configuration (e.g., Financial, Healthcare, Generic).
        /// If null, domain will be auto-detected.
        /// </summary>
        public IDomainConfiguration? Domain { get; set; }

        /// <summary>
        /// Enable automatic domain detection based on table content.
        /// </summary>
        public bool AutoDetectDomain { get; set; } = true;
    }

    public sealed class TableSemanticAnalysisResult
    {
        public int TableId { get; init; }
        public int NestedLevel { get; init; }
        public string DetectedTableName { get; init; } = string.Empty;
        public string NameSource { get; init; } = string.Empty;
        public double NameConfidence { get; init; }
        public int[] HeaderRowNumbers { get; init; } = [];
        public int? KeyColumnNumber { get; init; }
        public IReadOnlyList<ColumnSemanticInfo> Columns { get; init; } = [];
        public IReadOnlyList<string> Diagnostics { get; init; } = [];
        
        /// <summary>
        /// Detected or configured domain name (e.g., "Financial", "Healthcare", "Generic").
        /// </summary>
        public string DetectedDomain { get; init; } = string.Empty;
        
        /// <summary>
        /// Confidence score for domain detection (0.0 to 1.0).
        /// 1.0 if domain was explicitly configured.
        /// </summary>
        public double DomainConfidence { get; init; }
    }

    public sealed class ColumnSemanticInfo
    {
        public int ColumnNumber { get; init; }
        public string HeaderText { get; init; } = string.Empty;
        public string CanonicalName { get; init; } = string.Empty;
        public string SemanticType { get; init; } = "unknown";
        public double Confidence { get; init; }
    }

    public sealed class ExtractedTableData
    {
        public int TableId { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string? InternalTitle { get; set; }
        public List<string> HeaderRow { get; set; } = [];
        public List<ExtractedColumn> Columns { get; set; } = [];
        public List<Dictionary<string, object?>> Rows { get; set; } = [];
        
        /// <summary>
        /// Summary rows (Total, Subtotal, Average, etc.) by type.
        /// Only populated if total rows exist.
        /// </summary>
        public Dictionary<string, Dictionary<string, object?>>? TotalRows { get; set; }

        internal void AddTotalRow(string rowType, Dictionary<string, object?> values)
        {
            TotalRows ??= new Dictionary<string, Dictionary<string, object?>>(StringComparer.OrdinalIgnoreCase);
            TotalRows[rowType] = values;
        }

        public string ToJson(bool indented = true)
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = indented,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });
        }
    }

    public sealed class ExtractedColumn
    {
        public string SourceName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "text";
    }
}