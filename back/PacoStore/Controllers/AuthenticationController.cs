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
        var result = await database.ExecuteScalarAsync(
            "SELECT user_id FROM Users WHERE username = ? AND password = ?",
            new OdbcParameter("@username", credentials.Username),
            new OdbcParameter("@password", credentials.Password)
        );

        if (result == null)
            return Results.Unauthorized();

        return Results.Ok(new LoginResponse
        {
            Username = credentials.Username,
            Token = "Pass Token"
        });
    }
}