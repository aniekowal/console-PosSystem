# Plan

Konsolowy POS w .NET 10. Zaczął jako ćwiczenie C#, docelowo projekt do portfolio pokazujący zrozumienie języka.

**Gotowe =** działają dwie funkcje: zarządzanie produktami i sprzedaż. Potem rozwój okazjonalny.

## Architektura

Jeden program, dwie warstwy (na razie foldery w jednym projekcie):

- **Core** (`PosConsole.Core.*`) – logika i dane. Nie używa `Console` ani niczego z `App`.
- **App** (`PosConsole.App.*`) – ekrany konsoli: pytają użytkownika, wołają Core, tłumaczą statusy na komunikaty.

```
Program.Main
 └─ CashRegister (App)            składa bazy, usługi i ekrany
     ├─ InitializationService     wczytanie bazy + odzyskiwanie   [do przerobienia]
     └─ NavigationService         menu główne                     [do przerobienia]
         ├─ SaleService           sprzedaż (szkielet)             [do przerobienia]
         └─ ProductMenuScreen     menu produktów + edycja         [ekran ✔]
             └─ ProductService (Core)
                 └─ ProductDataBase : DataBaseJson<Product> : DataBase<T>
```

```
Core/
  DataBase/      DataBase<T>, DataBaseJson<T>, ProductDataBase
  Enums/         statusy: AddStatus, DeleteStatus, ReplaceStatus, ProductStatus, IOStatus
  Peristance/    JsonMethods, IOMethods
  Services/      ProductService
  Types/         Product, RawProduct, IDataBaseItem<T>
App/
  Enums/         opcje menu: PMOption, PMEditOption, ServiceSelector, RecoveryInitOption, ...
  Screens/       ekrany (przyrostek Screen); Common/ – wspólne pytania (BasicPrompts)
  Services/      CashRegister + usługi czekające na przerobienie na ekrany
  UserInterface/ IUserInterface + BasicConsoleUI – tymczasowe, znikają w miarę przenoszenia
```

## Zrobione

### Core
- [X] `DataBase<T>`: lista + HashSet, `TryAdd` / `TryDelete` (virtual), `IsAny`, `Where`, flaga `IsModified` (ustawiana przy zmianie, zerowana po udanym zapisie)
- [X] `DataBaseJson<T>`: zapis atomowy (`savetemp.json` → weryfikacja → podmiana, stary plik do `backup/`), `TryLoadAsync`, `TryLoadBackupAsync`, `ListBackups`
- [X] `ProductDataBase`: unikalność EAN w `TryAdd`
- [X] `Product`: niemutowalny, `Equals` / `GetHashCode` po całym obiekcie, EAN jako `string` (EAN-8 / EAN-13, cyfra kontrolna GS1), `ValidateData`, predykaty `MatchesEan` / `MatchesName`
- [X] `RawProduct`: surowe dane od użytkownika (record)
- [X] `ProductService`: `TryAdd` i `TryReplace` (parsowanie ceny + walidacja), `TryDelete`, `SearchByEan`, `SearchByName`, `TrySaveAsync`, `IsModified`
  - `TryReplace`: najpierw wszystkie sprawdzenia (EAN zajęty przez inny produkt, brak zmian), dopiero potem delete + add

### App
- [X] `ProductMenuScreen`: add, edit, save, exit (blokada wyjścia przy niezapisanych zmianach), help
- [X] Edycja: wyszukiwanie po EAN / nazwie (wybór z listy), draft `RawProduct`, `change ean/name/price`, `diff`, `replace`, `delete` (z potwierdzeniem), `discard`
- [X] `BasicPrompts`: wspólne pytania dla ekranów

## W toku: przerabianie usług na ekrany

Po każdym ekranie: usunąć z `IUserInterface` / `BasicConsoleUI` przeniesione metody, zbudować, przetestować, commit.

1. [X] Menu produktów → `ProductMenuScreen`
2. [ ] Sprzątanie po menu produktów: usunąć `ProductManagementService` i metody `PM...` z `IUserInterface` / `BasicConsoleUI`
3. [ ] Menu główne → `MainMenuScreen` (na Spectre.Console)
4. [ ] Sprzedaż → `SaleScreen` + logika koszyka w Core (na Spectre.Console)
5. [ ] Inicjalizacja: wczytywanie i lista backupów do Core, pętla odzyskiwania jako `InitScreen`
6. [ ] Usunąć `IUserInterface` i `BasicConsoleUI`
7. [ ] (opcjonalnie) Fasada w Core: tworzy bazy i usługi, bazy `internal`
8. [ ] (opcjonalnie) Core jako osobny projekt (class library) w solution – klasy używane przez App muszą być `public`

## Ustalenia
- Status zamiast wyjątków: metody `Try...` zwracają enumy; wartość `0` = brak wyniku (`None` / `NotStarted` / `NotInit`).
- Core zwraca dane i statusy, nigdy teksty dla użytkownika. Ekran zamienia status na komunikat i decyduje o nawigacji.
- Ekran ma być cienki: decyzja, która byłaby taka sama w każdym UI, należy do Core.
- Ekran dostaje w konstruktorze tylko usługi, których używa.
- Bez osobnej warstwy przepływ/widok w App (MVP/MVVM) – na tę skalę przerost formy.
- Walidacja danych produktu w `Product`, reguły bazy (unikalność EAN) w bazie.
- Zapis ręczny z menu; bez zmian = bez zapisu (mniej backupów).
- Istniejące ekrany zostają na zwykłym `Console`; nowe (menu główne, sprzedaż) na Spectre.Console. Spectre tylko w App.
- Branche: `feature/...`, `fix/...`, `refactor/...`; `master` zawsze się buduje i uruchamia; scalanie przez PR.

## Odłożone
- Testy jednostkowe Core (xUnit) – walidacja EAN, `TryAdd`, `TryReplace`.
- README pod portfolio: co projekt pokazuje, nie tylko jak uruchomić.
- Indeks po EAN (słownik) – przy obecnej skali niepotrzebny.
- Pierwsze uruchomienie (tworzenie folderów i pustych plików) – osobna klasa.
- Ścieżka danych: teraz względna `testDataBase`; docelowo `LocalApplicationData` + nadpisanie argumentem.
- Walidacja danych wczytanych z pliku (np. `null` w nazwie, duplikaty EAN).
- Limit / rotacja backupów; `testDataBase/backup/` do `.gitignore`.
- Wyszukiwanie przybliżone (FuzzySharp).
- Rachunek zapisuje kopię nazwy i ceny, nie odwołanie do produktu.
- API w ASP.NET na tej samej bibliotece Core.
- Weryfikacja plików przez hash.
