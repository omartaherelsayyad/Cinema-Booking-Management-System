using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using SMS.Dtos;
using SMS.IRepos;
using SMS.Models;

namespace SMS.Repos
{
    public class StudentRepo:IStudentRepo
    {
        private readonly DbContextttttttttttttttttttt _context;
        public StudentRepo(DbContextttttttttttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewStudentDto dto)
        {
            var teacher = _context.teachers.FirstOrDefault(x => x.TeacherId == dto.TeacherId);
           
            Student student= new Student
            {
                StudentEmail = dto.StudentEmail,
                StudentName = dto.StudentName,
                laptop=new Laptop
                {
                    LaptopModel=dto.laptopDto.LaptopModel,
                }
            };
            if (teacher != null)
            {
                student.teachers.Add(teacher);
            }
            _context.students.Add(student);
            _context.SaveChanges();
        }
        public bool Delete(int id)
        {
            var del = _context.students
                              .FirstOrDefault(x => x.StudentId == id);

            if (del == null)
            {
                return false;
            }

            _context.students.Remove(del);
            _context.SaveChanges();

            return true;
        }
        public List<GetAllStudentDto> GetAll()
        {
            var get=_context.students.Include(x=>x.laptop)
                .Include(x=>x.teachers)
                .Select(x => new GetAllStudentDto
                {
                    StudentEmail=x.StudentEmail,
                    StudentName=x.StudentName,
                    teachersDto=x.teachers.Select(x=>new TeacherDto
                    {
                        TeacherEmail=x.TeacherEmail,
                        TeacherName=x.TeacherName,
                        TeacherPhone=x.TeacherPhone,
                    }).ToList(),
                    laptopDto=new LaptopDto
                    {
                        LaptopModel=x.laptop.LaptopModel,
                    }
                    
                }).ToList();
            return get;
        }
        public bool UpdateStudent(int id, UpdateStudentDto dto)
        {
            var student = _context.students
                                  .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return false;
            }

           student.StudentName=dto.StudentName;
            student.StudentEmail=dto.StudentEmail;

            var teacher = _context.teachers
                                  .FirstOrDefault(t => t.TeacherId == dto.TeacherId);

            if (teacher != null &&
                !student.teachers.Any(t => t.TeacherId == teacher.TeacherId))
            {
                student.teachers.Add(teacher);
            }

            if (student.laptop != null)
            {
                student.laptop.LaptopModel = dto.laptop.LaptopModel;
            }
            else
            {
                student.laptop = new Laptop
                {
                    LaptopModel = dto.laptop.LaptopModel
                };
            }

            _context.SaveChanges();

            return true;
        }
    }
}
