using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Dtos;
using SMS.IRepos;

namespace SMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectRepo _repo;
        public SubjectController(ISubjectRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewSubject")]
        public IActionResult Add(AddNewSubjectDto dto)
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
    }
}
