namespace TradeVibe.API.Dtos.Auth
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string CountryName { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public string FlatNumber { get; set; }
        public string PostalCode { get; set; }
        public string Nip { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsMobileApp { get; set; } = false;
    }

    public class RefreshTokenDto
    {
        public string RefreshToken { get; set; }
    }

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
}