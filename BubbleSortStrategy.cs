namespace SortingLib;

public sealed class BubbleSortStrategy : ISortStrategy
{
    public string Name => "Bubble Sort";

    public int[] Sort(ReadOnlySpan<int> source)
    {
        var result = source.ToArray();
        for (int i = 0; i < result.Length - 1; i++)
        {
            for (int j = 0; j < result.Length - i - 1; j++)
            {
                if (result[j] > result[j + 1])
                    (result[j], result[j + 1]) = (result[j + 1], result[j]);
            }
        }
        return result;
    }
}