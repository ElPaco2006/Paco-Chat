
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
app.MapGet("/login", login);
app.MapGet("/users", () => "Not Implemented!");
app.MapGet("/accounts", () => "Not Implemented!");
app.MapGet("/movements", () => "Not Implemented!");
app.MapGet("/messages", () => "Not Implemented!");

app.Run();
return;

IResult login()
{
    return Results.Ok("Hello World!");
}

namespace Model
{
    public class User
    {
        public Guid user_id {get;set;}
        public string username {get;set;}
        public string password {get;set;}
    }    
}
