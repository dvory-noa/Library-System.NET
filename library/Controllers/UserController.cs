using Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repository.Entities;
using Repository.Interfaces;
using Service.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserServies   service;
        private readonly IConfiguration config;
        public UserController(IUserServies service, IConfiguration config)
        {
            this.service = service;
            this.config = config;
        }

        // POST api/user/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLOgin userLogin)
        {
            var user = await service.Authenticate(userLogin.Email, userLogin.Password);
            if (user != null)
            {
                string token = GenerateToken(user);
                return Ok(new { Token = token });
            }
            return BadRequest("User not found, please sign in.");
        }
        private string GenerateToken(UserDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
        new Claim("id", user.Id.ToString()), // הוסף את ה-Claim
        new Claim(ClaimTypes.NameIdentifier, user.Id.HasValue ? user.Id.Value.ToString() : string.Empty),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Surname, user.Name),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

            var token = new JwtSecurityToken(
                config["Jwt:Issuer"],
                config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //public async Task<IActionResult> Post([FromBody] UserLOgin userLogin)
        //{
              
        //    if (user != null)
        //    {
        //        var token = GenerateToken(user);
        //        return Ok(token);
        //    }

        //    return BadRequest("User not found or wrong password");
        //}

        // POST api/user/register
        // POST api/user/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto user)
        {
            if (User.Identity.IsAuthenticated)
            {
                return Forbid("Logged-in users can't register again.");
            }

            var newUser = await service.AddItem(user);

            // יצירת טוקן עבור המשתמש החדש
            string token = GenerateToken(newUser);

            return CreatedAtAction(nameof(Register), new { id = newUser.Id }, new { Token = token });
        }

        // PUT api/user/myProfile
        [Authorize]
        [HttpPut("myProfile")]
        public async Task<IActionResult> UpdateOwnProfile([FromBody] UserDto userDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized();

            await service.UpdateItem(int.Parse(userId), userDto);
            return Ok();
        }
    }
}

//using Common.Dto;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.IdentityModel.Tokens;
//using Repository.Entities;
//using Service.Interfaces;
//using System.CodeDom.Compiler;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;

//// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

//namespace ModelLayer.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class UserController : ControllerBase
//    {
//        private readonly IService<UserDto> service;
//        private readonly IConfiguration config;
//        public UserController(IService<AutorDto> service, IConfiguration config)
//        {
//            this.service = service;
//            this.config = config;

//        }
      
//        // POST api/<LoginController>
//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] UserLogin user)
//        {
//           AuthorDto user1 = Authenticate(user);
//            if(user1 != null)
//            {
//                string token = GenerateToken(user1);
//                return Ok(token);
//            }
//            return BadRequest("user not found, you can sighn in");
//        }

//        private string GenerateToken(AuthorDto user)
//        {
//            var securitykey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
//            var credentials = new SigningCredentials(securitykey, SecurityAlgorithms.HmacSha256);
//            var claims = new[] {
//            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
//            new Claim(ClaimTypes.Email,user.Mail),
//            new Claim(ClaimTypes.Surname,user.Name),
//            new Claim(ClaimTypes.Role,user.Role),
//            new Claim(ClaimTypes.GivenName,user.Password)
//            };
//            var token = new JwtSecurityToken(config["Jwt:Issure"], config["Jwt:Audience"],
//                claims,
//                expires: DateTime.Now.AddMinutes(15),
//                signingCredentials: credentials);
//            return new JwtSecurityTokenHandler().WriteToken(token);
//        }
//        //אימות 
//        private AuthorDto Authenticate(UserLogin user)
//        {
//         return  service.GetAll().Result.FirstOrDefault(x=>x.Name==user.UserName.password&& x.id==user.password);
//        }


     
//        // POST api/<UserController>
//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] UserDto user)
//        {
//          //  if()?????????????/
//            {
//                return Forbid("Logged-in users can't register again.");
//            }

//            return Ok(await service.AddItem(value););
//        }
//        ///////////////////////////////////////////////////////////////

//        // PUT api/User/MyProfile
//        [Authorize]
//        [HttpPut("MyProfile")]
//        public async Task<IActionResult> UpdateOwnProfile([FromForm] UserDto value)
//        {
//            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//            if (userId == null)
//                return Unauthorized();

//            await service.Update(int.Parse(userId), value);
//            return Ok();
//        }

//    }
//}
