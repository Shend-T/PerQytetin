using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using PerQytetin.Api.Data.Shared;
using PerQytetin.Api.DTOs.Shared;
using PerQytetin.Api.Mappings;

namespace PerQytetin.Api.Business.Shared;

public class AuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager
    )
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // Helper metodat
    private async Task<UserResponse> ToUserResponseAsync(ApplicationUser user) =>
        user.ToUserResponse(await _userManager.GetRolesAsync(user));

    private static AuthResponse Fail(string error) => new(false, [error]);

    public async Task<AuthResponse> RegisterCitizenAsync(RegisterRequest request)
    {
        if (
            string.IsNullOrWhiteSpace(request.FullName)
            || string.IsNullOrWhiteSpace(request.Email)
            || string.IsNullOrWhiteSpace(request.Password)
        )
        {
            return Fail("Emri i plote, email dhe password-i duhen.");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            FullName = request.FullName.Trim(),
        };

        var created = await _userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
        {
            return new AuthResponse(false, created.Errors.Select(e => e.Description).ToList());
        }

        var roleResult = await _userManager.AddToRoleAsync(user, AppRoles.Citizen);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return Fail("Ju lutem provoni perseri.");
        }

        return new AuthResponse(
            true,
            [],
            new UserResponse(user.Id, user.Email!, user.FullName, [AppRoles.Citizen])
        );
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Fail("Email ose Password gabim!");
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
        {
            return Fail("Email ose Password gabim!");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true
        );
        if (!result.Succeeded)
        {
            return Fail("Email ose Password gabim!");
        }

        return new AuthResponse(true, [], await ToUserResponseAsync(user));
    }

    public Task LogoutAsync() => _signInManager.SignOutAsync();

    public async Task<UserResponse?> GetCurrentUserAsync(ClaimsPrincipal principal)
    {
        var user = await _userManager.GetUserAsync(principal);
        return user is null ? null : await ToUserResponseAsync(user);
    }
}
