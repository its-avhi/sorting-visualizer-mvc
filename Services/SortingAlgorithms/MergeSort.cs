using SortingVisualizerMVC.Models;
using System.Collections.Generic;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class MergeSort : ISortingAlgorithm
    {
        public string Name => "MergeSort";

        public List<SortStep> Sort(int[] arr)
        {
            var steps = new List<SortStep>();

            Merge_Sort(arr, 0, arr.Length - 1, steps);

            return steps;
        }

        private void Merge_Sort(int[] arr, int left, int right, List<SortStep> steps)
        {
            if (left >= right) return;

            int mid = (left + right) / 2;

            Merge_Sort(arr, left, mid, steps);
            Merge_Sort(arr, mid + 1, right, steps);

            Merge(arr, left, mid, right, steps);
        }

        private void Merge(int[] arr, int left, int mid, int right, List<SortStep> steps)
        {
            int[] temp = new int[right - left + 1];

            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                steps.Add(new SortStep
                {
                    Type = "compare",
                    I = i,
                    J = j
                });

                if (arr[i] <= arr[j])
                    temp[k++] = arr[i++];
                else
                    temp[k++] = arr[j++];
            }

            while (i <= mid)
                temp[k++] = arr[i++];

            while (j <= right)
                temp[k++] = arr[j++];

            for (int t = 0; t < temp.Length; t++)
            {
                arr[left + t] = temp[t];

                steps.Add(new SortStep
                {
                    Type = "overwrite",
                    I = left + t,
                    Value = temp[t]
                });
            }
        }
    }
}