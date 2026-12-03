using System.Data.Odbc;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "Hello World!");

app.MapPost("/authentication", Session.Login.LogIn);


app.MapGet("/users", () => "Not Implemented!");
app.MapGet("/accounts", () => "Not Implemented!");
app.MapGet("/movements", () => "Not Implemented!");
app.MapGet("/messages", () => "Not Implemented!");

app.Run();
return;

namespace Session
{
    public static class Login
    {
        public static IResult LogIn([FromBody] Credentials credentials)
        {
            OdbcConnection connection = Database.GetConnection();
            lock (connection)
            {
                using (OdbcCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM Users WHERE username = ? AND password = ?";

                    cmd.Parameters.AddWithValue("@username", credentials.username);
                    cmd.Parameters.AddWithValue("@password", credentials.password);
                    
                    OdbcDataReader reader = cmd.ExecuteReader();
                    return reader.Read() ? Results.Ok("Logged In") : Results.Unauthorized();
                }
            }
        }
    }

    public class Credentials
    {
        public string username { get; set; }
        public string password { get; set; }
    }
}


public static class Database
{
    private static OdbcConnection _connection = Connect();

    private static OdbcConnection Connect()
    {
        const string connection_string =
                "DRIVER={PostgreSQL Unicode};" +
                "DATABASE=paco-store;" +
                "UID=paco;" +
                "PWD=elpapu31;" +
                "SERVER=localhost;" +
                "PORT=5432;";
        var  conn = new OdbcConnection(connection_string);
        conn.Open();
        
        return conn;
    }

    public static OdbcConnection GetConnection()
    {
        return _connection;
    }
}


namespace Model
{
    public class User
    {
        public Guid user_id { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }
}