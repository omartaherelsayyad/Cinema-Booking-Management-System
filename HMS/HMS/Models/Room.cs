using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        [Required]
        public string RoomNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoomType { get; set; }
        public Guest guest { get; set; }
    }
}
