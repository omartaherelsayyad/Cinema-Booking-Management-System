using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        [Required]
        public int TransactionAmount { get; set; }
        [Required]
        public DateTime TransactionDate { get; set; }
        public int AccountId { get; set; }
        public Account account { get; set; }
    }
}
