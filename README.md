# Pet Health History

Aplikacja do śledzenia historii zdrowia zwierząt domowych.

Autor: Olga Tomaszewska (31912)

## Funkcjonalności

- Zarządzanie listą zwierząt (dodawanie, edycja, usuwanie)
- Rejestrowanie zdarzeń medycznych:
    - Wizyty lekarskie
    - Zabiegi
    - Wyniki badań laboratoryjnych
- Przeszukiwanie historii zdrowia zwierzęcia
- Losowanie ciekawostek o danym gatunku zwierzęcia

## Wymagania projektowe

1. **Instrukcje warunkowe**: Wykorzystane do walidacji danych i sterowania logiką aplikacji (np. `if`, `switch`)
2. **Pętle**: Wykorzystane do wyświetlania list danych i przetwarzania kolekcji (np. `@foreach`)
3. **Kolekcje generyczne**: Wykorzystanie `ICollection<T>`, `List<T>`, `IEnumerable<T>` do przechowywania relacji i danych
4. **Baza danych**: Dane przechowywane w bazie SQLite przy użyciu Entity Framework
5. **Interfejs użytkownika**: Aplikacja webowa zbudowana w technologii Blazor z Bootstrap
6. **LINQ**: Wykorzystane do filtrowania i sortowania danych (np. `.Where()`, `.OrderByDescending()`, `.Select()`)
7. **Walidacja danych**: Sprawdzanie poprawności wprowadzanych danych (daty, wymagane pola)
8. **Asynchroniczność**: Operacje bazodanowe wykonywane asynchronicznie (`async`/`await`)

## Uruchomienie

Wymagany jest zainstalowany .NET SDK 10.0.

```bash
dotnet run
```

Aplikacja uruchomi się domyślnie na `https://localhost:5001`.
