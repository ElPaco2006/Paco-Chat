using System.Data;

namespace back.PacoStore.Models.PassToken;

public class PassToken
{
    public Guid token_id { get; set; } = Guid.Empty;
    public Guid user_id { get; set; } = Guid.Empty;
    public DateTimeOffset created_at { get; set; } = DateTimeOffset.MinValue;

    public static implicit operator PassToken(DataRow row)
    {
        return new PassToken
        {
            token_id = Guid.Parse(row["token_id"].ToString()!),
            user_id = Guid.Parse(row["user_id"].ToString()!),
            created_at = DateTimeOffset.Parse(row["created_at"].ToString()!) // FIXME: Time is Wrong due to cultural reasons
        };
    }
}