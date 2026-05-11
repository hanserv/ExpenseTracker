using ExpenseTracker.Core.Application.DTOs.User;
using ExpenseTracker.Core.Application.Interfaces;
using ExpenseTracker.Core.Application.ViewModels;
using ExpenseTracker.Core.Domain.Common.Enums;
using ExpenseTracker.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAccountServiceForWebApp _accountService;
        private readonly UserManager<AppUser> _userManager;
        public AuthController(IAccountServiceForWebApp accountService, UserManager<AppUser> userManager)
        {
            _accountService = accountService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            AppUser? userSession = await _userManager.GetUserAsync(User);
            if(userSession is not null)
            {
                var userDto = await _accountService.GetUserByEmailAsync(userSession.Email!);
                return RedirectToHomeByRole(userDto!.Roles![0]);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            var userDto = await _accountService.AuthenticateAsync(new LoginDto { Email =  vm.Email,Password = vm.Password });

            if(userDto is not null && !userDto.HasError)
            {
                return RedirectToHomeByRole(userDto.Roles![0]);
            }
            
            ModelState.AddModelError("userValidation",userDto!.Error!);
            return View(vm);
        }

        public async Task<IActionResult> LogOut()
        {
            await _accountService.SignOutAsync();
            return RedirectToRoute(new { controller = "Auth", action = "Index" });
        }

        public async Task<IActionResult> Register()
        {
            AppUser? userSession = await _userManager.GetUserAsync(User);
            if (userSession is not null)
            {
                var userDto = await _accountService.GetUserByEmailAsync(userSession.Email!);
                return RedirectToHomeByRole(userDto!.Roles![0]);
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if(!ModelState.IsValid)
            {
                return View(vm);
            }

            var response = await _accountService.RegisterAsync(new RegisterDto
            {
                Email = vm.Email, 
                Password = vm.Password,
                Name = vm.Name,
                LastName = vm.LastName,
            });

            if(response.HasError)
            {
                ViewBag.HasError = true;
                ViewBag.Error = response.Error;
                return View(vm);
            }

            return RedirectToRoute(new { controller = "Auth", action = "Index" });
        }

        #region Private Methods
        private IActionResult RedirectToHomeByRole(string role)
            => role switch
            {
                nameof(Roles.Admin) => RedirectToRoute(new { area = "Admin", controller = "Home", action = "Index" }),
                nameof(Roles.Regular) => RedirectToRoute(new { area = "Regular", controller = "Home", action = "Index" }),
                _ => RedirectToRoute(new { area = "Regular", controller = "Home", action = "Index" })
            };
        
        #endregion
    }
}
