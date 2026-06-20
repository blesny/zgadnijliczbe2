using System;
using System.Collections.Generic;
using System.Linq;

namespace ZgadnijLiczbe2._0
{
    // Pomocnicza klasa reprezentująca pojedynczy wynik
    public class PlayerRecord
    {
        public string Name { get; set; }
        public int Attempts { get; set; }
        public int Seconds { get; set; }
        public string Difficulty { get; set; } // "Łatwy", "Średni", "Trudny" lub wersje EN
        public bool IsNgPlus { get; set; }     // Czy rekord należy do trybu Nowa Gra Plus

        public PlayerRecord(string name, int attempts, int seconds, string difficulty, bool isNgPlus)
        {
            Name = name;
            Attempts = attempts;
            Seconds = seconds;
            Difficulty = difficulty;
            IsNgPlus = isNgPlus;
        }
    }

    public class HallOfFame
    {
        // Lista przechowująca nasze rekordy
        private List<PlayerRecord> _records;

        public HallOfFame()
        {
            _records = new List<PlayerRecord>();
        }

        // Zwraca liczbę rekordów (potrzebne do warunku w Menu Głównym)
        public int GetRecordsCount()
        {
            return _records.Count;
        }

        // Czyści całą tabelę wyników
        public void ClearRecords()
        {
            _records.Clear();
        }

        // Dodaje nowy rekord, sortuje i zostawia tylko TOP 5
        public void AddRecord(string name, int attempts, int seconds, string difficulty, bool isNgPlus)
        {
            // 1. Dodajemy nowy wpis do listy
            _records.Add(new PlayerRecord(name, attempts, seconds, difficulty, isNgPlus));

            // 2. Sortujemy za pomocą LINQ: najpierw po próbach rosnąco, potem po sekundach rosnąco
            _records = _records
                .OrderBy(r => r.Attempts)
                .ThenBy(r => r.Seconds)
                .ToList();
        }

        // Wyświetla tabelę wyników na ekranie (używane w MainMenu pod opcją 3)
        public void DisplayRecords(string language)
        {
            bool inHallOfFame = true;
            string currentDifficultyFilter = "Średni"; // Domyślny widok tabeli

            while (inHallOfFame)
            {
                Console.Clear();
                Console.WriteLine("============================================");

                if (language == "PL")
                {
                    Console.WriteLine("                HALL OF FAME                ");
                    Console.WriteLine($"      POZIOM: {currentDifficultyFilter.ToUpper()}      ");
                    Console.WriteLine("============================================");
                    Console.WriteLine("PRZEŁĄCZ POZIOM TRUDNOŚCI:");
                    Console.WriteLine("1. Łatwy | 2. Średni | 3. Trudny | 4. Powrót");
                    Console.WriteLine("--------------------------------------------");
                    Console.WriteLine(string.Format("{0,-5} | {1,-15} | {2,-7} | {3,-7}", "Poz.", "Gracz", "Próby", "Czas"));
                    Console.WriteLine("--------------------------------------------");
                }
                else
                {
                    // Tłumaczenie filtrów na potrzeby wyświetlania w EN
                    string engDiff = currentDifficultyFilter == "Łatwy" ? "EASY" : (currentDifficultyFilter == "Trudny" ? "HARD" : "MEDIUM");
                    Console.WriteLine("                HALL OF FAME                ");
                    Console.WriteLine($"      DIFFICULTY: {engDiff}      ");
                    Console.WriteLine("============================================");
                    Console.WriteLine("SWITCH DIFFICULTY LEVEL:");
                    Console.WriteLine("1. Easy | 2. Medium | 3. Hard | 4. Return");
                    Console.WriteLine("--------------------------------------------");
                    Console.WriteLine(string.Format("{0,-5} | {1,-15} | {2,-7} | {3,-7}", "Pos.", "Player", "Att.", "Time"));
                    Console.WriteLine("--------------------------------------------");
                }

                // Filtrujemy rekordy dla wybranego poziomu trudności i bierzemy tylko TOP 5
                var filteredRecords = _records
                    .Where(r => r.Difficulty == currentDifficultyFilter)
                    .Take(5)
                    .ToList();

                int position = 1;
                foreach (var record in filteredRecords)
                {
                    // Wyróżniamy wpisy z trybu Nowa Gra Plus dopiskiem [NG+] obok imienia gracza
                    string displayName = record.IsNgPlus ? $"{record.Name} [NG+]" : record.Name;

                    // string.Format dba o to, żeby kolumny były idealnie równe w konsoli
                    Console.WriteLine(string.Format("{0,-5} | {1,-15} | {2,-7} | {3}s",
                        position + ".",
                        displayName,
                        record.Attempts,
                        record.Seconds));
                    position++;
                }

                if (filteredRecords.Count == 0)
                {
                    Console.WriteLine(language == "PL" ? "   Brak rekordów dla tego poziomu." : "   No records for this difficulty level.");
                }

                Console.WriteLine("============================================");
                Console.WriteLine(language == "PL" ? "Wybierz opcję (1-4):" : "Choose option (1-4):");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        currentDifficultyFilter = "Łatwy";
                        break;
                    case "2":
                        currentDifficultyFilter = "Średni";
                        break;
                    case "3":
                        currentDifficultyFilter = "Trudny";
                        break;
                    case "4":
                        inHallOfFame = false;
                        break;
                }
            }
        }
    }
}