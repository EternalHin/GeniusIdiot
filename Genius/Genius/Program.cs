using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
namespace Genius

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ФИО");
            string fio = GetUserFio();

            int rightAnswerCount = 0;
            var pairs = new (int Answer, string Question)[]
            {
                (6, "Сколько будет 2 + 2 умножить на 2"),
                (9, "Бревно нужно распилить на 10 частей Сколько нужно распилов"),
                (25, "На двух руках 10 пальцев Сколько пальцев на 5 руках?"),
                (1, "Укол делают каждые пол часа Сколько минут нужно на 3 укола"),
                (5, "Мы считали дырки в сыре 3+2"),
                (1, "если бы ты родился в 2025 сколько бы тебе было"),
                (8, "(2+2) на 2"),
                (275, "пятью пятьдесят пять"),
            };
            Random.Shared.Shuffle(pairs);

            for (int i = 0; i < pairs.Length; i++)
            {
                Console.WriteLine(pairs[i].Question);
                if (GetUserValue() == pairs[i].Answer)
                {
                    rightAnswerCount++;
                }
            }
            Console.WriteLine(rightAnswerCount);
            string diagnosis = FindDiagnosis(rightAnswerCount, pairs.Length);
            Console.WriteLine(diagnosis);

            string filename = "log.txt";
            SaveFile(filename, fio, rightAnswerCount, diagnosis);

            Console.WriteLine("Показать логи прохожения?");
            bool logflag = Console.ReadLine() == "Да" ? true : false;

            if (logflag)
            {
                PrintTable(filename);
            }
        }
        static int GetUserValue()
        {
            while (true)
            {
                string guessedString = Console.ReadLine();
                if (int.TryParse(guessedString, out int guessedAnswer))
                {
                    return guessedAnswer;
                }
                Console.WriteLine("Введите число");
            }
        }
        static void PrintTable(string filename)
        {
            Console.WriteLine($"{"ФИО",-30} | {"Баллы",-8} | {"Диагноз",-15}");
            Console.WriteLine(new string('-', 59));

            foreach (string line in File.ReadLines(filename, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] columns = line.Split(';'); // Разбиваем строку на столбцы
                                                    // Форматируем вывод: {0,-15} означает левое выравнивание и ширину 15 символов
                Console.WriteLine($"{columns[0],-30} | {columns[1],-8} | {columns[2],-15}");
            }

        }

        static string FindDiagnosis(int rightAnswerCount, int questionAmount)
        {
            double correctAnserPercentage = (double)rightAnswerCount / questionAmount;
            Console.WriteLine(correctAnserPercentage);

            string userDiagnosis = "";
            switch (correctAnserPercentage)
            {
                case 1: userDiagnosis = "Гений"; break;
                case >= 0.8: userDiagnosis = "Талант"; break;
                case >= 0.6: userDiagnosis = "Нормальный"; break;
                case >= 0.4: userDiagnosis = "Дурак"; break;
                case >= 0.2: userDiagnosis = "Кретин"; break;
                default: userDiagnosis = "Идиот"; break;
            }
            return userDiagnosis;
        }

        static void SaveFile(string filename, string fio, int rightAnswerCount, string diagnosis)
        {
            string output = $"{fio};{rightAnswerCount};{diagnosis}";
            File.AppendAllText(filename, output + Environment.NewLine, Encoding.UTF8);
        }

        static string GetUserFio()
        {
            while (true)
            {
                string input = Console.ReadLine();
                bool flag = true;
                for (int i = 0; i < input.Length; i++)
                {
                    if (input[i] == ';')
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    return input;
                }
                else
                {
                    Console.WriteLine("Введите ФИО без дополнительных знаков");
                }
            }
        }
    }
}
