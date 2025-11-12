using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;

class Program
{

    const int FIELD_ROWS = 20;
    const int FIELD_COLS = 20;

    static void Main(string[] args)
    {
        bool programRun = true;

        while (programRun)
        {
            Console.WriteLine("--- ГЛАВНОЕ МЕНЮ ---");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Игра");
            Console.WriteLine("5. Выход");
            Console.WriteLine("Выберите пункт меню: ");

            int menuInput = GetRangeInput(1, 5);

            switch (menuInput)
            {
                case 1:
                    PlayGame();
                    break;
                case 2:
                    ShowInfo();
                    break;
                case 3:
                    SortArray();
                    break;
                case 4:
                    PlaySnakeGame();
                    break;
                case 5:
                    programRun = ExitProgram();
                    break;
            }

            Console.WriteLine();
        }
    }

    static void PlayGame()
    {
        Console.WriteLine("--- ОТГАДАЙТЕ ОТВЕТ ---");

        double a = GetDoubleInput("Введите значение a: ");
        double b = GetDoubleInput("Введите значение b: ");

        double correctRes = Math.Round(Calculate(a, b), 2);

        Console.WriteLine("Вычисление функции завершено. Попробуйте отгадать результат!");
        PlayGame(correctRes);
    }

    static double Calculate(double a, double b)
    {
        double f = Math.Sin(((Math.Pow(a, 3) + Math.Pow(b, 5)) / (Math.PI * 2)) * (Math.PI / 180)) +
                   Math.Cbrt(Math.Cos((a + b) * (Math.PI / 180)));
        return f;
    }

    static void PlayGame(double correctAnswer)
    {
        int attempts = 3;
        bool guessCheck = false;

        while (attempts > 0 && !guessCheck)
        {
            double userAns = GetDoubleInput($"Введите ваш ответ (попыток осталось: {attempts}): ");
            userAns = Math.Round(userAns, 2);

            if (userAns == correctAnswer)
            {
                Console.WriteLine("Ура...победа. Вы отгадали правильный ответ!");
                guessCheck = true;
            }
            else
            {
                Console.WriteLine("Не угадали!");
                attempts--;

                if (attempts > 0)
                {
                    Console.WriteLine("Попробуйте еще раз.");
                }
            }
        }

        if (!guessCheck)
        {
            Console.WriteLine($"Вы проиграли. Увы. Соболезную. Правильный ответ: {correctAnswer}");
        }
    }

    static void ShowInfo()
    {
        Console.WriteLine("--- ОБ АВТОРЕ ---");
        Console.WriteLine("ФИО: Елизаров Максим Александрович");
        Console.WriteLine("Группа: 6103 - 090301D");
    }

    static void SortArray()
    {
        Console.WriteLine("--- СОРТИРОВКА МАССИВА ---");

        int arrayLength = GetArrayLength();
        int[] originalArray = CreateArray(arrayLength);
        int[] arrayCopy = CreateArrayCopy(originalArray);

        Console.WriteLine("Исходный массив: \n");
        DisplayArray(originalArray);

        Stopwatch stopwatch1 = Stopwatch.StartNew();
        int[] gnomeSortedArray = GnomeSort(originalArray);
        stopwatch1.Stop();
        long gnomeTime = stopwatch1.ElapsedMilliseconds;

        Stopwatch stopwatch2 = Stopwatch.StartNew();
        int[] shellSortedArray = ShellSort(arrayCopy);
        stopwatch2.Stop();
        long shellTime = stopwatch2.ElapsedMilliseconds;

        Console.WriteLine("Результат гномьей сортировки: \n");
        DisplayArray(gnomeSortedArray);

        Console.WriteLine("Результат сортировки Шелла: \n");
        DisplayArray(shellSortedArray);

        Console.WriteLine($"Время гномьей сортировки: {gnomeTime} мс");
        Console.WriteLine($"Время сортировки Шелла: {shellTime} мс");

        if (gnomeTime < shellTime)
        {
            Console.WriteLine("Гномья сортировка быстрее");
        }
        else if (gnomeTime > shellTime)
        {
            Console.WriteLine("Сортировка Шелла быстрее");
        }
        else
        {
            Console.WriteLine("Время выполнения сортировок одинаково");
        }
    }

