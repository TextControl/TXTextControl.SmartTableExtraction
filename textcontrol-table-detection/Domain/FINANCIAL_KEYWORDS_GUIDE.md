# Financial Domain Configuration - Keywords Guide

## Overview
The Financial Domain Configuration now supports **three major financial document types**:
1. **Credit & Risk Management** - Exposure, ratings, limits
2. **P&L / Income Statement** - Revenue, costs, profits
3. **Balance Sheet** - Assets, liabilities, equity

## Supported Document Types

### 1. Credit & Risk Management Tables

**Example Headers:**
- Counterparty, Borrower, Client, Obligor, Issuer
- Exposure, Exposure EUR, Market Value
- Rating, Limit, Approved Limit
- Utilization, Utilization %
- ISIN, CUSIP, Ticker
- Portfolio, Sector, Region

**Canonical Names:**
- `counterparty`
- `exposure_amount`, `exposure_amount_eur`
- `rating`
- `approved_limit_amount`
- `utilization_percent`

### 2. P&L / Income Statement Tables

**Revenue Section:**
- Revenue, Sales, Income, Turnover ? `revenue`

**Cost Section:**
- Cost of Goods Sold, COGS, Cost of Sales ? `cost_of_goods_sold`
- Gross Profit, Gross Margin ? `gross_profit`

**Operating Section:**
- Operating Expenses, OPEX, Operating Costs ? `operating_expenses`
- Operating Profit, Operating Income, EBIT ? `operating_profit`
- EBITDA ? `ebitda`
- Depreciation, Amortization, D&A ? `depreciation_amortization`

**Financial Section:**
- Interest Expense ? `interest_expense`
- Interest Income ? `interest_income`
- Tax, Taxes, Income Tax ? `income_tax`

**Bottom Line:**
- Net Profit, Net Income, Earnings ? `net_income`
- Profit Before Tax, PBT ? `profit_before_tax`

### 3. Balance Sheet Tables

**Assets:**
- Total Assets ? `total_assets`
- Current Assets ? `current_assets`
- Fixed Assets, Non-Current Assets ? `fixed_assets`
- Cash, Cash Equivalents ? `cash`
- Accounts Receivable, Receivables, AR ? `accounts_receivable`
- Inventory, Stock ? `inventory`
- Property Plant Equipment, PPE, Tangible Assets ? `property_plant_equipment`
- Goodwill ? `goodwill`
- Intangible Assets ? `intangible_assets`

**Liabilities:**
- Total Liabilities ? `total_liabilities`
- Current Liabilities ? `current_liabilities`
- Long-Term Liabilities ? `long_term_liabilities`
- Accounts Payable, Payables, AP ? `accounts_payable`
- Debt, Borrowings, Loans ? `debt`

**Equity:**
- Equity, Shareholders Equity, Stockholders Equity ? `equity`
- Retained Earnings ? `retained_earnings`
- Reserves ? `reserves`

### 4. Period & Comparison Columns

**Time Periods:**
- Year to Date, YTD ? `year_to_date`
- Quarter to Date, QTD ? `quarter_to_date`
- Prior Year, PY ? `prior_year`
- Current Year, CY ? `current_year`

**Analysis Columns:**
- Actual ? `actual`
- Budget ? `budget`
- Forecast ? `forecast`
- Variance, Var ? `variance`

## Example Tables Supported

### Credit Risk Table
```
| Counterparty | Exposure EUR | Rating | Approved Limit | Utilization % |
|--------------|--------------|--------|----------------|---------------|
| Alpha AG     | 1,250,000    | A      | 2,000,000      | 62.5%         |
```

**JSON Output:**
```json
{
  "HeaderRow": ["Counterparty", "Exposure EUR", "Rating", "Approved Limit", "Utilization %"],
  "Columns": [
    { "Name": "counterparty", "Type": "identifier" },
    { "Name": "exposure_amount_eur", "Type": "amount" },
    { "Name": "rating", "Type": "rating" },
    { "Name": "approved_limit_amount", "Type": "amount" },
    { "Name": "utilization_percent", "Type": "percentage" }
  ]
}
```

### P&L Table
```
| Account             | Actual      | Budget      | Variance    |
|---------------------|-------------|-------------|-------------|
| Revenue             | 5,000,000   | 4,800,000   | 200,000     |
| COGS                | (2,000,000) | (1,920,000) | (80,000)    |
| Gross Profit        | 3,000,000   | 2,880,000   | 120,000     |
| Operating Expenses  | (1,500,000) | (1,440,000) | (60,000)    |
| EBIT                | 1,500,000   | 1,440,000   | 60,000      |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "account", "Type": "identifier" },
    { "Name": "actual", "Type": "amount" },
    { "Name": "budget", "Type": "amount" },
    { "Name": "variance", "Type": "amount" }
  ]
}
```

### Balance Sheet Table
```
| Account              | Current Year | Prior Year |
|----------------------|--------------|------------|
| Total Assets         | 10,000,000   | 9,500,000  |
| Current Assets       | 4,000,000    | 3,800,000  |
| - Cash               | 1,500,000    | 1,400,000  |
| - Accounts Receivable| 1,200,000    | 1,100,000  |
| - Inventory          | 1,300,000    | 1,300,000  |
| Fixed Assets         | 6,000,000    | 5,700,000  |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "account", "Type": "identifier" },
    { "Name": "current_year", "Type": "amount" },
    { "Name": "prior_year", "Type": "amount" }
  ]
}
```

## Automatic Canonicalization

Headers are automatically cleaned and standardized:

| Original Header      | Canonical Name           |
|---------------------|--------------------------|
| "Revenue"           | `revenue`                |
| "Cost of Sales"     | `cost_of_goods_sold`     |
| "Net Profit"        | `net_income`             |
| "Total Assets"      | `total_assets`           |
| "AR"                | `accounts_receivable`    |
| "AP"                | `accounts_payable`       |
| "YTD"               | `year_to_date`           |
| "EBITDA"            | `ebitda`                 |
| "PPE"               | `property_plant_equipment`|

## Total Row Detection

The Financial Domain recognizes these summary rows:
- **Total**
- **Subtotal**
- **Grand Total**
- **Sum**
- **Average**
- **Aggregate**

Example with multiple totals:
```json
{
  "TotalRows": {
    "subtotal": { "account": "Subtotal", "actual": 3000000 },
    "total": { "account": "Total", "actual": 5000000 }
  }
}
```

## Usage

```csharp
var options = new TableSemanticAnalysisOptions
{
    Domain = new FinancialDomainConfiguration()
};

var analyzer = new TableSemanticAnalyzer(options);
```

This configuration will now correctly analyze:
? Credit risk tables  
? P&L / Income statements  
? Balance sheets  
? Budget vs. Actual reports  
? Period comparison tables  
? Financial metrics tables  
