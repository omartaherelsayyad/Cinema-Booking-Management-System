using CBM.Dtos;
using CBM.IRepos;
using CBM.Models;

namespace CBM.Repos
{
    public class HallRepo:IHallRepo
    {
        private readonly DbContextttttttttttttt _context;
        public HallRepo(DbContextttttttttttttt context)
        {
            _context = context;
        }
        public void AddNewHall(AddNewHallDto dto)
        {
            var add = new Hall
            {
                HallCapacity=dto.HallCapacity,
                HallName=dto.HallName,
            };
            _context.halls.Add(add);
            _context.SaveChanges();
        }
    }
}
