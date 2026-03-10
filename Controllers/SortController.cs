using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SortingVisualizerMVC.Models;
using SortingVisualizerMVC.Services.SortingAlgorithms;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SortingVisualizerMVC.Controllers
{
    [ApiController]
    [Route("api/sort")]
    public class SortController : Controller
    {
        private readonly SortingAlgorithmFactory _factory;
        private readonly IMemoryCache _cache;

        public SortController(
            SortingAlgorithmFactory factory,
            IMemoryCache cache)
        {
            _factory = factory;
            _cache = cache;
        }

        [HttpPost]
        public IActionResult Sort([FromBody] SortRequest request)
        {
            string cacheKey =
                request.Algorithm +
                "-" +
                string.Join(",", request.Array);

            if (_cache.TryGetValue(cacheKey, out List<SortStep> cachedSteps))
            {
                return Json(cachedSteps);
            }

            var algorithm = _factory.GetAlgorithm(request.Algorithm);

            if (algorithm == null)
                return BadRequest("Invalid algorithm");

            var steps = algorithm.Sort((int[])request.Array.Clone());

            _cache.Set(
                cacheKey,
                steps,
                TimeSpan.FromMinutes(10)
            );

            return Json(steps);
        }
    }
}