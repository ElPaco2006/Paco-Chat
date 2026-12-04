namespace Models.User;

public class AccountCreateRequest
{
    public Guid pass_token { get; set; } = Guid.Empty;
    public string name { get; set; } = "";
}