namespace week6;

using System;

public class NumberProcessor
{
    public void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int num in numbers)
            if (condition(num))
                Console.WriteLine(num);
    }
}
