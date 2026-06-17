using HMS.Dtos;
using HMS.IRepos;
using HMS.Models;

namespace HMS.Repos
{
    public class DepartmentRepo:IDepartmentRepo
    {
        private readonly DBContextttttttttttt _context;
        public DepartmentRepo(DBContextttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewDepartmentDto dto)
        {
            var add = new Department
            {
                DepartmentDescription = dto.DepartmentDescription,
                DepartmentName = dto.DepartmentName,
            };
            _context.departments.Add(add);
            _context.SaveChanges();
        }
    }
}
