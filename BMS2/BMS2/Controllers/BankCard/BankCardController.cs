using BMS2.DTOS;
using BMS2.IRepos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BMS2.Controllers.BankCard
{
    [Route("api/[controller]")]
    [ApiController]
    public class BankCardController : ControllerBase
    {
        private readonly IBankCardRepo _repo;
        public BankCardController(IBankCardRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("AddNewBankCard")]
        public IActionResult AddNewBankCard(AddBankCardDto dto)
        {
            _repo.AddBankCard(dto);
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            return Ok("Done");
        }
    }
}
