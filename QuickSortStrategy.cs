namespace SortingLib;

public sealed class QuickSortStrategy : ISortStrategy
{
    public string Name => "Quick Sort";

    public int[] Sort(ReadOnlySpan<int> source)
    {
        var result = source.ToArray();
        if (result.Length > 1)
            QuickSort(result, 0, result.Length - 1);
        return result;
    }

    private static void QuickSort(int[] arr, int low, int high)
    {
        int i = low, j = high;
        int pivot = arr[low + (high - low) / 2];

        while (i <= j)
        {
            while (arr[i] < pivot) i++;
            while (arr[j] > pivot) j--;
            if (i <= j)
            {
                (arr[i], arr[j]) = (arr[j], arr[i]);
                i++;
                j--;
            }
        }

        if (low < j) QuickSort(arr, low, j);
        if (i < high) QuickSort(arr, i, high);
    }
}