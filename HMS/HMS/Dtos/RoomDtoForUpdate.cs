using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class RoomDtoForUpdate
    {
        [Required]
        public string RoomNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoomType { get; set; }
    }
}
