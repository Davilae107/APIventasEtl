namespace SalesAnalysisAPI.Models
{
    public class Product
    {
        public string Codigo_Producto { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Subcategoria { get; set; } = string.Empty;
        public decimal Precio_Base { get; set; }
        public string Unidad_Medida { get; set; } = string.Empty;
        public int Stock_Disponible { get; set; }
        public bool Estado { get; set; }
    }
}
