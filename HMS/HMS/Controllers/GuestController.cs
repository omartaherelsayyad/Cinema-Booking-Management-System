using HMS.Dtos;
using HMS.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGuestRepo _repo;
        public GuestController(IGuestRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewGuest")]
        public IActionResult Add(AddNewGuestDto dto)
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
        [HttpGet("GetAllGuests")]
        public IActionResult GetAll()
        {
            var get = _repo.GetAllGuests();
            return Ok(get);
        }
        [HttpDelete("DeleteGuest")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Id");
            }
            var del=_repo.Delete(id);
            if (!del)
            {
                return NotFound("Id Not Found");
            }
            return Ok("Deleted");
            
           

        }
        [HttpPut("UpdateGuest")]
        public IActionResult Update(UpdateGuestDto dto,int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid Id");
            }
            var result = _repo.Update(dto, id);
            if (!result)
            {
                return NotFound("Guest Not Found");
            }
            return Ok("Updated Successfully");
        }
    }
}
