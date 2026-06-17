using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        [Required,MaxLength(20)]
        public string AccountNumber {  get; set; }
        [Required]
        public int AccountBalance {  get; set; }
        public int CustomerId { get; set; }
        public Customer customer { get; set; }
        public List<Transaction> transactions { get; set; }=new List<Transaction>();
    }
}
