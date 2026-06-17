using BMS2.DTOS;
using BMS2.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BMS2.Controllers.Customer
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
        public IActionResult AddNewCustomer(AddCustomerDto dto)
        {
            _repo.AddNewCustomer(dto);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok("Done");
        }
        [HttpGet("GetCustomers")]
        public IActionResult GetData()
        {
            var get =_repo.GetAllCustomer();
            if(get == null)
            {
                return NotFound("No Customers");
            }
            return Ok(get);
        }
        [HttpGet("GetById")]
        public IActionResult GetById(int id)
        {
            var get=_repo.GetCustomersById(id);
            if(get == null)
            {
                return NotFound();
            }
            return Ok(get);
        }
    }
}
