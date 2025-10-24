using SalesAnalysisAPI.Models;

namespace SalesAnalysisAPI.Repositories
{
    public interface ISalesAnalysisRepository
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<List<Product>> GetAllActiveProductsAsync();
    }
}
