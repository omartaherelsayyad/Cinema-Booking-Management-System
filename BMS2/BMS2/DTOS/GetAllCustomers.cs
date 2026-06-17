using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class GetAllCustomers
    {
        
        [Required]
        public string CustomerName { get; set; }
        [Required, EmailAddress]
        public string CustomerEmail { get; set; }
        [MaxLength(15)]
        public string? CustomerPhone { get; set; }
        public BankCardDto BankCardDto { get; set; }
        public List<AccountDto> AccountList { get; set; }=new List<AccountDto>();
    }
}
