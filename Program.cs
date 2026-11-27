using System;
using System.Diagnostics;
using System.Globalization;

namespace lab3
{
    /// <summary>
    /// Класс, который соединяет все в единую программу с мини-играми, сортировкой и информацией о создателе.
    /// </summary>
    class Game
    {
        static void Main()
        {
            bool isRunning = false;
            while (!isRunning)
            {
                int f = menu();
                switch (f)
                {
                    case 1:
                        Math_game.game_1();
                        break;
                    case 2:
                        game_2();
                        break;
                    case 3:
                        Array_work.Game_3();
                        break;
                    case 4:
                        isRunning = Input.game_4();
                        break;
                    default:
                        Console.WriteLine("Неправильная цифра, введите от 1 до 4 включительно");
                        break;
                }
            }
        }

        private static int menu()
        {
            Console.WriteLine("\nМеню выбора\n1 игра отгадай ответ\n2 Фио\n3 сортировка массива\n4 выход\n");
            int f = Input.IntInput();
            return f;
        }

        private static void game_2()
        {
            Console.Write("\nВы на этапе 2 ");
            Console.WriteLine("Шумаков Кирилл Александрович из 6106-09.03.01");
        }
    }

    /// <summary>
    /// Класс для проверки правильности ввода разных типов данных и ввода важных данных.
    /// </summary>
    public static class Input
    {
        /// <summary>
        /// Проверяет правильность написания пользователем целого числа.
        /// </summary>
        /// <returns>Написанное пользователем число.</returns>
        public static int IntInput()
        {
            string? text = Console.ReadLine();
            bool isNumber = int.TryParse(text, out int f);
            while (!isNumber)
            {
                Console.WriteLine("Ошибка, введите цифру от 1 до 4");
                text = Console.ReadLine();
                isNumber = int.TryParse(text, out f);
            }

            return f;
        }

        /// <summary>
        /// Проверяет правильность написания пользователем числа с запятой.
        /// </summary>
        /// <param name="name">Название переменной, которую вводит пользователь.</param>
        /// <returns>Число с запятой.</returns>
        public static double Doubperem(string name)
        {
            if (name != "")
            {
                Console.WriteLine("Введите " + name);
            }

            string? text = Console.ReadLine();
            bool isname = TryParseDouble(text, out double x);
            while (!isname)
            {
                Console.WriteLine("Вы ввели не число");
                text = Console.ReadLine();
                isname = TryParseDouble(text, out x);
            }
            return x;
        }

