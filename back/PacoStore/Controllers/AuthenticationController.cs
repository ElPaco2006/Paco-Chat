using System.Data.Odbc;
using Services;
using Microsoft.AspNetCore.Mvc;
using Models.Authentication;

namespace back.PacoStore.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthenticationController(DatabaseService database) : ControllerBase
{
    [HttpPost("/login")]
    public async Task<IResult> Login([FromBody] LoginRequest credentials)
    {
        var pass_token = (Guid?)await database.ExecuteScalarAsync(
            "SELECT logIn(?, ?)",
            new OdbcParameter("@username", credentials.Username),
            new OdbcParameter("@password", credentials.Password)
        );

        if (pass_token == null)
            return Results.Unauthorized();

        return Results.Ok(new LoginResponse
        {
            Username = credentials.Username,
            Token = (Guid)pass_token
        });
    }
}