using System;
using System.Collections.Generic;
using System.Text;

namespace ZgadnijLiczbe2._0
{
    public class MainMenu
    {
        private Settings _settings;
        private HallOfFame _hallOfFame;

        public MainMenu(Settings settings, HallOfFame hallOfFame)
        {
            _settings = settings;
            _hallOfFame = hallOfFame;
        }

        public void Show()
        {
            bool Showmenu = true;
            while (Showmenu)
            {
                Console.Clear(); // Dodano czyszczenie ekranu, żeby menu ładnie się odświeżało
                Console.WriteLine("============================================");
                Console.WriteLine("====== ZGADNIJ LICZBE 2! / GUESS THE NUMBER 2! =======");
                Console.WriteLine("============================================");
                Console.WriteLine("[USTAWIENIA/ SETTINGS]");
                Console.WriteLine("Jezyk / Language: " + _settings.Language);
                Console.WriteLine("Pytaj o zaklad / Ask for Bet: " + _settings.GameMode);
                Console.WriteLine("1. " + (_settings.Language == "PL" ? "NOWA GRA" : "NEW GAME")); // Zrobione dynamiczne tłumaczenie opcji 1
                Console.WriteLine("2. " + (_settings.Language == "PL" ? "USTAWIENIA" : "SETTINGS"));

                if (_hallOfFame.GetRecordsCount() > 0)
                {
                    Console.WriteLine("3. HALL OF FAME");
                }
                Console.WriteLine("4. " + (_settings.Language == "PL" ? "WYJŚCIE" : "EXIT"));
                Console.WriteLine("============================================");

                Console.WriteLine(_settings.Language == "PL" ? "WYBIERZ OPCJE:" : "CHOOSE OPTION:");
                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        // Wywołujemy nasze nowe, eleganckie podmenu wyboru trybu gry
                        HandleGameSelection();
                        break;

                    case "2":
                        Console.WriteLine(_settings.Language == "PL" ? "Ustawienia" : "Settings");
                        HandleSettings();
                        break;

                    case "3":
                        if (_hallOfFame.GetRecordsCount() > 0)
                        {
                            Console.WriteLine(_settings.Language == "PL" ? "Wyswietlam Hall of Fame... " : "Displaying Hall of Fame...");
                            _hallOfFame.DisplayRecords(_settings.Language);
                        }
                        else
                        {
                            Console.WriteLine(_settings.Language == "PL" ? "Nieprawidłowa opcja, spróbuj ponownie." : "Invalid option, try again.");
                            Console.ReadKey();
                        }
                        break;

                    case "4":
                        Console.WriteLine(_settings.Language == "PL" ? "Wyjście z gry - Do zobaczenia!" : "Exiting game - See you!");
                        Showmenu = false;
                        break;

                    default:
                        Console.WriteLine(_settings.Language == "PL" ? "Nieprawidłowa opcja, spróbuj ponownie." : "Invalid option, try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // NOWA METODA: Podmenu wyboru trybu rozgrywki (Standard vs NG+)
        private void HandleGameSelection()
        {
            Console.Clear();
            if (_settings.Language == "PL")
            {
                Console.WriteLine("=======================================");
                Console.WriteLine("        WYBIERZ TRYB ROZGRYWKI         ");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Gra Standardowa (Za mało / Za dużo)");
                Console.WriteLine("2. NG+");
                Console.WriteLine("3. Powrót do Menu Głównego");
                Console.WriteLine("=======================================");
                Console.WriteLine("Wybierz opcję:");
            }
            else
            {
                Console.WriteLine("=======================================");
                Console.WriteLine("           CHOOSE GAME MODE            ");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Standard Game (Too low / Too high)");
                Console.WriteLine("2. NG+)");
                Console.WriteLine("3. Return to Main Menu");
                Console.WriteLine("=======================================");
                Console.WriteLine("Choose option:");
            }

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    StandardGame standardGame = new StandardGame(_settings, _hallOfFame);
                    standardGame.Play(); // Wywołanie polimorficznej metody Play()
                    break;

                case "2":
                    NewGamePlus ngPlusGame = new NewGamePlus(_settings, _hallOfFame);
                    ngPlusGame.Play(); // Wywołanie polimorficznej metody Play()
                    break;

                case "3":
                    // Po prostu wychodzi z metody i wraca do głównej pętli menu
                    break;

                default:
                    Console.WriteLine(_settings.Language == "PL" ? "Nieprawidłowa opcja!" : "Invalid option!");
                    Console.ReadKey();
                    break;
            }
        }

        private void HandleSettings()
        {
            bool inSettings = true;
            while (inSettings)
            {
                Console.Clear();
                Console.WriteLine("=======================================");

                if (_settings.Language == "PL")
                {
                    Console.WriteLine("USTAWIENIA");
                    Console.WriteLine("1. Zmiana języka (PL/EN): " + _settings.Language);
                    Console.WriteLine("2. Pytaj o zaklad (Aktualnie): " + _settings.GameMode);
                    Console.WriteLine("3. Wyczysc Hall of Fame");
                    Console.WriteLine("4. Powrót do menu głównego");
                }
                else
                {
                    Console.WriteLine("SETTINGS");
                    Console.WriteLine("1. Change language (PL/EN): " + _settings.Language);
                    Console.WriteLine("2. Ask for Bet (Currently): " + _settings.GameMode);
                    Console.WriteLine("3. Clear Hall of Fame");
                    Console.WriteLine("4. Return to main menu");
                }
                Console.WriteLine("=======================================");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        _settings.Language = _settings.Language == "PL" ? "EN" : "PL"; // Uproszczony zapis przypisania
                        break;
                    case "2":
                        _settings.GameMode = _settings.GameMode == "ON" ? "OFF" : "ON";
                        break;
                    case "3":
                        if (_settings.Language == "PL")
                        {
                            Console.WriteLine("Czy na pewno chcesz wyczyścić Hall of Fame? (T/N)");
                            string confirm = Console.ReadLine();
                            if (confirm.ToUpper() == "T")
                            {
                                _hallOfFame.ClearRecords();
                                Console.WriteLine("Hall of Fame został wyczyszczony.");
                                Console.ReadKey();
                            }
                        }
                        else
                        {
                            Console.WriteLine("Are you sure you want to clear the Hall of Fame? (Y/N)");
                            string confirm = Console.ReadLine();
                            if (confirm.ToUpper() == "Y")
                            {
                                _hallOfFame.ClearRecords();
                                Console.WriteLine("Hall of Fame has been cleared.");
                                Console.ReadKey();
                            }
                        }
                        break;
                    case "4":
                        inSettings = false;
                        break;
                }
            }
        }
    }
}