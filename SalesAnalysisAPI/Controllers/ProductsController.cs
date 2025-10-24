using Microsoft.AspNetCore.Mvc;
using SalesAnalysisAPI.Models;
using SalesAnalysisAPI.Repositories;

namespace SalesAnalysisAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ISalesAnalysisRepository _repository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ISalesAnalysisRepository repository, ILogger<ProductsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene la lista de productos activos
        /// </summary>
        /// <returns>Lista de productos activos en formato JSON</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Product>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                _logger.LogInformation("GET /api/products - Retrieving all active products");
                
                var products = await _repository.GetAllActiveProductsAsync();

                if (products == null || products.Count == 0)
                {
                    _logger.LogWarning("No active products found in database");
                    return Ok(new List<Product>());
                }

                _logger.LogInformation($"Successfully returned {products.Count} active products");
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving products");
                return StatusCode(500, new { 
                    message = "An error occurred while retrieving products", 
                    error = ex.Message 
                });
            }
        }
    }
}
