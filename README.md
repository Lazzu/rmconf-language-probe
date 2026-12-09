# Fixture repository

This repository is the corpus a `reality-model-conformance` run indexes into its
own namespace. It is deliberately small: every file below is referenced by at
least one requirement, and every expectation in
[`../requirements/query.yaml`](../requirements/query.yaml) names a file here.

Nothing in this repository is compiled, executed, or shipped. It exists so the
suite states expectations against content whose exact text it controls, instead
of against a product namespace that changes under it.

## Languages

Eight languages, chosen so that every pipeline the suite tests has at least one
language that exercises it, and so that the *unsupported* cases have a language
too — Go has no `inherits`, and only C# emits `injects` and `references`
([`../../docs/languages.md`](../../docs/languages.md)).

## What it contains

| Path | Language | Role |
| --- | --- | --- |
| `code/Python/operations/invoice_rounding.py` | Python | Money rounding; the code half of the rounding pair. |
| `code/Python/operations/inventory_reservation.py` | Python | Stock reservations; code with no documentation pair. |
| `code/Python/operations/stock_api.py` | Python | FastAPI routes and an `httpx` call; the fixture's only Python route and service edge. |
| `code/Go/settlement/netting.go` | Go | Counterparty netting, and the fixture's only `net/http` call site. |
| `code/CSharp/Billing/CreditNoteAllocator.cs` | C# | Credit note allocation, plus the constructor-injection and field-reference pair. |
| `code/CSharp/Api/ShipmentsController.cs` | C# | The data-path controller: an attributed route that writes a table and reads it back. |
| `code/TypeScript/shipping/settlement.ts` | TypeScript | Class inheritance, calls, and the fixture's only `fetch`/`axios` route calls. |
| `code/Java/warehouse/CountedBin.java` | Java | Class inheritance and calls. |
| `code/Rust/shipping/tariff.rs` | Rust | Trait implementation, calls to `http.Get`-free helpers, and `use`. |
| `code/PHP/delivery/Address.php` | PHP | Class inheritance and calls. |
| `code/Ruby/routing/stop.rb` | Ruby | Class inheritance and a private helper call. |
| `notes/invoice-rounding.md` | Markdown | Prose describing the rounding rule and naming the method. |
| `notes/reservations.md` | Markdown | Prose describing reservations and naming the ledger methods. |
| `notes/netting.md` | Markdown | Prose describing netting and naming the Go functions. |
| `notes/credit-notes.md` | Markdown | Prose describing credit note allocation. |
| `notes/pick-slip-printing.md` | Markdown | Prose outside the documentation workspace. |
| `notes/workspaces/picking-schedule.md` | Markdown | Prose inside the documentation workspace, or outside it when the workspace is not declared. |

Chunk categories follow the platform's file-type rules: every file in the table
above is `SourceCode`, every `.md` file is `Documentation`, and the
`jira/search-jql.json` payload is data for a mock, not a fixture document. None of these files is
a build file, a lockfile, or infrastructure, so no chunk of this repository is
expected to be reclassified as `InfrastructureAsCode` or `Configuration`.

Two rules the fixture keeps on purpose, so that a query can be written that
separates the two sides:

- Each documentation page names at least one symbol from its code file, so a
  symbol-name query can be answered by documentation as well as by code.
- No page repeats a distinctive sentence from another page, so a chunk-level
  assertion on prose is unique to one file.

The documentation workspace under `notes/workspaces/` holds exactly one page.
Its purpose is defined in
[`../docs/requirements/scoping.md`](../docs/requirements/scoping.md).
