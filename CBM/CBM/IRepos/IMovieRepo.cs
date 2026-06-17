using CBM.Dtos;

namespace CBM.IRepos
{
    public interface IMovieRepo
    {
        public void AddNewMovie(AddNewMovieDto dto);
        public  GetByIdMoviesWithHall getbyid(int id);
    }
}
