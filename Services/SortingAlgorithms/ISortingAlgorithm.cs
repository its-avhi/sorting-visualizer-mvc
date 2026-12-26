using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public interface ISortingAlgorithm
    {
        string Name { get; }

        IEnumerable<SortStep> Sort(int[] arr);
    }
}
