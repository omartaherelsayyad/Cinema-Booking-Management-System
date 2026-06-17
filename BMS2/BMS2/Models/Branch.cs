using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class Branch
    {
        public int BranchId { get; set; }
        [Required]
        public string BranchName { get; set; }
        [Required]
        public string BranchLocation { get; set; }
        public List<Employee> Employees { get; set; }=new List<Employee>();
    }
}
