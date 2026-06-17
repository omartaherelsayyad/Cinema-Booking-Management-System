using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class TicketDto
    {
        [Required]
        public string TicketSeatNumber { get; set; }
       
    }
}
