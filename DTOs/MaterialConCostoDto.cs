namespace GreenWall.Api.DTOs
{
    public class MaterialConCostoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public int StockActual { get; set; }
        public decimal CostoPromedio { get; set; }
    }
}