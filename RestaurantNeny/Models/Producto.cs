using System.ComponentModel.DataAnnotations;

namespace RestaurantNeny.Models
{
    public class Producto
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;


        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(200)]
        public string Descripcion { get; set; } = string.Empty;


        [Required(ErrorMessage = "La categoría es obligatoria")]
        public string Categoria { get; set; } = string.Empty;


        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(1, 10000, ErrorMessage = "El precio debe estar entre 1 y 10000")]
        public decimal Precio { get; set; }


        public bool Disponible { get; set; }
    }
}
