using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class MovieDto
    {
        [Required, MaxLength(150)]
        public string MovieTitle { get; set; }
        [Required]
        public int MovieDuration { get; set; }
    }
}
