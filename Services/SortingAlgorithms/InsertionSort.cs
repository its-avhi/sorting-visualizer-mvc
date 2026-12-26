using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class InsertionSort : ISortingAlgorithm
    {
        public string Name => "InsertionSort";

        public IEnumerable<SortStep> Sort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 1; i < n; i++)
            {
                int j = i;

                while (j > 0)
                {
                    yield return new SortStep
                    {
                        Type = SortOperation.Compare,
                        I = j,
                        J = j - 1
                    };

                    if (arr[j] < arr[j - 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j - 1];
                        arr[j - 1] = temp;

                        yield return new SortStep
                        {
                            Type = SortOperation.Swap,
                            I = j,
                            J = j - 1
                        };

                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
            }

        }
    }
}
