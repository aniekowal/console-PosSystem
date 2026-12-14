# Plan

Konsolowy POS w .NET 10. Logika docelowo trafi do osobnej biblioteki.

## Architektura

```
Program.Main
 └─ CashRegister                 tworzy bazy i usługi, uruchamia inicjalizację i nawigację
     ├─ InitializationService    wczytanie baz + odzyskiwanie (ponów / backup / zakończ)
     └─ NavigationService        główne menu (ServiceSelector)
         ├─ SaleService          sprzedaż (szkielet)
         └─ ProductManagementService   menu produktów (PMOption), zapis przy wyjściu
             └─ ProductService   logika produktów: dodaj, usuń, szukaj, zapis
                 └─ ProductDataBase : DataBaseJson<Product> : DataBase<T>
```

- `IUserInterface` – kasa i usługi rozmawiają z użytkownikiem tylko przez interfejs; `BasicConsoleUI` to testowa implementacja. `Console` używamy wyłącznie w klasie UI.
- Ta sama instancja bazy jest współdzielona przez usługi (typ referencyjny, pola `readonly`).

## Zrobione

### DataBase&lt;T&gt; (abstrakcyjna)
- [X] Lista + HashSet, `GetList`, `GetHashSet`, `SetList` (protected)
- [X] `TryAdd` → `AddStatus`, `TryDelete` → `DeleteStatus` (virtual)
- [X] `IsAny`, `Where(Func<T,bool>)`

### DataBaseJson&lt;T&gt; (abstrakcyjna)
- [X] `TrySaveAsync` – zapis atomowy: `savetemp.json` → weryfikacja odczytu → podmiana `save.json`, stary plik idzie do `backup/`
- [X] `TryLoadAsync`, `TryLoadBackupAsync`
- [X] `ListBackups` – tylko pliki `backup-*-*.json`, posortowane od najnowszych, zwraca status

### Product
- [X] Niemutowalny (właściwości tylko `get`), serializuje się przez System.Text.Json
- [X] `Equals` / `GetHashCode` po całym obiekcie (`HashCode.Combine`)
- [X] EAN jako `string`: same cyfry ASCII, EAN-8 / EAN-13, cyfra kontrolna GS1
- [X] `ValidateData` → `ProductStatus`
- [X] Predykaty do wyszukiwania: `MatchesEan`, `MatchesName` (fragment, `OrdinalIgnoreCase`)

### Usługi
- [X] `InitializationService` – wczytanie + pętla odzyskiwania
- [X] `ProductService` – `TryAdd` (walidacja → dodanie, unikalność EAN), `TryDelete`, `SearchByEan`, `SearchByName`, `TrySaveAsync`
- [X] `NavigationService` – główne menu
- [X] `ProductManagementService` – szkielet menu, zapis i wyjście

### StaticMethods
- [X] `JsonMethods` – serializacja / deserializacja z mapowaniem wyjątków na `IOStatus`
- [X] `IOMethods` – usuwanie, przenoszenie, podmiana plików, tworzenie katalogu

## W toku: menu produktów (seria branchy)
1. [ ] `feature/product-menu` – szkielet menu, zapis przy wyjściu tylko gdy były zmiany, obsługa błędu zapisu (komunikat + ponów)
2. [ ] `feature/product-edit` – dodawanie, usuwanie (wyszukaj → wybierz → potwierdź), edycja (nowy obiekt + podmiana)
3. [ ] `feature/save-rollback` – kopia listy po udanym zapisie, opcja przywrócenia stanu przy nieudanym zapisie

## Ustalenia
- Status zamiast wyjątków: metody `Try...` zwracają enumy (`IOStatus`, `AddStatus`, `DeleteStatus`, `ProductStatus`); wartość `0` w enumie = brak wyniku (`None` / `NotStarted` / `NotInit`).
- Walidacja danych produktu w `Product`, reguły bazy (duplikaty, klucz) w bazie.
- `Trim` danych wejściowych robi UI przy odczycie, usługi dostają czyste dane.
- Autozapis: przy wyjściu z menu, nie po każdej operacji; bez zmian = bez zapisu (mniej backupów).
- Branche: `feature/...`, `fix/...`, `refactor/...`; `master` zawsze się buduje i uruchamia; scalanie przez PR.

## Odłożone
- Indeks po EAN (słownik) – przy obecnej skali niepotrzebny; jeśli wróci: haczyki `protected virtual` w `DataBase<T>` (Template Method).
- Wstrzykiwanie zależności z zewnątrz + interfejsy usług – przy testach jednostkowych lub wydzielaniu biblioteki.
- Pierwsze uruchomienie (tworzenie folderów i pustych plików) – osobna klasa statyczna.
- Ścieżka danych: teraz względna `testDataBase` (działa z `dotnet run` w folderze projektu); docelowo `LocalApplicationData` + nadpisanie argumentem.
- Walidacja danych wczytanych z pliku (np. `null` w nazwie, duplikaty EAN).
- Limit / rotacja backupów.
- Wyszukiwanie przybliżone (FuzzySharp) jako fallback, osobny branch.
- Ładne UI (Spectre.Console) jako druga implementacja `IUserInterface`.
- Sprzedaż / rachunki – rachunek zapisuje kopię nazwy i ceny, nie odwołanie do produktu.
- Weryfikacja plików przez hash.
