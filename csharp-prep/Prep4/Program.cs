using System;

class Program
{
    static void Main(string[] args)
    {
        List<int> numbers = new List<int>();
        Console.WriteLine("Enter a list of numbers, type 0 when finished.");
        int userNumber = 1;

        while (userNumber != 0)
        {
            Console.Write("Enter number: ");
            userNumber = int.Parse(Console.ReadLine());
            if (userNumber != 0)
            {
                numbers.Add(userNumber);
            }
        }

        if (numbers.Count == 0)
        {
            Console.WriteLine("No numbers entered.");
        }
        else
        {
            // Find sum and maximum
            double totalSum = 0;
            int largest = numbers[0];

            foreach (int number in numbers)
            {
                totalSum += number;
                if (number > largest)
                {
                    largest = number;
                }
            }

            double avg = totalSum / numbers.Count;
            Console.WriteLine($"The sum is: {totalSum}");
            Console.WriteLine($"The average is: {avg}");
            Console.WriteLine($"The largest number is: {largest}");
        }
    }
}
