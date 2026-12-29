using SortingLib;
using Xunit;

namespace SortingLib.Tests;

public class SortContextTests
{
    public static IEnumerable<object[]> Strategies =>
    [
        [new BubbleSortStrategy()],
        [new QuickSortStrategy()],
        [new MergeSortStrategy()]
    ];

    [Theory]
    [MemberData(nameof(Strategies))]
    public void ExecuteSort_UnsortedArray_ReturnsSortedAscending(ISortStrategy strategy)
    {
        var context = new SortContext(strategy);
        int[] input = [5, 1, 4, 2, 8, -3, 2];

        var result = context.ExecuteSort(input);

        Assert.Equal([-3, 1, 2, 2, 4, 5, 8], result);
        Assert.Equal([5, 1, 4, 2, 8, -3, 2], input);
    }

    [Theory]
    [MemberData(nameof(Strategies))]
    public void ExecuteSort_EmptyAndSingleElement_HandledCorrectly(ISortStrategy strategy)
    {
        var context = new SortContext(strategy);

        Assert.Empty(context.ExecuteSort([]));
        Assert.Equal([7], context.ExecuteSort([7]));
    }

    [Fact]
    public void LibraryGateway_ReturnsSameSingletonInstance()
    {
        var a = LibraryGateway.Instance;
        var b = LibraryGateway.Instance;

        Assert.Same(a, b);
    }

    [Fact]
    public void LibraryGateway_UnknownStrategy_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => LibraryGateway.Instance.CreateContext("unknown"));
    }
}
