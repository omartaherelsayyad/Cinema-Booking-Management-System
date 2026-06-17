using HMS.Dtos;
using HMS.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffRepo _repo;
        public StaffController(IStaffRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewStaff")]
        public IActionResult Add(AddNewStaffDto dto)
        {
            try
            {
                _repo.Add(dto);
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return Ok();
        }
        [HttpGet("GetStaffs")]
        public IActionResult Get(int id)
        {
            var get = _repo.GetById(id);
            try
            {
                
                if(get == null)
                {
                    return NotFound("Id Not Found");
                }
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
            return Ok(get);
        }
    }
}