        private static bool TryParseDouble(string? text, out double x)
        {
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out x))
            {
                return true;
            }
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out x);
        }

        /// <summary>
        /// Ввод длины массива с проверкой, что длина больше 0.
        /// </summary>
        /// <returns>Длина массива.</returns>
        public static int ArrayLength()
        {
            Console.WriteLine("\nВы на этапе 3 Сортировка массива\nНапишите размер массива (целое число больше 0)");
            bool ok = int.TryParse(Console.ReadLine(), out int length);
            while (!ok || length <= 0)
            {
                Console.WriteLine("Вы ввели неправильный символ, введите целое число больше 0");
                ok = int.TryParse(Console.ReadLine(), out length);
            }
            return length;
        }

        /// <summary>
        /// Реализация выхода из программы.
        /// </summary>
        /// <returns>true, если надо закрыть программу; false, если остаться.</returns>
        public static bool game_4()
        {
            bool isRunning = false;
            Console.WriteLine("\nВы на этапе 4, чтоб выйти из программы нажмите д, если хотите остаться в программе нажмите н");
            string? c = Console.ReadLine()?.Trim().ToLower();
            while (c != "д" && c != "н")
            {
                Console.WriteLine("Неправильный символ, чтоб выйти из программы нажмите д, если хотите остаться в программе нажмите н");
                c = Console.ReadLine()?.Trim().ToLower();
            }
            if (c == "д")
            {
                isRunning = true;
            }
            return isRunning;
        }
    }

    /// <summary>
    /// Класс реализации игры угадайки с математической формулой.
    /// </summary>
    public static class Math_game
    {
        private static void Guess(double result)
        {
            int attempts = 3;
            bool guessed = false;
            int i = 0;
            while (i < attempts && !guessed)
            {
                double gr = Input.Doubperem("");
                i++;
                int lostAttempts = attempts - i;
                if (Math.Round(gr, 2) == result)
                {
                    guessed = true;
                    Console.WriteLine("Ответ верный! Вы выиграли, ответ: " + result);
                }
                else
                {
                    Console.WriteLine("Ответ неверный. У вас осталось " + lostAttempts + " попыток");
                }
            }
            if (!guessed)
            {
                Console.WriteLine("К сожалению вы проиграли, правильный ответ: " + result);
            }
        }

        private static double Result(double gj, double gk)
        {
            double result = Math.Sin((Math.Pow(gj, 3) + Math.Pow(gk, 5)) / (2 * Math.PI)) + Math.Cbrt(Math.Cos(gk + gj));
            return result;
        }

        /// <summary>
        /// Метод для реализации игры: запрашивает значения и проверяет ответ пользователя.
        /// </summary>
        public static void game_1()
        {
            Console.WriteLine("\nВы на этапе 1, мини игра отгадай ответ");
            double gj = Input.Doubperem("a");
            double gk = Input.Doubperem("b");
            double result = Math.Round(Result(gj, gk), 2);
            if (result == 0)
            {
                result = 0;
            }

            Console.WriteLine("Угадайте результат, если число не целое с десятичной дробью, то записывайте его с запятой пример: 3,14");
            Guess(result);
        }
    }

    /// <summary>
    /// Класс для работы с массивом: создание, копирование, вывод, сортировка гномья и Шелла, сравнение времени.
    /// </summary>
    public static class Array_work
    {
        private static int[] Fill_Mass(int len)
        {
            int[] mass = new int[len];
            Random rnd = new Random();
            for (int i = 0; i < len; i++)
            {
                mass[i] = rnd.Next(-100, 100);
            }
            return mass;
        }

        private static int[] SameMass(int[] mass)
        {
            int[] samemass = new int[mass.Length];
            for (int i = 0; i < mass.Length; i++)
            {
                samemass[i] = mass[i];
            }
            return samemass;
        }

        private static void Print(int[] mass)
        {
            if (mass.Length <= 10)
            {
                for (int i = 0; i < mass.Length; i++)
                {
                    Console.Write(mass[i] + " ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
        }

        private static int[] GnomeSort(int[] mass)
        {
            int len = mass.Length;
            for (int i = 0; (i + 1) < len; i++)
            {
                while (mass[i] > mass[i + 1])
                {
                    int temp = mass[i];
                    mass[i] = mass[i + 1];
                    mass[i + 1] = temp;
                    if (i > 0)
                    {
                        i--;
                    }
                }
            }
            return mass;
        }

        private static int[] ShellSort(int[] samemass)
        {
            int len = samemass.Length;
            for (int shag = len / 2; shag > 0; shag /= 2)
            {
                for (int j = 0; j + shag < len; j++)
                {
                    int k = j;
                    while (k >= 0 && samemass[k] > samemass[k + shag])
                    {
                        int temp = samemass[k];
                        samemass[k] = samemass[k + shag];
                        samemass[k + shag] = temp;
                        k -= shag;
                    }
                }
            }
            return samemass;
        }

        /// <summary>
        /// Метод сортировки массива: создание, клонирование, сортировки с выводом и сравнением времени.
        /// </summary>
        public static void Game_3()
        {
            int n = Input.ArrayLength();
            int[] mass = Fill_Mass(n);
            int[] samemass = SameMass(mass);

            Console.WriteLine("\nИсходный массив:");
            Print(mass);

            Stopwatch sw = Stopwatch.StartNew();
            mass = GnomeSort(mass);
            sw.Stop();
            double time1 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine("После гномьей сортировки:");
            Print(mass);

            sw.Restart();
            samemass = ShellSort(samemass);
            sw.Stop();
            double time2 = sw.Elapsed.TotalMilliseconds;
            Console.WriteLine("После сортировки Шелла:");
            Print(samemass);

            Console.WriteLine("Шелла " + time2 + " мс");
            Console.WriteLine("Гномья " + time1 + " мс");
            if (time1 < time2)
            {
                Console.WriteLine("Сортировка гномья быстрее");
            }
            else if (time1 > time2)
            {
                Console.WriteLine("Сортировка шелла быстрее");
            }
            else
            {
                Console.WriteLine("Они одинаковые, очень удачливый массив");
            }
        }
    }
}
