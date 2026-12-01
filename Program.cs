int[] scores = new int[7];

for (int i = 0; i < scores.Length; i++)
{
    Console.Write($"Результат {i + 1}: ");
    scores[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Анализ результатов");
Console.WriteLine();
Console.WriteLine($"Сумма: {SumArray(scores)}");
Console.WriteLine($"Минимум: {FindMin(scores)}");
Console.WriteLine($"Максимум: {FindMax(scores)}");
Console.WriteLine($"Результатов 50 и больше: {CountAtLeast(scores, 50)}");
Console.WriteLine("Какой результат найти:");
int target = Convert.ToInt32(Console.ReadLine());
int index = FindIndex(scores, target);

if (index == -1)
{
    Console.WriteLine("Результат не найден");
    }
    else
    {
        Console.WriteLine($"Первый индекс: {index}");
        }
        
        static int SumArray(int[] arr)
        {
            int sum = 0;
            foreach (int item in arr)
            {
                sum += item;
            }
            return sum;
        }

        static int FindMin(int[] arr)
        {
            int min = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
            }
            return min;
        }

        static int FindMax(int[] arr)
        {
            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
            }
            return max;
        }

        static int CountAtLeast(int[] arr, int threshold)
        {
            int count = 0;
            foreach (int item in arr)
            {
                if (item >= threshold)
                {
                    count++;
                }
            }
            return count;
        }

        static int FindIndex(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    return i;
                }
            }
            return -1;
        }