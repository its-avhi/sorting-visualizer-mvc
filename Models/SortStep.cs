namespace SortingVisualizerMVC.Models
{
    // Each step tells frontend what animation to perform
    public class SortStep
    {
        public string Type { get; set; }

        public int I { get; set; }

        public int J { get; set; }

        public int Value { get; set; }
    }
}