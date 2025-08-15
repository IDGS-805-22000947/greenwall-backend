namespace GreenWall.Api.DTOs
{
    public class ResultadoCotizacionDto
    {
        public string NombreProducto { get; set; }
        public decimal MetrosCuadrados { get; set; }
        public decimal CostoTotal { get; set; }
        public string Detalles { get; set; }
    }
}
