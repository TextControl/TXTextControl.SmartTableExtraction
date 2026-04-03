# Generic Domain Configuration - Keywords Guide

## Overview
The Generic Domain Configuration is a **fallback for general-purpose tables** that don't fit specific industry domains. It provides broad coverage for common table patterns across all industries.

## When Generic Domain is Used

### Automatic Detection
Generic domain is selected when:
- No specific domain keywords are detected
- Table contains only common terms (name, date, amount, etc.)
- Multiple domains score equally low
- Table structure doesn't match Financial, Healthcare, or Manufacturing patterns

### Manual Selection
Use Generic domain explicitly for:
- Custom business tables
- Mixed-domain data
- General reference data
- Configuration tables
- Lookup tables

## Supported Keywords

### Common Identifiers
```
name
id
identifier
code
key
```

### Descriptive Fields
```
description
desc
type
category
status
```

### Temporal Fields
```
date
time
timestamp
created
modified
```

### Numeric Fields
```
amount
amt
quantity
qty
value
price
cost
count
total
sum
```

## Header Synonyms (Complete List)

### Abbreviations
```
Qty ? quantity
Amt ? amount
Desc ? description
ID ? identifier
```

## Example Tables Supported

### Employee Directory
```
| ID   | Name          | Department | Status   | Start Date |
|------|---------------|------------|----------|------------|
| E001 | John Smith    | IT         | Active   | 2020-01-15 |
| E002 | Jane Doe      | HR         | Active   | 2019-05-20 |
| E003 | Bob Johnson   | Sales      | Inactive | 2018-03-10 |
```

**JSON Output:**
```json
{
  "DetectedDomain": "Generic",
  "DomainConfidence": 0.65,
  "HeaderRow": ["ID", "Name", "Department", "Status", "Start Date"],
  "Columns": [
    { "Name": "identifier", "Type": "identifier" },
    { "Name": "name", "Type": "text" },
    { "Name": "department", "Type": "text" },
    { "Name": "status", "Type": "text" },
    { "Name": "start_date", "Type": "date" }
  ]
}
```

### Product Price List
```
| Code  | Description       | Category | Price  | Status |
|-------|-------------------|----------|--------|--------|
| PR001 | Widget A          | Hardware | 19.99  | Active |
| PR002 | Gadget B          | Software | 29.99  | Active |
| PR003 | Tool C            | Hardware | 49.99  | EOL    |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "code", "Type": "identifier" },
    { "Name": "description", "Type": "text" },
    { "Name": "category", "Type": "text" },
    { "Name": "price", "Type": "amount" },
    { "Name": "status", "Type": "text" }
  ]
}
```

### Event Schedule
```
| Event ID | Event Name        | Date       | Time  | Location    |
|----------|-------------------|------------|-------|-------------|
| EV001    | Team Meeting      | 2024-02-15 | 10:00 | Room A      |
| EV002    | Training Session  | 2024-02-16 | 14:00 | Room B      |
| EV003    | Client Presentation| 2024-02-17 | 09:00 | Conference  |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "identifier", "Type": "identifier" },
    { "Name": "name", "Type": "text" },
    { "Name": "date", "Type": "date" },
    { "Name": "time", "Type": "text" },
    { "Name": "location", "Type": "text" }
  ]
}
```

### Sales Summary
```
| Region  | Sales Rep     | Amount   | Status    |
|---------|---------------|----------|-----------|
| North   | Alice Brown   | 125,000  | Completed |
| South   | Charlie Davis | 98,500   | Completed |
| East    | David Evans   | 156,000  | Pending   |
| West    | Emma Foster   | 142,000  | Completed |
| Total   |               | 521,500  |           |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "region", "Type": "text" },
    { "Name": "name", "Type": "text" },
    { "Name": "amount", "Type": "amount" },
    { "Name": "status", "Type": "text" }
  ],
  "TotalRows": {
    "total": {
      "region": "Total",
      "amount": 521500
    }
  }
}
```

