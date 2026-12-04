using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using Models.Authentication;
using Models.User;
using Services;

namespace back.PacoStore.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController(DatabaseService database, AuthenticationService authenticator) : ControllerBase
{
    [HttpPost("/account")]
    public async Task<IResult> UserCreate([FromBody] AccountCreateRequest request)
    {
        if (!authenticator.IsLoggedIn(request.pass_token)) return Results.Unauthorized();
        
        return Results.Created();
    }
}