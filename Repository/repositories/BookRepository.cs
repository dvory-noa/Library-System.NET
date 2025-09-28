using Repository.Entities;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Repository.Repositories
{
    public class BookRepository : IBooKRepository
    {
        private readonly IContext _dbContext;

        public BookRepository(IContext context)
        {
            this._dbContext = context;
        }

        public async Task<Book> AddItem(Book item)
        {
            await _dbContext.Books.AddAsync(item);
            await _dbContext.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var book = await GetById(id);
            if (book != null)
            {
                _dbContext.Books.Remove(book);
                await _dbContext.Save();
            }
        }

        public async Task<List<Book>> GetAll()
        {
            return await _dbContext.Books.ToListAsync();
        }

        public async Task<Book> GetById(int id)
        {
            return await _dbContext.Books.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateItem(int id, Book item)
        {
            var existingBook = await GetById(id);
            if (existingBook != null)
            {
                if (existingBook != null)
                {
                    if (!string.IsNullOrEmpty(item.Name))
                    {
                        existingBook.Name = item.Name;
                    }
                    if(item.IsReturn==true|| item.IsReturn==false)
                    existingBook.IsReturn = item.IsReturn; // Assuming 'Lend' is a property of Book

                    if (item.AuthorId != null) // Assuming AuthorId is a nullable type
                    {
                        existingBook.AuthorId = item.AuthorId;
                    }

                    if (item.NumPages > 0) // Assuming NumPages should be a positive integer
                    {
                        existingBook.NumPages = item.NumPages;
                    }

                    await _dbContext.Save();
                }
            }
        }

        public async Task<List<Book>> GetByAuthor(int authorId)
        {
            return await _dbContext.Books.Where(x => x.AuthorId == authorId).ToListAsync();
        }

        public async Task<List<Book>> GetByNumPages(int numPages1)
        {
            return await _dbContext.Books.Where(x => x.NumPages >=numPages1).ToListAsync();
        }
    }
}






//using Repository.Entities;
//using Repository.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Repository.Repositories
//{
//    public class BookRepository : IRepository<Book>, IBookRepository

//    {
//          //1/ database db=new database();
//        private readonly IContext _dbcontext;
//        public BookRepository(IContext context)
//        {
//            //new database();
//            this._dbcontext = context;
//        }
//        public async Task<Book> AddItem(Book item)
//        {
//            await _dbcontext.Books.Add(item);
//            await _dbcontext.Save();
//            return item;
//        }

//        public async Task DeleteItem(int id)
//        {
//            var book=await GetById(id));
//            if (book != null)
//            {
//                await _dbcontext.Books.Remove(GetById(id));
//                await _dbcontext.Save();
//            }
//            return book;
//        }

//        public async Task<List<Book>> GetAll()
//        {
//            return _dbcontext.Books.ToList();
//        }

//        public async Task<Book> GetById(int id)
//        {
//            return await _dbcontext.Books.FirstOrDefault(x => x.Id == id);
//        }

//        public async Task UpdateItem(int id, Book item)
//        {
//            var i = await GetById(id);
//            if (i != null)
//            {
//                i.Name = item.Name;
//                i.lend.IsReturn = item.lend.IsReturn;
//                i.AutherId = item.AuthorId;
//                i.NumPages = item.NumPages;
//                _dbcontext.Save();
//            }
             
//        }

//        public async Task<List<Book>> GetByAuthor(int AuthorId)
//        {
//            return await _dbcontext.Books.Where(x=>x.Where(y=>y.AuthorId == AuthorId)).ToListAsync();
//        }

//  }
//}
