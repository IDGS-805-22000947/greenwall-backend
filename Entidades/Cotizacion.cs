using System;
using System.ComponentModel.DataAnnotations;

namespace GreenWall.Api.Entidades
{
    public class Cotizacion
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        // CAMBIO CLAVE: Se añade la propiedad para guardar el producto que se cotizó.
        public int ProductoId { get; set; }
        public virtual Producto Producto { get; set; }

        public decimal MetrosCuadrados { get; set; }
        public decimal CostoTotal { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Estatus { get; set; }
        public string? MotivoRechazo { get; set; }
    }
}