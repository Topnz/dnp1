namespace Ex16SpellOutTheNumber;

public class Logic
{
    string[] ones =
    {
        "zero", "one", "two", "three", "four",
        "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen",
        "fourteen", "fifteen", "sixteen", "seventeen",
        "eighteen", "nineteen"
    };

    string[] tens =
    {
        "", "", "twenty", "thirty", "forty",
        "fifty", "sixty", "seventy", "eighty", "ninety"
    };
    
    public string SpellNumber(int number)
    {
        if (number < 20)
        {
            return ones[number];
        }

        if (number < 100)
        {
            int ten = number / 10;
            int one = number % 10;

            if (one == 0)
            {
                return tens[ten];
            }

            return tens[ten] + " " + ones[one];
        }

        int hundred = number / 100;
        int remainder = number % 100;

        if (remainder == 0)
        {
            return ones[hundred] + " hundred";
        }

        return ones[hundred] + " hundred and " + SpellNumber(remainder);
    }
}