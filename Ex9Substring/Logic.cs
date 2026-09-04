namespace Ex9Substring;

public class Logic
{
    public string Splicer(int n, string input)
    {
        string start = input.Substring(0, n);
        string end = input.Substring(input.Length - n, n);

        return start + end;

    }
    
}