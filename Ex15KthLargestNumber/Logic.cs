namespace Ex15KthLargestNumber;

public class Logic
{
    public int LargestNumber(int[] ints, int k)
    {
        if (ints.Length < k)
        {
            return 0;
        }
        
        Array.Sort(ints);
        Array.Reverse(ints);

        return ints[k];
    }
}