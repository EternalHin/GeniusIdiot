using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
namespace Genius

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите ФИО");
            string fio = GetUserFio();

            string filename = "log.txt";
            string fileQuestionsPath = "questions.txt";

            var shufflePairs = new List<(int Number, int Answer, string Question)>();
            foreach (string line in File.ReadAllLines(fileQuestionsPath))
            {
                // Делим строку максимум на 3 части: Номер | Ответ | Вопрос
                string[] parts = line.Split('|', 3);

                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out int number) &&
                    int.TryParse(parts[1], out int answer))
                {
                    shufflePairs.Add((number, answer, parts[2]));
                }
            }
            var pairs = shufflePairs.ToList();
            //{
            //    (1, 6, "Сколько будет 2 + 2 умножить на 2"),
            //    (2, 9, "Бревно нужно распилить на 10 частей Сколько нужно распилов"),
            //    (3, 25, "На двух руках 10 пальцев Сколько пальцев на 5 руках?"),
            //    (4, 1, "Укол делают каждые пол часа Сколько минут нужно на 3 укола"),
            //    (5, 5, "Мы считали дырки в сыре 3+2"),
            //    (6, 1, "если бы ты родился в 2025 сколько бы тебе было"),
            //    (7, 8, "(2+2) на 2"),
            //    (8, 275, "пятью пятьдесят пять"),
            //};

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(shufflePairs));

            Console.WriteLine("Овечаем на вопросы?");
            if (Console.ReadLine() == "Да")
            {
                int rightAnswerCount = 0;
                for (int i = 0; i < shufflePairs.Count; i++)
                {
                    Console.WriteLine(shufflePairs[i].Question);
                    if (GetUserValue() == shufflePairs[i].Answer)
                    {
                        rightAnswerCount++;
                    }
                }
                Console.WriteLine(rightAnswerCount);

                string diagnosis = FindDiagnosis(rightAnswerCount, shufflePairs.Count);
                Console.WriteLine(diagnosis);

                SaveFile(filename, fio, rightAnswerCount, diagnosis);
            }

            Console.WriteLine("Показать логи прохожения?");
            bool logflag = Console.ReadLine() == "Да" ? true : false;

            if (logflag)
            {
                PrintTable(filename);
            }

            Console.WriteLine("Хотите добавить новый вопрос?");
            if (Console.ReadLine() == "Да")
            {
                AddQuestion(fileQuestionsPath, pairs);
            }

            Console.WriteLine("Хотите удалить вопрос?");
            if (Console.ReadLine() == "Да")
            {
                DeleteQuestion(fileQuestionsPath, pairs);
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

            string userDiagnosis;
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
                if (!input.Contains(';'))
                {
                    return input;
                }
                else
                {
                    Console.WriteLine("Введите ФИО без дополнительных знаков");
                }
            }
        }

        static void AddQuestion(string path, List<(int Number, int Answer, string Question)> pairs)
        {
            Console.WriteLine("Введите вопрос");
            string question = Console.ReadLine();
            Console.WriteLine("Введите ответ");
            int answer = GetUserValue();
            pairs.Add((pairs.Count, answer, question));
            string newLine = $"{pairs.Count}|{answer}|{question}";
            File.AppendAllLines(path, new[] { newLine });
        }

        static void DeleteQuestion(string filePath, List<(int Number, int Answer, string Question)> pairs)
        {
            if (pairs.Count == 0)
            {
                Console.WriteLine("Список вопросов пуст — удалять нечего.");
                return;
            }

            // Показываем текущие вопросы, чтобы пользователь видел их номера
            Console.WriteLine("\nТекущий список вопросов:");
            foreach (var item in pairs)
            {
                Console.WriteLine($"#{item.Number}: {item.Question}");
            }

            Console.Write("\nВведите номер вопроса для удаления: ");
            int targetNumber = GetUserValue();

            // RemoveAll удаляет все элементы, где Number совпадает с введенным, 
            // и возвращает количество удаленных элементов
            int removedCount = pairs.RemoveAll(p => p.Number == targetNumber);

            if (removedCount > 0)
            {
                // СДВИГАЕМ НОМЕРА: проходим по всем оставшимся элементам и присваиваем номера 1, 2, 3...
                for (int i = 0; i < pairs.Count; i++)
                {
                    pairs[i] = (i + 1, pairs[i].Answer, pairs[i].Question);
                }

                // Перезаписываем файл обновленным списком
                var lines = pairs.Select(p => $"{p.Number}|{p.Answer}|{p.Question}");
                File.WriteAllLines(filePath, lines);

                Console.WriteLine($"Вопрос #{targetNumber} успешно удален!");
            }
            else
            {
                Console.WriteLine($"Вопрос с номером #{targetNumber} не найден.");
            }
            //test commit
        }
    }
}
