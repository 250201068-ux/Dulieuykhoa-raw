# Project

You are a senior .NET software engineer.

Design and implement a Windows Forms application using **C# (.NET 8 LTS)**.

The application must:

* Run completely offline.
* Not use any database.
* Be publishable as a **single self-contained EXE**.
* Run on Windows 10 and Windows 11.
* Be compatible with Visual Studio 2022.

The application is **NOT**:

* an EHR system
* a hospital management system
* an AI application
* a machine learning project

Its only responsibility is:

**Read medical documents → Remove personally identifiable information (PII/PHI) → Export cleaned documents**

---

# Functional Requirements

## Input

Allow the user to choose an **Input Folder**.

Supported file types

* PDF
* DOCX
* DOC

The application must recursively scan all supported files.

Never modify the original documents.

---

## Output

Allow the user to choose an **Output Folder**.

Generate one cleaned UTF-8 text file for each input document.

Output filename format

```
Case_000001.txt
Case_000002.txt
Case_000003.txt
```

The output folder must be created automatically if it does not exist.

---

# User Interface

Create only one Windows Form.

Controls

* txtInputFolder

* btnBrowseInput

* txtOutputFolder

* btnBrowseOutput

* btnProcess
  Text = "Làm sạch dữ liệu"

* progressBar

* lblStatus

No additional windows.

No settings dialog.

No configuration UI.

---

# Architecture

The project must follow a layered architecture.

Business logic must never exist inside Form1.

Project structure

```
MedicalRecordCleaner

├── UI
│   └── Form1

├── Services

├── Readers

├── Exporters

├── Interfaces

├── Models

├── Helpers

└── Program.cs
```

---

# Service Responsibilities

## Form1

Responsibilities

* Select folders
* Start processing
* Update ProgressBar
* Display processing status

Nothing else.

---

## IDocumentReader

Read one document.

Returns

```
string ExtractText(string filePath)
```

Implementations

* PdfDocumentReader
* DocxDocumentReader
* DocDocumentReader

---

## DocumentReaderFactory

Automatically selects the correct reader based on file extension.

No switch statement inside Form1.

---

## IAnonymizer

Responsible for

* Detecting PII
* Removing PII
* Preserving all medical information

The first implementation must use Regex.

Future implementations may use NLP or AI without changing the rest of the application.

---

## IFileExporter

Responsible for

* Creating output filename
* Writing UTF-8 text
* Preserving document structure

---

# Libraries

Only use free open-source libraries.

Allowed libraries

DOCX

* DocumentFormat.OpenXml

DOC

* NPOI

PDF

* UglyToad.PdfPig

OCR

* Tesseract OCR for .NET

Dependency Injection

* Microsoft.Extensions.DependencyInjection

Logging

* Microsoft.Extensions.Logging

Do NOT use

* Aspose
* Spire
* iTextSharp
* Any commercial library
* Any library requiring a paid license

---

# OCR Rules

OCR must run ONLY when

* the document is an image
  or
* extracted text is empty

Never OCR a searchable PDF.

Embed

```
vie.traineddata
```

as an Embedded Resource.

Automatically extract it into a temporary directory at runtime.

No manual installation should be required.

---

# Processing Flow

For every file

```
Read

↓

Extract Text

↓

If OCR required

↓

Run OCR

↓

Anonymize

↓

Export

↓

Continue
```

If one document fails

* log the error
* continue processing

Never stop the batch.

---

# Anonymization Rules

Current implementation must use a configurable Rule Engine.

Each rule consists of

* Name
* Keywords
* Regex Pattern
* Replacement

Rules must be loaded from

```
anonymization-rules.json
```

Do NOT hardcode keywords inside source code.

The default replacement value is

```
[ẨN DANH]
```

---

# Information to Remove

Patient

* Name
* Patient ID
* Medical Record Number
* Insurance Number
* National ID
* Passport
* Birth Date
* Address
* Phone
* Email

Relatives

* Father
* Mother
* Husband
* Wife
* Emergency Contact

Medical Staff

* Doctor
* Nurse
* Technician
* Department Head
* Signature
* Printed By

Hospital

Keep hospital names by default.

---

# Preserve Medical Information

Never modify

* Chief Complaint
* History of Present Illness
* Past Medical History
* Physical Examination
* Vital Signs
* Laboratory Results
* Imaging
* Diagnosis
* Medication
* Treatment
* Clinical Notes
* Summary
* Prognosis

Preserve

* paragraphs
* line breaks
* section titles
* table contents

Do not collapse formatting into a single line.

---

# Error Handling

Each document must be processed independently.

Use try/catch per file.

Display

* Current File
* Processed Files
* Failed Files

Create

```
error.log
```

inside the output folder.

---

# Performance

Use

* async/await
* CancellationToken
* IDisposable where appropriate

Release all unmanaged resources.

The application should process thousands of documents.

---

# Code Quality

Follow

* SOLID
* DRY
* KISS

Use

* Dependency Injection
* Interfaces
* XML Documentation

Keep classes focused.

Avoid static helper classes unless absolutely necessary.

---

# Deliverables

Generate a complete Visual Studio solution.

The solution must compile successfully before continuing.

Implement incrementally.

Milestone 1

Create solution and architecture.

STOP.

Wait for approval.

Milestone 2

Implement UI.

STOP.

Wait for approval.

Milestone 3

Implement document readers.

STOP.

Wait for approval.

Milestone 4

Implement anonymization engine.

STOP.

Wait for approval.

Milestone 5

Implement export.

STOP.

Wait for approval.

Milestone 6

Integration testing.

STOP.

Wait for approval before moving to the next milestone.

Documentation Template in folder: D:\Cao học\Luận văn\Bệnh án mẫu