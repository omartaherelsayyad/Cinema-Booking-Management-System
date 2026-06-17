using SMS.Models;
using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class GetAllStudentDto
    {
        [Required, MaxLength(100)]
        public string StudentName { get; set; }
        [Required, EmailAddress]
        public string StudentEmail { get; set; }
        public List<TeacherDto> teachersDto { get; set; } = new List<TeacherDto>();
        public LaptopDto laptopDto { get; set; }
    }
}
