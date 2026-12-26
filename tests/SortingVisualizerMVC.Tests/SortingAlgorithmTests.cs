using SortingVisualizerMVC.Models;
using SortingVisualizerMVC.Services.SortingAlgorithms;

namespace SortingVisualizerMVC.Tests;

public class SortingAlgorithmTests
{
    [Fact]
    public void BubbleSortStopsAfterOnePassWhenAlreadySorted()
    {
        int[] input = [1, 2, 3, 4, 5];

        var steps = new BubbleSort().Sort(input).ToList();

        Assert.Equal(4, steps.Count);
        Assert.All(steps, step => Assert.Equal(SortOperation.Compare, step.Type));
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, input);
    }

    [Theory]
    [InlineData("BubbleSort")]
    [InlineData("InsertionSort")]
    [InlineData("MergeSort")]
    [InlineData("QuickSort")]
    [InlineData("SelectionSort")]
    public void SortsUnsortedNumbers(string name)
    {
        CheckSort(name, [5, 2, 4, 1, 3], [1, 2, 3, 4, 5]);
    }

    [Theory]
    [InlineData("BubbleSort")]
    [InlineData("InsertionSort")]
    [InlineData("MergeSort")]
    [InlineData("QuickSort")]
    [InlineData("SelectionSort")]
    public void SortsNumbersWithDuplicates(string name)
    {
        CheckSort(name, [4, 2, 4, 1, 2], [1, 2, 2, 4, 4]);
    }

    private static void CheckSort(string name, int[] input, int[] expected)
    {
        ISortingAlgorithm algorithm = name switch
        {
            "BubbleSort" => new BubbleSort(),
            "InsertionSort" => new InsertionSort(),
            "MergeSort" => new MergeSort(),
            "QuickSort" => new QuickSort(),
            "SelectionSort" => new SelectionSort(),
            _ => throw new ArgumentException("Unknown algorithm", nameof(name))
        };

        var visualized = (int[])input.Clone();
        foreach (var step in algorithm.Sort(input))
        {
            if (step.Type == SortOperation.Swap)
                (visualized[step.I], visualized[step.J]) = (visualized[step.J], visualized[step.I]);
            else if (step.Type == SortOperation.Overwrite)
                visualized[step.I] = step.Value;
        }

        Assert.Equal(expected, input);
        Assert.Equal(expected, visualized);
    }
}
