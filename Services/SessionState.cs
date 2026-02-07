using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using ApiNet.DTOs;

namespace ApiNet.Services;

public class SessionState
{
    private readonly ProtectedSessionStorage _storage;
    private bool _initialized;

    public string? Token { get; private set; }
    public Guid UserId { get; private set; }
    public string? Username { get; private set; }
    public string? Email { get; private set; }
    public int Credits { get; set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    public SessionState(ProtectedSessionStorage storage) => _storage = storage;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        try
        {
            var result = await _storage.GetAsync<SessionData>("session");
            if (result.Success && result.Value != null)
            {
                Token = result.Value.Token;
                UserId = result.Value.UserId;
                Username = result.Value.Username;
                Email = result.Value.Email;
                Credits = result.Value.Credits;
            }
        }
        catch { }
        _initialized = true;
    }

    public async Task SetAsync(string token, UserInfo user)
    {
        Token = token;
        UserId = user.Id;
        Username = user.Username;
        Email = user.Email;
        Credits = user.Credits;
        await _storage.SetAsync("session", new SessionData(Token, UserId, Username, Email, Credits));
    }

    public void Set(string token, UserInfo user)
    {
        Token = token;
        UserId = user.Id;
        Username = user.Username;
        Email = user.Email;
        Credits = user.Credits;
        _ = _storage.SetAsync("session", new SessionData(Token, UserId, Username, Email, Credits));
    }

    public async Task ClearAsync()
    {
        Token = null;
        UserId = Guid.Empty;
        Username = null;
        Email = null;
        Credits = 0;
        await _storage.DeleteAsync("session");
    }

    public void Clear()
    {
        Token = null;
        UserId = Guid.Empty;
        Username = null;
        Email = null;
        Credits = 0;
        _ = _storage.DeleteAsync("session");
    }

    record SessionData(string? Token, Guid UserId, string? Username, string? Email, int Credits);
}
