using System.Security.Claims;
using ByWay.APIs.DTOs.AccountDtos;
using ByWay.APIs.ErrorHandling;
using ByWay.Core.Constants;
using ByWay.Core.Entities.Identity;
using ByWay.Core.Services.Contracts;
using ByWay.Repository.Migrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ByWay.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IAuthService _authenticationService;
        private readonly IEmailService _emailService;

        public AccountController(UserManager<AppUser> userManager,
                                SignInManager<AppUser> signInManager,
                                 RoleManager<IdentityRole> roleManager,
                                 IAuthService authenticationService,
                                 IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _authenticationService = authenticationService;
            _emailService = emailService;
        }

        [HttpPost("AdminRegister")]
        public async Task<ActionResult<AdminToReturnDto>> AdminRegister(AdminRegisterDto registerDto)
        {
            if (registerDto == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound));

            var userEmailIsExist = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userEmailIsExist != null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Email is already Exist"));

            AppUser user = new AppUser
            {
                Email = registerDto.Email,
                UserName = registerDto.Email.Split("@")[0]
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded == false)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest));

            if (!await _roleManager.RoleExistsAsync(RolesConstants.Admin))
            {
                await _roleManager.CreateAsync(new IdentityRole(RolesConstants.Admin));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, RolesConstants.Admin);
            if (roleResult.Succeeded == false)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest));

            string token = await _authenticationService.GenerateToken(user);

            return new AdminToReturnDto
            {
                Token = token
            };
        }

        [HttpPost("AdminLogin")]
        public async Task<ActionResult<AdminToReturnDto>> AdminLogin(LoginDto adminLoginDto)
        {
            var user = await _userManager.FindByEmailAsync(adminLoginDto.Email);
            if (user == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Email or Password are false"));

            var result = await _userManager.CheckPasswordAsync(user, adminLoginDto.Password);
            if (result == false)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Email or Password are false"));

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(RolesConstants.Admin))
                return Unauthorized(new ApiResponse(StatusCodes.Status403Forbidden, "You are not allowed to login"));

            string token = await _authenticationService.GenerateToken(user);

            return new AdminToReturnDto
            {
                Token = token
            };
        }


        [HttpPost("UserRegister")]
        public async Task<ActionResult<UserToReturnDto>> UserRegister(UserRegisterDto registerDto)
        {
            if (registerDto == null)
                return NotFound(new ApiResponse(StatusCodes.Status404NotFound));

            var userEmailIsExist = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userEmailIsExist != null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Email is already Exist"));

            AppUser user = new AppUser
            {
                FullName = registerDto.FirstName + " " + registerDto.LastName,
                Email = registerDto.Email,
                UserName = registerDto.UserName
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded == false)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest,"User Name Is Already Exist"));

            if (!await _roleManager.RoleExistsAsync(RolesConstants.User))
            {
                await _roleManager.CreateAsync(new IdentityRole(RolesConstants.User));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, RolesConstants.User);
            if (roleResult.Succeeded == false)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest));

            string token = await _authenticationService.GenerateToken(user);

            // Send Email
            await _emailService.SendEmailAsync(user.Email, $"🎉 Welcome aboard, {registerDto.FirstName}!", $"🎓 Your learning journey starts here. Let’s grow your skills together!");

            return new UserToReturnDto
            {
                FullName = user.FullName,
                Token = token
            };
        }

        [HttpPost("UserLogin")]
        public async Task<ActionResult<UserToReturnDto>> UserLogin(LoginDto adminLoginDto)
        {
            var user = await _userManager.FindByEmailAsync(adminLoginDto.Email);
            if (user == null)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Email or Password are false"));

            var result = await _userManager.CheckPasswordAsync(user, adminLoginDto.Password);
            if (result == false)
                return Unauthorized(new ApiResponse(StatusCodes.Status401Unauthorized, "Email or Password are false"));

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(RolesConstants.User)) 
                return Unauthorized(new ApiResponse(StatusCodes.Status403Forbidden, "You are not allowed to login"));

            string token = await _authenticationService.GenerateToken(user);

            return new UserToReturnDto
            {
                FullName = user.FullName,
                Token = token
            };
        }


        [HttpGet("Google-Login")]
        public IActionResult ExternalLoginGoogle()
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginGoogleCallback), "Account");
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl);
            return Challenge(properties, "Google");
        }


        [HttpGet("ExternalLoginGoogleCallback")]
        public async Task<IActionResult> ExternalLoginGoogleCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return Redirect("/login-failed");

            // Sign in the user with this external login provider if the user already has a login
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
            AppUser user;

            if (result.Succeeded)
            {
                user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            }
            else
            {
                // If the user does not have an account, create one
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                var name = info.Principal.FindFirstValue(ClaimTypes.Name);

                user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new AppUser { UserName = email, Email = email, FullName = name };
                    await _userManager.CreateAsync(user);
                    await _userManager.AddLoginAsync(user, info);
                    await _userManager.AddToRoleAsync(user, RolesConstants.User);
                }
            }

            // Issue JWT from your service
            var token = await _authenticationService.GenerateToken(user);

            // Here you can redirect with token
            return Redirect($"http://localhost:5173/auth-callback#token={token}");
        }


        [HttpGet("Microsoft-Login")]
        public IActionResult ExternalLoginMicrosoft()
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginMicrosoftCallback), "Account");
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Microsoft", redirectUrl);
            return Challenge(properties, "Microsoft");
        }


        [HttpGet("externallogincallback")]
        public async Task<IActionResult> ExternalLoginMicrosoftCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return Redirect("/login-failed");

            // Sign in the user with this external login provider if the user already has a login
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, false);
            AppUser user;

            if (result.Succeeded)
            {
                user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            }
            else
            {
                // If the user does not have an account, create one
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                var name = info.Principal.FindFirstValue(ClaimTypes.Name);

                user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new AppUser { UserName = email, Email = email, FullName = name };
                    await _userManager.CreateAsync(user);
                    await _userManager.AddLoginAsync(user, info);
                    await _userManager.AddToRoleAsync(user, RolesConstants.User);
                }
            }

            // Issue JWT from your service
            var token = await _authenticationService.GenerateToken(user);

            // Here you can redirect with token
            return Redirect($"http://localhost:5173/auth-callback#token={token}");
        }

    }

}
