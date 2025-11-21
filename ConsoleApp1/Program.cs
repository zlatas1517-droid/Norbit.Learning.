using System;

class Program
{
    static void Main()
    {
        Console.Write("N: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write(GetOddNumbers(n));
        Console.Write(GetSquare(n));

        Console.Write("Введите слово: ");
        string s = Console.ReadLine();

        if (CheckHello(s))
            Console.WriteLine("YES");
        else
            Console.WriteLine("NO");
    }

    static string GetOddNumbers(int n)
    {
        string numbers = string.Empty;

        for (int i = 1; i <= n; i += 2)
            numbers += i + ", ";

        return numbers.TrimEnd(',', ' ') + ".\n\n";
    }

    static string GetSquare(int n)
    {
        string square = "";

        if (n < 2)
            return "Размер квадрата должен быть больше 1\n";

        // верхняя строка
        square += new string('X', n) + "\n";

        // середина
        for (int i = 0; i < n - 2; i++)
        {
            square += "X" + new string(' ', n - 2) + "X\n";
        }

        // нижняя строка
        square += new string('X', n) + "\n";

        return square;
    }

    static bool CheckHello(string s)
    {
        string word = "hello";
        int j = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (j < word.Length && s[i] == word[j])
                j++;
        }

        return j == word.Length;
    }
}
