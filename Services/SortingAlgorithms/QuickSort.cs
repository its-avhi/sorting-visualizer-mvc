using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class QuickSort : ISortingAlgorithm
    {
        public string Name => "QuickSort";

        public IEnumerable<SortStep> Sort(int[] arr) => SortRange(arr, 0, arr.Length - 1);

        private IEnumerable<SortStep> SortRange(int[] arr, int low, int high)
        {
            if (low >= high) yield break;
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                yield return new SortStep
                {
                    Type = SortOperation.Compare,
                    I = j,
                    J = high
                };

                if (arr[j] < pivot)
                {
                    i++;

                    (arr[i], arr[j]) = (arr[j], arr[i]);

                    yield return new SortStep
                    {
                        Type = SortOperation.Swap,
                        I = i,
                        J = j
                    };
                }
            }

            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);

            yield return new SortStep
            {
                Type = SortOperation.Swap,
                I = i + 1,
                J = high
            };

            int pivotIndex = i + 1;
            foreach (var step in SortRange(arr, low, pivotIndex - 1)) yield return step;
            foreach (var step in SortRange(arr, pivotIndex + 1, high)) yield return step;
        }
    }
}
