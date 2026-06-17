using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Dtos;
using SMS.IRepos;

namespace SMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherRepo _repo;
        public TeacherController(ITeacherRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewTeacher")]
        public IActionResult Add(AddNewTeacherDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                _repo.Add(dto);
                return Ok();

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            try
            {
                if (id == null)
                {
                    return NotFound();
                }
              var gett=_repo.get(id);
              return Ok(gett);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
            
        }
    }
}
