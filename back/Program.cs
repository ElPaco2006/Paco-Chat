using System.Data;
using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddSingleton<DatabaseService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

[ApiController]
[Route("[controller]")]
public class AuthenticationController(DatabaseService database) : ControllerBase
{
    [HttpPost("/login")]
    public async Task<IResult> Login([FromBody] Credentials credentials)
    {
        var result = await database.ExecuteScalarAsync(
            "SELECT user_id FROM Users WHERE username = ? AND password = ?",
            new OdbcParameter("@username", credentials.Username),
            new OdbcParameter("@password", credentials.Password)
        );
        
        return result != null ? Results.Ok("Logged In") : Results.Unauthorized();
    }

    public class Credentials
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}

public class DatabaseService(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("Database") ??
                                                throw new InvalidOperationException("Missing connection string");
    
    public async Task<int> ExecuteAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);

        command.Parameters.AddRange(parameters);

        return await command.ExecuteNonQueryAsync();
    }
    
    public async Task<DataTable> ExecuteQueryAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        await using var reader = await command.ExecuteReaderAsync();

        var table = new DataTable();
        table.Load(reader);

        return table;
    }    
    
    public async Task<object?> ExecuteScalarAsync(string sql, params OdbcParameter[] parameters)
    {
        await using var connection = new OdbcConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new OdbcCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        return await command.ExecuteScalarAsync();
    }
}