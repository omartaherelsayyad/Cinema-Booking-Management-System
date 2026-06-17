using Microsoft.EntityFrameworkCore;
using SMS.Dtos;
using SMS.IRepos;
using SMS.Models;

namespace SMS.Repos
{
    public class TeacherRepo:ITeacherRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public TeacherRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewTeacherDto dto)
        {
            Teacher teacher = new Teacher
            {
                TeacherEmail = dto.TeacherEmail,
                TeacherName = dto.TeacherName,
                TeacherPhone = dto.TeacherPhone,
                SubjectId = dto.SubjectId,
            };
            _context.teachers.Add(teacher);
            _context.SaveChanges();
        }
        public GetTeacherWithSubjectDto get(int id)
        {
            var get=_context.teachers.Include(x=>x.subject)
                .FirstOrDefault(x=>x.TeacherId == id);
            return new GetTeacherWithSubjectDto
            {
                TeacherEmail = get.TeacherEmail,
                TeacherName = get.TeacherName,
                TeacherPhone = get.TeacherPhone,
                subjectDto = new SubjectDto
                {
                    SubjectDescription = get.subject.SubjectDescription,
                    SubjectName = get.subject.SubjectName,
                }
            };
        }
    }
}
