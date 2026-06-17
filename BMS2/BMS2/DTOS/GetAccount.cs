using System.ComponentModel.DataAnnotations;

namespace BMS2.DTOS
{
    public class GetAccount
    {
        public int AccountId { get; set; }
        [Required, MaxLength(20)]
        public string AccountNumber { get; set; }
        [Required]
        public int AccountBalance { get; set; }
        public int CustomerId { get; set; }
    }
}
