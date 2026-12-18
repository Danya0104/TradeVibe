using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TradeVibe.API.Common;
using TradeVibe.API.Dtos.Auth;
using TradeVibe.API.Dtos.Common;
using TradeVibe.API.Models;
using TradeVibe.API.Services.Interfaces;
using TradeVibe.Data;
using TradeVibe.Models.Customization;

namespace TradeVibe.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            AppDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // =========================================================
        // 1. REGISTER
        // =========================================================
        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                return AuthResult.Fail("Passwords do not match.");

            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
                return AuthResult.Fail("Email is already registered.");

            var newUser = new ApplicationUser
            {
                Email = dto.Email,
                UserName = string.IsNullOrWhiteSpace(dto.UserName) ? dto.Email.Split('@')[0] : dto.UserName,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                FullName = $"{dto.FirstName} {dto.LastName}".Trim(),
                PhoneNumber = dto.PhoneNumber,
                Role = UserRoles.User,
                IsAdmin = false,
                IsActive = true,
                DateCreated = DateTime.UtcNow
            };

            var customer = new Customer
            {
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                Nip = dto.Nip,
                Points = 0
            };

            var country = DbFuncs.GetCountriesList(_context)
                .FirstOrDefault(c => c.CountryName.ToLower() == dto.CountryName?.ToLower());

            customer.Addresses.Add(new Address
            {
                City = dto.City,
                Country = country.ToString(),
                State = dto.State,
                Street = dto.Street,
                HouseNumber = dto.HouseNumber,
                FlatNumber = dto.FlatNumber,
                PostalCode = dto.PostalCode,
                IsActive = true
            });

            newUser.Customers.Add(customer);

            var createResult = await _userManager.CreateAsync(newUser, dto.Password);
            if (!createResult.Succeeded)
                return AuthResult.Fail("Registration failed.",
                    createResult.Errors.Select(e => e.Description));

            await _userManager.AddToRoleAsync(newUser, UserRoles.User);

            return AuthResult.Success("Registration successful. Please log in.");
        }

        // =========================================================
        // 2. LOGIN
        // =========================================================
        public async Task<AuthResult> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.Users
                .Include(u => u.Customers)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return AuthResult.Fail("Invalid email or password.");

            if ((bool)!user.IsActive)
                return AuthResult.Fail("Account is disabled. Contact support.");

            var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!passwordValid)
                return AuthResult.Fail("Invalid email or password.");

            var userDto = MapToUserDto(user);

            // ---- MOBILE: JWT ----
            if (dto.IsMobileApp)
            {
                var (accessToken, expires) = _tokenService.GenerateAccessToken(user, user.Role);
                var refreshToken = _tokenService.GenerateRefreshToken();

                user.IsAuthenticated = true;
                await _userManager.UpdateAsync(user);

                return new AuthResult
                {
                    Succeeded = true,
                    Message = "Login successful.",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = expires,
                    User = userDto
                };
            }

            // ---- WEB: Cookie ----
            var signIn = await _signInManager.PasswordSignInAsync(user, dto.Password, isPersistent: true, lockoutOnFailure: false);
            if (!signIn.Succeeded)
                return AuthResult.Fail("Login failed.");

            var userClaims = await _userManager.GetClaimsAsync(user);
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserName ?? ""),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Role, user.Role ?? UserRoles.User),
                new("CustomerId", userDto.CustomerId?.ToString() ?? ""),
                new("IsAdmin", user.IsAdmin.ToString())
            };
            claims.AddRange(userClaims);

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProps = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTime.UtcNow.AddDays(12)
            };

            await _httpContextAccessor.HttpContext!.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);

            // Merge guest cart
            var guestCartId = _httpContextAccessor.HttpContext.Session.GetString("CartId");
            if (!string.IsNullOrEmpty(guestCartId))
            {
                var shoppingCart = new ShoppingCart(
                    _context,
                    _httpContextAccessor.HttpContext.Session,
                    _httpContextAccessor);

                await shoppingCart.MergeCartWithUser(user.Id, guestCartId);
            }

            user.IsAuthenticated = true;
            await _userManager.UpdateAsync(user);

            var permissions = userClaims
                .Where(c => c.Type == "Permission")
                .Select(c => c.Value)
                .ToList();

            return new AuthResult
            {
                Succeeded = true,
                Message = "Login successful.",
                User = userDto,
                Permissions = permissions
            };
        }

        // =========================================================
        // 3. REFRESH TOKEN
        // =========================================================
        public async Task<AuthResult> RefreshTokenAsync(string refreshToken)
        {
            // If you persist refresh tokens, validate against DB here.
            // For now, generate a new pair if token exists.
            if (string.IsNullOrWhiteSpace(refreshToken))
                return AuthResult.Fail("Invalid refresh token.");

            // ⚠️ TODO: Look up in RefreshTokens table, revoke old, issue new.
            // Placeholder — implement per your RefreshToken table schema.

            await Task.CompletedTask;
            return AuthResult.Fail("Refresh token flow not configured yet.");
        }

        // =========================================================
        // 4. LOGOUT
        // =========================================================
        public async Task<bool> LogoutAsync(string userId)
        {
            // Web cookie sign-out
            await _httpContextAccessor.HttpContext!.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            // Disable IsAuthenticated flag
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsAuthenticated = false;
                await _userManager.UpdateAsync(user);
            }

            return true;
        }

        // =========================================================
        // 5. CURRENT USER
        // =========================================================
        public async Task<UserDto> GetCurrentUserAsync(string userId)
        {
            var user = await _userManager.Users
                .Include(u => u.Id)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            return MapToUserDto(user);
        }

        // =========================================================
        // HELPERS
        // =========================================================
        private static UserDto MapToUserDto(ApplicationUser user)
        {
            return new UserDto
            {
                UserId = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                IsAdmin = user.IsAdmin,
                IsActive = (bool)user.IsActive,
                CustomerId = user.Customers?.FirstOrDefault()?.Id.ToString()
            };
        }
    }
}