namespace GreenWall.Api.Entidades
{
    public class Material
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Unidad { get; set; }
        public bool IsActivo { get; set; } = true;

    }
}