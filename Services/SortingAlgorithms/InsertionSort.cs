using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class InsertionSort : ISortingAlgorithm
    {
        public string Name => "InsertionSort";

        public List<SortStep> Sort(int[] arr)
        {
            var steps = new List<SortStep>();
            int n = arr.Length;

            for (int i = 1; i < n; i++)
            {
                int j = i;

                while (j > 0)
                {
                    steps.Add(new SortStep
                    {
                        Type = "compare",
                        I = j,
                        J = j - 1
                    });

                    if (arr[j] < arr[j - 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j - 1];
                        arr[j - 1] = temp;

                        steps.Add(new SortStep
                        {
                            Type = "swap",
                            I = j,
                            J = j - 1
                        });

                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            return steps;
        }
    }
}