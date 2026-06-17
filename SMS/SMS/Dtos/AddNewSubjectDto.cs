using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class AddNewSubjectDto
    {
        [Required, MaxLength(50)]
        public string SubjectName { get; set; }
        public string? SubjectDescription { get; set; }
    }
}
