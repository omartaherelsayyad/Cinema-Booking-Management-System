using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class DepartmentDto
    {
        [Required]
        [MaxLength(50)]
        public string DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }
    }
}
