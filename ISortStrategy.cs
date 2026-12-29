namespace SortingLib;

public interface ISortStrategy
{
    string Name { get; }
    int[] Sort(ReadOnlySpan<int> source);
}