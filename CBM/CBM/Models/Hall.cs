using System.ComponentModel.DataAnnotations;

namespace CBM.Models
{
    public class Hall
    {
        public int HallId { get; set; }
        [Required,MaxLength(50)]
        public string HallName { get; set; }
        [Required]
        public int HallCapacity { get; set; }
        public List<Movie> movies {  get; set; }=new List<Movie>();
    }
}
