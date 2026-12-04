using System;
using System.Diagnostics;
using System.Globalization;

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            bool isRunning = true;

            while (isRunning)
            {
                ShowMenu();
                int choice = ReadInt("Выберите пункт меню: ");

                switch (choice)
                {
                    case 1:
                        HandleGuessGameMenu();
                        break;

                    case 2:
                        HandleAboutAuthorMenu();
                        break;

                    case 3:
                        HandleArraySortingMenu();
                        break;

                    case 4:
                        if (HandleExitMenu())
                        {
                            isRunning = false;
                        }
                        break;

                    default:
                        Console.WriteLine("Ошибка: выберите пункт от 1 до 4.");
                        break;
                }
            }
        }
        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");
        }
        static void HandleGuessGameMenu()
        {
            Console.WriteLine();
            bool isDomainValid = false;
            double a = 0;
            double b = 0;
            double exactValue = 0;

            while (!isDomainValid)
            {
                a = ReadDouble("Введите a: ");
                b = ReadDouble("Введите b: ");

                string errorMessage = CalculateFunction(a, b, out exactValue);
                if (errorMessage == string.Empty)
                {
                    isDomainValid = true;
                }
                else
                {
                    Console.WriteLine("Недопустимые значения: " + errorMessage);
                }
            }

            double targetRounded = Math.Round(exactValue, 2, MidpointRounding.AwayFromZero);
            PlayGuessingGame(targetRounded);
        }

        static void HandleAboutAuthorMenu()
        {
            Console.WriteLine();
            Console.WriteLine("ФИО: Кулакова Шакира Михайловна");
            Console.WriteLine("Группа: 6101-090301D");
        }

        static void HandleArraySortingMenu()
        {
            Console.WriteLine();
            int length = ReadArrayLength("Введите размер массива n: ");
            int[] originalArray = CreateAndInitArray(length, minValue: -100, maxValue: 100);

            int[] bubbleSource = CloneArray(originalArray);
            int[] selectionSource = CloneArray(originalArray);

            Console.WriteLine("Исходный массив:");
            PrintArray(originalArray);

            Stopwatch bubbleTimer = Stopwatch.StartNew();
            int[] sortedBubble = SortBubble(bubbleSource);
            bubbleTimer.Stop();

            Stopwatch selectionTimer = Stopwatch.StartNew();
            int[] sortedSelection = SortSelection(selectionSource);
            selectionTimer.Stop();

            Console.WriteLine("После сортировки пузырьком:");
            PrintArray(sortedBubble);

            Console.WriteLine("После сортировки выбором:");
            PrintArray(sortedSelection);

            Console.WriteLine();
            Console.WriteLine($"Время сортировки пузырьком: {bubbleTimer.Elapsed.TotalMilliseconds:F4} мс ({bubbleTimer.ElapsedTicks} тиков)");
            Console.WriteLine($"Время сортировки выбором:   {selectionTimer.Elapsed.TotalMilliseconds:F4} мс ({selectionTimer.ElapsedTicks} тиков)");

            if (bubbleTimer.ElapsedTicks < selectionTimer.ElapsedTicks)
            {
                Console.WriteLine("Быстрее выполнилась сортировка пузырьком.");
            }
            else if (selectionTimer.ElapsedTicks < bubbleTimer.ElapsedTicks)
            {
                Console.WriteLine("Быстрее выполнилась сортировка выбором.");
            }
            else
            {
                Console.WriteLine("Оба алгоритма выполнились за одинаковое время.");
            }
        }

        static bool HandleExitMenu()
        {
            while (true)
            {
                Console.Write("Выйти из программы? (д/н): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

                if (answer == "д" || answer == "l")
                {
                    return true;
                }

                if (answer == "н" || answer == "y")
                {
                    return false;
                }

                Console.WriteLine("Ошибка: введите «д» или «н».");
            }
        }

        // --- Ввод и проверка данных ---

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

                bool isParsed = double.TryParse(
                    raw,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double parsedValue
                );

                if (isParsed && !double.IsNaN(parsedValue) && !double.IsInfinity(parsedValue))
                {
                    return parsedValue;
                }

                Console.WriteLine("Ошибка ввода: введите корректное число (без букв).");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(raw, out int parsedInt))
                {
                    return parsedInt;
                }

                Console.WriteLine("Ошибка ввода: введите целое число.");
            }
        }

        static int ReadArrayLength(string prompt)
        {
            while (true)
            {
                int length = ReadInt(prompt);
                if (length > 0)
                {
                    return length;
                }

                Console.WriteLine("Ошибка: длина массива должна быть больше 0.");
            }
        }

        // --- Вычисление функции и игра «Угадайка» ---

        static string CalculateFunction(double a, double b, out double result)
        {
            result = 0;

            if (Math.Abs(b) < 1e-12)
            {
                return "деление на ноль (b не должно быть равно 0).";
            }

            if (a < 0)
            {
                return "корень из отрицательного числа (a должно быть >= 0).";
            }

            result = (Math.Sqrt(a) + b) / b;

            if (double.IsNaN(result) || double.IsInfinity(result))
            {
                return "результат выходит за пределы допустимых значений.";
            }

            return string.Empty;
        }

        static void PlayGuessingGame(double targetRounded)
        {
            int maxAttempts = 3;
            int attemptsUsed = 0;
            bool isWon = false;

            while (attemptsUsed < maxAttempts && !isWon)
            {
                attemptsUsed++;
                int attemptsRemaining = maxAttempts - attemptsUsed;

                double guess = ReadDouble("Введите предполагаемый ответ: ");
                double guessRounded = Math.Round(guess, 2, MidpointRounding.AwayFromZero);

                if (guessRounded == targetRounded)
                {
                    isWon = true;
                    Console.WriteLine($"Ответ верный! Вы выиграли (осталось попыток: {attemptsRemaining}).");
                }
                else
                {
                    Console.WriteLine($"Ответ неверный. Осталось попыток: {attemptsRemaining}.");
                }
            }

            if (!isWon)
            {
                Console.WriteLine($"Вы проиграли. Правильный ответ: {targetRounded:F2}");
            }
        }

        // --- Работа с одномерными массивами и сортировками ---

        static int[] CreateAndInitArray(int length, int minValue, int maxValue)
        {
            int[] array = new int[length];
            Random random = new Random();

            for (int i = 0; i < length; i++)
            {
                array[i] = random.Next(minValue, maxValue + 1);
            }

            return array;
        }

        static int[] CloneArray(int[] source)
        {
            int[] copy = new int[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                copy[i] = source[i];
            }
            return copy;
        }

        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
                return;
            }

            Console.WriteLine(string.Join(" ", array));
        }

        static int[] SortBubble(int[] array)
        {
            int[] sorted = CloneArray(array);
            int n = sorted.Length;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - 1 - i; j++)
                {
                    if (sorted[j] > sorted[j + 1])
                    {
                        int temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }

        static int[] SortSelection(int[] array)
        {
            int[] sorted = CloneArray(array);
            int n = sorted.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (sorted[j] < sorted[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = sorted[i];
                    sorted[i] = sorted[minIndex];
                    sorted[minIndex] = temp;
                }
            }

            return sorted;
        }
    }
}