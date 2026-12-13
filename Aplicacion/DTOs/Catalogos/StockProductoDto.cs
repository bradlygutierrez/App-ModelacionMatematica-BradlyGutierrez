
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class StockProductoDto
    {
        [Required]
        [StringLength(26)]
        public string IdStockProducto { get; set; } = string.Empty;

        [Required]
        [StringLength(6)]
        public string CodProducto { get; set; } = string.Empty;

        public string? NombreProducto { get; set; }

        [Required]
        [StringLength(12)]
        public string CodEstante { get; set; } = string.Empty;

        public string? NombreEstante { get; set; }

        [Range(1, int.MaxValue)]
        public int CodProyecto { get; set; }

        public string? NombreProyecto { get; set; }

        [Range(1, int.MaxValue)]
        public int CodFuente { get; set; }

        public string? NombreFuente { get; set; }

        [Range(0, int.MaxValue)]
        public int StockInicial { get; set; }

        [Range(0, int.MaxValue)]
        public int StockActual { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal CostoPromedio { get; set; }
    }

}
