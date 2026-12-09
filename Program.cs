// int[] scores = { 60, 80, 40, 80, 90 };
// int sum = 0;

// foreach (int score in scores)
// {
//     sum += score;
// }

// int SumArray(int[] numbers)
// {
//     int sum = 0;

//     foreach (int number in numbers)
//     {
//         sum += number;
//     }

//     return sum;
// }

// Console.WriteLine(SumArray(scores));
// int SumArray(int[] numbers)
// {
//     int sum = numbers[0];

//     for (int i = 1; i < numbers.Length; i++)
//     {
//         sum += numbers[i];
//     }

//     return sum;
// }

// Console.WriteLine(SumArray(new int[] { 5, -2, 7 }));
// int[] scores = { 60, 80, 40, 30, 90 };
// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }

// Console.WriteLine(CountAtLeast(scores, 50));

// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count += 1;
//         }
//     }

//     return count;
// }

// Console.WriteLine(CountAtLeast(new int[] { 40, 50, 80 }, 50));

// int[] numbers = { 60, 80, 40, 80, 90 };

// int FindMin(int[] numbers)
// {
//     int max = numbers[0];

//     for (int i = 1; i < numbers.Length; i++)
//     {
//         if (numbers[i] < max)
//         {
//             max = numbers[i];
//         }
//     }

//     return max;
// }

// Console.WriteLine(FindMin(new int[] { 12, 4, 9 }));


// int FindIndex(int[] numbers, int target)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             return i;
//         }
//     }

//     return -1;
// }

// Console.WriteLine(FindIndex(scores, 80));
// Console.WriteLine(FindIndex(scores, 100));

// int FindIndex(int[] numbers, int target)
// {
//     int index = -1;

//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             index = i;
//         }
//     }

//     return index;
// }

// Console.WriteLine(FindIndex(scores, 80));
// Console.WriteLine(FindIndex(scores, 60));
// Console.WriteLine(FindIndex(scores, 100));

// int[] scores = new int[7];


// for (int i = 0; i < scores.Length; i++)
// {
//     Console.Write($"Результат {i + 1}: ");
//     scores[i] = Convert.ToInt32(Console.ReadLine());
// }

// int FindMax(int[] numbers)
// {
//     int max = numbers[0];

//     for (int i = 1; i < numbers.Length; i++)
//     {
//         if (numbers[i] > max)
//         {
//             max = numbers[i];
//         }
//     }

//     return max;
// }

// int FindMin(int[] numbers)
// {
//     int min = numbers[0];

//     foreach (int number in numbers)
//     {
//         if (number < min)
//         {
//             min = number;
//         }
//     }

//     return min;
// }

// int SumArray(int[] numbers)
// {
//     int sum = 0;

//     foreach (int number in numbers)
//     {
//         sum += number;
//     }

//     return sum;
// }

// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }

// int FindIndex(int[] numbers, int target)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             Console.WriteLine("Первый индекс: ");
//             return i;
//         }
//     }
//     Console.Write("Результат не найден: ");
//     return -1;
    
// }

// Console.Write("Сумма равна: ");
// Console.WriteLine(SumArray(scores));
// Console.Write("Минимум равен: ");
// Console.WriteLine(FindMin(scores));
// Console.Write("Максимум равен: ");
// Console.WriteLine(FindMax(scores));
// Console.Write("Количество результатов +50: ");
// Console.WriteLine(CountAtLeast(scores, 50));
// Console.Write("Введите искомый индеекс: ");
// int pon = int.Parse(Console.ReadLine());
// Console.WriteLine(FindIndex(scores, pon));

int SumArray(int[] values)
{
    int sum = 0;
    foreach (int number in values)
    {
        sum += number;
    }
    return sum;
}

double CalculateAverage(int[] numbers)
{
    return (double)SumArray(numbers) / numbers.Length;
}

int[] values = { 1, 2 };
Console.WriteLine(CalculateAverage(values));