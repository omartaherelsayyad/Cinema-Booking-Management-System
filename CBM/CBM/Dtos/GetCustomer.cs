using System.ComponentModel.DataAnnotations;

namespace CBM.Dtos
{
    public class GetCustomer
    {
        [Required, MaxLength(100)]
        public string CustomerName { get; set; }
        [Required, EmailAddress]
        public string CustomerEmail { get; set; }
        public TicketDto TicketDtos {  get; set; }
        public List<MovieDto> Movies { get; set; }=new List<MovieDto>();
    }
}
