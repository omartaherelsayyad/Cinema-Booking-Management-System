using SMS.Dtos;

namespace SMS.IRepos
{
    public interface ITeacherRepo
    {
        public void Add(AddNewTeacherDto dto);
        public GetTeacherWithSubjectDto get(int id);
    }
}
