using CBM.Dtos;
using CBM.IRepos;
using CBM.Models;
using Microsoft.EntityFrameworkCore;

namespace CBM.Repos
{
    public class MovieRepo:IMovieRepo
    {
        private readonly DbContextttttttttttttt _context;
        public MovieRepo(DbContextttttttttttttt context)
        {
            _context = context;
        }
        public void AddNewMovie(AddNewMovieDto dto)
        {
            Movie movie = new Movie
            {
                MovieDuration = dto.MovieDuration,
                MovieTitle = dto.MovieTitle,
                HallId = dto.HallId,
            };
            _context.movies.Add(movie);
            _context.SaveChanges();
               
        }
        public GetByIdMoviesWithHall getbyid(int id)
        {
            var get=_context.movies.Include(x=>x.hall)
                .FirstOrDefault(x=>x.MovieId == id);
            if(get == null)
            {
                return null;
            }
            return new GetByIdMoviesWithHall
            {
                MovieDuration = get.MovieDuration,
                MovieTitle = get.MovieTitle,
                hallDto = new HallDto
                {
                    HallCapacity = get.hall.HallCapacity,
                    HallName = get.hall.HallName,
                }
            };
        }
    }
}
