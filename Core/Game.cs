using System;
using System.Diagnostics;

namespace ZgadnijLiczbe2._0
{
    public abstract class Game
    {
        protected Settings _settings;
        protected HallOfFame _hallOfFame;
        protected Stopwatch _stopwatch;
        protected string _currentDifficulty = "Średni"; // Przechowuje tekstową nazwę poziomu trudności

        // Baza losowych komunikatów
        protected string[] tooLowPL = { "Za mało!", "Spróbuj wyżej!", "Niestety, to wciąż za mała liczba.", "Chyba musisz dodać parę oczek!", "Nisko! Celuj wyżej." };
        protected string[] tooLowEN = { "Too low!", "Try a higher number!", "Unfortunately, that's still too small.", "You need to add a bit more!", "Low! Aim higher." };
        protected string[] tooHighPL = { "Za dużo!", "Przesadziłeś!", "Zejdź trochę niżej.", "Wystrzeliłeś w kosmos! Za dużo.", "Za wysokie progi! Zmniejsz liczbę." };
        protected string[] tooHighEN = { "Too high!", "You went over!", "Go a bit lower.", "Shot into space! Too high.", "Too much! Lower your guess." };

        public Game(Settings settings, HallOfFame hallOfFame)
        {
            _settings = settings;
            _hallOfFame = hallOfFame;
            _stopwatch = new Stopwatch();
        }

        public abstract void Play();

        // Metoda startowa z wyborem poziomu trudności
        public int StartGame(int maxAttempts = 0)
        {
            Console.Clear();
            int maxNumber = 100; // Domyślnie średni

            if (_settings.Language == "PL")
            {
                Console.WriteLine("WYBIERZ POZIOM TRUDNOŚCI:");
                Console.WriteLine("1. Łatwy (1-50)");
                Console.WriteLine("2. Średni (1-100)");
                Console.WriteLine("3. Trudny (1-250)");
            }
            else
            {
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

            // Automatycznie przechodzimy do pętli gry z wybranym zakresem
            return ExecuteGameLoop(1, maxNumber, maxAttempts);
        }

        // Główna pętla mechaniki zgadywania z losowymi komunikatami
        protected int ExecuteGameLoop(int min, int max, int maxAttempts)
        {
            Random random = new Random();
            int targetNumber = random.Next(min, max + 1);
            int attempts = 0;
            bool hasGuessed = false;

            _stopwatch.Restart();

            while (!hasGuessed)
            {
                if (maxAttempts > 0 && attempts >= maxAttempts)
                {
                    _stopwatch.Stop();
                    // [GAME OVER]
                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"\n[SYSTEM] GAME OVER! Przekroczyłeś limit prób zakładu ({maxAttempts}). Liczba to: {targetNumber}");
                    }
                    else
                    {
                        Console.WriteLine($"\n[SYSTEM] GAME OVER! You exceeded your bet limit ({maxAttempts} attempts). The number was: {targetNumber}");
                    }
                    Console.ReadKey();
                    return -1; //  porażka
                }
                if (_settings.Language == "PL")
                {
                    Console.WriteLine($"[Próba {attempts + 1}{(maxAttempts > 0 ? "/" + maxAttempts : "")}] Podaj liczbę od {min} do {max}:");
                }
                else
                {
                    Console.WriteLine($"[Attempt {attempts + 1}{(maxAttempts > 0 ? "/" + maxAttempts : "")}] Enter a number between {min} and {max}:");
                }

                string input = Console.ReadLine();

                if (!int.TryParse(input, out int playerGuess))
                {
                    Console.WriteLine(_settings.Language == "PL" ? "To nie jest poprawna liczba!" : "That's not a valid number!");
                    continue;
                }
                if (playerGuess < min || playerGuess > max)
                {
                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"[BŁĄD] Podana liczba musi być w zakresie od {min} do {max}! Ta próba nie jest liczona.");
                    }
                    else
                    {
                        Console.WriteLine($"[ERROR] Entered number must be between {min} and {max}! This attempt is not counted.");
                    }
                    continue; //  (nie zwiększa attempts++)
                }

                attempts++;

                if (playerGuess == targetNumber)
                {
                    _stopwatch.Stop();
                    hasGuessed = true;

                    int seconds = (int)_stopwatch.Elapsed.TotalSeconds;

                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"Brawo! Zgadłeś za {attempts}. razem. Czas: {seconds} sekund.");
                    }
                    else
                    {
                        Console.WriteLine($"Congratulations! You guessed it in {attempts} attempts. Time: {seconds} seconds.");
                    }
                    string playerName = "";
                    bool isFirstAttempt = true;
                    do
                    {
                        if (!isFirstAttempt)
                        {
                            
                            Console.WriteLine(_settings.Language == "PL"
                                ? "\n[BŁĄD] Nick nie może być pusty!"
                                : "\n[ERROR] Nick cannot be empty!");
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
                        isFirstAttempt = false; // Każda kolejna próba w pętli nie jest już pierwszą

                    } while (string.IsNullOrWhiteSpace(playerName));

                    // Przekazujemy trudność oraz 'false', ponieważ to tryb standardowy, a nie NG+
                    _hallOfFame.AddRecord(playerName, attempts, seconds, _currentDifficulty, false);

                    Console.ReadKey();
                    return attempts;
                }

                ShowHint(playerGuess, targetNumber, random);
            }
            return attempts;
        }

        protected void ShowHint(int playerGuess, int targetNumber, Random random)
        {
            if (playerGuess < targetNumber)
            {
                if (_settings.Language == "PL")
                {
                    Console.WriteLine(tooLowPL[random.Next(tooLowPL.Length)]);
                }
                else
                {
                    Console.WriteLine(tooLowEN[random.Next(tooLowEN.Length)]);
                }
            }
            else
            {
                if (_settings.Language == "PL")
                {
                    Console.WriteLine(tooHighPL[random.Next(tooHighPL.Length)]);
                }
                else
                {
                    Console.WriteLine(tooHighEN[random.Next(tooHighEN.Length)]);
                }
            }
        }
    }
}