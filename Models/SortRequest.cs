namespace SortingVisualizerMVC.Models
{
    // This model represents the data sent from frontend to backend
    public class SortRequest
    {
        public string Algorithm { get; set; }

        public int[] Array { get; set; }
    }
}