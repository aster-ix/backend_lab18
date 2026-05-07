using backend_lab18.Metrics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
namespace backend_lab18.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> Products = new()
        {
            new Product(1, "product 1", 73737, "Electronics"),
            new Product(2, "product 2", 123, "Furniture"),
            new Product (3, "product 3", 32432, "Electronics"),
        };

        private readonly AppMetrics _metrics;

        public ProductsController(AppMetrics metrics)
        {
            _metrics = metrics;
        }

        // GET /api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            var stopwatch = Stopwatch.StartNew();

            _metrics.IncrementRequestCount();
            var res = Ok(Products);
            stopwatch.Stop();
            _metrics.RecordDuration(stopwatch.Elapsed.TotalMilliseconds);
            return res;
        }

    
        // POST /api/products
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            var stopwatch = Stopwatch.StartNew();
            _metrics.IncrementRequestCount();
            var newProd =product with { Id = Products.Count + 1 };
            Products.Add(newProd);
            _metrics.SetProductCount(Products.Count);
            stopwatch.Stop();
            _metrics.RecordDuration(stopwatch.Elapsed.TotalMilliseconds);
            return Ok(newProd); 
        }

        // DELETE /api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var stopwatch = Stopwatch.StartNew();
            _metrics.IncrementRequestCount();

            var product = Products.FirstOrDefault(i => i.Id == id);

            if (product == null)
            {
                stopwatch.Stop();
                _metrics.RecordDuration(stopwatch.Elapsed.TotalMilliseconds);
                return NotFound(new { message = "товар с таким айди не найден" });
            }

            Products.Remove(product);
            _metrics.SetProductCount(Products.Count);

            stopwatch.Stop();
            _metrics.RecordDuration(stopwatch.Elapsed.TotalMilliseconds);

            return Ok(new { message = "товар удален" });
        }

        [HttpGet("error")]
        public IActionResult Error()
        {
            var stopwatch = Stopwatch.StartNew();
            _metrics.IncrementRequestCount();

            stopwatch.Stop();
            _metrics.RecordDuration(stopwatch.Elapsed.TotalMilliseconds);

            return StatusCode(500, new { message = "Симулированная ошибка" });
        }
    }
    public record Product(int Id, string Name, decimal Price, string Category);
}
