
# Projekt WPF - Lista uczniów

## Opis projektu

Aplikacja desktopowa stworzona w technologii WPF (Windows Presentation Foundation) w języku C#.

Program umożliwia wyświetlanie listy uczniów z podziałem na klasy oraz sortowanie ich alfabetycznie według nazwiska.

## Funkcjonalności

- Wczytywanie danych uczniów z pliku dane.txt.
- Automatyczne pobieranie dostępnych klas.
- Wybieranie klasy z listy rozwijanej.
- Wyświetlanie uczniów należących do wybranej klasy.
- Sortowanie uczniów alfabetycznie według nazwiska.
- Wyświetlanie danych w tabeli DataGrid.

## Technologie

- C#
- WPF
- .NET
- LINQ
- XAML
- Visual Studio

## Struktura danych

Każdy uczeń posiada następujące informacje:

- Imię
- Nazwisko
- Klasa
- Numer

Dane uczniów przechowywane są w pliku dane.txt.

## Format pliku dane.txt

Każdy wiersz zawiera dane jednego ucznia oddzielone spacjami.

Przykład:

    Jan Kowalski 2A 15
    Anna Nowak 2B 8
    Piotr Wiśniewski 2A 12

## Obsługa programu

1. Uruchom aplikację.
2. Wybierz klasę z listy rozwijanej.
3. Kliknij przycisk Pokaż, aby wyświetlić uczniów z wybranej klasy.
4. Kliknij przycisk SORTUJ, aby posortować uczniów alfabetycznie według nazwiska.

## TODO.md
- int.Parse
- cala biblioteka Linq
  - .where
  - .selected
- x:Name czy Name
- Split
- Lista objektów List<Uczen>



## Uruchomienie projektu

1. Sklonuj repozytorium z GitHuba.
2. Otwórz plik rozwiązania .slnx lub .sln w Visual Studio.
3. Upewnij się, że plik dane.txt znajduje się w odpowiednim miejscu i jest kopiowany do katalogu wyjściowego.
4. Uruchom projekt.
