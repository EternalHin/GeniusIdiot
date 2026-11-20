namespace Genius
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int rightAnswersCount = 0;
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
                    rightAnswersCount++;
                }
            }
            Console.WriteLine(rightAnswersCount);
            double correctAnserPercentage = (double)rightAnswersCount / pairs.Length;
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
            Console.WriteLine(userDiagnosis);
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
        //easttaeqatte
    }
}
