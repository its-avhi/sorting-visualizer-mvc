using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class BubbleSort : ISortingAlgorithm
    {
        public string Name => "BubbleSort";

        public List<SortStep> Sort(int[] arr)
        {
            var steps = new List<SortStep>();

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    steps.Add(new SortStep
                    {
                        Type = "compare",
                        I = j,
                        J = j + 1
                    });

                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);

                        steps.Add(new SortStep
                        {
                            Type = "swap",
                            I = j,
                            J = j + 1
                        });
                    }
                }
            }

            return steps;
        }
    }
}