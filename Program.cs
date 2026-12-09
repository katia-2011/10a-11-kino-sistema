using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    // Един филм = еднакъв индекс в трите списъка
    static List<string> filmTitles = new List<string>();
    static List<int> filmDurations = new List<int>();
    static List<string> filmGenres = new List<string>();

    // Прожекции: код (П1, П2...) -> заглавие на филма и код -> час
    static Dictionary<string, string> projectionFilms = new Dictionary<string, string>();
    static Dictionary<string, string> projectionTimes = new Dictionary<string, string>();

    // Номер за следващия код, за да са кодовете уникални и след изтриване
    static int nextProjectionNumber = 1;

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
            Console.WriteLine("3. Изтрий филм");
            Console.WriteLine("4. Покажи всички прожекции");
            Console.WriteLine("5. Добави прожекция");
            Console.WriteLine("6. Изтрий прожекция");
            Console.WriteLine("7. Търси филми по жанр");
            Console.WriteLine("0. Изход");
            Console.Write("Избор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowAllFilms(); break;
                case "2": AddFilm(); break;
                case "3": DeleteFilm(); break;
                case "4": ShowAllProjections(); break;
                case "5": AddProjection(); break;
                case "6": DeleteProjection(); break;
                case "7": SearchFilmsByGenre(); break;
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

        AddProjectionToData("Интерстелар", "18:30");
        AddProjectionToData("Матрицата", "21:00");
        AddProjectionToData("Цар Лъв", "11:00");
        AddProjectionToData("Титаник", "19:15");
        AddProjectionToData("Сам вкъщи", "16:00");
        AddProjectionToData("Интерстелар", "22:00");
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

    static void DeleteFilm()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми за изтриване.");
            return;
        }
        ShowAllFilms();
        Console.Write("Номер на филм за изтриване: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > filmTitles.Count)
        {
            Console.WriteLine("Няма такъв номер.");
            return;
        }

        string title = filmTitles[n - 1];

        // Първо събираме кодовете, после ги трием (не може да се трие докато обхождаме речника)
        List<string> codesToDelete = new List<string>();
        foreach (var pair in projectionFilms)
        {
            if (pair.Value == title)
                codesToDelete.Add(pair.Key);
        }
        foreach (string code in codesToDelete)
        {
            projectionFilms.Remove(code);
            projectionTimes.Remove(code);
        }

        filmTitles.RemoveAt(n - 1);
        filmDurations.RemoveAt(n - 1);
        filmGenres.RemoveAt(n - 1);
        Console.WriteLine($"Филмът „{title}“ е изтрит заедно с {codesToDelete.Count} прожекции.");
    }

    static void SearchFilmsByGenre()
    {
        Console.Write("Жанр: ");
        string genre = Console.ReadLine().Trim();
        bool found = false;
        for (int i = 0; i < filmTitles.Count; i++)
        {
            if (filmGenres[i].Equals(genre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"- {filmTitles[i]} – {filmDurations[i]} мин.");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Няма филми от този жанр.");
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

    // ---------- Прожекции ----------

    static void ShowAllProjections()
    {
        if (projectionFilms.Count == 0)
        {
            Console.WriteLine("Няма прожекции.");
            return;
        }
        foreach (var pair in projectionFilms)
            Console.WriteLine($"{pair.Key}: {pair.Value} от {projectionTimes[pair.Key]} ч.");
    }

    static void AddProjection()
    {
        if (filmTitles.Count == 0)
        {
            Console.WriteLine("Няма филми. Първо добавете филм.");
            return;
        }
        ShowAllFilms();
        Console.Write("Номер на филм: ");
        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > filmTitles.Count)
        {
            Console.WriteLine("Няма такъв филм.");
            return;
        }

        Console.Write("Час (например 18:30): ");
        string time = Console.ReadLine().Trim();
        if (!IsValidTime(time))
        {
            Console.WriteLine("Невалиден час.");
            return;
        }

        string code = AddProjectionToData(filmTitles[n - 1], time);
        Console.WriteLine($"Прожекцията е добавена с код {code}.");
    }

    static void DeleteProjection()
    {
        if (projectionFilms.Count == 0)
        {
            Console.WriteLine("Няма прожекции за изтриване.");
            return;
        }
        ShowAllProjections();
        Console.Write("Код на прожекция (например П1): ");
        string code = NormalizeCode(Console.ReadLine());
        if (!projectionFilms.ContainsKey(code))
        {
            Console.WriteLine("Няма прожекция с такъв код.");
            return;
        }
        projectionFilms.Remove(code);
        projectionTimes.Remove(code);
        Console.WriteLine("Прожекцията е изтрита.");
    }

    // Създава прожекция с нов уникален код и го връща
    static string AddProjectionToData(string title, string time)
    {
        string code = "П" + nextProjectionNumber;
        nextProjectionNumber++;
        projectionFilms.Add(code, title);
        projectionTimes.Add(code, time);
        return code;
    }

    // Приема "п3", "P3" (латиница) или само "3" и връща "П3"
    static string NormalizeCode(string input)
    {
        string code = input.Trim().ToUpper();
        if (code.StartsWith("П") || code.StartsWith("P"))
            code = code.Substring(1);
        return "П" + code;
    }

    // Проверява дали часът е във формат ЧЧ:ММ
    static bool IsValidTime(string time)
    {
        string[] parts = time.Split(':');
        if (parts.Length != 2)
            return false;
        if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
            return false;
        return hours >= 0 && hours <= 23 && minutes >= 0 && minutes <= 59 && parts[1].Length == 2;
    }
}
