namespace SortingLib;

public sealed class SortContext
{
    private ISortStrategy _strategy;

    public SortContext(ISortStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void SetStrategy(ISortStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public int[] ExecuteSort(IEnumerable<int> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var array = data.ToArray();
        return _strategy.Sort(array);
    }
}