using CodePulse.API.Models.DTO;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository _tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager,ITokenRepository tokenRepository)
        {
            this.userManager = userManager;
            this._tokenRepository = tokenRepository;
        }
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LogInRequestDto request)
        {
            var identityUser=await userManager.FindByEmailAsync(request.Email);
            if (identityUser is not null) 
            {
                var checkPasswordResult=await userManager.CheckPasswordAsync(identityUser,request.Password);
                if (checkPasswordResult)
                {
                    var roles=await userManager.GetRolesAsync(identityUser);

                    var token= _tokenRepository.CreateJwtToken(identityUser,roles.ToList());

                    var response = new LogInResponseDto()
                    { 
                    Email= request.Email,
                    Roles= roles.ToList(),
                    };
                    Response.Cookies.Append("access_token", token, new CookieOptions
                    {
                        HttpOnly= true,
                        Secure= true,
                        SameSite=SameSiteMode.Lax,
                        Expires=DateTime.UtcNow.AddMinutes(15)
                    });
                    return Ok(response);
                }
            }
            ModelState.AddModelError("","Email Or Password Incorrect");

            return ValidationProblem(ModelState);
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            //create IdentityUser Object
            var user = new IdentityUser
            { 
            UserName=request.Email?.Trim(),
            Email=request.Email?.Trim()
            };
            //Create User
          var identityResult=  await userManager.CreateAsync(user,request.Password);
            if (identityResult.Succeeded)
            {
                //Add Role to user (Reader)
                identityResult = await userManager.AddToRoleAsync(user, "Reader");
                if (identityResult.Succeeded)
                {
                    return Ok();
                }
                else
                {
                    if (identityResult.Errors.Any())
                    {
                        foreach (var error in identityResult.Errors)
                        {
                            ModelState.AddModelError("", error.Description);
                        }
                    }
                }
            }
            else
            {
                if (identityResult.Errors.Any())
                {
                    foreach (var error in identityResult.Errors)
                    {
                        ModelState.AddModelError("",error.Description);
                    }
                }
            }
            return ValidationProblem(ModelState);
        }

        [Authorize]
        [HttpGet]
        [Route("me")]
        public IActionResult UserDetails()
        {
            if (User.Identities == null || !User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }
            var response = new LogInResponseDto
            {
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Roles = User.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList()
            };

            return Ok(response);
        }

        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            //override privious cookies
            Response.Cookies.Append("access_token", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(-1)
            });
            return Ok();
        }
    }
}
