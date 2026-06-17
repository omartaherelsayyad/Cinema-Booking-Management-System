using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class GetTeacherWithSubjectDto
    {
        [Required, MaxLength(100)]
        public string TeacherName { get; set; }
        [Required, EmailAddress]
        public string TeacherEmail { get; set; }
        public string? TeacherPhone { get; set; }
        public SubjectDto subjectDto { get; set; }
    }
}
