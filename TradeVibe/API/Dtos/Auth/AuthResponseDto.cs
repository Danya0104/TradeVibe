namespace TradeVibe.API.Dtos.Auth
{
    public class AuthResponseDto
    {
        public bool Success { get; set; } 
        public string Message { get; set; }

        public AuthResponseDto(bool success, string message)
        {
            Success = success;
            Message = message;
        }
        public string? AccessToken { get; set; }

        public string? RefreshToken { get; set; }
        public DateTime? ExpiresAt { get; set; }

        public UserDto? user { get; set; }
    }
}
