# Healthcare Domain Configuration - Keywords Guide

## Overview
The Healthcare Domain Configuration is designed for **medical and patient data tables**, including:
1. **Patient Records** - Demographics, MRN, visits
2. **Clinical Data** - Diagnoses, procedures, medications
3. **Administrative** - Encounters, appointments, departments

## Supported Document Types

### 1. Patient Demographics Tables

**Example Headers:**
- Patient ID, Patient, MRN, Medical Record Number
- Date of Birth, DOB, Birthdate
- Patient Name, Name

**Canonical Names:**
- `patient_id`
- `date_of_birth`
- `patient` (for name fields)

### 2. Clinical Tables

**Diagnosis Section:**
- Diagnosis, ICD, ICD-10, ICD Code ? `diagnosis_code`
- Diagnosis Description ? `diagnosis`

**Procedure Section:**
- Procedure, CPT, CPT Code ? `procedure_code`
- Procedure Description ? `procedure`

**Medication Section:**
- Medication, Med, Drug
- Dosage, Dose
- Frequency

### 3. Encounter/Visit Tables

**Visit Information:**
- Encounter, Visit, Visit ID ? `visit_id`
- Admission, Admit Date ? `admission_date`
- Discharge, DC Date ? `discharge_date`
- LOS, Length of Stay, Days ? `length_of_stay`

**Provider Information:**
- Physician, Doctor, Provider
- Department, Dept
- Specialty

### 4. Lab Results & Vitals

**Lab Data:**
- Lab Result, Test Result
- Lab Name, Test Name
- Result Value
- Reference Range

**Vital Signs:**
- Vital Signs, Vitals
- Blood Pressure, BP
- Heart Rate, HR
- Temperature, Temp

## Header Synonyms (Complete List)

### Patient Identifiers
```
MRN ? patient_id
Patient Number ? patient_id
Medical Record Number ? patient_id
```

### Dates
```
DOB ? date_of_birth
Birthdate ? date_of_birth
Admit Date ? admission_date
DC Date ? discharge_date
```

### Clinical Codes
```
ICD ? diagnosis_code
ICD 10 ? diagnosis_code
CPT ? procedure_code
```

### Length of Stay
```
LOS ? length_of_stay
Days ? length_of_stay
```

## Example Tables Supported

### Patient Demographics Table
```
| Patient ID | MRN    | DOB        | Patient Name | Physician   |
|------------|--------|------------|--------------|-------------|
| P001       | 123456 | 1980-05-15 | John Doe     | Dr. Smith   |
| P002       | 123457 | 1975-08-22 | Jane Smith   | Dr. Johnson |
```

**JSON Output:**
```json
{
  "DetectedDomain": "Healthcare",
  "DomainConfidence": 0.92,
  "HeaderRow": ["Patient ID", "MRN", "DOB", "Patient Name", "Physician"],
  "Columns": [
    { "Name": "patient_id", "Type": "identifier" },
    { "Name": "patient_id", "Type": "identifier" },
    { "Name": "date_of_birth", "Type": "date" },
    { "Name": "patient", "Type": "text" },
    { "Name": "physician", "Type": "text" }
  ]
}
```

### Clinical Diagnoses Table
```
| Patient ID | Encounter | ICD-10  | Diagnosis Description      | Physician   |
|------------|-----------|---------|----------------------------|-------------|
| P001       | E12345    | E11.9   | Type 2 Diabetes Mellitus   | Dr. Smith   |
| P002       | E12346    | I10     | Essential Hypertension     | Dr. Johnson |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "patient_id", "Type": "identifier" },
    { "Name": "encounter", "Type": "identifier" },
    { "Name": "diagnosis_code", "Type": "text" },
    { "Name": "diagnosis", "Type": "text" },
    { "Name": "physician", "Type": "text" }
  ]
}
```

### Encounter/Admission Table
```
| Patient ID | Admit Date | Discharge Date | LOS  | Department       | Physician   |
|------------|------------|----------------|------|------------------|-------------|
| P001       | 2024-01-15 | 2024-01-18     | 3    | Cardiology       | Dr. Smith   |
| P002       | 2024-01-16 | 2024-01-20     | 4    | Internal Medicine| Dr. Johnson |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "patient_id", "Type": "identifier" },
    { "Name": "admission_date", "Type": "date" },
    { "Name": "discharge_date", "Type": "date" },
    { "Name": "length_of_stay", "Type": "amount" },
    { "Name": "department", "Type": "text" },
    { "Name": "physician", "Type": "text" }
  ]
}
```

### Medication List
```
| Patient ID | Medication Name | Dosage  | Frequency | Physician   |
|------------|-----------------|---------|-----------|-------------|
| P001       | Metformin       | 500mg   | BID       | Dr. Smith   |
| P002       | Lisinopril      | 10mg    | Daily     | Dr. Johnson |
```

**JSON Output:**
```json
{
  "Columns": [
    { "Name": "patient_id", "Type": "identifier" },
    { "Name": "medication", "Type": "text" },
    { "Name": "dosage", "Type": "text" },
    { "Name": "frequency", "Type": "text" },
    { "Name": "physician", "Type": "text" }
  ]
}
```

## Automatic Canonicalization

Headers are automatically cleaned and standardized:

| Original Header         | Canonical Name      |
|------------------------|---------------------|
| "Patient ID"           | `patient_id`        |
| "MRN"                  | `patient_id`        |
| "DOB"                  | `date_of_birth`     |
| "ICD-10"               | `diagnosis_code`    |
| "CPT"                  | `procedure_code`    |
| "Admit Date"           | `admission_date`    |
| "DC Date"              | `discharge_date`    |
| "LOS"                  | `length_of_stay`    |

## Total Row Detection

The Healthcare Domain recognizes these summary rows:
- **Total**
- **Subtotal**
- **Aggregate**
- **Summary**
- **Overall**

Example:
```json
{
  "TotalRows": {
    "total": { 
      "patient_id": "Total", 
      "encounters": 1250,
      "length_of_stay": 3800 
    }
  }
}
```

## Identifier Headers

These headers are recognized as key/identifier columns:
- `patient`
- `patient_id`
- `mrn`
- `encounter`
- `visit_id`

This helps the system identify the primary key column for grouping data.

## Usage

```csharp
// Explicit configuration
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = false,
    Domain = new HealthcareDomainConfiguration()
};

// Or let it auto-detect
var options = new TableSemanticAnalysisOptions
{
    AutoDetectDomain = true  // Will detect Healthcare tables automatically
};

var analyzer = new TableSemanticAnalyzer(options);
```

## Auto-Detection Triggers

The Healthcare domain is automatically detected when tables contain:
- **Patient identifiers**: patient, mrn, patient id
- **Clinical codes**: icd, cpt, diagnosis
- **Medical terms**: physician, medication, procedure
- **Date fields**: dob, admission, discharge

Example: A table with "Patient ID", "MRN", "Diagnosis", and "Physician" will automatically be detected as Healthcare domain with high confidence (85%+).

## Common Table Types

? Patient demographics  
? Diagnosis lists (ICD codes)  
? Procedure records (CPT codes)  
? Medication lists  
? Lab results  
? Vital signs  
? Encounter/admission records  
? Appointment schedules  
? Clinical summaries  

## Integration with HIPAA Compliance

While this library provides semantic analysis, remember:
- ?? Healthcare data is PHI (Protected Health Information)
- ?? Ensure proper encryption and access controls
- ?? Follow HIPAA compliance requirements
- ?? Do not log sensitive patient data

This library only analyzes table structure and semantics; it does not handle PHI security or compliance.
