using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class AddNewGuestDto
    {
        [Required]
        [MaxLength(100)]
        public string GuestName { get; set; }

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; }
        public int StaffId { get; set; }
        public RoomDto? roomDto { get; set; }
    }
}
