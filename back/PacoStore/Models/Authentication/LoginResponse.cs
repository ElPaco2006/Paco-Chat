namespace Models.Authentication;

public class LoginResponse
{
    public string Username { get; set; } = "";
    public Guid Token { get; set; } =  Guid.Empty;
}