### Configuration Table
```
| Setting Name     | Value      | Type    | Category |
|------------------|------------|---------|----------|
| MaxConnections   | 100        | Integer | Database |
| Timeout          | 30         | Integer | Network  |
| EnableLogging    | true       | Boolean | System   |
| CacheSize        | 512        | Integer | Memory   |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "name", "Type": "identifier" },
    { "Name": "value", "Type": "text" },
    { "Name": "type", "Type": "text" },
    { "Name": "category", "Type": "text" }
  ]
}
```

## Automatic Canonicalization

Headers are automatically cleaned and standardized:

| Original Header | Canonical Name  |
|----------------|-----------------|
| "ID"           | `identifier`    |
| "Qty"          | `quantity`      |
| "Amt"          | `amount`        |
| "Desc"         | `description`   |
| "Employee ID"  | `employee_id`   |
| "Start Date"   | `start_date`    |

## Total Row Detection

The Generic Domain recognizes these summary rows:
- **Total**
- **Subtotal**
- **Grand Total**
- **Sum**
- **Average**
- **Count**
- **Aggregate**

## Identifier Headers

These headers are recognized as key/identifier columns:
- `name`
- `id`
- `identifier`
- `code`
- `key`

## Usage

```csharp
// Explicit Generic domain
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = false,
    Domain = new GenericDomainConfiguration()
};

// Auto-detect (falls back to Generic if no match)
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = true
};

var analyzer = new TableSemanticAnalyzer(options);
```

## When to Use Generic Domain

### ? Use Generic When:
- Tables contain general business data
- No industry-specific terminology
- Mixed-purpose tables
- Custom application tables
- Simple lookup/reference tables
- Configuration data
- Employee directories
- Event schedules
- Contact lists
- Status reports

### ? Don't Force Generic When:
- Financial data (use Financial domain)
- Healthcare/patient data (use Healthcare domain)
- Manufacturing/inventory data (use Manufacturing domain)

Let auto-detection choose the best domain!

## Limitations

?? **Generic domain provides:**
- Basic canonicalization (snake_case conversion)
- Common abbreviation mapping (ID, Qty, Amt, Desc)
- Standard total row detection
- Generic type inference

?? **Generic domain does NOT provide:**
- Industry-specific synonym mapping
- Advanced semantic understanding
- Domain-specific validation
- Specialized identifier detection

For better results with industry-specific data, use the appropriate domain or let auto-detection choose.

## Confidence Scores

When auto-detected:
- **High confidence (0.7-1.0)**: Clear generic table with common keywords
- **Medium confidence (0.5-0.7)**: Likely generic but ambiguous
- **Low confidence (0.3-0.5)**: Unclear structure, fallback choice

Lower confidence suggests you might want to:
1. Use a specific domain explicitly
2. Add domain-specific keywords to your table
3. Review the table structure

## Common Use Cases

### Business Applications
? Employee directories  
? Contact lists  
? Event schedules  
? Task lists  
? Status reports  
? Configuration tables  
? Lookup tables  
? Reference data  

### Administrative
? Meeting rosters  
? Resource booking  
? Project milestones  
? Action items  
? Document registers  

### General Purpose
? Any table that doesn't fit specific domains  
? Custom business tables  
? Mixed-domain data  
? Experimental/prototype tables  

## Pro Tips

?? **Tip 1**: Start with auto-detection. Let the system choose Generic if appropriate.

?? **Tip 2**: If a table is detected as Generic but should be industry-specific, add more domain keywords to headers.

?? **Tip 3**: For custom domains, implement `IDomainConfiguration` instead of forcing Generic.

?? **Tip 4**: Check `DomainConfidence` - low scores indicate potential misclassification.

## Extending Generic Domain

To add custom keywords:

```csharp
public class CustomGenericDomain : GenericDomainConfiguration
{
    public CustomGenericDomain()
    {
        // Add your custom keywords
        HeaderKeywords.Add("custom_field");
        HeaderKeywords.Add("special_id");
        
        // Add custom synonyms
        HeaderSynonyms["custom"] = "custom_field";
    }
}
```

Then use it:
```csharp
var options = new TableSemanticAnalysisOptions
{
    Domain = new CustomGenericDomain()
};
```
