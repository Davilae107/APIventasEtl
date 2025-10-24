using Microsoft.AspNetCore.Mvc;
using SalesAnalysisAPI.Models;
using SalesAnalysisAPI.Repositories;

namespace SalesAnalysisAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ISalesAnalysisRepository _repository;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(ISalesAnalysisRepository repository, ILogger<CustomersController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene la lista completa de clientes
        /// </summary>
        /// <returns>Lista de clientes en formato JSON</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Customer>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllCustomers()
        {
            try
            {
                _logger.LogInformation("GET /api/customers - Retrieving all customers");
                
                var customers = await _repository.GetAllCustomersAsync();

                if (customers == null || customers.Count == 0)
                {
                    _logger.LogWarning("No customers found in database");
                    return Ok(new List<Customer>());
                }

                _logger.LogInformation($"Successfully returned {customers.Count} customers");
                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving customers");
                return StatusCode(500, new { 
                    message = "An error occurred while retrieving customers", 
                    error = ex.Message 
                });
            }
        }
    }
}
