using System;
using System.Text;
using System.Linq;

namespace ConsoleApp8
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.OutputEncoding = Encoding.UTF8;

                Console.WriteLine("\n===== STRING / STRINGBUILDER TASKS =====");
                Console.WriteLine("1 - Вставити рядок у задану позицію");
                Console.WriteLine("2 - Перевірка на паліндром");
                Console.WriteLine("3 - Відсоток малих і великих літер");
                Console.WriteLine("4 - Замінити останні 3 символи слів");
                Console.WriteLine("5 - Знайти слово за номером");
                Console.WriteLine("6 - Замінити пробіли на '*'");
                Console.WriteLine("7 - StringBuilder (слова через кому)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1();
                        break;
                    case "2":
                        Task2();
                        break;
                    case "3":
                        Task3();
                        break;
                    case "4":
                        Task4();
                        break;
                    case "5":
                        Task5();
                        break;
                    case "6":
                        Task6();
                        break;
                    case "7":
                        Task7();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }

        static void Task1()
        {
            Console.Write("Введіть основний рядок: ");
            string text = Console.ReadLine();

            Console.Write("Введіть рядок для вставки: ");
            string insertText = Console.ReadLine();

            Console.Write("Введіть позицію: ");
            int pos = int.Parse(Console.ReadLine());

            if (pos < 0 || pos > text.Length)
            {
                Console.WriteLine("Невірна позиція!");
                return;
            }

            string result = text.Insert(pos, insertText);

            Console.WriteLine("Результат: " + result);
        }

        static void Task2()
        {
            Console.Write("Введіть рядок: ");
            string text = Console.ReadLine().ToLower().Replace(" ", "");

            string reversed = new string(text.Reverse().ToArray());

            if (text == reversed)
                Console.WriteLine("Це паліндром.");
            else
                Console.WriteLine("Не паліндром.");
        }

        static void Task3()
        {
            Console.Write("Введіть текст: ");
            string text = Console.ReadLine();

            int lower = 0;
            int upper = 0;

            foreach (char c in text)
            {
                if (char.IsLower(c))
                    lower++;
                else if (char.IsUpper(c))
                    upper++;
            }

            double lowerPercent = (double)lower / text.Length * 100;
            double upperPercent = (double)upper / text.Length * 100;

            Console.WriteLine($"Малі літери: {lowerPercent:F2}%");
            Console.WriteLine($"Великі літери: {upperPercent:F2}%");
        }

        static void Task4()
        {
            Console.Write("Введіть слова через пробіл: ");
            string[] words = Console.ReadLine().Split(' ');

            Console.Write("Оберіть довжину слова: ");
            int len = int.Parse(Console.ReadLine());

            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length == len && words[i].Length >= 3)
                {
                    words[i] =
                        words[i].Substring(0, words[i].Length - 3) + "$$$";
                }
            }

            Console.WriteLine("Результат: " + string.Join(" ", words));
        }

        static void Task5()
        {
            Console.Write("Введіть текст: ");
            string[] words = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            Console.Write("Введіть номер слова (з 1): ");
            int n = int.Parse(Console.ReadLine());

            if (n < 1 || n > words.Length)
            {
                Console.WriteLine("Невірний номер!");
                return;
            }

            Console.WriteLine("Перша буква: " + words[n - 1][0]);
        }

        static void Task6()
        {
            Console.Write("Введіть рядок: ");
            string text = Console.ReadLine();

            string result = string.Join("*",
                text.Split(' ', StringSplitOptions.RemoveEmptyEntries));

            Console.WriteLine("Результат: " + result);
        }

        static void Task7()
        {
            StringBuilder sb = new StringBuilder();

            Console.WriteLine("Вводьте слова (останнє слово повинно закінчуватись крапкою):");

            while (true)
            {
                string word = Console.ReadLine();

                if (sb.Length > 0)
                    sb.Append(", ");

                sb.Append(word);

                if (word.EndsWith("."))
                    break;
            }

            Console.WriteLine("Результат:");
            Console.WriteLine(sb.ToString());
        }
    }
}