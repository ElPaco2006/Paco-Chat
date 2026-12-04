using System.Data.Odbc;
using back.PacoStore.Models.PassToken;
using Services;
using Microsoft.AspNetCore.Mvc;
using Models.Authentication;

namespace back.PacoStore.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthenticationController(DatabaseService database, AuthenticationService authenticator) : ControllerBase
{
    [HttpPost("/login")]
    public async Task<IResult> Login([FromBody] LoginRequest credentials)
    {
        var result = await database.ExecuteQueryAsync(
            "SELECT * FROM logIn(?, ?)",
            new OdbcParameter("@username", credentials.Username),
            new OdbcParameter("@password", credentials.Password)
        );

        if (result.Rows.Count == 0)
            return Results.Unauthorized();
        
        var token = (PassToken)result.Rows[0];
        authenticator.AddToken(token);

        return Results.Ok(new LoginResponse
        {
            Username = credentials.Username,
            Token = token.token_id
        });
    }
}