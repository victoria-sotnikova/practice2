using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("___ Задание 19 ___");

        
        int rows; 
        int cols; 

        Console.Write("Введите количество строк матрицы: ");
        if (!int.TryParse(Console.ReadLine(), out rows) || rows <= 0)
        {
            Console.WriteLine("Ошибка: Количество строк должно быть положительным целым числом.");
            return;
        }

        Console.Write("Введите количество столбцов матрицы: ");
        if (!int.TryParse(Console.ReadLine(), out cols) || cols <= 0)
        {
            Console.WriteLine("Ошибка: Количество столбцов должно быть положительным целым числом.");
            return;
        }

        
        int[,] matrix = new int[rows, cols];
        Random rand = new Random();
        int minValue = -50; 
        int maxValue = 50;  

        Console.WriteLine("\nИсходная матрица:");
        for (int i = 0; i < rows; i++)
        {
            Console.Write("[ ");
            for (int j = 0; j < cols; j++)
            {
                matrix[i, j] = rand.Next(minValue, maxValue + 1);
                Console.Write($"{matrix[i, j],5}"); 
            }
            Console.WriteLine(" ]");
        }

        
        int maxNegativeInRow = int.MinValue; 
        int minPositiveInCol = int.MaxValue; 
        int maxNegativeRowIndex = -1; 
        int minPositiveColIndex = -1; 

        
        for (int i = 0; i < rows; i++)
        {
            int currentRowMaxNegative = int.MinValue;
            bool foundNegativeInRow = false;
            for (int j = 0; j < cols; j++)
            {
                if (matrix[i, j] < 0)
                {
                    foundNegativeInRow = true;
                    if (matrix[i, j] > currentRowMaxNegative)
                    {
                        currentRowMaxNegative = matrix[i, j];
                    }
                }
            }
            if (foundNegativeInRow && currentRowMaxNegative > maxNegativeInRow)
            {
                maxNegativeInRow = currentRowMaxNegative;
                maxNegativeRowIndex = i;
            }
        }

       
        for (int j = 0; j < cols; j++)
        {
            int currentColMinPositive = int.MaxValue;
            bool foundPositiveInCol = false;
            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, j] > 0)
                {
                    foundPositiveInCol = true;
                    if (matrix[i, j] < currentColMinPositive)
                    {
            currentColMinPositive = matrix[i, j];
        }
    }
}
if (foundPositiveInCol && currentColMinPositive < minPositiveInCol)
{
    minPositiveInCol = currentColMinPositive;
    minPositiveColIndex = j;
}
        }

        Console.WriteLine("\n___ Результаты ___");

if (maxNegativeRowIndex != -1 && minPositiveColIndex != -1)
{
    Console.WriteLine($"Максимальное отрицательное число в строке: {maxNegativeInRow} (находится в строке {maxNegativeRowIndex + 1})");
    Console.WriteLine($"Минимальное положительное число в столбце: {minPositiveInCol} (находится в столбце {minPositiveColIndex + 1})");

    Console.WriteLine("\nМатрица после замены:");

    int[,] modifiedMatrix = (int[,])matrix.Clone();

    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (i == maxNegativeRowIndex && j == minPositiveColIndex)
            {
                modifiedMatrix[i, j] = maxNegativeInRow;
            }
            else if (i == maxNegativeRowIndex)
            {
                modifiedMatrix[i, j] = minPositiveInCol;
            }
            else if (j == minPositiveColIndex)
            {
                modifiedMatrix[i, j] = maxNegativeInRow;
            }
        }
    }

    for (int i = 0; i < rows; i++)
    {
        Console.Write("[ ");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($"{modifiedMatrix[i, j],5}");
        }
        Console.WriteLine(" ]");
    }
}
else if (maxNegativeRowIndex == -1)
{
    Console.WriteLine("В матрице не найдено отрицательных чисел.");
}
else 
{
    Console.WriteLine("В матрице не найдено положительных чисел.");
}

Console.WriteLine("\nНажмите любую клавишу для выхода...");
Console.ReadKey(); 
    }
}