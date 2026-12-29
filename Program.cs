using SortingLib;

int[] numbers = [42, -5, 19, 0, 19, 7, -100, 3];
var gateway = LibraryGateway.Instance;

var context = gateway.CreateContext("bubble");
Console.WriteLine($"Bubble: {string.Join(", ", context.ExecuteSort(numbers))}");

context.SetStrategy(new QuickSortStrategy());
Console.WriteLine($"Quick:  {string.Join(", ", context.ExecuteSort(numbers))}");

context.SetStrategy(new MergeSortStrategy());
Console.WriteLine($"Merge:  {string.Join(", ", context.ExecuteSort(numbers))}");