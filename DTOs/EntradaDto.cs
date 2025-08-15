using System.ComponentModel.DataAnnotations;

namespace GreenWall.Api.DTOs
{
    /// <summary>
    /// DTO para recibir los datos de una nueva entrada de inventario.
    /// </summary>
    public class EntradaDto
    {
        [Required]
        public int MaterialId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El costo unitario debe ser mayor a 0.")]
        public decimal CostoUnitario { get; set; }
    }
}