using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class GetAllGuestsDto
    {
        [Required]
        [MaxLength(100)]
        public string GuestName { get; set; }

        [Required]
        [EmailAddress]
        public string GuestEmail { get; set; }
        public List<StaffDto> staffDtos {  get; set; }=new List<StaffDto>();
        public RoomDto roomDto { get; set; }
    }
}
