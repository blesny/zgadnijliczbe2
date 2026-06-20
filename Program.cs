using System;

namespace ZgadnijLiczbe2._0
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Tworzymy obiekty konfiguracji i tabeli wyników (będą żyć przez cały czas działania gry)
            Settings settings = new Settings();
            HallOfFame hallOfFame = new HallOfFame();

            // 2. Tworzymy menu główne i przekazujemy mu te obiekty
            MainMenu mainMenu = new MainMenu(settings, hallOfFame);

            // 3. Odpalamy menu!
            mainMenu.Show();
        }
    }
}