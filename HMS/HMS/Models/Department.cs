using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DepartmentName { get; set; }

        public string? DepartmentDescription { get; set; }
        public List<Staff> staffs {  get; set; }=new List<Staff>();
    }
}

