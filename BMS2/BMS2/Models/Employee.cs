using System.ComponentModel.DataAnnotations;

namespace BMS2.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required]
        public string EmployeeName { get; set; }
        [Required]
        public MT mT { get; set; }
        public List<Branch> branches {  get; set; }=new List<Branch>();
    }
}
