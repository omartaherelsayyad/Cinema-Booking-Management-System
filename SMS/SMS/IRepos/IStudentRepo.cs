using SMS.Dtos;

namespace SMS.IRepos
{
    public interface IStudentRepo
    {
        public void Add(AddNewStudentDto dto);
        public bool Delete(int id);
        public List<GetAllStudentDto> GetAll();
        public bool UpdateStudent(int id, UpdateStudentDto dto);
    }
}
