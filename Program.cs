static int SumArray(int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
    sum += n;
    return sum;
}

static double CalculateAverage(int[] numbers)
{
    int sum = SumArray(numbers);
    return (double)sum / numbers.Length;
}