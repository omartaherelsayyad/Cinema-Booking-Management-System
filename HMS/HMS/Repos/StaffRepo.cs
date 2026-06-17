using HMS.Dtos;
using HMS.IRepos;
using HMS.Models;
using Microsoft.EntityFrameworkCore;

namespace HMS.Repos
{
    public class StaffRepo:IStaffRepo
    {
        private readonly DBContextttttttttttt _context;
        public StaffRepo(DBContextttttttttttt context)
        {
            _context = context;
        }
        public void Add(AddNewStaffDto dto)
        {
            var add = new Staff
            {
                StaffEmail = dto.StaffEmail,
                StaffName = dto.StaffName,
                StaffPhone = dto.StaffPhone,
                DepartmentId = dto.DepartmentId,
            };
            _context.staffs.Add(add);
            _context.SaveChanges();
        }
        public GetStaffWithDepartmentDto GetById(int id)
        {
            var get=_context.staffs.Include(x=>x.department)
                .FirstOrDefault(x=>x.StaffId==id);
            if (get == null)
            {
                return null;
            }
            return new GetStaffWithDepartmentDto
            {
                StaffName = get.StaffName,
                StaffEmail = get.StaffEmail,
                StaffPhone = get.StaffPhone,
                departmentDto = new DepartmentDto
                {
                    DepartmentDescription = get.department.DepartmentDescription,
                    DepartmentName = get.department.DepartmentName,
                }
            };
        }
    }
}
