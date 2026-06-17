using System.ComponentModel.DataAnnotations;

namespace CBM.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        [Required,MaxLength(150)]
        public string MovieTitle { get; set; }
        [Required]
        public int MovieDuration { get; set; }
        public List<Customer> customers {  get; set; }=new List<Customer>();
        public int HallId { get; set; }
        public Hall hall { get; set; }
    }
}
