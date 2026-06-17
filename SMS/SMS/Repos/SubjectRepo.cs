using SMS.Dtos;
using SMS.IRepos;
using SMS.Models;

namespace SMS.Repos
{
    public class SubjectRepo:ISubjectRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public SubjectRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewSubjectDto dto)
        {
            var add = new Subject
            {
                SubjectDescription = dto.SubjectDescription,
                SubjectName = dto.SubjectName,

            };
            _context.subjects.Add(add);
            _context.SaveChanges();
        }
    }
}
