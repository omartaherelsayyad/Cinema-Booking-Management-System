using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class Guest
    {
        public int GuestId { get; set; }

        [Required]
        [MaxLength(100)]
        public string GuestName { get; set; }

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; }
        public List<Staff> Staffs { get; set; }= new List<Staff>();
        public int RoomId { get; set; }
        public Room room { get; set; }
    }
}
