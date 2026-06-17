using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class AccountDto
    {
        [Required, MaxLength(20)]
        public string AccountNumber { get; set; }
        [Required]
        public int AccountBalance { get; set; }
       
    }
}
