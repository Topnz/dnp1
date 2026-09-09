namespace Ex14IdentifyPalindromes;

public class Logic
{
    public bool IsPalindrome(string text)
    {
        text = text.Replace(" ", "").ToLower();

        for (int i = 0; i < text.Length / 2; i++)
        {
            if (text[i] != text[text.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }
}