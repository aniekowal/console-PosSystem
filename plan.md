# Plan

A console POS in .NET 10. It started as a C# exercise and is meant to become a portfolio project that shows an understanding of the language.

**Done =** two features work: product management and sales. After that, occasional development.

**Deadlines:** cart and sales with tests by 2026-12-30 (done), final fixes by 2027-01-03. After that: learning SQL, EF Core and ASP.NET.

## Architecture

Three projects in the solution (`PosConsole.slnx`):

- **Core** (`PosConsole.Core.*`) – logic and data. Does not use `Console` or anything from `App`.
- **App** (`PosConsole.App.*`) – console screens: they ask the user, call Core and turn statuses into messages.
- **Tests** (`PosConsole.Core.Tests`) – xUnit tests for Core; can see `internal` Core classes through `InternalsVisibleTo`.

```
Program.Main
 └─ CashRegister (App)            builds databases, services and screens
     ├─ InitScreen                database loading + recovery     [screen ✔]
     │   └─ InitService (Core)
     └─ MainMenuScreen            main menu                       [screen ✔]
         ├─ SaleService (App)     sales (skeleton)                [to be replaced by SaleScreen]
         │   └─ SaleService (Core) + Cart                         [cart ✔, service in progress]
         └─ ProductMenuScreen     product menu + editing          [screen ✔]
             └─ ProductService (Core)

InitService and ProductService share one database:
ProductDataBase : DataBaseJson<Product> : DataBase<T>
```

```
Core/
  DataBase/      DataBase<T>, DataBaseJson<T>, ProductDataBase
  Enums/         statuses: AddStatus, DeleteStatus, ReplaceStatus, ProductStatus, IOStatus
  Peristance/    JsonMethods, IOMethods
  Services/      InitService, ProductService, SaleService (in progress)
  Types/         Product, RawProduct, IDataBaseItem<T>; CartTypes/ – Cart, CartItem
App/
  Enums/         menu options: MainMenuSelector, RecoveryInitOption
  Screens/       screens (Screen suffix); Common/ – BasicPrompts, BasicSpectreMethods
  Services/      CashRegister + old SaleService (to be removed)
  UserInterface/ IUserInterface + BasicConsoleUI – temporary, only used by the old SaleService
Tests/           InitServiceTest, CartTest
```

## Done

### Core
- [X] `DataBase<T>`: list + HashSet, `TryAdd` / `TryDelete` (virtual), `IsAny`, `Where`, `IsModified` flag (set on change, cleared after a successful save)
- [X] `DataBaseJson<T>`: atomic save (`savetemp.json` → verification → swap, old file goes to `backup/`), `TryLoadAsync`, `TryLoadBackupAsync`, `ListBackups`
- [X] `ProductDataBase`: EAN uniqueness in `TryAdd`
- [X] `Product`: immutable, `Equals` / `GetHashCode` over the whole object, EAN as `string` (EAN-8 / EAN-13, GS1 check digit), `ValidateData`, `MatchesEan` / `MatchesName` predicates
- [X] `RawProduct`: raw user input (record)
- [X] `ProductService`: `TryAdd` and `TryReplace` (price parsing + validation), `TryDelete`, `SearchByEan`, `SearchByName`, `TrySaveAsync`, `IsModified`
  - `TryReplace`: all checks first (EAN taken by another product, no changes), only then delete + add
- [X] `InitService`: loading the database, listing backups, loading a backup
- [X] `CartItem`: product + quantity (at least 1), item total
- [X] `Cart` (`internal`): `TryAdd` (adding again increases the quantity), `TryChangeQuantity`, `Delete`, `GetSum`, read-only list

### App
- [X] `ProductMenuScreen`: add, edit, save, exit (blocked when there are unsaved changes), help
- [X] Editing: search by EAN / name (pick from a list), `RawProduct` draft, `change ean/name/price`, `diff`, `replace`, `delete` (with confirmation), `discard`
- [X] `MainMenuScreen`: main menu in Spectre.Console
- [X] `InitScreen`: database loading and recovery loop (reload / backup / cancel)
- [X] `BasicPrompts`, `BasicSpectreMethods`: shared prompts and status output for screens
- [X] All user-facing text in English

