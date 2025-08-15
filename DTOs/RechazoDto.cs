using System.ComponentModel.DataAnnotations;

namespace GreenWall.Api.DTOs
{
    /// <summary>
    /// DTO para recibir el motivo del rechazo de una cotización.
    /// </summary>
    public class RechazoDto
    {
        [Required(ErrorMessage = "El motivo del rechazo es obligatorio.")]
        public string Motivo { get; set; }
    }
}