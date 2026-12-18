using TradeVibe.API.Dtos.Auth;

public class AuthResult
{
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public IEnumerable<string> Errors { get; set; } = new List<string>();
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public UserDto User { get; set; }
    public IList<string> Permissions { get; set; } = new List<string>();

    public static AuthResult Success(string msg = "Success") =>
        new() { Succeeded = true, Message = msg };

    public static AuthResult Fail(string msg, IEnumerable<string> errors = null) =>
        new() { Succeeded = false, Message = msg, Errors = errors ?? new List<string>() };
}
