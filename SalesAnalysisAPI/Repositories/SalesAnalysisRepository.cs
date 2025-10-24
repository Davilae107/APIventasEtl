using Microsoft.Data.SqlClient;
using SalesAnalysisAPI.Models;

namespace SalesAnalysisAPI.Repositories
{
    public class SalesAnalysisRepository : ISalesAnalysisRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<SalesAnalysisRepository> _logger;

        public SalesAnalysisRepository(IConfiguration configuration, ILogger<SalesAnalysisRepository> logger)
        {
            _connectionString = configuration.GetConnectionString("SalesAnalysisDB") 
                ?? throw new ArgumentNullException(nameof(configuration), "Connection string 'SalesAnalysisDB' not found.");
            _logger = logger;
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"SELECT Codigo_Cliente, Nombre, Apellido, Email, Telefono, 
                                     Direccion, Ciudad, Pais 
                              FROM Customers";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var customers = new List<Customer>();
                
                // Pre-obtener los índices de las columnas (más rápido que buscar por nombre en cada fila)
                var codigoIdx = reader.GetOrdinal("Codigo_Cliente");
                var nombreIdx = reader.GetOrdinal("Nombre");
                var apellidoIdx = reader.GetOrdinal("Apellido");
                var emailIdx = reader.GetOrdinal("Email");
                var telefonoIdx = reader.GetOrdinal("Telefono");
                var direccionIdx = reader.GetOrdinal("Direccion");
                var ciudadIdx = reader.GetOrdinal("Ciudad");
                var paisIdx = reader.GetOrdinal("Pais");

                while (await reader.ReadAsync())
                {
                    customers.Add(new Customer
                    {
                        Codigo_Cliente = reader.IsDBNull(codigoIdx) ? string.Empty : reader.GetString(codigoIdx),
                        Nombre = reader.IsDBNull(nombreIdx) ? string.Empty : reader.GetString(nombreIdx),
                        Apellido = reader.IsDBNull(apellidoIdx) ? string.Empty : reader.GetString(apellidoIdx),
                        Email = reader.IsDBNull(emailIdx) ? string.Empty : reader.GetString(emailIdx),
                        Telefono = reader.IsDBNull(telefonoIdx) ? string.Empty : reader.GetString(telefonoIdx),
                        Direccion = reader.IsDBNull(direccionIdx) ? string.Empty : reader.GetString(direccionIdx),
                        Ciudad = reader.IsDBNull(ciudadIdx) ? string.Empty : reader.GetString(ciudadIdx),
                        Pais = reader.IsDBNull(paisIdx) ? string.Empty : reader.GetString(paisIdx)
                    });
                }

                _logger.LogInformation($"Successfully retrieved {customers.Count} customers from database.");
                return customers;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error occurred while retrieving customers.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving customers.");
                throw;
            }
        }

        public async Task<List<Product>> GetAllActiveProductsAsync()
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var query = @"SELECT Codigo_Producto, Nombre, Descripcion, Categoria, 
                                     Subcategoria, Precio_Base, Unidad_Medida, 
                                     Stock_Disponible, Estado 
                              FROM Products 
                              WHERE Estado = 1 OR Estado = 'true'";

                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                var products = new List<Product>();
                
                // Pre-obtener los índices de las columnas (más rápido que buscar por nombre en cada fila)
                var codigoIdx = reader.GetOrdinal("Codigo_Producto");
                var nombreIdx = reader.GetOrdinal("Nombre");
                var descripcionIdx = reader.GetOrdinal("Descripcion");
                var categoriaIdx = reader.GetOrdinal("Categoria");
                var subcategoriaIdx = reader.GetOrdinal("Subcategoria");
                var precioIdx = reader.GetOrdinal("Precio_Base");
                var unidadIdx = reader.GetOrdinal("Unidad_Medida");
                var stockIdx = reader.GetOrdinal("Stock_Disponible");
                var estadoIdx = reader.GetOrdinal("Estado");

                while (await reader.ReadAsync())
                {
                    products.Add(new Product
                    {
                        Codigo_Producto = reader.IsDBNull(codigoIdx) ? string.Empty : reader.GetString(codigoIdx),
                        Nombre = reader.IsDBNull(nombreIdx) ? string.Empty : reader.GetString(nombreIdx),
                        Descripcion = reader.IsDBNull(descripcionIdx) ? string.Empty : reader.GetString(descripcionIdx),
                        Categoria = reader.IsDBNull(categoriaIdx) ? string.Empty : reader.GetString(categoriaIdx),
                        Subcategoria = reader.IsDBNull(subcategoriaIdx) ? string.Empty : reader.GetString(subcategoriaIdx),
                        Precio_Base = reader.IsDBNull(precioIdx) ? 0 : reader.GetDecimal(precioIdx),
                        Unidad_Medida = reader.IsDBNull(unidadIdx) ? string.Empty : reader.GetString(unidadIdx),
                        Stock_Disponible = reader.IsDBNull(stockIdx) ? 0 : reader.GetInt32(stockIdx),
                        Estado = reader.IsDBNull(estadoIdx) ? false : reader.GetBoolean(estadoIdx)
                    });
                }

                _logger.LogInformation($"Successfully retrieved {products.Count} active products from database.");
                return products;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error occurred while retrieving products.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving products.");
                throw;
            }
        }
    }
}
