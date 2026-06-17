using BMS2.DTOS;
using BMS2.IRepos;
using BMS2.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BMS2.Controllers.Account
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepo _repo;
        public AccountController(IAccountRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewAccount")]
        public IActionResult AddAccount(AddAccountDto dto)
        {
           var result= _repo.AddAccount(dto);
            if (!result.isSuccess)
            {
                return NotFound(result.message);
            }
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok("Done");
        }
        [HttpGet("GetAccounts")]
        public IActionResult GetAccount()
        {
            var get = _repo.getAccounts();
            if(get == null)
            {
                return NotFound();
            }
            return Ok(get);
        }
        [HttpPut("UpdateAccounts")]
        public IActionResult Update(UpdateAccountDto dto, int id)
        {
            if (id == null)
            {
                return NotFound();
            }
            _repo.UpdateAccounts(id,dto);
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteAccount(int id)
        {
            try
            {
                _repo.DeleteAccount(id);

                return Ok("Account deleted successfully");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}
