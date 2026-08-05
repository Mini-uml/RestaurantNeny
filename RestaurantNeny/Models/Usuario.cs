using System.ComponentModel.DataAnnotations;

namespace RestaurantNeny.Models
{
    public class Usuario
    {
        public int Id { get; set; }


        [Required]
        public string NombreUsuario { get; set; } = string.Empty;


        [Required]
        public string Password { get; set; } = string.Empty;
    }
}