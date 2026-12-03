using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;
using Models.Authentication;
using Models.User;
using Services;

namespace back.PacoStore.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(DatabaseService database) : ControllerBase
{
    [HttpPost("/user")]
    public async Task<IResult> UserCreate([FromBody] UserCreateRequest credentials)
    {
        try
        {
            var result = await database.ExecuteScalarAsync(
                "INSERT INTO Users (username, password) VALUES (?, ?)",
                new OdbcParameter("@username", credentials.Username),
                new OdbcParameter("@password", credentials.Password)
            );

            return Results.Created();
        }
        catch (OdbcException e)
        {
            // IDK WHY THE ERROR 23505 TURNS INTO THIS
            if (e.ErrorCode == -2146232009)
            {
                return Results.Conflict();
            }
        }
        
        return Results.InternalServerError();
    }
}