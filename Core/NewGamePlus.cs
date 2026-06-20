using System;

namespace ZgadnijLiczbe2._0
{
    // Dziedziczymy po klasie Game
    public class NewGamePlus : Game
    {
        private string _currentDifficulty = "Średni";

        public NewGamePlus(Settings settings, HallOfFame hallOfFame) : base(settings, hallOfFame)
        {
        }

        public override void Play()
        {
            Console.Clear();
            int maxNumber = 100; // Domyślnie średni

            // 1. Wybór poziomu trudności (taki sam jak w zwykłej grze)
            if (_settings.Language == "PL")
            {
                Console.WriteLine("=== TRYB NEW GAME PLUS (ZA DUŻO / ZA MAŁO + PRZELOSOWYWANIE) ===");
                Console.WriteLine("WYBIERZ POZIOM TRUDNOŚCI:");
                Console.WriteLine("1. Łatwy (1-50)");
                Console.WriteLine("2. Średni (1-100)");
                Console.WriteLine("3. Trudny (1-250)");
            }
            else
            {
                Console.WriteLine("=== NEW GAME PLUS MODE (TOO HIGH / TOO LOW + REROLL) ===");
                Console.WriteLine("CHOOSE DIFFICULTY LEVEL:");
                Console.WriteLine("1. Easy (1-50)");
                Console.WriteLine("2. Medium (1-100)");
                Console.WriteLine("3. Hard (1-250)");
            }

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    maxNumber = 50;
                    _currentDifficulty = "Łatwy";
                    break;
                case "2":
                    maxNumber = 100;
                    _currentDifficulty = "Średni";
                    break;
                case "3":
                    maxNumber = 250;
                    _currentDifficulty = "Trudny";
                    break;
                default:
                    Console.WriteLine(_settings.Language == "PL" ? "Niepoprawny wybór. Ustawiono poziom Średni." : "Invalid choice. Medium level set.");
                    _currentDifficulty = "Średni";
                    Console.ReadKey();
                    break;
            }

            // 2. Uruchomienie specyficznej pętli NG+
            ExecuteNgPlusLoop(1, maxNumber);
        }

        private int ExecuteNgPlusLoop(int min, int max)
        {
            Random random = new Random();
            int targetNumber = random.Next(min, max + 1);

            int totalAttempts = 0;
            int currentSeriesShots = 0;
            int changeThreshold = random.Next(6, 9);

            bool hasGuessed = false;

            _stopwatch.Restart();

            while (!hasGuessed)
            {
                if (_settings.Language == "PL")
                {
                    Console.WriteLine($"\n[Próba {totalAttempts + 1}] Podaj liczbę od {min} do {max}:");
                }
                else
                {
                    Console.WriteLine($"\n[Attempt {totalAttempts + 1}] Enter a number between {min} and {max}:");
                }

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int currentGuess))
                {
                    Console.WriteLine(_settings.Language == "PL" ? "To nie jest poprawna liczba!" : "That's not a valid number!");
                    continue;
                }
                if (currentGuess < min || currentGuess > max)
                {
                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"[BŁĄD] Podana liczba musi być w zakresie od {min} do {max}! Ta próba nie jest liczona.");
                    }
                    else
                    {
                        Console.WriteLine($"[ERROR] Entered number must be between {min} and {max}! This attempt is not counted.");
                    }
                    continue; // Przeskakuje resztę pętli (nie zwiększa liczników prób)
                }
                totalAttempts++;
                currentSeriesShots++;

                // WARUNEK WYGRANEJ
                if (currentGuess == targetNumber)
                {
                    _stopwatch.Stop();
                    hasGuessed = true;
                    int seconds = (int)_stopwatch.Elapsed.TotalSeconds;

                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"NIESAMOWITE! Ukończyłeś tryb NG+ za {totalAttempts}. razem! Czas: {seconds} sekund.");
                    }
                    else
                    {
                        Console.WriteLine($"INCREDIBLE! You completed NG+ mode in {totalAttempts} attempts! Time: {seconds} seconds.");
                    }
                    string playerName = "";
                    bool isFirstAttempt = true;

                    do
                    {
                        if (!isFirstAttempt)
                        {
                            Console.WriteLine(_settings.Language == "PL" ? "\n[BŁĄD] Nick nie może być pusty!" : "\n[ERROR] Nick cannot be empty!");
                        }

                        if (_settings.Language == "PL")
                        {
                            Console.WriteLine("Podaj swój nick do Hall of Fame:");
                        }
                        else
                        {
                            Console.WriteLine("Enter your nick for Hall of Fame:");
                        }

                        playerName = Console.ReadLine();
                        isFirstAttempt = false;

                    } while (string.IsNullOrWhiteSpace(playerName));

                    // ZAPISUJEMY REKORD NG+ DO TEJ SAMEY TABELI
                    _hallOfFame.AddRecord(playerName, totalAttempts, seconds, _currentDifficulty, true);
                    Console.ReadKey();
                    return totalAttempts;
                }

                if (currentSeriesShots >= changeThreshold)
                {
                    targetNumber = random.Next(min, max + 1);
                    currentSeriesShots = 0;
                    changeThreshold = random.Next(6, 9);

                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine("[SYSTEM] Liczba została zmieniona i przelosowana na nowo!");
                    }
                    else
                    {
                        Console.WriteLine("[SYSTEM] The number has been rerolled!");
                    }
                    continue;
                }

                base.ShowHint(currentGuess, targetNumber, random);
            }

            return totalAttempts;
        }
    }
}