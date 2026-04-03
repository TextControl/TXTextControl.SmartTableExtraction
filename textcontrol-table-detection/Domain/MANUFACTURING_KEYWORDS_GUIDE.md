# Manufacturing Domain Configuration - Keywords Guide

## Overview
The Manufacturing Domain Configuration is designed for **inventory, supply chain, and production data**, including:
1. **Product/Part Tables** - SKUs, part numbers, items
2. **Inventory Tables** - Stock levels, quantities, locations
3. **Supply Chain Tables** - Suppliers, vendors, orders
4. **Production Tables** - Batch numbers, manufacturing dates

## Supported Document Types

### 1. Product/Part Master Tables

**Example Headers:**
- Part Number, Part No, Part, SKU, Item ? `product_id`
- Product Description, Item Description
- Unit of Measure, UOM, Unit ? `unit_of_measure`

**Canonical Names:**
- `product_id`
- `description`
- `unit_of_measure`

### 2. Inventory Tables

**Stock Information:**
- Quantity, Qty ? `quantity`
- Unit of Measure, UOM ? `unit_of_measure`
- Inventory, Stock, On Hand
- Warehouse, WH, Location ? `warehouse`

**Values:**
- Cost, Unit Cost, Price
- Value, Total Value
- Balance

### 3. Supply Chain Tables

**Supplier Information:**
- Supplier, Vendor ? `supplier`
- Manufacturer, MFG ? `manufacturer`

**Location:**
- Location, Loc ? `location`
- Warehouse, WH ? `warehouse`

### 4. Production/Batch Tables

**Batch Information:**
- Batch, Lot, Lot Number
- Serial, Serial Number
- Production Date, Mfg Date
- Expiry, Expiration Date

## Header Synonyms (Complete List)

### Product Identifiers
```
SKU ? product_id
Item ? product_id
Part ? product_id
Part Number ? product_id
Part No ? product_id
```

### Quantity Fields
```
Qty ? quantity
UOM ? unit_of_measure
Unit ? unit_of_measure
```

### Supplier Fields
```
Vendor ? supplier
MFG ? manufacturer
```

### Location Fields
```
WH ? warehouse
Loc ? location
```

## Example Tables Supported

### Product Catalog Table
```
| Part Number | Description          | UOM | Unit Cost | Supplier      |
|-------------|----------------------|-----|-----------|---------------|
| P-001-2024  | Steel Bolt M8x20     | PC  | 0.15      | Fasteners Inc |
| P-002-2024  | Bearing 608ZZ        | PC  | 2.50      | BearCo Ltd    |
| P-003-2024  | Motor Assembly 12V   | EA  | 45.00     | MotorTech     |
```

**JSON Output:**
```json
{
  "DetectedDomain": "Manufacturing",
  "DomainConfidence": 0.88,
  "HeaderRow": ["Part Number", "Description", "UOM", "Unit Cost", "Supplier"],
  "Columns": [
    { "Name": "product_id", "Type": "identifier" },
    { "Name": "description", "Type": "text" },
    { "Name": "unit_of_measure", "Type": "text" },
    { "Name": "cost", "Type": "amount" },
    { "Name": "supplier", "Type": "text" }
  ]
}
```

### Inventory Status Table
```
| SKU        | Description          | Warehouse | Qty | UOM | Value    |
|------------|----------------------|-----------|-----|-----|----------|
| P-001-2024 | Steel Bolt M8x20     | WH-01     | 5000| PC  | 750.00   |
| P-002-2024 | Bearing 608ZZ        | WH-01     | 1200| PC  | 3,000.00 |
| P-003-2024 | Motor Assembly 12V   | WH-02     | 85  | EA  | 3,825.00 |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "product_id", "Type": "identifier" },
    { "Name": "description", "Type": "text" },
    { "Name": "warehouse", "Type": "text" },
    { "Name": "quantity", "Type": "amount" },
    { "Name": "unit_of_measure", "Type": "text" },
    { "Name": "value", "Type": "amount" }
  ]
}
```

### Supplier List Table
```
| Supplier ID | Supplier Name    | Part Number | Lead Time | Unit Price |
|-------------|------------------|-------------|-----------|------------|
| SUP-001     | Fasteners Inc    | P-001-2024  | 5 days    | 0.15       |
| SUP-002     | BearCo Ltd       | P-002-2024  | 10 days   | 2.50       |
| SUP-003     | MotorTech        | P-003-2024  | 15 days   | 45.00      |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "supplier_id", "Type": "identifier" },
    { "Name": "supplier", "Type": "text" },
    { "Name": "product_id", "Type": "identifier" },
    { "Name": "lead_time", "Type": "text" },
    { "Name": "price", "Type": "amount" }
  ]
}
```

