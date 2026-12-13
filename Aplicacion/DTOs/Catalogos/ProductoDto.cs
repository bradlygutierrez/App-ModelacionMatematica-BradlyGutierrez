namespace Aplicacion.DTOs.Catalogos
{
    public class ProductoDto
    {
        public string CodProducto { get; set; } = null!;
        public string DescripcionProd { get; set; } = null!;
        public int CodUm { get; set; }
        public String DescripcionUm { get; set; }
        public int StockMin { get; set; }
        public int StockMax { get; set; }
        public int CodReglon { get; set; }
        public String NombreRenglon { get; set; }
        public int? Estado { get; set; }
        public string UsuarioReg { get; set; } = null!;
        public DateTime FecchaReg { get; set; }
        public string? UsuarioMod { get; set; }
        public DateTime? FecchaMod { get; set; }
    }
}
