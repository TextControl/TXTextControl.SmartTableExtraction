using System.Collections.Generic;

namespace TextControl.TableDetection.Domain
{
    /// <summary>
    /// Defines domain-specific knowledge for table analysis.
    /// </summary>
    public interface IDomainConfiguration
    {
        /// <summary>
        /// Keywords that help identify header rows in this domain.
        /// </summary>
        ISet<string> HeaderKeywords { get; }

        /// <summary>
        /// Keywords that identify total/summary rows.
        /// </summary>
        ISet<string> TotalRowKeywords { get; }

        /// <summary>
        /// Maps known header synonyms to canonical names.
        /// Only include non-obvious mappings; auto-canonicalization handles the rest.
        /// </summary>
        IDictionary<string, string> HeaderSynonyms { get; }

        /// <summary>
        /// Headers that typically identify key/identifier columns.
        /// </summary>
        ISet<string> IdentifierHeaders { get; }
    }
}