### Production Batch Table
```
| Batch Number | Part Number | Qty  | Production Date | Expiry Date | Location |
|--------------|-------------|------|-----------------|-------------|----------|
| B2024-001    | P-001-2024  | 5000 | 2024-01-15      | 2026-01-15  | WH-01    |
| B2024-002    | P-002-2024  | 1200 | 2024-01-16      | 2026-01-16  | WH-01    |
| B2024-003    | P-003-2024  | 85   | 2024-01-17      | 2025-01-17  | WH-02    |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "batch", "Type": "identifier" },
    { "Name": "product_id", "Type": "identifier" },
    { "Name": "quantity", "Type": "amount" },
    { "Name": "production_date", "Type": "date" },
    { "Name": "expiry", "Type": "date" },
    { "Name": "location", "Type": "text" }
  ]
}
```

### Stock Movement Table
```
| Item       | Warehouse | Beginning | Received | Issued | Ending |
|------------|-----------|-----------|----------|--------|--------|
| P-001-2024 | WH-01     | 4500      | 1000     | 500    | 5000   |
| P-002-2024 | WH-01     | 1000      | 500      | 300    | 1200   |
| P-003-2024 | WH-02     | 100       | 20       | 35     | 85     |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "product_id", "Type": "identifier" },
    { "Name": "warehouse", "Type": "text" },
    { "Name": "beginning", "Type": "amount" },
    { "Name": "received", "Type": "amount" },
    { "Name": "issued", "Type": "amount" },
    { "Name": "ending", "Type": "amount" }
  ],
  "TotalRows": {
    "total": {
      "product_id": "Total",
      "beginning": 5600,
      "received": 1520,
      "issued": 835,
      "ending": 6285
    }
  }
}
```

## Automatic Canonicalization

Headers are automatically cleaned and standardized:

| Original Header      | Canonical Name        |
|---------------------|----------------------|
| "Part Number"       | `product_id`         |
| "SKU"               | `product_id`         |
| "Qty"               | `quantity`           |
| "UOM"               | `unit_of_measure`    |
| "Vendor"            | `supplier`           |
| "MFG"               | `manufacturer`       |
| "WH"                | `warehouse`          |
| "Loc"               | `location`           |

## Total Row Detection

The Manufacturing Domain recognizes these summary rows:
- **Total**
- **Subtotal**
- **Grand Total**
- **Sum**
- **Aggregate**

Example with totals:
```json
{
  "TotalRows": {
    "total": { 
      "product_id": "Total", 
      "quantity": 6285,
      "value": 7575.00 
    }
  }
}
```

## Identifier Headers

These headers are recognized as key/identifier columns:
- `product_id`
- `sku`
- `part_number`
- `item`
- `serial`

This helps identify primary keys for inventory tracking and product management.

## Usage

```csharp
// Explicit configuration
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = false,
    Domain = new ManufacturingDomainConfiguration()
};

// Or let it auto-detect
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = true  // Will detect Manufacturing tables automatically
};

var analyzer = new TableSemanticAnalyzer(options);
```

## Auto-Detection Triggers

The Manufacturing domain is automatically detected when tables contain:
- **Product identifiers**: sku, part number, item
- **Inventory terms**: quantity, stock, warehouse
- **Supply chain terms**: supplier, vendor, manufacturer
- **Production terms**: batch, lot, production date

Example: A table with "SKU", "Qty", "Warehouse", and "Supplier" will automatically be detected as Manufacturing domain with high confidence (85%+).

## Common Table Types

? Product catalogs / Bill of Materials (BOM)  
? Inventory status reports  
? Stock movement reports  
? Supplier master lists  
? Purchase orders  
? Production schedules  
? Batch/lot tracking  
? Warehouse location mapping  
? Material requirements planning (MRP)  
? Quality control records  

## Industry Applications

**Applicable Industries:**
- Manufacturing & Assembly
- Warehousing & Distribution
- Automotive Parts
- Electronics Manufacturing
- Food & Beverage Production
- Pharmaceutical Manufacturing
- Consumer Goods
- Industrial Equipment

## Common Units of Measure (UOM)

Recognized UOM abbreviations:
- **PC** - Pieces
- **EA** - Each
- **KG** - Kilograms
- **LB** - Pounds
- **L** - Liters
- **GAL** - Gallons
- **M** - Meters
- **FT** - Feet
- **BOX** - Box
- **PALLET** - Pallet

The system automatically normalizes these to standard formats.
