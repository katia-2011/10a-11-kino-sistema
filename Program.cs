using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    // Един филм = еднакъв индекс в трите списъка
    static List<string> filmTitles = new List<string>();
    static List<int> filmDurations = new List<int>();
    static List<string> filmGenres = new List<string>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        LoadSampleData();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Кино система ===");
            Console.WriteLine("1. Покажи всички филми");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowAllFilms(); break;
                case "0": return;
                default: Console.WriteLine("Невалиден избор."); break;
            }
        }
    }

    static void LoadSampleData()
    {
        filmTitles.Add("Интерстелар"); filmDurations.Add(169); filmGenres.Add("Фантастика");
        filmTitles.Add("Матрицата"); filmDurations.Add(136); filmGenres.Add("Фантастика");
        filmTitles.Add("Цар Лъв"); filmDurations.Add(88); filmGenres.Add("Анимация");
        filmTitles.Add("Титаник"); filmDurations.Add(195); filmGenres.Add("Драма");
        filmTitles.Add("Сам вкъщи"); filmDurations.Add(103); filmGenres.Add("Комедия");
    }

    // ---------- Филми ----------

    static void ShowAllFilms()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми.");
            return;
        }
        for (int i = 0; i < filmTitles.Count; i++)
            Console.WriteLine($"{i + 1}. {filmTitles[i]} – {filmDurations[i]} мин., {filmGenres[i]}");
    }
}
