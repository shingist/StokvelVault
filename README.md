# StokvelVault — Automated Stokvel Ledger & Proof-of-Payment Reconciliation API

A South African-anchored financial ledger and automated receipt-reconciliation API built with **.NET 10 (LTS)**, **Clean Architecture**, **Entity Framework Core**, **QuestPDF**, and **Azure Functions + Azure AI Document Intelligence**.

---

## 1. What Problem Does This Solve?
Across South Africa, millions of people save together through **Stokvels** (community savings clubs) and rotational grocery or burial societies. However, most treasurers still manage group funds manually by collecting bank proof-of-payment screenshots on WhatsApp and tracking balances in paper notebooks or spreadsheets—leading to disputes, human math errors, and lack of transparent audit trails.

**StokvelVault** digitizes and automates that workflow:
1. **Group & Rotation Management:** Treasurers create a Stokvel group with a monthly Rand (`ZAR`) target, a fixed payout day (`1–28`), and member payout rotation order, validating South African mobile numbers (`+27`).
2. **Automated Proof-of-Payment Reconciliation:** When a member uploads a bank EFT/ATM receipt image (e.g., Capitec, FNB, Nedbank, ABSA) to Azure Blob Storage, an event-driven **Azure Function** triggers **Azure AI Document Intelligence** to extract the Rand amount.
3. **Fraud & Mismatch Detection:** If the extracted receipt amount matches the member's claimed deposit, the contribution is marked **Verified**, the member's balance is credited, and an immutable **LedgerEntry** is recorded. If the numbers differ, the contribution is automatically flagged as **Disputed** with a clear reason.
4. **Instant PDF Audit Statements:** Treasurers can export a formatted A4 PDF statement showing every member's balance, rotation position, and immutable ledger history for transparent sharing.

---

## 2. Solution Architecture
The repository follows **Clean Architecture** principles so core financial rules stay isolated from database and cloud infrastructure:

- **`.github/workflows/dotnet-ci.yml`** — Automated GitHub Actions CI (.NET 10 build + xUnit tests)
- **`src/StokvelVault.Domain`** — Pure entities (`StokvelGroup`, `Member`, `Contribution`, `LedgerEntry`) and South African validation rules
- **`src/StokvelVault.Application`** — Ledger orchestration service (`StokvelLedgerService`), DTOs, and persistence/OCR interfaces
- **`src/StokvelVault.Infrastructure`** — EF Core `DbContext`, South African seed data, QuestPDF generator, and Azure AI OCR client
- **`src/StokvelVault.Api`** — ASP.NET Core 10 REST API, Swagger UI, and PDF download endpoint
- **`src/StokvelVault.Functions`** — Isolated-worker Azure Function (Blob Trigger on `proofs-of-payment/{name}`)
- **`tests/StokvelVault.UnitTests`** — Automated xUnit tests for domain math, `+27` validation, and SQLite ledger reconciliation

---

## 3. API Endpoints

| Method | Endpoint | Description |
| :--- | :--- | :--- |
| `GET` | `/api/StokvelGroups` | Lists all Stokvel groups, members, rotation order, and total pool balance (`ZAR`). |
| `GET` | `/api/StokvelGroups/{groupId}` | Fetches full details for a specific Stokvel group. |
| `POST` | `/api/StokvelGroups` | Creates a new Stokvel group with a monthly `ZAR` target and payout day. |
| `POST` | `/api/StokvelGroups/{groupId}/members` | Registers a member and normalizes local `082...` numbers to `+2782...`. |
| `GET` | `/api/StokvelGroups/{groupId}/contributions` | Lists all pending, verified, and disputed contributions for a group. |
| `POST` | `/api/StokvelGroups/{groupId}/contributions` | Logs a new member contribution awaiting receipt verification. |
| `POST` | `/api/StokvelGroups/contributions/{id}/reconcile` | Reconciles a contribution against an extracted receipt `ZAR` amount. |
| `GET` | `/api/StokvelGroups/{groupId}/statement` | Generates and downloads an official A4 PDF audit statement via **QuestPDF**. |

---

## 4. How to Run Locally

### Prerequisites
- .NET 10.0 SDK

### Steps
1. Clone the repository and open the root `StokvelVault` folder in your terminal.
2. Run `dotnet test` to execute all automated xUnit domain and ledger service tests.
3. Run `dotnet run --project src/StokvelVault.Api` to start the Web API (this automatically creates and seeds the local SQLite database).
4. Open `https://localhost:7274/swagger` in your browser to explore the seeded **Tshepisong & Soweto Grocery Stokvel** data and download a sample PDF statement.

---

## 5. Architecture Decision Records (ADRs)

### ADR-001: .NET 10 (LTS) Target Runtime
- **Context:** .NET 8 reached end-of-support in November 2026.
- **Decision:** Standardize on **.NET 10 (LTS)** across the Web API, Class Libraries, and Isolated Azure Functions.
- **Trade-off:** Ensures long-term security patches through November 2028 while leveraging modern C# records and EF Core precision configurations.

### ADR-002: Relational SQL (`DECIMAL(18,2)`) over Document NoSQL for Ledger Math
- **Context:** Stokvel member balances and rotational payouts require strict ACID guarantees and zero floating-point rounding drift.
- **Decision:** Model `StokvelGroups`, `Members`, `Contributions`, and immutable `LedgerEntries` relationally with `DECIMAL(18,2)` and `CultureInfo.InvariantCulture` formatting.
- **Trade-off:** Slightly stricter schema migrations in exchange for guaranteed transactional consistency and auditable running balances.

### ADR-003: Asynchronous Blob-Triggered Azure Function for Receipt OCR
- **Context:** Extracting totals from South African bank proof-of-payment screenshots via Azure AI Document Intelligence takes 2–5 seconds.
- **Decision:** Decouple receipt OCR into an event-driven Blob-triggered Azure Function rather than blocking the HTTP API request.
- **Trade-off:** Introduces eventual consistency (`PendingVerification` -> `Verified`/`Disputed`) in exchange for fast API responsiveness and automatic retry resilience.
