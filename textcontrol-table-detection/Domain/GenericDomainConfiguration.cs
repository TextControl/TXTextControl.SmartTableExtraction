using System;
using System.Collections.Generic;

namespace TextControl.TableDetection.Domain
{
    public sealed class GenericDomainConfiguration : IDomainConfiguration
    {
        public ISet<string> HeaderKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "name", "id", "identifier", "code", "description",
            "date", "time", "status", "type", "category",
            "amount", "quantity", "value", "price", "cost",
            "total", "sum", "count"
        };

        public ISet<string> TotalRowKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "total", "subtotal", "grand total", "sum", "average", "count", "aggregate"
        };

        public IDictionary<string, string> HeaderSynonyms { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["qty"] = "quantity",
            ["amt"] = "amount",
            ["desc"] = "description",
            ["id"] = "identifier"
        };

        public ISet<string> IdentifierHeaders { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "name", "id", "identifier", "code", "key"
        };
    }
}
