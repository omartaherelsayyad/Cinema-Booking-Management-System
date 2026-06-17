using SMS.Models;
using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class LaptopDto
    {
        [Required, MaxLength(100)]
        public string LaptopModel { get; set; }
        
    }
}
