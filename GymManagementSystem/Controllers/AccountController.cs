using GymManagementSystem.Entities.Identity;
using GymManagementSystem.Service.Contract;
using GymManagementSystem.ViewModels.AccountViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Templates;

namespace GymManagementSystem.Controllers
{
    public class AccountController:Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;


        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }



        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password,model.RememberMe,true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index","Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError("", "Account locked out try again later");
                    return View(model);
                }

            }
            ModelState.AddModelError("", "Email or pass maybe invalid");

            return View(model);

        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]

        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]

        public IActionResult ForgetPassword()
        {
            return View();

        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is not null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("ResetPassword", "Account", new
                {
                    email = model.Email,
                    token = token


                },Request.Scheme);

                await _mailService.SendEmail(new Email()
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = ResetPasswordTemplate.ResetPassword(user.FirstName,resetLink!)
                });
            }
            return RedirectToAction(nameof(CheckYourInbox));
        }


        [HttpGet]

        public IActionResult CheckYourInbox()
        {
            return View();
        }


        [HttpGet]

        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null)
                return BadRequest();

            return View(new ResetPasswordViewModel() { Email= email,Token= token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return RedirectToAction(nameof(Login));

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password Changed Successfully";
                return RedirectToAction(nameof(Login));

            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        }

    }

