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
// int[] scores = { 45, 50, 60, 30, 75, 80 };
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

int[] numbers = { 60, 80, 40, 80, 90 };

int FindMin(int[] numbers)
{
    int max = numbers[0];

    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < max)
        {
            max = numbers[i];
        }
    }

    return max;
}

Console.WriteLine(FindMin(new int[] { 12, 4, 9 }));