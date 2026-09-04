namespace MathLib;

public class Calculator
{
    public static int Add(int x, int y)
    {
        return x + y;
    }

    public static int Add(int[] numbers)
    {
        int sum = 0;
        
        foreach (int number in numbers)
        {
            sum += number;

        }

        return sum;
    }

    public static void HighestNumber()
    {
        Console.WriteLine("Please type your first integer:");
        int x = Int32.Parse(Console.ReadLine());
        
        Console.WriteLine("Please type your second integer:");
        int y = Int32.Parse(Console.ReadLine());

        if (x > y)
        {
            Console.WriteLine($"Your highest number is: {x}");
        }
        else if (x == y)
        {
            Console.WriteLine("Your numbers are identical.");
        }
        else
        {
            Console.WriteLine($"Your highest number is: {y}");
        }
        
        
        
        
    }
}