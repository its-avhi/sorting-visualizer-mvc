using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class BubbleSort : ISortingAlgorithm
    {
        public string Name => "BubbleSort";

        public IEnumerable<SortStep> Sort(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                bool swapped = false;
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    yield return new SortStep
                    {
                        Type = SortOperation.Compare,
                        I = j,
                        J = j + 1
                    };

                    if (arr[j] > arr[j + 1])
                    {
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                        swapped = true;

                        yield return new SortStep
                        {
                            Type = SortOperation.Swap,
                            I = j,
                            J = j + 1
                        };
                    }
                }
                if (!swapped) break;
            }

        }
    }
}
