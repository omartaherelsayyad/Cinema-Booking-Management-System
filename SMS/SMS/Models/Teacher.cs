using System.ComponentModel.DataAnnotations;

namespace SMS.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        [Required,MaxLength(100)]
        public string TeacherName { get; set; }
        [Required,EmailAddress]
        public string TeacherEmail { get; set; }
        public string? TeacherPhone { get; set; }
        public List<Student> students { get; set; } = new List<Student>();
        public int SubjectId { get; set; }
        public Subject subject { get; set; }
    }
}
