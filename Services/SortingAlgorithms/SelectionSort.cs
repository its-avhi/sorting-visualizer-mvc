using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class SelectionSort : ISortingAlgorithm
    {
        public string Name => "SelectionSort";

        public IEnumerable<SortStep> Sort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;

                for (int j = i + 1; j < n; j++)
                {
                    yield return new SortStep
                    {
                        Type = SortOperation.Compare,
                        I = minIdx,
                        J = j
                    };

                    if (arr[j] < arr[minIdx])
                        minIdx = j;
                }

                if (minIdx != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIdx];
                    arr[minIdx] = temp;

                    yield return new SortStep
                    {
                        Type = SortOperation.Swap,
                        I = i,
                        J = minIdx
                    };
                }
            }

        }
    }
}
