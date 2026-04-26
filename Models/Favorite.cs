using System.ComponentModel.DataAnnotations;

namespace NikiaWebApi.Models
{
    public class Favorite
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Fireworks { get; set; } = string.Empty;

        [Required]
        public string FavoriteBands { get; set; } = string.Empty;

        [Required]
        public string FavoriteNascarDrivers { get; set; } = string.Empty;

        [Required]
        public string FavoriteFootballTeam { get; set; } = string.Empty;

        [Required]
        public string FavoriteRollerCoasters { get; set; } = string.Empty;
    }
}
