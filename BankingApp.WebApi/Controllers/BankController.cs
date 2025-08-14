using BankingApp.Model;
using BankingApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace BankingApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankController:ControllerBase
    {
        private readonly BankService _bankService;

        public BankController(BankService bankService)
        {
            _bankService = bankService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount([FromBody] Account account)
        {
            var response = await _bankService.CreateAccount(account);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromQuery] long accountNo, [FromQuery] int amount)
        {
            var response = await _bankService.Deposit(accountNo, amount);
            return response.Success ? Ok(response) : BadRequest(response.Message);
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromQuery] long accountNo, [FromQuery] int amount)
        {
            var response = await _bankService.Withdraw(accountNo, amount);
            return response.Success ? Ok(response) : BadRequest(response.Message);
        }


        [HttpGet("balance/{accountNo}")]
        public async Task<ActionResult> GetBalance(long accountNo)
        {
            var account = await  _bankService.GetAccount(accountNo);
            if (account == null) return BadRequest("Account not found");
            return Ok(new { account.HolderName, account.AccountNo, account.Balance });
        }

        [HttpGet("accounts")]
        public async Task<IActionResult> GetAllAccounts()
        {
            var accounts = await _bankService.GetAllAccounts(); 
            return Ok(accounts);
        }

    }
}
