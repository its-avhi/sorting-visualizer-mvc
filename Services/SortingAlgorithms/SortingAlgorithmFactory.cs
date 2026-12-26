namespace SortingVisualizerMVC.Services.SortingAlgorithms
{
    public class SortingAlgorithmFactory
    {
        private readonly Dictionary<string, ISortingAlgorithm> _algorithms;

        public SortingAlgorithmFactory(IEnumerable<ISortingAlgorithm> algorithms)
        {
            _algorithms = algorithms.ToDictionary(a => a.Name, a => a);
        }

        public ISortingAlgorithm? GetAlgorithm(string name)
        {
            return _algorithms.TryGetValue(name, out var algo) ? algo : null;
        }
    }
}
