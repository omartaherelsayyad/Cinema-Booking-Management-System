using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Dtos;
using SMS.IRepos;

namespace SMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepo _repo;
        public StudentController(IStudentRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewStudent")]
        public IActionResult Add(AddNewStudentDto dto)
        {
            
            try {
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
        [HttpDelete("DeleteStudent/{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _repo.Delete(id);

            if (!deleted)
            {
                return NotFound("Student not found");
            }

            return Ok("Deleted successfully");
        }
        [HttpGet("GetAllStudents")]
        public IActionResult GetAll()
        {
            var get=_repo.GetAll();
            return Ok(get);
        }
        [HttpPut("UpdateStudent")]
        public ActionResult UpdateStudent(int id, UpdateStudentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool updated = _repo.UpdateStudent(id, dto);

            if (!updated)
            {
                return NotFound("Student not found");
            }

            return Ok("Updated successfully");
        }
    }
}
