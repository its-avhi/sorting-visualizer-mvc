using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class MergeSort : ISortingAlgorithm
    {
        public string Name => "MergeSort";

        public IEnumerable<SortStep> Sort(int[] arr) => SortRange(arr, 0, arr.Length - 1);

        private IEnumerable<SortStep> SortRange(int[] arr, int left, int right)
        {
            if (left >= right) yield break;

            int mid = (left + right) / 2;

            foreach (var step in SortRange(arr, left, mid)) yield return step;
            foreach (var step in SortRange(arr, mid + 1, right)) yield return step;
            foreach (var step in Merge(arr, left, mid, right)) yield return step;
        }

        private IEnumerable<SortStep> Merge(int[] arr, int left, int mid, int right)
        {
            int[] temp = new int[right - left + 1];

            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                yield return new SortStep
                {
                    Type = SortOperation.Compare,
                    I = i,
                    J = j
                };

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

                yield return new SortStep
                {
                    Type = SortOperation.Overwrite,
                    I = left + t,
                    Value = temp[t]
                };
            }
        }
    }
}
