using System.ComponentModel.DataAnnotations.Schema;

namespace GreenWall.Api.Entidades
{
    public class ProductoMaterial
    {
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }
        public int MaterialId { get; set; }
        public Material Material { get; set; }
        // Cantidad de este material necesaria para 1m² del producto
        [Column(TypeName = "decimal(18,2)")]
        public decimal CantidadPorM2 { get; set; }
    }
}