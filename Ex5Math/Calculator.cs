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
    
    
    
}