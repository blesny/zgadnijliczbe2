using System;
using System.Collections.Generic;
using System.Text;

namespace ZgadnijLiczbe2._0
{
    public class StandardGame : Game
    {
        public StandardGame(Settings settings, HallOfFame hallOfFame) : base(settings, hallOfFame)
        {

        }
        public override void Play()
        {
            int predictedAttempts = 0;

            if (_settings.GameMode == "ON")
            {
                Console.Clear();
                if (_settings.Language == "PL")
                {


                    Console.WriteLine("=== TRYB ZAKLADU ===");
                    Console.WriteLine("Podaj przewidywaną liczbę prób:");
                }
                else
                {
                    Console.WriteLine("=== BETTING MODE ===");
                    Console.WriteLine("Enter the predicted number of attempts:");
                }
                string input = Console.ReadLine();
                int.TryParse(input, out predictedAttempts);
            }
            int actualAttempts = base.StartGame(predictedAttempts);

            if (_settings.GameMode == "ON" && predictedAttempts > 0)
            {
                Console.WriteLine("\n====================================");
                if (actualAttempts != -1 && _settings.GameMode == "ON" && predictedAttempts > 0)
                {
                    if (_settings.Language == "PL")
                    {
                        Console.WriteLine($"Gratulacje! Udało Ci się zgadnąć liczbę w {actualAttempts} próbach, co jest równe lub mniejsze niż Twoje przewidywanie ({predictedAttempts} prób).");
                    }
                    else
                    {
                        Console.WriteLine($"Congratulations! You guessed the number in {actualAttempts} attempts, which is equal to or less than your prediction ({predictedAttempts} attempts).");
                    }
                }
                else
                {
                    if(_settings.Language == "PL")
                    {
                        Console.WriteLine($"Niestety przegrałeś zaklad. Przekroczyles limit prób!");
                    }
                    else
                    {
                        Console.WriteLine($"Unfortunately, you lost the bet. You have exceeded the limit!");
                    }
                }
                Console.WriteLine("====================================");
                Console.ReadKey();
            }
    }
}
}
