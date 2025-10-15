
using Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IServices<AuthorDto> service;

        public AuthorController(IServices<AuthorDto> service)
        {
            this.service = service;
        }

        // GET: api/author
        [HttpGet]
        public async Task<ActionResult<List<AuthorDto>>> GetAll()
        {
            var authors = await service.GetAll();
            return Ok(authors);
        }

        // GET: api/author/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AuthorDto>> GetById(int id)
        {
            var author = await service.GetById(id);
            if (author == null)
            {
                return NotFound(); // Return 404 if author not found
            }
            return Ok(author);
        }

        // POST: api/author
        [HttpPost]
        [Authorize(Roles = "Admin")] // Authorization check for admin
        public async Task<ActionResult<AuthorDto>> AddItem([FromForm] AuthorDto authorDto)
        {
            try
            {
                var createdAuthor = await service.AddItem(authorDto);
                return CreatedAtAction(nameof(GetById), new { id = createdAuthor.Id }, createdAuthor); // Return 201
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Return 400 for any exceptions
            }
        }

        // PUT: api/author/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Authorization check for admin
        public async Task<IActionResult> Update(int id, [FromBody] AuthorDto authorDto)
        {
            try
            {
                await service.UpdateItem(id, authorDto);
                return NoContent(); // Return 204 for success
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Return 400 for any exceptions
            }
        }

        // DELETE: api/author/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Authorization check for admin
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await service.DeleteItem(id);
                return NoContent(); // Indicate successful deletion
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message); // Return 404 if not found
            }
        }
    }
}
