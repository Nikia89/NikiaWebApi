using System.ComponentModel.DataAnnotations;

namespace NikiaWebApi.Models
{
    public class StudentInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string CollegeProgram { get; set; } = string.Empty;

        [Required]
        public string YearInProgram { get; set; } = string.Empty;

        [Required]
        public string FavoriteMajorCourse { get; set; } = string.Empty;

        [Required]
        public string FavoriteElectiveCourse { get; set; } = string.Empty;
    }
}
