namespace Ex8Surround;

public class Logic
{
    public string SurroundString(string x, string surround)
    {
        if (surround.Length != 4)
        {
            return "Kill yourself";
        }
        string start = surround.Substring(0,2);
        string end = surround.Substring(2, 2);
        
        return ($"{start}{x}{end}");
    }
}