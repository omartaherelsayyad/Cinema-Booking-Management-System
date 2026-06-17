using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class AddNewHallDto
    {
        [Required, MaxLength(50)]
        public string HallName { get; set; }
        [Required]
        public int HallCapacity { get; set; }
    }
}
