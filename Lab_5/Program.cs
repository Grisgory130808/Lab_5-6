namespace Lab_5
{
    internal class Program
    {
        #region input
        /// <summary>
        /// функция для ввода числа пользователем 
        /// </summary>
        /// <param name="text">строка перед вводом</param>
        /// <returns>число</returns>
        static int GetNum(string text = "")
        {
            // возможность конвертации в int и проверка переполнения
            bool isConvert = false, isOverflowed = true;
            int n = -1;
            do
            {
                try
                {
                    Console.Write(text);
                    n = int.Parse(Console.ReadLine());
                    isConvert = true;
                    isOverflowed = false;
                }
                catch (OverflowException) // проверка переполнения типа int
                {
                    Console.WriteLine("Число выходит за границы!\n");
                    isOverflowed = true;
                }
                catch (FormatException) // проверка типа введенных данных
                {
                    Console.WriteLine("Некорректный ввод!\n");
                    isConvert = false;
                }
            } while (!isConvert || isOverflowed);

            return n;
        }

        /// <summary>
        /// функция для ввода размеров массива пользователем 
        /// </summary>
        /// <returns>длина</returns>
        static int GetDimentions(string name)
        {
            int dimention = -1;

            do
            {
                dimention = GetNum($"Введите количество {name} массива: ");
                
                if (dimention <= 0)
                {
                    Console.WriteLine($"Количество {name} должно быть неотрицательным!\n");
                }
            } while (dimention <= 0);
            
            return dimention;
        }
        #endregion input

        #region menu
        /// <summary>
        /// функция для печати меню
        /// </summary>
        /// <param name="k">набор сообщений</param>
        static void PrintMenu(int k)
        {
            switch (k)
            {
                case 1:
                    Console.WriteLine("-------------------------------------------------------------------------------------------------------");
                    Console.WriteLine("Добро пожаловать! Данная программа умеет работать с двумерными массивами, строками и рваными массивами.");
                    Console.WriteLine("-------------------------------------------------------------------------------------------------------");
                    break;
                case 2:
                    Console.WriteLine("1. Работа с двумерными массивами.");
                    Console.WriteLine("2. Работа с рваными масивами.");
                    Console.WriteLine("3. Работа со строками.");
                    Console.WriteLine("4. Выход\n");
                    break;
                case 3:
                    Console.WriteLine("1. Создать строку.");
                    Console.WriteLine("2. Напечатать массив.");
                    Console.WriteLine("3. Напечатать идентификаторы.");
                    Console.WriteLine("4. Назад\n");
                    break;
                case 4:
                    Console.WriteLine("1. Ввести строку.");
                    Console.WriteLine("2. Использовать тестовую строку.");
                    Console.WriteLine("3. Назад\n");
                    break;
                case 5:
                    Console.WriteLine("1. Сформировать двумерный массив вручную.");
                    Console.WriteLine("2. Сформировать двумерный массив с помощью ДСЧ.");
                    Console.WriteLine("3. Назад\n");
                    break;
                case 6:
                    Console.WriteLine("1. Сформировать рваный массив вручную.");
                    Console.WriteLine("2. Сформировать рваный массив с помощью ДСЧ.");
                    Console.WriteLine("3. Назад\n");
                    break;
            }
        }
        #endregion menu

        #region create matrix
        /// <summary>
        /// функция для формирования матрицы с помощью ДСЧ
        /// </summary>
        /// <param name="rows">количество строк</param>
        /// <param name="cols">количество столбцов</param>
        /// <param name="min">минимум</param>
        /// <param name="max">максимум</param>
        /// <returns>матрицы сформированная с помощью ДСЧ</returns>
        static int[,] CreateMatrix(int rows, int cols, int min, int max)
        { 
            int[,] array = new int[rows, cols];

            if (rows == 0 || cols == 0)
                return array;

            Random rand = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array[i,j] = rand.Next(min, max); // формирование элемента с помощью ДСЧ
                }
            }
            
            return array;
        }

        /// <summary>
        /// функция для формирования матрицы вручную
        /// </summary>
        /// <param name="rows">количество строк</param>
        /// <param name="cols">количество столбцов</param>
        /// <returns>матрица сформированная вручную</returns>
        static int[,] CreateMatrix(int rows, int cols)
        {
            int[,] array = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Введите элемент [{i}][{j}]: ");
                    array[i,j] = GetNum(); // ввод элемента с клавиатуры
                }
            }

            return array;
        }
        #endregion create matrix

        #region create jagged
        /// <summary>
        /// функция для формирования рваного массива с помощью ДСЧ
        /// </summary>
        /// <param name="min">минимум</param>
        /// <param name="max">максимум</param>
        /// <returns>массив сформированный с помощью ДСЧ</returns>
        static int[][] CreateJaggedArrayRandom(int min, int max)
        {
            int rows = GetDimentions("строк");
            int[][] jaggedArray = new int[rows][];

            if (rows == 0)
                return jaggedArray;

            Random rand = new Random();

            for (int i = 0; i < rows; i++)
            {
                int cols = GetNum($"Введите количество элементов в {i+1} строке");
                jaggedArray[i] = new int[cols]; //создание i-ой строки

                for (int j = 0; j < cols; j++)
                {
                    jaggedArray[i][j] = rand.Next(min, max); // формирование элемента с помощью ДСЧ
                }
            }

            return jaggedArray;
        }

        /// <summary>
        /// функция для формирования рваного массива вручную
        /// </summary>
        /// <returns>рваный массив сформированный вручную</returns>
        static int[][] CreateJaggedArrayUser(int rows)
        {
            int[][] jaggedArray = new int[rows][];

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"Введите количество элементов в строке {i + 1}: ");
                int cols = GetDimentions($"элементов в {i + 1} строке");
                jaggedArray[i] = new int[cols]; //создание i-ой строки
                
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Введите элемент [{i}][{j}]: ");
                    jaggedArray[i][j] = GetNum(); // ввод элемента с клавиатуры
                }
            }

            return jaggedArray;
        }
        #endregion create jagged

        #region print
        /// <summary>
        /// функция для печати матрицы
        /// </summary>
        /// <param name="matrix">матрица для печати</param>
        static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0); // количество строк
            int cols = matrix.GetLength(1); // количество столбцов

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i,j] + " "); // печать элемента
                }
                
                Console.WriteLine();
            }
        }

        /// <summary>
        /// функция для печати рваного массива
        /// </summary>
        /// <param name="jaggedArray">рваный массив для печати</param>
        static void PrintJaggedArray(int[][] jaggedArray)
        {         
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    Console.Write(jaggedArray[i][j] + " "); // печать элемента
                }

                Console.WriteLine();
            }
        }
        #endregion print

        #region 1 Task
        /// <summary>
        /// функция для добавления новой строки в конец матрицы
        /// </summary>
        /// <param name="matrix">старая матрица</param>
        /// <param name="newRow">новая строка</param>
        /// <returns>новая матрица</returns>
        /// <exception cref="ArgumentException">несовпадение длины строки и матрицы</exception>
        static int[,] AddRowToEnd(int[,] matrix, int[] newRow)
        {
            int oldRows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // проверка длины новой строки
            if (newRow.Length != cols)
            {
                throw new ArgumentException("Длина новой строки не совпадает с количеством столбцов матрицы.");
            }

            // создание новой матрицы на 1 строку больше
            int[,] newMatrix = new int[oldRows + 1, cols];

            // копирование старых данных
            for (int i = 0; i < oldRows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    newMatrix[i, j] = matrix[i, j];
                } 
            }
                
            // добавление новой строки
            for (int j = 0; j < cols; j++)
            {
                newMatrix[oldRows, j] = newRow[j];
            }
                
            return newMatrix;
        }

        /// <summary>
        /// функция для ввода новой строки
        /// </summary>
        /// <param name="cols">количество столбцов исходноной матрицы</param>
        /// <returns>новая строка</returns>
        static int[] InputMatrixRow(int cols)
        {
            int[] row = new int[cols];

            for (int i = 0; i < cols; i++)
            {
                Console.Write($"Введите элемент [{cols+1},{i}]: ");
                row[i] = int.Parse(Console.ReadLine());
            }

            return row;
        }
        #endregion 1 Task

        #region 2 Task
        /// <summary>
        /// функция для удаления строк с нулями
        /// </summary>
        /// <param name="jaggedArray">рваный массив</param>
        /// <returns>новый массив</returns>
        static int[][] RemoveRowsWithZeros(int[][] jaggedArray)
        {
            //подcчет количества строк без нулей
            int count = 0;
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                bool hasZero = false;
                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    if (jaggedArray[i][j] == 0)
                    {
                        hasZero = true;
                        break;
                    }
                }

                if (!hasZero)
                    count++;
            }

            if (count == 0)
                return new int[0][];

            //создание нового рваного массива нужного размера
            int[][] result = new int[count][];
            int index = 0;

            //копирование строк без нулей
            for (int i = 0; i < jaggedArray.Length; i++)
            {
                bool hasZero = false;

                for (int j = 0; j < jaggedArray[i].Length; j++)
                {
                    if (jaggedArray[i][j] == 0)
                    {
                        hasZero = true;
                        break;
                    }
                }

                if (!hasZero)
                {
                    result[index] = jaggedArray[i];
                    index++;
                }
            }

            return result;
        }
        #endregion 2 Task


        static void Main(string[] args)
        {
            bool exit = false; // условие возврата или конца программы
            PrintMenu(1); // печать приветствия

            do
            {
                PrintMenu(2); // печать меню для формирования массива
                int choice = GetNum("Введите число - пункт из меню: "); // выбор пункта из меню

                switch (choice)
                {
                    case 1:
                        {
                            do
                            {
                                int[,] matrix;
                                PrintMenu(5);
                                int option = GetNum("Введите число - пункт из меню: ");
                                switch (option)
                                {
                                    case 1:
                                        {
                                            Console.WriteLine("Вы выбрали формирование матрицы вручную");
                                            int rows = GetDimentions("строк");
                                            int cols = GetDimentions("столбцов");
                                            matrix = CreateMatrix(rows, cols);
                                            break;
                                        }
                                    case 2:
                                        {
                                            Console.WriteLine("Вы выбрали формирование матрицы с помощью ДСЧ");
                                            int rows = GetDimentions("строк");
                                            int cols = GetDimentions("столбцов");
                                            Console.WriteLine("Введите ограничения: ");
                                            int min = GetNum("min: ");
                                            int max = GetNum("max: ");
                                            matrix = CreateMatrix(rows, cols, min, max);
                                            break;
                                        }
                                    case 3:
                                        {
                                            exit = true;
                                            break;
                                        }
                                    default:
                                        {
                                            Console.WriteLine("Неправильно введен выбор!");
                                            break;
                                        }
                                }
                            }while (!exit);
                            break;    
                        }
                    case 2:
                        {

                        }
                }
            } while(!exit)
        }
    }
}
