using HMS.Dtos;
using HMS.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepo _repo;
        public DepartmentController(IDepartmentRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewDepartment")]
        public IActionResult Add(AddNewDepartmentDto dto)
        {
            try
            {
                _repo.Add(dto);
                if(!ModelState.IsValid)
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
    }
}
