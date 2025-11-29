using ITI.Project.Core.DTOs;
using ITI.Project.Core.Entites.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Text;

namespace ITI.Project.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

        public AccountController(UserManager<AppUser> userManager ,IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }
        [HttpPost("Register")]
        public async Task <IActionResult> Register(RegisterDto UserFromRequest)
        {
            if (ModelState.IsValid)
            {
                AppUser user = new AppUser();
                user.UserName = UserFromRequest.UserName;
                user.Email = UserFromRequest.Email;
                IdentityResult result = 
                    await _userManager.CreateAsync(user, UserFromRequest.Password);
                if (result.Succeeded)
                {
                    return Ok("Create");  
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("Password", item.Description); 
                }
            }
            return BadRequest(ModelState);

        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto userFromRequest)
        {
            // 1. Find the user
            AppUser userFormDb = await _userManager.FindByNameAsync(userFromRequest.UserName);

            // 2. Check if user exists and password is correct
            if (userFormDb != null)
            {
                bool found = await _userManager.CheckPasswordAsync(userFormDb, userFromRequest.Password);

                if (found == true)
                {
                    //  All checks passed, generate token 
                    List<Claim> UserClaims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, userFormDb.Id),
                new Claim(ClaimTypes.Name, userFormDb.UserName)
            };

                    var UserRoles = await _userManager.GetRolesAsync(userFormDb);
                    foreach (var roleName in UserRoles)
                    {
                        UserClaims.Add(new Claim(ClaimTypes.Role, roleName));
                    }

                    var SignInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                       _configuration["JWT:SecritKey"]));
                    SigningCredentials signingCred = 
                        new SigningCredentials
                        (SignInKey, SecurityAlgorithms.HmacSha256);

                    var mytoken = new JwtSecurityToken(
                        audience: _configuration["JWT:AudienceIP"],
                        issuer: _configuration["JWT:IssuerIP"],
                        expires: DateTime.Now.AddHours(1),
                        claims: UserClaims,
                        signingCredentials: signingCred
                    );

                    //  Return the successful token response 
                    return Ok(new
                    {
                        token = new JwtSecurityTokenHandler().WriteToken(mytoken), 
                        expiration = DateTime.Now.AddHours(1)
                    });
                }
            }

            ModelState.AddModelError("Username", "username or password invaild");
            return BadRequest(ModelState);
        }

    } 
        
    }

