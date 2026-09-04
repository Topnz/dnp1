namespace Ex4;

public class Program
{
    private static void Main(string[] args)
    {
        EvenNumbers(20);
        EvenNumbers(40);

        UnevenNumbers(20);
        UnevenNumbers(40);

        PrintDivisibleNumbers(20, 2);
    }

    private static void EvenNumbers(int input)
    {
        for (int i = 0; i <= input; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }

    private static void UnevenNumbers(int input)
    {
        for (int i = 0; i <= input; i++)
        {
            if (i % 2 != 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
    
    private static void PrintDivisibleNumbers(int x, int y)
    {
        if (y == 0)
        {
            Console.WriteLine("Kan ikke dividere med 0.");
            return;
        }
 
        for (int i = 0; i <= x; i++)
        {
            if (i % y == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
} 