### Tests
- [X] `InitServiceTest`: loading the database, listing and loading backups
- [X] `CartTest`: adding, changing quantity, deleting, total

## In progress: turning services into screens

After each screen: remove the moved methods from `IUserInterface` / `BasicConsoleUI`, build, test, commit.

1. [X] Product menu → `ProductMenuScreen`
2. [X] Cleanup after the product menu: remove `ProductManagementService` and the `PM...` methods from `IUserInterface` / `BasicConsoleUI`
3. [X] Main menu → `MainMenuScreen` (in Spectre.Console)
4. [X] Sales
   - [X] `Cart` and `CartItem` in Core + tests
   - [X] `SaleService` in Core: product by EAN → cart, statuses + tests
   - [X] `SaleScreen` in Spectre.Console, remove `SaleService` from App
5. [X] Initialization: loading and backup listing moved to Core, recovery loop as `InitScreen`
6. [ ] Remove `IUserInterface` and `BasicConsoleUI`
7. [ ] (optional) Facade in Core: creates databases and services, databases become `internal`
8. [X] Core as a separate project (class library) in the solution – classes used by App must be `public`

## Fixes by 2027-01-03
- [ ] A database loaded from a backup is not marked as modified, so it cannot be saved to `save.json` without editing something first.
- [ ] `Cart.TryAdd`: `Append(...).ToList()` replaces the list, so a read-only list returned earlier shows the old state.
- [ ] Remove the unused `JsonMethodsResult` enum.
- [ ] `SaleScreen`: finish and check adding several items at once (`5`, `*`, EAN, Enter).
- [ ] `SaleScreen`: clear the typed text and the last message when a sale ends; set the message after deleting an item.
- [ ] `SaleScreen`: ignore Enter on an empty EAN; reset the selection when entering `Delete`.
- [ ] `SaleScreen`: `ReadKey(true)`, typos in messages, unused `using`.
- [X] Typos in `InitScreen` messages.

## Decisions
- Statuses instead of exceptions: `Try...` methods return enums; value `0` = `NotStarted`, `1` = `Success`, then errors. Compare by name, not by number.
- Core returns data and statuses, never text for the user. The screen turns a status into a message and decides on navigation.
- Screens stay thin: a decision that would be the same in any UI belongs in Core.
- A screen's constructor takes only the services it uses.
- No separate flow/view layer in App (MVP/MVVM) – overkill at this scale.
- Only `Cart` creates cart items; `SaleService` passes it a product and a quantity.
- `Cart` recognizes a product by reference (`==`). This is enough as long as a cart cannot outlive a product edit; switch to comparing by EAN with EF Core.
- Product data is validated in `Product`, database rules (EAN uniqueness) in the database.
- Saving is manual, from the menu; no changes = no save (fewer backups).
- `ProductMenuScreen` stays on plain `Console`; the other screens use Spectre.Console. Spectre only in App.
- Branches: `feature/...`, `fix/...`, `refactor/...`; `master` always builds and runs; merging through PRs.

## Postponed
- Tests for `ProductService` and `Product` – EAN validation, `TryAdd`, `TryReplace`.
- Portfolio README: what the project shows, not only how to run it.
- EAN index (dictionary) – not needed at the current scale.
- First run (creating folders and empty files) – a separate class. `testDataBase/` is in `.gitignore`, so on a fresh clone the program cannot get past recovery without a manually created `save.json`.
- Data path: currently the relative `testDataBase`; eventually `LocalApplicationData` + override by argument.
- Validation of data loaded from a file (e.g. `null` name, duplicate EANs).
- Backup limit / rotation.
- Fuzzy search (FuzzySharp).
- A receipt stores a copy of the name and price, not a reference to the product.
- ASP.NET API on the same Core library, data in SQL through EF Core.
- Employees and login, saving receipts, regular customers.
- File verification by hash.
