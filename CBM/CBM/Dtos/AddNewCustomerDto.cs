using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class AddNewCustomerDto
    {
        [Required, MaxLength(100)]
        public string CustomerName { get; set; }
        [Required, EmailAddress]
        public string CustomerEmail { get; set; }
        public int? MovieId { get; set; }
        public string? TicketSeatNumber { get; set; }
    }
}
