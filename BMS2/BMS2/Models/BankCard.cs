using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class BankCard
    {
        public int BankCardId { get; set; }
        [Required,MaxLength(16)]
        public string BankCardNumber { get;set; }
        [Required]
        public DateTime BankCardExpiryDate {  get; set; }
        public Customer customer { get; set; }
    }
}
