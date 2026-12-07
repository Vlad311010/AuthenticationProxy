using Api.Models.RequestModels;
using App.Interfaces;
using App.Models.Commands;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class AccountsController(IUsersService usersService) : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAccountRequestModel requestModel)
        {
            CreateAccountCommand command = new CreateAccountCommand(
                requestModel.Login,
                requestModel.Email,
                requestModel.Password
            );

            await usersService.CreateUserAsync(command);
            return Created();
        }
    }
}