    static int GetArrayLength()
    {
        int length = 0;
        while (length <= 0)
        {
            length = GetInput("Введите размер массива: ");
            if (length <= 0)
            {
                Console.WriteLine("Размер массива должен быть больше 0.");
            }
        }
        return length;
    }

    static int[] CreateArray(int length)
    {
        Random random = new Random();
        int[] array = new int[length];

        for (int i = 0; i < length; i++)
        {
            array[i] = random.Next(-100, 101);
        }

        return array;
    }

    static int[] CreateArrayCopy(int[] sourceArray)
    {
        int[] copy = new int[sourceArray.Length];

        for (int i = 0; i < sourceArray.Length; i++)
        {
            copy[i] = sourceArray[i];
        }

        return copy;
    }

    static void DisplayArray(int[] array)
    {
        if (array.Length > 10)
        {
            Console.WriteLine("Длина массива больше 10 \n");
        }
        else
        {
            Console.WriteLine(string.Join(" ", array));
        }
    }

    static int[] GnomeSort(int[] array)
    {
        int[] sortedArray = CreateArrayCopy(array);
        int i = 0;
        int n = sortedArray.Length;

        while (i < n)
        {
            if (i == 0)
            {
                i++;
            }
            if (sortedArray[i] >= sortedArray[i - 1])
            {
                i++;
            }
            else
            {
                int temp = sortedArray[i];
                sortedArray[i] = sortedArray[i - 1];
                sortedArray[i - 1] = temp;
                i--;
            }
        }

        return sortedArray;
    }

    static int[] ShellSort(int[] array)
    {
        int[] sortedArray = CreateArrayCopy(array);
        int n = sortedArray.Length;

        for (int g = n / 2; g > 0; g /= 2)
        {
            for (int i = g; i < n; i++)
            {
                int temp = sortedArray[i];
                int j;

                for (j = i; j >= g && sortedArray[j - g] > temp; j -= g)
                {
                    sortedArray[j] = sortedArray[j - g];
                }

                sortedArray[j] = temp;
            }
        }

        return sortedArray;
    }

    static bool ExitProgram()
    {
        bool check = false;
        bool wasExit = false;

        while (!check)
        {
            Console.Write("Вы уверены, что хотите выйти? (д/н): ");
            string exitInput = Console.ReadLine().ToLower();

            if (exitInput == "д")
            {
                Console.WriteLine("Вы вышли из программы.");
                wasExit = true;
                check = true;
            }
            else if (exitInput == "н")
            {
                Console.WriteLine("Программа продолжит работу.");
                check = true;
            }
            else
            {
                Console.WriteLine("Ошибка! Неправильный ввод.");
            }
        }

        return wasExit;
    }

    static int GetInput(string a)
    {
        int result;
        Console.Write(a);

        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Ошибка ввода! Введите целое число.");
            Console.Write(a);
        }

