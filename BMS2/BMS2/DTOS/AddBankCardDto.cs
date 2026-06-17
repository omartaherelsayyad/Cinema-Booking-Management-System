using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class AddBankCardDto
    {
        [Required, MaxLength(16)]
        public string BankCardNumber { get; set; }
        [Required]
        public DateTime BankCardExpiryDate { get; set; }
    }
}
