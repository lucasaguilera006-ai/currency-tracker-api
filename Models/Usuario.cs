using System.ComponentModel.DataAnnotations;

namespace CurrencyTrackerAPI.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}