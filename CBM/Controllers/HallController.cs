using CBM.Dtos;
using CBM.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HallController : ControllerBase
    {
        private readonly IHallRepo _repo;
        public HallController(IHallRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewHall")]
        public IActionResult AddNewHall(AddNewHallDto dto)
        {
            _repo.AddNewHall(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok(dto);
        }
    }
}
