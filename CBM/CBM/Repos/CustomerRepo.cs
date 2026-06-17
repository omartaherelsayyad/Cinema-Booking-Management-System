using CBM.Dtos;
using CBM.IRepos;
using CBM.Models;
using Microsoft.EntityFrameworkCore;

namespace CBM.Repos
{
    public class CustomerRepo:ICustomerRepo
    {
        private readonly DbContextttttttttttttt _context;
        public CustomerRepo (DbContextttttttttttttt context)
        {
            _context = context;
        }
        public void AddNewCustomer(AddNewCustomerDto dto)
        {
            Customer customer = new Customer
            {
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,

                movies = new List<Movie>(),

                ticket = new Ticket
                {
                    TicketSeatNumber = dto.TicketSeatNumber,
                }
            };
            if (dto.MovieId != null)
            {
                var movie = _context.movies
                    .FirstOrDefault(m => m.MovieId == dto.MovieId);

                if (movie != null)
                {
                    customer.movies.Add(movie);
                }
            }

            _context.customers.Add(customer);
            _context.SaveChanges();
        }
        public List<GetCustomer> GetCustomer()
        {
            var get = _context.customers.Include(x => x.movies)
                .Include(x => x.ticket).Select(x => new GetCustomer
                {
                    CustomerName = x.CustomerName,
                    CustomerEmail = x.CustomerEmail,
                    TicketDtos = new TicketDto
                    {
                       
                        TicketSeatNumber = x.ticket.TicketSeatNumber,
                    },
                    Movies = x.movies.Select(x => new MovieDto
                    {
                        MovieDuration = x.MovieDuration,
                        MovieTitle = x.MovieTitle,
                    }).ToList()

                }).ToList();
           
             return get;
        }
        public void Update(AddNewCustomerDto dto, int id, out bool isFound)
        {
            var customer = _context.customers
                .Include(x => x.ticket)
                .Include(x => x.movies)
                .FirstOrDefault(x => x.CustomerId == id);

            if (customer == null)
            {
                isFound = false;
                return;
            }

            isFound = true;

            customer.CustomerName = dto.CustomerName;
            customer.CustomerEmail = dto.CustomerEmail;

            if (customer.ticket != null)
            {
                customer.ticket.TicketSeatNumber = dto.TicketSeatNumber;
            }

            var movie = _context.movies
                .FirstOrDefault(x => x.MovieId == dto.MovieId);

            if (movie != null)
            {
                if (!customer.movies.Any(x => x.MovieId == movie.MovieId))
                {
                    customer.movies.Add(movie);
                }
            }

            _context.SaveChanges();
        }
        public bool Delete(int id)
        {
            var customer = _context.customers
                .Include(x => x.ticket)
                .Include(x => x.movies)
                .FirstOrDefault(x => x.CustomerId == id);

            if (customer == null)
                return false;

            if (customer.ticket != null)
                _context.tickets.Remove(customer.ticket);

            customer.movies.Clear();

            _context.customers.Remove(customer);

            _context.SaveChanges();

            return true;
        }
    }
}
