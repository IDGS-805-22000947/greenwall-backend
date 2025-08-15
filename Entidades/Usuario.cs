using Microsoft.AspNetCore.Identity;

namespace GreenWall.Api.Entidades
{
    // Heredamos de IdentityUser para tener toda la funcionalidad de autenticación
    public class Usuario : IdentityUser
    {
        public string NombreCompleto { get; set; }
    }
}