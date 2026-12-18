using TradeVibe.API.Dtos.Auth;
using TradeVibe.Dtos.Auth;
using TradeVibe.Models.Customization;

namespace TradeVibe.API.Services.Interfaces
{
    public interface IAccountService
    {
        Task<LoginResponse> Login(LoginViewModel loginVM, bool isMobileApp);
        Task<ResponseModel> Register(RegisterUserVM registerVM);
        Task Logout();
        //Task<UserUpdateVM> GetUpdateUserModel(ApplicationUser user);
    }
}
