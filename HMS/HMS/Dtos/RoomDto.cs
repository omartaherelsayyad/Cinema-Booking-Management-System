using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class RoomDto
    {
        
        public string RoomNumber { get; set; }

        
        [MaxLength(50)]
        public string RoomType { get; set; }
    }
}
