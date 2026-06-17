using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class AddNewMovieDto
    {
        [Required, MaxLength(150)]
        public string MovieTitle { get; set; }
        [Required]
        public int MovieDuration { get; set; }
        public int HallId { get; set; }
    }
}
