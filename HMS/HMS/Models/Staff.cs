using System.ComponentModel.DataAnnotations;

namespace HMS.Models
{
    public class Staff
    {
        public int StaffId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StaffName { get; set; }

        [Required]
        [EmailAddress]
        public string StaffEmail { get; set; }

        public string? StaffPhone { get; set; }
        public List<Guest> Guests { get; set; } = new List<Guest>();
        public int DepartmentId { get; set; }
        public Department department { get; set; }
    }
}
