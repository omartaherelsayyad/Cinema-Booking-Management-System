using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class AddAccountDto
    {
        [Required, MaxLength(20)]
        public string AccountNumber { get; set; }
        [Required]
        public int AccountBalance { get; set; }
        [Required]
        public int CustomerId { get; set; }

    }
}
