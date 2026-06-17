using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class AddCustomerDto
    {
        [Required]
        public string CustomerName { get; set; }
        [Required, EmailAddress]
        public string CustomerEmail { get; set; }
        [MaxLength(15)]
        public string? CustomerPhone { get; set; }
        public int BankCardId { get; set; }
    }
}
