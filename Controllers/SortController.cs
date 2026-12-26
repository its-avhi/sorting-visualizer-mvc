using Microsoft.AspNetCore.Mvc;
using SortingVisualizerMVC.Models;
using SortingVisualizerMVC.Services.SortingAlgorithms;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace SortingVisualizerMVC.Controllers
{
    [ApiController]
    [Route("api/sort")]
    public class SortController : Controller
    {
        private readonly SortingAlgorithmFactory _factory;
        private readonly JsonSerializerOptions _jsonOptions;

        public SortController(SortingAlgorithmFactory factory, IOptions<JsonOptions> jsonOptions)
        {
            _factory = factory;
            _jsonOptions = jsonOptions.Value.JsonSerializerOptions;
        }

        [HttpPost]
        [RequestSizeLimit(16384)]
        public async Task<IActionResult> Sort([FromBody] SortRequest request)
        {
            var algorithm = _factory.GetAlgorithm(request.Algorithm);

            if (algorithm == null)
                return BadRequest("Invalid algorithm");

            Response.ContentType = "application/x-ndjson; charset=utf-8";
            var cancellationToken = HttpContext.RequestAborted;
            int count = 0;
            foreach (var step in algorithm.Sort((int[])request.Array.Clone()))
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Response.WriteAsync(JsonSerializer.Serialize(step, _jsonOptions) + "\n", cancellationToken);
                if (++count == 1 || count % 32 == 0)
                    await Response.Body.FlushAsync(cancellationToken);
            }

            await Response.WriteAsync("{\"complete\":true}\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
            return new EmptyResult();
        }
    }
}
