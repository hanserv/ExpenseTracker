using ExpenseTracker.Core.Application.DTOs.User;
using ExpenseTracker.Core.Application.Interfaces;
using ExpenseTracker.Core.Domain.Common.Enums;
using ExpenseTracker.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Identity.Services
{
    public class AccountServiceForWebApp : IAccountServiceForWebApp
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public AccountServiceForWebApp(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto)
        {
            var response = new LoginResponseDto
            {
                Email = "",
                Name = "",
                LastName = "",
                Id = "",
                HasError = false
            };

            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user is null)
            {
                response.HasError = true;
                response.Error = $"No account linked to the email: {loginDto.Email}";
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginDto.Password, isPersistent: false, lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = $"Credentials no valid.";
                return response;
            }

            var roles = await _userManager.GetRolesAsync(user);

            response.Id = user.Id;
            response.Email = user.Email!;
            response.Name = user.Name;
            response.LastName = user.LastName;
            response.Roles = roles.ToList();

            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegisterResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var response = new RegisterResponseDto
            {
                Email = "",
                Name = "",
                LastName = "",
                Id = "",
                HasError = false
            };

            var userWithSameEmail = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userWithSameEmail != null)
            {
                response.HasError = true;
                response.Error = $"The email: {registerDto.Email} is already taken.";
                return response;
            }

            var appUser = new AppUser
            {
                Name = registerDto.Name,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                EmailConfirmed = true,
                UserName = registerDto.Email
            };

            var result = await _userManager.CreateAsync(appUser, registerDto.Password);
            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Error = result.Errors.Select(s => s.Description).First() ?? "An error occurred trying to register the user.";
            }

            await _userManager.AddToRoleAsync(appUser, nameof(Roles.Regular));
            return response;
        }

        public async Task<DeleteResponseDto> DeleteAsync(string id)
        {
            var response = new DeleteResponseDto
            {
                HasError = false
            };
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
            {
                response.HasError = true;
                response.Error = $"No account register with the id provided.";
                return response;
            }

            await _userManager.DeleteAsync(user);
            return response;
        }

        public async Task<List<UserDto>> GetAllUserAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserDto>();
            foreach (var user in users)
            {
                var userRoles = await _userManager.GetRolesAsync(user);

                result.Add(new UserDto
                {
                    Id = user.Id,
                    Email = user.Email!,
                    Name = user.Name,
                    LastName = user.LastName,
                    Roles = userRoles.ToList()
                });
            }

            return result;
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            var userDto = new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                Name = user.Name,
                LastName = user.LastName,
                Roles = roles.ToList()
            };

            return userDto;
        }
    }
}
