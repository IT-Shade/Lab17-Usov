int[] scores = { 60, 80, 40, 80, 90 };

int SumArray(int[] numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}
Console.WriteLine($"Сумма: {SumArray(scores)}");

int FindMin(int[] numbers)
{
    int min = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    return min;
}
Console.WriteLine($"Минимум: {FindMin(scores)}");

int FindMax(int[] numbers)
{
    int max = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            max = numbers[i];
        }
    }
    return max;
}
Console.WriteLine($"Максимум: {FindMax(scores)}");

int CountAtLeast(int[] numbers, int limit)
{
    int count = 0;
    foreach (int number in numbers)
    {
        if (number >= limit)
        {
            count++;
        }
    }
    return count;
}
Console.WriteLine($"Количество 50+: {CountAtLeast(scores, 50)}");

int FindFirstIndex(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}
Console.WriteLine($"Первый индекс 80: {FindFirstIndex(scores, 80)}");
