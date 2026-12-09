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
            Console.WriteLine("2. Добави филм");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowAllFilms(); break;
                case "2": AddFilm(); break;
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

    static void AddFilm()
    {
        Console.Write("Заглавие: ");
        string title = Console.ReadLine().Trim();
        if (title == "")
        {
            Console.WriteLine("Заглавието не може да е празно.");
            return;
        }
        if (FindFilmIndex(title) != -1)
        {
            Console.WriteLine("Вече има филм с това заглавие.");
            return;
        }

        Console.Write("Продължителност (минути): ");
        if (!int.TryParse(Console.ReadLine(), out int duration) || duration <= 0)
        {
            Console.WriteLine("Невалидна продължителност.");
            return;
        }

        Console.Write("Жанр: ");
        string genre = Console.ReadLine().Trim();
        if (genre == "")
        {
            Console.WriteLine("Жанрът не може да е празен.");
            return;
        }

        filmTitles.Add(title);
        filmDurations.Add(duration);
        filmGenres.Add(genre);
        Console.WriteLine("Филмът е добавен.");
    }

    // Връща индекса на филма или -1, ако го няма
    static int FindFilmIndex(string title)
    {
        for (int i = 0; i < filmTitles.Count; i++)
        {
            if (filmTitles[i].Equals(title, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }
}
