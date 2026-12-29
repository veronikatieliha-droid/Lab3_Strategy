namespace SortingLib;

public sealed class LibraryGateway
{
    private static readonly Lazy<LibraryGateway> LazyInstance =
        new(() => new LibraryGateway());

    private readonly Dictionary<string, Func<ISortStrategy>> _strategies;

    private LibraryGateway()
    {
        _strategies = new Dictionary<string, Func<ISortStrategy>>(StringComparer.OrdinalIgnoreCase)
        {
            ["bubble"] = () => new BubbleSortStrategy(),
            ["quick"] = () => new QuickSortStrategy(),
            ["merge"] = () => new MergeSortStrategy()
        };
    }

    public static LibraryGateway Instance => LazyInstance.Value;

    public SortContext CreateContext(string strategyName)
    {
        if (!_strategies.TryGetValue(strategyName, out var factory))
            throw new ArgumentException($"Unknown strategy: {strategyName}", nameof(strategyName));

        return new SortContext(factory());
    }
}