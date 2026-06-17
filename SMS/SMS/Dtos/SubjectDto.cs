using System.ComponentModel.DataAnnotations;

namespace SMS.Dtos
{
    public class SubjectDto
    {
        [Required, MaxLength(50)]
        public string SubjectName { get; set; }
        public string? SubjectDescription { get; set; }
    }
}
