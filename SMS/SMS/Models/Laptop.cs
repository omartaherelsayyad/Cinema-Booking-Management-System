using System.ComponentModel.DataAnnotations;

namespace SMS.Models
{
    public class Laptop
    {
        public int LaptopId { get; set; }
        [Required,MaxLength(100)]
        public string LaptopModel { get; set; }
        public Student student { get; set; }
    }
}
