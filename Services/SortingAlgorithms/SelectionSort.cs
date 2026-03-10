using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class SelectionSort : ISortingAlgorithm
    {
        public string Name => "SelectionSort";

        public List<SortStep> Sort(int[] arr)
        {
            var steps = new List<SortStep>();
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;

                for (int j = i + 1; j < n; j++)
                {
                    steps.Add(new SortStep
                    {
                        Type = "compare",
                        I = minIdx,
                        J = j
                    });

                    if (arr[j] < arr[minIdx])
                        minIdx = j;
                }

                if (minIdx != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIdx];
                    arr[minIdx] = temp;

                    steps.Add(new SortStep
                    {
                        Type = "swap",
                        I = i,
                        J = minIdx
                    });
                }
            }

            return steps;
        }
    }
}