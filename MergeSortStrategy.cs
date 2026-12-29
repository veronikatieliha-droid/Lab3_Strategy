namespace SortingLib;

public sealed class MergeSortStrategy : ISortStrategy
{
    public string Name => "Merge Sort";

    public int[] Sort(ReadOnlySpan<int> source)
    {
        var result = source.ToArray();
        if (result.Length > 1)
            MergeSort(result, 0, result.Length - 1);
        return result;
    }

    private static void MergeSort(int[] arr, int left, int right)
    {
        if (left >= right) return;
        int mid = left + (right - left) / 2;
        MergeSort(arr, left, mid);
        MergeSort(arr, mid + 1, right);
        Merge(arr, left, mid, right);
    }

    private static void Merge(int[] arr, int left, int mid, int right)
    {
        int n1 = mid - left + 1;
        int n2 = right - mid;
        int[] lArr = new int[n1];
        int[] rArr = new int[n2];

        Array.Copy(arr, left, lArr, 0, n1);
        Array.Copy(arr, mid + 1, rArr, 0, n2);

        int i = 0, j = 0, k = left;
        while (i < n1 && j < n2)
            arr[k++] = lArr[i] <= rArr[j] ? lArr[i++] : rArr[j++];

        while (i < n1) arr[k++] = lArr[i++];
        while (j < n2) arr[k++] = rArr[j++];
    }
}