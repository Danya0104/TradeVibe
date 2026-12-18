using System.ComponentModel.DataAnnotations;

namespace TradeVibe.Dtos.Auth
{
    public class LoginViewModel
    {

        [Display(Name = "EmailAddress")]
        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
