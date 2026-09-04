namespace Ex10BigDiff;

public class Logic
{
    public int bigDiff(int[] input)
    {
        int small = input[0];
        int large = input[0];
        for (int i = 0; i<input.Length; i++)
        {
            if (input[i] < small)
            {
                small = input[i];
            }
            if (input[i] > large)
            {
                large = input[i];
            }
        }
        return large - small;
    }
}