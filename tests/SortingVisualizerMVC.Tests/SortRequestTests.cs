using System.ComponentModel.DataAnnotations;
using SortingVisualizerMVC.Models;

namespace SortingVisualizerMVC.Tests;

public class SortRequestTests
{
    [Theory]
    [InlineData(4, false)]
    [InlineData(5, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void ValidatesArrayLength(int length, bool expected)
    {
        var request = new SortRequest { Algorithm = "BubbleSort", Array = new int[length] };

        var valid = Validator.TryValidateObject(request, new ValidationContext(request), null, true);

        Assert.Equal(expected, valid);
    }

    [Fact]
    public void RequiresAlgorithmAndArray()
    {
        var request = new SortRequest();
        var errors = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(request, new ValidationContext(request), errors, true);

        Assert.False(valid);
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SortRequest.Algorithm)));
        Assert.Contains(errors, error => error.MemberNames.Contains(nameof(SortRequest.Array)));
    }
}
