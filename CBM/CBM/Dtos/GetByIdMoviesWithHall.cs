using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class GetByIdMoviesWithHall
    {
        [Required, MaxLength(150)]
        public string MovieTitle { get; set; }
        [Required]
        public int MovieDuration { get; set; }
        public HallDto hallDto { get; set; }
    }
}
