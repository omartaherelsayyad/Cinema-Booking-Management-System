using System.ComponentModel.DataAnnotations;

namespace SMS.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        [Required,MaxLength(50)]
        public string SubjectName { get; set; }
        public string? SubjectDescription {  get; set; }
        public List<Teacher> teachers { get; set; } = new List<Teacher>();
    }
}
