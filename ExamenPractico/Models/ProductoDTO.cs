namespace ExamenPractico.Models
{
    public class ProductoDTO
    {
        public Guid ProductoId { get; set; }

        public string? Nombre { get; set; }

        public string? Descripcion { get; set; }

        public double Precio { get; set; }

        public string? Imagen { get; set; }

        public Guid CategoriaId { get; set; }

        public string? Categoria { get; set; }
    }
}
