using Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ModelLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IServices<UserDto> service;

        public AdminController(IServices<UserDto> service)
        {
            this.service = service;
        }

        // GET: api/admin
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAllUsers()
        {
            var users = await service.GetAll();
            return Ok(users);
        }

        // GET: api/admin/{id}
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetUserById(int id)
        {
            var user = await service.GetById(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }
            return Ok(user);
        }

        // PUT: api/admin/{id}
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserByAdmin(int id, [FromBody] UserDto value)
        {
            await service.UpdateItem(id, value);
            return Ok();
        }

        // DELETE: api/admin/{id}
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await service.GetById(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            await service.DeleteItem(id);
            return NoContent(); // Indicate successful deletion
        }
    }
}

//using Common.Dto;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Service.Interfaces;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace ModelLayer.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AdminController : ControllerBase
//    {
//        private readonly IService<UserDto> service; // Corrected type
//        private readonly IConfiguration config;

//        public AdminController(IService<UserDto> service, IConfiguration config) // Corrected parameter type
//        {
//            this.service = service;
//            this.config = config;
//        }

        // GET: api/<UserController>
//        [Authorize(Roles = "Admin")]
//        [HttpGet]
//        public async Task<List<UserDto>> Get()
//        {
//            return await service.GetAll();
//        }

//        // GET api/<UserController>/5
//        [Authorize(Roles = "Admin")]
//        [HttpGet("{id}")]
//        public async Task<UserDto> Get(int id)
//        {
//            return await service.GetById(id);
//        }

//        // PUT api/User/admin/5
//        [Authorize(Roles = "Admin")]
//        [HttpPut("admin/{id}")]
//        public async Task<IActionResult> UpdateUserByAdmin(int id, [FromBody] UserUpdate value)
//        {
//            await service.Update(id, value);
//            return Ok();
//        }

//        // DELETE api/<UserController>/5
//        [Authorize(Roles = "Admin")]
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id) // Added return type
//        {
//            await service.DeleteItem(id);
//            return NoContent(); // Indicate successful deletion
//        }
//    }
//}