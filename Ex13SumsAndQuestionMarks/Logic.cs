namespace Ex13SumsAndQuestionMarks;

public class Logic
{
    public string GenerateRandomString(int lenght)
    {
        Random rnd = new Random();

        string output = "";

        List<int> allowedDigits = new List<int>();
        allowedDigits.Add(63); //Questionmark
        allowedDigits.AddRange(Enumerable.Range(97, 26)); //From 97 to 122 - Lowercase Letters
        allowedDigits.AddRange(Enumerable.Range(48, 10)); //From 48 to 57 - Numbers
        
        for (int i = 0; i < lenght; i++)
        { 
            int random = rnd.Next(0, allowedDigits.Count);
            
            output += (char)allowedDigits[random];
        }
        return output;
    }

    public string FindSums(string s)
    {
        string[] parts = s.Split("?");

        string output = "";
        
        for (int i = 0; i < parts.Length; i++)
        {
            string subPart = parts[i];
            int sum = 0;
            
            for (int j = 0; j < parts[i].Length; j++)
            {
                if (subPart[j] >= '0' && subPart[j] <= '9')
                {
                    sum += subPart[j] - '0';
                }
            }

            output += sum + ", ";
        }

        return output;
    }
}