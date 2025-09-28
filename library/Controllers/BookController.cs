using Common.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Interfaces;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace library.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class BookController : ControllerBase
        {
            private readonly IBookService service;

            public BookController(IBookService service)
            {
                this.service = service;
            }

            // GET: api/book
            [HttpGet]
            public async Task<ActionResult<List<BookDto>>> GetAll()
            {
                return Ok(await service.GetAll());
            }

            // GET: api/Book/byAuthor?authorId=...
            [HttpGet("byAuthor")]
            public async Task<ActionResult<List<BookDto>>> GetByAuthor([FromQuery] int authorId)
            {
                var books = await service.GetByAuthor(authorId);
                if (books == null || books.Count == 0)
                {
                    return NotFound(); // Return 404 if no books are found
                }
                return Ok(books);
            }

         
            // POST
            [HttpPost]
            [Authorize] // Require authorization
            public async Task<ActionResult<BookDto>> AddItem([FromForm] BookDto value)
            {
                //if (!ModelState.IsValid)
                //{
                //    return BadRequest(ModelState); // Return 400 if input is invalid
                //}

                var path = Path.Combine(Environment.CurrentDirectory, "Images", value.ImageFile.FileName);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    await value.ImageFile.CopyToAsync(fs);
                }

                var createdBook = await service.AddItem(value);
                return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook); // Return 201
            }

            // PUT api/book/{id}
            [HttpPut("{id}")]
            [Authorize] // Require authorization
            public async Task<IActionResult> UpdateItem(int id, [FromForm] BookDto value)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); // Return 400 if input is invalid
                }

                var existingBook = await service.GetById(id);
                if (existingBook == null)
                {
                    return NotFound(); // Return 404 if the book does not exist
                }

            // Check if user is authorized to update the book
            if (User.IsInRole("Admin") || existingBook.AuthorId.ToString()== User.FindFirst("UserId")?.Value) ;
                {
                    await service.UpdateItem(id, value);
                    return NoContent(); // Return 204 to indicate success
                }
                return Forbid(); // Return 403 if the user is not authorized
            }

            // DELETE api/book/{id}
            [HttpDelete("{id}")]
            [Authorize] // Require authorization
            public async Task<IActionResult> Delete(int id)
            {
                var existingBook = await service.GetById(id);
                if (existingBook == null)
                {
                    return NotFound(); // If the book does not exist, return 404
                }

                // Check if user is authorized to delete the book
                if (User.IsInRole("Admin") || existingBook.AuthorId.ToString() == User.FindFirst("UserId")?.Value)
                {
                    await service.DeleteItem(id);
                    return NoContent(); // Indicate successful deletion
                }
                return Forbid(); // Return 403 if the user is not authorized
            }

        // GET: api/book/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetById(int id)
        {
            var book = await service.GetById(id);
            if (book == null)
            {
                return NotFound(); // Return 404 if book not found
            }
            return Ok(book);
        }



        // GET: api/Book/by-numPage?...
        [HttpGet("by-NsmPages")]
        [Authorize] // Require authorization

        public async Task<List<BookDto>> GetByNumPages([FromQuery] int numPages1)
        {
            return await service.GetByNumPages(numPages1);
        }

    }
}



    //}


//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.IO;
//using System.Threading.Tasks;

//namespace library.Controllers
//    {
//        [Route("api/[controller]")]
//        [ApiController]
//        public class BookController : Controller
//        {
//            private readonly IService<BookDto> service;

//            public BookController(IService<BookDto> service)
//            {
//                this.service = service;
//            }

//            // GET: api/book
//            [HttpGet]
//            public async Task<List<BookDto>> GetAll()
//            {
//                return await service.GetAll();
//            }

//            [HttpGet]
//            public async Task<List<BookDto>> GetByAuthor()
//            {
//                return await service.GetBooksByAuthor(AuthorId);
//            }

//            // GET: api/book/{id}
//            [HttpGet("{id}")]
//            public async Task<BookDto> GetById(int id)
//            {
//                return await service.GetById(id); // מתקן את השגיאה כאן
//            }

//            [HttpPost]
//            [Authorize]
//            public async Task<BookDto> AddItem([FromForm] BookDto book) // תיקון ל-BookDto
//            {
//                try
//                {
//                    // שמירת הקובץ בתיקיה Images
//                    var path = Path.Combine(Environment.CurrentDirectory, "Images", book.file.FileName);
//                    using (FileStream fs = new FileStream(path, FileMode.Create))
//                    {
//                        await book.file.CopyToAsync(fs); // מתקן את השגיאה כאן
//                    }

//                    return await service.AddItem(book); // שינוי מהפרמטר id ל-book
//                }
//                catch
//                {
//                    return null; // מומלץ להוסיף טיפול בשגיאות או לזרוק שגיאה
//                }
//            }

//            [HttpPut("{id}")]
//            public void Put(int id, [FromBody] BookDto book)
//            {
//                service.Update(id, book);
//            }

//            // DELETE api/book/{id}
//            [HttpDelete("{id}")]
//            public void Delete(int id)
//            {
//                service.DeleteItem(id);
//            }
//        }
//    }
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace library.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class BookController : Controller
//    {

//        private readonly IService<BooktDto> service;
//        public BookController(IService<BooktDto> service)
//        {
//            this.service = service;
//        }
//        // GET: api/<ProductController>

//        [HttpGet("{id}")]
//        public async Task<List<BookDto>> Get()
//        {
//            return await service.GetAll();
//        }

//        // GET: api/Book/byAuthor?authorId=...
//        [HttpGet("byAuthor")]
//        public async Task<List<BookDto>> GetByAuthor([FromQuery] int AutherId)
//        {
//            return await service.GetByAuthorId(int AuthorId)

//        }

//        // GET: BookController/Details/5
//        [HttpGet("{id}")]
//        public async Task<BookDto> GetById(int id)
//        {
//        }   return await service.GetById(id);





//        [HttpPost]
//        public async Task<BookDto> AddItem([FromForm] BookDto value)
//        {

//            // הכריכה ניתוב מלא של  
//            //מהתיקיה של הפרויקט שכרגע בהרצה
//            var path = Path.Combine(Environment.CurrentDirectory, "Images/", value.file.FileName);
//            using (FileStream fs = new FileStream(path, FileMode.Create))
//            {
//                await value.file.CopyToAsync(fs);

//                fs.Close();
//            }

//            return await service.AddItem(value);



//            [HttpPut("{id}")]
//            public void Put(int id, [FromBody] BookDto value)
//            {
//                service.UpdateItem(id, value);
//                using (FileStream fs = new FileStream(path, FileMode.Create))
//                {
//                    await value.file.CopyToAsync(fs);
//                    fs.Close();
//                }
//            }


//            // DELETE api/<BookController>/5
//            [HttpDelete("{id}")]
//            public void Delete(int id)
//            {
//                service.DeleteItem(id);
//                //var path = Path.Combine(Environment.CurrentDirectory, "Images/", value.file.FileName);
//                //using (FileStream fs = new FileStream(path, FileMode.Create))
//                //{
//                // ////????   await value.file.delete(fs);
//                //    fs.Close();
//                //}
//            }

//        }




