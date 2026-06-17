using CBM.Dtos;
using CBM.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieRepo _repo;
        public MovieController(IMovieRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewMovie")]
        public IActionResult Add(AddNewMovieDto dto)
        {
            _repo.AddNewMovie(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok();
        }
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
           var get= _repo.getbyid(id);
            if (get == null)
            {
                return NotFound();
            }
            return Ok(get);
        }
    }
}
