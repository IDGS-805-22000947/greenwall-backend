namespace GreenWall.Api.Entidades
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // Ej: "Muro Verde Básico"
        public string Descripcion { get; set; }
        // Relación muchos a muchos con Materiales
        public virtual ICollection<ProductoMaterial> ProductoMateriales { get; set; }
    }
}