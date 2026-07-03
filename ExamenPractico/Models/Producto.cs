using System.Text.Json.Serialization;

namespace ExamenPractico.Models
{
    public class Producto
    {
        public Guid ProductoId { get; set; }
        public string? Nombre { get; set; }

        public string? Descripcion { get; set; }

        public double Precio { get; set; }

        public string? Imagen { get; set; }

        public Guid CategoriaId { get; set; }

        [JsonIgnore]
        public Categoria Categoria { get; set; }

    }
}
