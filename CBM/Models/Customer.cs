using System.ComponentModel.DataAnnotations;

namespace CBM.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Required,MaxLength(100)]
        public string CustomerName { get; set; }
        [Required,EmailAddress]
        public string CustomerEmail {  get; set; }
        public List<Movie> movies {  get; set; }=new List<Movie>();
        public int TicketId { get; set; }
        public Ticket ticket { get; set; }
    }
}
