namespace TradeVibe.API.Dtos.Auth
{
    public class UserDto
    {
        public string UserId { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? CustomerId { get; set; }
        public string? UserName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool IsActive { get; set; }
        public string? Role { get; set; }         
        public bool IsAdmin { get; set; }        
        public DateTime? CreatedAt { get; set; }
    }
}