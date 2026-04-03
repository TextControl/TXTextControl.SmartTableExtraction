using System;
using System.Collections.Generic;

namespace TextControl.TableDetection.Domain
{
    /// <summary>
    /// Healthcare domain configuration for medical/patient data tables.
    /// </summary>
    public sealed class HealthcareDomainConfiguration : IDomainConfiguration
    {
        public ISet<string> HeaderKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "patient", "patient id", "mrn", "dob", "date of birth",
            "diagnosis", "icd", "cpt", "procedure", "physician",
            "department", "admission", "discharge", "los", "length of stay",
            "medication", "dosage", "lab result", "vital signs",
            "encounter", "visit", "appointment"
        };

        public ISet<string> TotalRowKeywords { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "total", "subtotal", "aggregate", "summary", "overall"
        };

        public IDictionary<string, string> HeaderSynonyms { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Patient identifiers
            ["mrn"] = "patient_id",
            ["patient number"] = "patient_id",
            ["medical record number"] = "patient_id",
            
            // Dates
            ["dob"] = "date_of_birth",
            ["birthdate"] = "date_of_birth",
            ["admit date"] = "admission_date",
            ["dc date"] = "discharge_date",
            
            // Clinical codes
            ["icd"] = "diagnosis_code",
            ["icd 10"] = "diagnosis_code",
            ["cpt"] = "procedure_code",
            
            // Length of stay
            ["los"] = "length_of_stay",
            ["days"] = "length_of_stay"
        };

        public ISet<string> IdentifierHeaders { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "patient", "patient_id", "mrn", "encounter", "visit_id"
        };
    }
}
