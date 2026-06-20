# ZgadnijLiczbe2.0

Projekt akademicki realizowany w ramach przedmiotu Programowanie Obiektowe. Gra konsolowa napisana w języku C#, polegająca na odgadywaniu wylosowanej liczby z wykorzystaniem mechanizmów programowania obiektowego (OOP). Jest to sequel projektu **ZgadnijLiczbe**.

## 🚀 Funkcje aplikacji

* **Tryb Standardowy:** Klasyczna rozgrywka w zgadywanie liczby z podpowiedziami „Za dużo / Za mało”.
* **Tryb New Game Plus (NG+):** Wyższy poziom trudności, w którym szukana liczba jest automatycznie przelosowywana na nową po wykonaniu określonej serii strzałów.
* **Wybór poziomu trudności:** Łatwy (1-50), Średni (1-100), Trudny (1-250).
* **System zapisu wyników:** Tabela najlepszych wyników (Hall of Fame) segregująca graczy według liczby prób i czasu rozgrywki.
* **Obsługa wielu języków:** Gra dostępna w wersji polskiej (PL) oraz angielskiej (EN).

## 🏗️ Architektura projektu i wykorzystane mechanizmy OOP

Projekt został zaprojektowany zgodnie z zasadami czystego kodu oraz paradygmatem obiektowym:

* **Abstrakcja i Polimorfizm:** Klasa bazowa `Game` definiuje abstrakcyjną metodę `Play()`, której specyficzną implementację dostarczają klasy pochodne.
* **Dziedziczenie:** Klasa `NewGamePlus` dziedziczy po klasie `Game`, wykorzystując konstruktor bazowy (`base`) oraz współdzielone metody pomocnicze, takie jak system podpowiedzi `ShowHint`.
* **Hermetyzacja:** Pola i metody pomocnicze klas zostały zabezpieczone odpowiednimi modyfikatorami dostępu (`private`, `protected`).
* **Zasada DRY (Don't Repeat Yourself):** Wspólna logika generowania komunikatów została wydzielona do klasy bazowej, co zapobiega duplikacji kodu.
* **Przetwarzanie danych (LINQ):** Tablica wyników Hall of Fame jest filtrowana i sortowana przy użyciu zapytań LINQ.

## 🛠️ Technologie

* **Język:** C# 
* **Platforma:** .NET Core / .NET Console Application
* **Narzędzia:** Visual Studio / Git

## 📋 Jak uruchomić projekt

1. Sklonuj repozytorium:
   ```bash
   git clone [https://github.com/blesny/ZgadnijLiczbe2.0.git](https://github.com/blesny/ZgadnijLiczbe2.0.git)
