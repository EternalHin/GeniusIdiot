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

            string fileLogPath = "log.txt";
            string fileQuestionsPath = "questions.txt";

            if (!File.Exists(fileQuestionsPath))
            {
                File.Create(fileQuestionsPath).Close();
            }


            var questionsList = new List<(int Number, int Answer, string Question)>();
            foreach (string line in File.ReadAllLines(fileQuestionsPath))
            {
                // Делим строку максимум на 3 части: Номер | Ответ | Вопрос
                string[] parts = line.Split('|', 3);

                if (parts.Length == 3 &&
                    int.TryParse(parts[0], out int number) &&
                    int.TryParse(parts[1], out int answer))
                {
                    questionsList.Add((number, answer, parts[2]));
                }
            }
            var questionsListForTest = questionsList.ToList();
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

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(questionsListForTest));

            Console.WriteLine("Овечаем на вопросы?");
            if (ReadYesOrNo())
            {
                int rightAnswerCount = 0;
                for (int i = 0; i < questionsListForTest.Count; i++)
                {
                    Console.WriteLine(questionsListForTest[i].Question);
                    if (GetUserValue() == questionsListForTest[i].Answer)
                    {
                        rightAnswerCount++;
                    }
                }

                string diagnosis = FindDiagnosis(rightAnswerCount, questionsListForTest.Count);
                if (diagnosis != "Список вопросов пуст")
                {
                    Console.WriteLine(diagnosis);

                    SaveFile(fileLogPath, fio, rightAnswerCount, diagnosis);
                }
                else
                {
                    Console.WriteLine(diagnosis);
                }
            }

            Console.WriteLine("Показать логи прохожения?");

            if (ReadYesOrNo())
            {
                PrintTable(fileLogPath);
            }

            Console.WriteLine("Показать список вопросов?");

            if (ReadYesOrNo())
            {
                if (questionsList.Count != 0)
                {
                    Console.WriteLine("\nТекущий список вопросов:");
                    foreach (var item in questionsList)
                    {
                        Console.WriteLine($"#{item.Number}:  {item.Question}; {item.Question}");
                    }
                }
                else
                {
                    Console.WriteLine("Список вопросов пуст");
                }
            }

            Console.WriteLine("Хотите добавить новый вопрос?");
            if (ReadYesOrNo())
            {
                AddQuestion(fileQuestionsPath, questionsList);
            }

            Console.WriteLine("Хотите удалить вопрос?");
            if (ReadYesOrNo())
            {
                DeleteQuestion(fileQuestionsPath, questionsList);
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
            if (!File.Exists(filename))
            {
                Console.WriteLine("Результатов пока нет");
                return;
            }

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
            if (questionAmount == 0)
            {
                return "Список вопросов пуст";
            }

            double correctAnserPercentage = (double)rightAnswerCount / questionAmount;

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
                if (!string.IsNullOrWhiteSpace(input) && !input.Contains(';'))
                {
                    return input.Trim();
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

            int newNumber = pairs.Count + 1;
            pairs.Add((newNumber, answer, question));

            string newLine = $"{newNumber}|{answer}|{question}";
            //File.AppendAllLines(path, new[] { newLine });
            File.AppendAllText(path, newLine + Environment.NewLine);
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

        static bool ReadYesOrNo()
        {
            while (true)
            {
                string input = Console.ReadLine().Trim().ToLower();
                if (input == "да")
                {
                    return true;
                }
                if (input == "не" || input == "нет")
                {
                    return false;
                }

                Console.WriteLine("Введите Да или Нет");
            }
        }
    }
}
