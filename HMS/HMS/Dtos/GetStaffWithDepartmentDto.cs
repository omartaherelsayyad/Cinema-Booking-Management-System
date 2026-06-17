using System.ComponentModel.DataAnnotations;

namespace HMS.Dtos
{
    public class GetStaffWithDepartmentDto
    {
        [Required]
        [MaxLength(100)]
        public string StaffName { get; set; }

        [Required]
        [EmailAddress]
        public string StaffEmail { get; set; }

        public string? StaffPhone { get; set; }
        public DepartmentDto departmentDto { get; set; }
    }
}
