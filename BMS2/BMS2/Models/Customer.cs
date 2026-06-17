using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required]
        public string CustomerName { get; set; }
        [Required,EmailAddress]
        public string CustomerEmail { get; set; }
        [MaxLength(15)]
        public string CustomerPhone { get; set; }
        public List<Account> accounts { get; set; }=new List<Account>();
        public int BankCardId { get; set; }
        public BankCard bankCard { get; set; }
    }
}
