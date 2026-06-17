using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class UpdateStudentDto
    {
        [Required, MaxLength(100)]
        public string StudentName { get; set; }
        [Required, EmailAddress]
        public string StudentEmail { get; set; }
        public int? TeacherId { get; set; }
        public LaptopDto laptop { get; set; }
        
    }
}
