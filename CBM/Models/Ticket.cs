using System.ComponentModel.DataAnnotations;

namespace CBM.Models
{
    public class Ticket
    {
        public int TicketId { get; set; }
        [Required]
        public string TicketSeatNumber { get; set; }
        [Required]
        public Decimal TicketPrice { get; set; }
        [Required]
        public DateTime TicketShowtime { get; set; }
        public Customer customer { get; set; }
    }
}
