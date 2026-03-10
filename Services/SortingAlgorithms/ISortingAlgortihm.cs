// for algorithms to behave like a plug-in strategy
using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public interface ISortingAlgorithm
    {
        string Name { get; }

        List<SortStep> Sort(int[] arr);
    }
}