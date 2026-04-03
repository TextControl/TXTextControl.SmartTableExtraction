using System;
using System.Collections.Generic;

namespace TextControl.TableDetection.Domain
{
    /// <summary>
    /// Manufacturing/Supply Chain domain configuration.
    /// </summary>
    public sealed class ManufacturingDomainConfiguration : IDomainConfiguration
    {
        public ISet<string> HeaderKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "part", "part number", "sku", "item", "product",
            "quantity", "qty", "unit", "uom", "unit of measure",
            "cost", "price", "value", "inventory", "stock",
            "supplier", "vendor", "manufacturer", "location", "warehouse",
            "batch", "lot", "serial", "production date", "expiry"
        };

        public ISet<string> TotalRowKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "total", "subtotal", "grand total", "sum", "aggregate"
        };

        public IDictionary<string, string> HeaderSynonyms { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Product identifiers
            ["sku"] = "product_id",
            ["item"] = "product_id",
            ["part"] = "product_id",
            ["part number"] = "product_id",
            ["part no"] = "product_id",
            
            // Quantity
            ["qty"] = "quantity",
            ["uom"] = "unit_of_measure",
            ["unit"] = "unit_of_measure",
            
            // Supplier
            ["vendor"] = "supplier",
            ["mfg"] = "manufacturer",
            
            // Location
            ["wh"] = "warehouse",
            ["loc"] = "location"
        };

        public ISet<string> IdentifierHeaders { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "product_id", "sku", "part_number", "item", "serial"
        };
    }
}
