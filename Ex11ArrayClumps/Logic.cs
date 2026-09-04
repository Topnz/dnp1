using System.Diagnostics.Metrics;

namespace Ex11ArrayClumps;

public class Logic
{
    public int Clumps(int[] array)
    {
        int counter = 0;
        
        for (int i = 0; i<array.Length-1; i++)
        {
            
            int element1 = array[i];
            int element2 = array[i + 1];
            
            if (element1 == element2)
            {
                if (i > 0 && array[i-1] == element1)
                {
                    continue;
                }
                counter++;
            }
        }
        return counter;
    }
}