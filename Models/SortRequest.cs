namespace SortingVisualizerMVC.Models
{
    public class SortRequest
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Algorithm { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.MinLength(5, ErrorMessage = "The array must contain at least 5 numbers.")]
        [System.ComponentModel.DataAnnotations.MaxLength(100, ErrorMessage = "The array must contain no more than 100 numbers.")]
        public int[] Array { get; set; } = null!;
    }
}
