namespace Ex12LargestProduct;

public class Class1
{
    public void LargestProduct(string numbers, int lenght)
    {
        long highestProduct = 0;
        string highestGroup = "";

        for (int i = 0; i <= numbers.Length - lenght; i++)
        {
            long product = 1;

            for (int j = 0; j < lenght; j++)
            {
                product *= numbers[i + j] - '0';
            }

            if (product > highestProduct)
            {
                highestProduct = product;
                highestGroup = numbers.Substring(i, lenght);
            }
        }

        Console.WriteLine("Opgave 1:");
        Console.WriteLine($"Gruppe: {highestGroup}");
        Console.WriteLine($"Produkt: {highestProduct}");
        Console.WriteLine();
    }

    public bool ContainsProduct(string numbers, int target)
    {
        int x = 4;

        for (int i = 0; i <= numbers.Length - x; i++)
        {
            long product = 1;

            for (int j = 0; j < x; j++)
            {
                product *= numbers[i + j] - '0';
            }

            if (product == target)
            {
                string group = numbers.Substring(i, x);

                Console.WriteLine("Opgave 2:");
                Console.WriteLine($"Fundet gruppe: {group}");
                Console.WriteLine($"Produkt: {product}");
                Console.WriteLine();

                return true;
            }
        }
        
        Console.WriteLine("Opgave 2:");
        Console.WriteLine("Ingen gruppe fundet.");
        Console.WriteLine();

        return false;
    }

    public bool SameValueSum(string numbers)
    {
        int lengthOfCombination = 4;
        
        // 5287502485027508247502
        for (int i = 0; i <= numbers.Length - lengthOfCombination; i++)
        {
            long multiplicationProduct = 1;

            //Product (multiplication)
            for (int j = 0; j < lengthOfCombination; j++)
            {
                multiplicationProduct *= numbers[i + j] -'0';
            }
            
            //Sum (addition)
            for (int k = 0; k <= numbers.Length - lengthOfCombination; k++)
            {
                long additionSum = 0;

                for (int b = 0; b < lengthOfCombination; b++)
                {
                    additionSum += numbers[k + b] -'0';
                } 
                    
                if(multiplicationProduct == additionSum)
                {
                    string productGroup = numbers.Substring(i, lengthOfCombination);
                    string sumGroup = numbers.Substring(k, lengthOfCombination);

                    Console.WriteLine("The product and the sum have been found to be equal somewhere in your string!");
                    Console.WriteLine($"Combination of Product {productGroup}");
                    Console.WriteLine($"Combination of Sum {sumGroup}");
                    return true;
                }
            }
        }
        return false;
    }
}