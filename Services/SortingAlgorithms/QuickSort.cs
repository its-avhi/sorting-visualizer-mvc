using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class QuickSort : ISortingAlgorithm
    {
        public string Name => "QuickSort";

        public List<SortStep> Sort(int[] arr)
        {
            var steps = new List<SortStep>();

            Quick_Sort(arr, 0, arr.Length - 1, steps);

            return steps;
        }

        private void Quick_Sort(int[] arr, int low, int high, List<SortStep> steps)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high, steps);

                Quick_Sort(arr, low, pi - 1, steps);
                Quick_Sort(arr, pi + 1, high, steps);
            }
        }

        private int Partition(int[] arr, int low, int high, List<SortStep> steps)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                steps.Add(new SortStep
                {
                    Type = "compare",
                    I = j,
                    J = high
                });

                if (arr[j] < pivot)
                {
                    i++;

                    (arr[i], arr[j]) = (arr[j], arr[i]);

                    steps.Add(new SortStep
                    {
                        Type = "swap",
                        I = i,
                        J = j
                    });
                }
            }

            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);

            steps.Add(new SortStep
            {
                Type = "swap",
                I = i + 1,
                J = high
            });

            return i + 1;
        }
    }
}