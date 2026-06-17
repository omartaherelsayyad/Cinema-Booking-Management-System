using CBM.Dtos;
using CBM.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CBM.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepo _repo;
        public CustomerController(ICustomerRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewCustomer")]
        public IActionResult Add(AddNewCustomerDto dto)
        {
            _repo.AddNewCustomer(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok();
        }
        [HttpGet("GetAllCustomer")]
        public IActionResult GetAll()
        {
           var get= _repo.GetCustomer();
            return Ok(get);
        }
        [HttpPut("Update")]
        public IActionResult Update(int id, AddNewCustomerDto dto)
        {
            if (id <= 0)
                return BadRequest("Invalid Id");

            _repo.Update(dto, id, out bool isFound);

            if (!isFound)
                return NotFound("Customer with id not found");

            return Ok("Updated successfully");
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid Id");

            var result = _repo.Delete(id);

            if (!result)
                return NotFound("Customer with id not found");

            return Ok("Deleted successfully");
        }
    }
}
