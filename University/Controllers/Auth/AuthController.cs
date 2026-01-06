using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using University.Entities.Auth;
using University.Entities.DTOs.Auth;

namespace University.Controllers.Auth
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser<Guid>> _usermanager;
        private readonly RoleManager<IdentityRole> _rolemanager;
        IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly TokenOption _tokenOption;

        public AuthController(UserManager<AppUser<Guid>> usermanager, RoleManager<IdentityRole> rolemanager, IMapper mapper,IConfiguration config,TokenOption tokenOption)
        {
            _usermanager = usermanager;
            _rolemanager = rolemanager;
            _mapper = mapper;
            _config = config;
            _tokenOption = config.GetSection("TokenOptions").Get<TokenOption>(); 
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = _mapper.Map<AppUser<Guid>>(dto);
            var resultUser = await _usermanager.CreateAsync(user, dto.Password);
            if (!resultUser.Succeeded)
            {
                return BadRequest(resultUser.Errors);
            }
            await _rolemanager.CreateAsync(new IdentityRole("User"));
            var resultRole = await _usermanager.AddToRoleAsync(user, "User");
            if (!resultRole.Succeeded)
            {
                return BadRequest(resultRole.Errors);
            }
            return Ok("User registered successfully");
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            AppUser<Guid> user = await _usermanager.FindByNameAsync(dto.Username);
            if (user is null)
            {
                return NotFound("User not found");
            }
            bool isValidPassword = await _usermanager.CheckPasswordAsync(user, dto.Password);
            if (!isValidPassword)
            {
                return Unauthorized("Invalid password");
            }

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_tokenOption.SecurityKey));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
            JwtHeader header = new JwtHeader(signingCredentials);

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Email,user.Email),
                new Claim("FullName",user.FullName)
            };
            foreach (var userRole in await _usermanager.GetRolesAsync(user))
            {
                claims.Add(new Claim(ClaimTypes.Role,userRole));
            }

            JwtPayload payload=new JwtPayload(audience:_tokenOption.Audience,issuer:_tokenOption.Issuer,
                claims:claims,expires:DateTime.UtcNow.AddMinutes(_tokenOption.AccessTokenExpiration),notBefore:DateTime.UtcNow);
            JwtSecurityToken token = new JwtSecurityToken(header,payload);
            JwtSecurityTokenHandler tokenHandler= new JwtSecurityTokenHandler();
            string jwt=tokenHandler.WriteToken(token);
            return Ok(new
            {
                Token = jwt,
                StatusCode = 200
            });
        }
    }
}
