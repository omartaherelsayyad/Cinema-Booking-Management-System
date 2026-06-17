using HMS.Dtos;

namespace HMS.IRepos
{
    public interface IStaffRepo
    {
        public void Add(AddNewStaffDto dto);
        public GetStaffWithDepartmentDto GetById(int id);
    }
}
