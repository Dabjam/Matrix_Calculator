using System;  

namespace Matrix    

{
    class Program
    {
        static void Main()
        {
            Random rnd = new Random(245); //Генератор случайных чисел

            Console.Write("---Калькулятор матрицы---\n");
            Console.Write("Выберете размерность матрицы =>\n");

            Console.Write("Введите значение n: ");
            int dimension_matrix_n = int.Parse(Console.ReadLine());

            Console.Write("Введите значение m: ");
            int dimension_matrix_m = int.Parse(Console.ReadLine());

            Console.Write($"Размерность матрицы {dimension_matrix_n}x{dimension_matrix_m}" + "\n");

            // Созадаем 2 матрицы
            int[,] matrix_1 = new int[dimension_matrix_n, dimension_matrix_m];
            int[,] matrix_2 = new int[dimension_matrix_n, dimension_matrix_m];

            Console.Write("Выберете действие: 1) Написать значения для матрицы самому 2) Создать рандомные значения для матрицы: ");
            int fisrt_action = int.Parse(Console.ReadLine());

            // Проверяем, что пользователь выбрал 1 или 2
            if (fisrt_action == 1) 
            {
                // Задаем значение для матрицы 1 в ручную
                Console.Write("\nЗададим значения для матрицы №1\n");
                for (int i = 0; i < matrix_1.GetLength(0); i++) 
                {
                    for (int j = 0; j < matrix_1.GetLength(1); j++)
                    {
                        Console.Write($"Введите значение по индексу в матрице № 1 [{i}, {j}]: ");
                        matrix_1[i, j] = int.Parse(Console.ReadLine());
                    }
                }

                // Вывод результата матрицы 1
                Console.WriteLine($"Матрица № 1 {dimension_matrix_n}x{dimension_matrix_m}:");
                for (int i = 0; i < matrix_1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_1.GetLength(1); j++)
                    {
                        Console.Write(matrix_1[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
                // Задаем значения для матрицы 2
                Console.Write("\nЗададим значения для матрицы №2\n");
                for (int i = 0; i < matrix_2.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_2.GetLength(1); j++)
                    {
                        Console.Write($"Введите значение по индексу в матрице № 2 [{i}, {j}]: ");
                        matrix_2[i, j] = int.Parse(Console.ReadLine());
                    }
                }
                // Вывод результата матрицы 2
                Console.WriteLine($"Матрица № 2 {dimension_matrix_n}x{dimension_matrix_m}:");
                for (int i = 0; i < matrix_2.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_2.GetLength(1); j++)
                    {
                        Console.Write(matrix_2[i, j] + "\t");
                    }
                    Console.WriteLine();
                }

            }
            // Рассматриваем условие, когда пользователь выбирает действие созадть матрицы с рандомными значениями
            else if (fisrt_action == 2)
            {
                // Вводим диапазон перебора занчений для матриц
                Console.Write("\nВведите диапазон перебора значений [a,b)\n");
                Console.Write("Введите занчение для a: ");
                int a = int.Parse(Console.ReadLine());
                Console.Write("Введите занчение для b: ");
                int b = int.Parse(Console.ReadLine());

                // Заполняем  случайными значениями матрицу 1 
                for (int i = 0; i < matrix_1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_1.GetLength(1); j++)
                    {
                        matrix_1[i, j] = rnd.Next(a, b + 1);
                    }
                }
                // Вывод результата матрицы 1
                Console.WriteLine($"Матрица № 1 {dimension_matrix_n}x{dimension_matrix_m}:");
                for (int i = 0; i < matrix_1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_1.GetLength(1); j++)
                    {
                        Console.Write(matrix_1[i, j] + "\t");
                    }
                    Console.WriteLine();
                }

                // Заполняем случайными значениями матрицу 2
                for (int i = 0; i < matrix_2.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_2.GetLength(1); j++)
                    {
                        matrix_2[i, j] = rnd.Next(a, b + 1);
                    }
                }
                // Вывод результата матрицы 2
                Console.WriteLine($"Матрица № 2 {dimension_matrix_n}x{dimension_matrix_m}:");
                for (int i = 0; i < matrix_2.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_2.GetLength(1); j++)
                    {
                        Console.Write(matrix_2[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
            // Запрос выбора операции над матрицами
            Console.Write("Выберите действия: 1) Сложение матриц 2) Умножение: ");
            int second_action = int.Parse(Console.ReadLine());

            // Выполянем операцию сложение, если матрциы одинаковые по размерности
            if (second_action == 1 && dimension_matrix_n == dimension_matrix_m)
            {
                // Создание результирующей матрицы для суммы
                int[,] matrix_sum = new int[dimension_matrix_n, dimension_matrix_m];

                // Вычисление суммы элементов соответствующих позиций
                for (int i = 0; i < matrix_1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_1.GetLength(1); j++)
                    {
                        matrix_sum[i, j] = matrix_1[i, j] + matrix_2[i, j];
                    }
                }

                // Вывод результирующей матрицы суммы
                Console.WriteLine($"Матрица №1 + матрица №2 =>");
                for (int i = 0; i < matrix_1.GetLength(1); i++)
                {
                    for (int j = 0; j < matrix_1.GetLength(0); j++)
                    {
                        Console.Write(matrix_sum[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
            // Сообщение об ошибке для сложения (если размеры не подходят)
            else if (second_action == 1)
            {
                Console.WriteLine($"Сложение невозможно: столбцы первой матрицы ({matrix_1.GetLength(1)}) не равны строки второй {matrix_2.GetLength(0)}. Нужно чтобы n = m, т.е. сложение только для квадратных матриц");
            }
            // Блок умножения матриц (если количество столбцов первой равно строкам второй)
            else if (second_action == 2 && matrix_1.GetLength(1) == matrix_2.GetLength(0))
            {
                // Определение размеров результирующей матрицы
                int n1 = matrix_1.GetLength(0);
                int m1 = matrix_1.GetLength(1);
                int m2 = matrix_2.GetLength(1);

                // Создание результирующей матрицы
                int[,] matrix_ymn = new int[n1, m2];

                // Вычисление произведения матриц по правилу скалярного умножения строк и столбцов
                for (int p = 0; p < n1; p++)
                {
                    for (int q = 0; q < m2; q++)
                    {
                        int sum = 0;
                        for (int k = 0; k < m1; k++)
                        {
                            sum += matrix_1[p, k] * matrix_2[k, q];
                        }
                        matrix_ymn[p, q] = sum;
                    }
                }
                // Вывод результирующей матрицы произведения
                Console.WriteLine($"Матрица 1 * матрица №2 =>");
                for (int i = 0; i < matrix_ymn.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix_ymn.GetLength(1); j++)
                    {
                        Console.Write(matrix_ymn[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
            // Сообщение об ошибке для умножения (если размеры не подходят)
            else if (second_action == 2)
                {
                    Console.WriteLine($"Умножение невозможно: столбцы первой матрицы ({matrix_1.GetLength(1)}) не равны строкам второй матрицы ({matrix_2.GetLength(0)}). Нужно чтобы n=m, т.е. умножение только для квадратных матриц");
                }
        }
    }
}