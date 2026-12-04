using System.Data;
using System.Globalization;
using back.PacoStore.Models.PassToken;

namespace Services;

public class AuthenticationService
{
    private Dictionary<Guid, PassToken> _cachedTokens = new();
    private Lock _cache_lock  = new Lock();
    private readonly DatabaseService _database;
    
    public AuthenticationService(DatabaseService database)
    {
        _database = database;
        _ = CacheTokens();
    }

    public bool IsLoggedIn(Guid pass_token)
    {
        lock (_cache_lock)
        {
            return _cachedTokens.TryGetValue(pass_token, out _);
        }
    }

    public void AddToken(PassToken token)
    {
        lock (_cache_lock)
        {
            _cachedTokens.Add(token.token_id, token);
        }
    }
    
    private async Task CacheTokens()
    {
        var cache = new Dictionary<Guid, PassToken>();
        var tokens = await _database.ExecuteQueryAsync("SELECT * FROM PassTokens");
        foreach (DataRow row in tokens.Rows)
        {
            var token = (PassToken)row;
            cache.Add(token.token_id, token);
        }

        lock (_cache_lock)
        {
            _cachedTokens = cache;
        }    
    }
}