        return result;
    }

    static int GetRangeInput(int minValue, int maxValue)
    {
        int result = GetInput("");
        while (result < minValue || result > maxValue)
        {
            Console.WriteLine($"Ошибка ввода! Число должно быть от {minValue} до {maxValue}.");
            result = GetInput("");
        }
        return result;
    }

    static double GetDoubleInput(string a)
    {
        double result;
        Console.Write(a);

        while (!double.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Ошибка ввода! Введите числовое значение.");
            Console.Write(a);
        }

        return result;
    }









 

    static void PlaySnakeGame()
    {
        bool playAgain = true;
        while (playAgain)
        {
            RunSnake();
            Console.Write("Сыграть ещё? (д/н): ");
            string ans = Console.ReadLine().ToLower();
            while (ans != "д" && ans != "н")
            {
                Console.Write("Ошибка ввода! Введите 'д' или 'н': ");
                ans = Console.ReadLine().ToLower();
            }
            playAgain = (ans == "д");
            Console.Clear();
        }
    }

    static void RunSnake()
    {
        // 0 — пусто, 1 — тело змейки, 2 — еда
        int[,] field = new int[FIELD_ROWS, FIELD_COLS];
        InitializeField(field);

        // Координаты змейки (каждая строка — одна часть)
        int[,] snakeCoords = new int[FIELD_ROWS * FIELD_COLS, 2];
        int snakeLength = 1;
        snakeCoords[0, 0] = FIELD_ROWS / 2; // row
        snakeCoords[0, 1] = FIELD_COLS / 2; // col
        field[snakeCoords[0, 0], snakeCoords[0, 1]] = 1;

        // Направление (вправо)
        int dRow = 0, dCol = 1;

        // Создаём еду
        (int foodRow, int foodCol) = GenerateFood(field);
        field[foodRow, foodCol] = 2;

        int score = 0;
        bool gameOver = false;
        int delay = 150;
        DateTime lastMove = DateTime.Now;

        Console.Clear();
        DrawField(field, score);

        while (!gameOver)
        {
            // Управление
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                (int ndRow, int ndCol) = GetDirectionFromKey(key.Key, dRow, dCol);

                // запрет движения в обратную сторону
                if (!(ndRow == -dRow && ndCol == -dCol))
                {
                    dRow = ndRow;
                    dCol = ndCol;
                }
            }

            if ((DateTime.Now - lastMove).TotalMilliseconds >= delay)
            {
                lastMove = DateTime.Now;

                int headRow = snakeCoords[snakeLength - 1, 0];
                int headCol = snakeCoords[snakeLength - 1, 1];
                int newRow = headRow + dRow;
                int newCol = headCol + dCol;

                // Столкновение со стеной
                if (newRow < 0 || newRow >= FIELD_ROWS || newCol < 0 || newCol >= FIELD_COLS)
                {
                    gameOver = true;
                    break;
                }

                // Самопересечение
                if (field[newRow, newCol] == 1)
                {
                    gameOver = true;
                    break;
                }

                bool ateFood = (field[newRow, newCol] == 2);

                // Новая голова
                snakeCoords[snakeLength, 0] = newRow;
                snakeCoords[snakeLength, 1] = newCol;
                field[newRow, newCol] = 1;
                snakeLength++;

                if (ateFood)
                {
                    score++;
                    (foodRow, foodCol) = GenerateFood(field);
                    if (foodRow >= 0) field[foodRow, foodCol] = 2;
                }
                else
                {
                    // Удаляем хвост
                    int tailRow = snakeCoords[0, 0];
                    int tailCol = snakeCoords[0, 1];
                    field[tailRow, tailCol] = 0;

                    for (int i = 0; i < snakeLength - 1; i++)
                    {
                        snakeCoords[i, 0] = snakeCoords[i + 1, 0];
                        snakeCoords[i, 1] = snakeCoords[i + 1, 1];
                    }
                    snakeLength--;
                }

                DrawField(field, score);
            }

            Thread.Sleep(5);
        }

        DrawField(field, score);
        Console.WriteLine("Игра окончена!");
        Console.WriteLine($"Ваш счёт: {score}");
    }

    static void InitializeField(int[,] field)
    {
        for (int r = 0; r < FIELD_ROWS; r++)
            for (int c = 0; c < FIELD_COLS; c++)
                field[r, c] = 0;
    }

    static void DrawField(int[,] field, int score)
    {
        Console.SetCursorPosition(0, 0);
        Console.WriteLine(new string('#', FIELD_COLS + 2));

        for (int r = 0; r < FIELD_ROWS; r++)
        {
            Console.Write("#");
            for (int c = 0; c < FIELD_COLS; c++)
            {
                char ch = field[r, c] switch
                {
                    0 => ' ',
                    1 => 'O',
                    2 => '*',
                    _ => ' '
                };
                Console.Write(ch);
            }
            Console.WriteLine("#");
        }

        Console.WriteLine(new string('#', FIELD_COLS + 2));
        Console.WriteLine($"Счёт: {score}");
    }

    static (int, int) GetDirectionFromKey(ConsoleKey key, int curDRow, int curDCol)
    {
        return key switch
        {
            ConsoleKey.UpArrow => (-1, 0),
            ConsoleKey.DownArrow => (1, 0),
            ConsoleKey.LeftArrow => (0, -1),
            ConsoleKey.RightArrow => (0, 1),
            _ => (curDRow, curDCol)
        };
    }

    static (int, int) GenerateFood(int[,] field)
    {
        List<(int, int)> freeCells = new List<(int, int)>();
        for (int r = 0; r < FIELD_ROWS; r++)
            for (int c = 0; c < FIELD_COLS; c++)
                if (field[r, c] == 0)
                    freeCells.Add((r, c));

        if (freeCells.Count == 0) return (-1, -1);

        Random rnd = new Random();
        return freeCells[rnd.Next(freeCells.Count)];
    }
}
