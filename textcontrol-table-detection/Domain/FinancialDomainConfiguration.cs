using System;
using System.Collections.Generic;

namespace TextControl.TableDetection.Domain
{
    public sealed class FinancialDomainConfiguration : IDomainConfiguration
    {
        public ISet<string> HeaderKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            // Credit & Risk Management
            "counterparty", "borrower", "client", "obligor", "issuer",
            "asset", "portfolio", "holding", "isin", "cusip", "ticker",
            "exposure", "market value", "nominal", "notional",
            "rating", "limit", "approved limit", "utilization",
            "currency", "sector", "region", "maturity",
            
            // P&L / Income Statement
            "revenue", "sales", "income", "turnover",
            "cost of goods sold", "cogs", "cost of sales",
            "gross profit", "gross margin",
            "operating expenses", "opex", "operating costs",
            "operating profit", "operating income", "ebit",
            "ebitda", "depreciation", "amortization",
            "interest", "interest expense", "interest income",
            "tax", "taxes", "income tax",
            "net profit", "net income", "net loss", "earnings",
            "profit before tax", "pbt",
            
            // Balance Sheet
            "assets", "total assets", "current assets", "fixed assets", "non-current assets",
            "liabilities", "total liabilities", "current liabilities", "long-term liabilities",
            "equity", "shareholders equity", "stockholders equity", "capital",
            "cash", "cash equivalents", "accounts receivable", "receivables",
            "accounts payable", "payables", "inventory", "stock",
            "property plant equipment", "ppe", "tangible assets",
            "goodwill", "intangible assets",
            "retained earnings", "reserves",
            "debt", "borrowings", "loans",
            
            // Common Financial Terms
            "budget", "actual", "variance", "forecast",
            "year to date", "ytd", "quarter to date", "qtd",
            "prior year", "py", "current year", "cy",
            "amount", "value", "balance", "total"
        };

        public ISet<string> TotalRowKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "total", "subtotal", "grand total", "sum", "average", "aggregate"
        };

        public IDictionary<string, string> HeaderSynonyms { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Counterparty synonyms
            ["borrower"] = "counterparty",
            ["client"] = "counterparty",
            ["obligor"] = "counterparty",
            ["issuer"] = "counterparty",
            ["counterparty name"] = "counterparty",
            
            // Amount synonyms
            ["exposure"] = "exposure_amount",
            ["exposure eur"] = "exposure_amount_eur",
            ["exposure (eur)"] = "exposure_amount_eur",
            ["market value"] = "market_value",
            ["mv"] = "market_value",
            ["nominal"] = "nominal_amount",
            ["notional"] = "notional_amount",
            
            // Limit synonyms
            ["limit"] = "limit_amount",
            ["approved limit"] = "approved_limit_amount",
            ["credit limit"] = "approved_limit_amount",
            
            // Utilization synonyms
            ["utilization"] = "utilization_percent",
            ["utilization %"] = "utilization_percent",
            ["util %"] = "utilization_percent",
            
            // Date synonyms
            ["maturity"] = "maturity_date",
            ["mat date"] = "maturity_date",
            ["expiry"] = "expiry_date",
            
            // P&L synonyms
            ["revenue"] = "revenue",
            ["sales"] = "revenue",
            ["turnover"] = "revenue",
            ["income"] = "revenue",
            ["cogs"] = "cost_of_goods_sold",
            ["cost of sales"] = "cost_of_goods_sold",
            ["gross profit"] = "gross_profit",
            ["gross margin"] = "gross_profit",
            ["opex"] = "operating_expenses",
            ["operating costs"] = "operating_expenses",
            ["operating profit"] = "operating_profit",
            ["operating income"] = "operating_profit",
            ["ebit"] = "operating_profit",
            ["ebitda"] = "ebitda",
            ["depreciation"] = "depreciation",
            ["d&a"] = "depreciation_amortization",
            ["amortization"] = "amortization",
            ["interest expense"] = "interest_expense",
            ["interest income"] = "interest_income",
            ["tax"] = "income_tax",
            ["taxes"] = "income_tax",
            ["income tax"] = "income_tax",
            ["net profit"] = "net_income",
            ["net income"] = "net_income",
            ["net loss"] = "net_income",
            ["earnings"] = "net_income",
            ["pbt"] = "profit_before_tax",
            ["profit before tax"] = "profit_before_tax",
            
            // Balance Sheet synonyms
            ["total assets"] = "total_assets",
            ["current assets"] = "current_assets",
            ["fixed assets"] = "fixed_assets",
            ["non-current assets"] = "fixed_assets",
            ["total liabilities"] = "total_liabilities",
            ["current liabilities"] = "current_liabilities",
            ["long-term liabilities"] = "long_term_liabilities",
            ["shareholders equity"] = "equity",
            ["stockholders equity"] = "equity",
            ["share capital"] = "equity",
            ["accounts receivable"] = "accounts_receivable",
            ["receivables"] = "accounts_receivable",
            ["ar"] = "accounts_receivable",
            ["accounts payable"] = "accounts_payable",
            ["payables"] = "accounts_payable",
            ["ap"] = "accounts_payable",
            ["inventory"] = "inventory",
            ["stock"] = "inventory",
            ["ppe"] = "property_plant_equipment",
            ["property plant equipment"] = "property_plant_equipment",
            ["tangible assets"] = "property_plant_equipment",
            ["intangible assets"] = "intangible_assets",
            ["goodwill"] = "goodwill",
            ["retained earnings"] = "retained_earnings",
            
            // Period synonyms
            ["ytd"] = "year_to_date",
            ["year to date"] = "year_to_date",
            ["qtd"] = "quarter_to_date",
            ["quarter to date"] = "quarter_to_date",
            ["py"] = "prior_year",
            ["prior year"] = "prior_year",
            ["cy"] = "current_year",
            ["current year"] = "current_year",
            ["actual"] = "actual",
            ["budget"] = "budget",
            ["forecast"] = "forecast",
            ["variance"] = "variance",
            ["var"] = "variance"
        };

        public ISet<string> IdentifierHeaders { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "counterparty", "borrower", "client", "obligor", "issuer",
            "asset", "isin", "cusip", "ticker", "portfolio"
        };
    }
}
