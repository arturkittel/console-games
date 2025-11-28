public class Program
{
    public static void Main()
    {
        var arr = new int[] { 1, 2, 3, 4, 5, 6, 7 };
        var average = FindAverage(arr);
    }

    private static int FindAverage(int[] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            int smaller = 0;
            int bigger = 0;
            for(int j = 0; j < arr.Length; j++)
            {
                if (arr[j] < arr[i])
                    smaller++;
                if (arr[j] > arr[i])
                    bigger++;
            }
            if (smaller == bigger)
                return arr[i];
        }
        return -1;
    }
}