using System;

class Program
{
    static void Main(string[] args)
    {
        // Test all three constructors
        Fraction first = new Fraction();
        Console.WriteLine(first.GetFractionString());
        Console.WriteLine(first.GetDecimalValue());

        Fraction second = new Fraction(5);
        Console.WriteLine(second.GetFractionString());
        Console.WriteLine(second.GetDecimalValue());

        Fraction third = new Fraction(3, 4);
        Console.WriteLine(third.GetFractionString());
        Console.WriteLine(third.GetDecimalValue());

        // Test getters and setters
        third.SetTop(1);
        third.SetBottom(3);
        Console.WriteLine($"{third.GetTop()}/{third.GetBottom()}");
        Console.WriteLine(third.GetDecimalValue());

        // Generate random fractions
        Fraction fraction = new Fraction();
        Random random = new Random();

        for (int i = 1; i <= 20; i++)
        {
            fraction.SetTop(random.Next(1, 11));
            fraction.SetBottom(random.Next(1, 11));
            Console.WriteLine($"Fraction {i}: string: {fraction.GetFractionString()} Number: {fraction.GetDecimalValue()}");
        }
    }
}
