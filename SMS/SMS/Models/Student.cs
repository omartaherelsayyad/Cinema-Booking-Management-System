using System.ComponentModel.DataAnnotations;

namespace SMS.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required,MaxLength(100)]
        public string StudentName { get; set; }
        [Required,EmailAddress]
        public string StudentEmail { get; set; }
        public List<Teacher> teachers {  get; set; }=new List<Teacher>();
        public int LaptopId { get; set; }
        public Laptop laptop { get; set; }
    }
}
