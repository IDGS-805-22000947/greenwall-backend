using GreenWall.Api.DTOs;
using System.Threading.Tasks;

namespace GreenWall.Api.Servicios
{
    public interface ICotizacionService
    {
        // ✨ --- CONTRATO ACTUALIZADO --- ✨
        // Estos son los dos únicos métodos que el servicio debe prometer implementar.
        Task<ResultadoCotizacionDto> PrevisualizarCotizacion(CotizacionPeticionDto peticion);
        Task ConfirmarCotizacion(CotizacionPeticionDto peticion, string usuarioId);
    }
}