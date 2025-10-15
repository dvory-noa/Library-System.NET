 using Repository.Entities;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Repository.Repositories
    {
        public class AuthorRepository : IRepository<Author>
        {
            private readonly IContext _dbContext;

            public AuthorRepository(IContext context)
            {
                this._dbContext = context;
            }

            public async Task<Author> AddItem(Author item)
            {
                await _dbContext.Authors.AddAsync(item);
                await _dbContext.Save();
                return item;
            }

            public async Task DeleteItem(int id)
            {
                var author = await GetById(id);
                if (author != null)
                {
                    _dbContext.Authors.Remove(author);
                    await _dbContext.Save();
                }
            }

            public async Task<List<Author>> GetAll()
            {
                return await _dbContext.Authors.ToListAsync();
            }

            public async Task<Author> GetById(int id)
            {
                return await _dbContext.Authors.FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task UpdateItem(int id, Author item)
            {
                var existingAuthor = await GetById(id);
                if (existingAuthor != null)
                {
                    existingAuthor.Name = item.Name;
                    existingAuthor.books = item.books;
                    existingAuthor.books = item.books;

                    await _dbContext.Save();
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

//namespace Repository.repositories

    //public class CustomerRepository : ICustomerRepository
    //{
    //    private readonly AdvertiserContext _dbContext;

    //    public CustomerRepository(AdvertiserContext dbContext)
    //    {
    //        _dbContext = dbContext;

    //    }
    //    public class AutherRepository:IRepository<Aurhor>
    //{
    //    //1/ database db=new database();
    //    private readonly IContext _dbContext;;
    //    public AutherRepository(IContext context)
    //    {
    //        //new database();
    //        this._dbContext = context;
    //    }
    //    public async Task<Author> AddItem(Author item)
    //    {
    //        await _dbContext.Author.Add(item);
    //        await _dbContext.Save();
    //        return item;
    //    }

    //    public async Task DeleteItem(int id)
    //    {
    //        var Author = GetById(id);

    //        if (Author != null)
    //        {
    //            await _dbContext.Author.Remove(GetById(id));
    //            await _dbContext.Save();
    //        }
    //    }

    //    public async Task<List<Author>> GetAll()
    //    {
    //        return await _dbContext.Author.ToList();
    //    }

    //    public async Task<Author> GetById(int id)
    //    {
    //        return await _dbContext.Author.FirstOrDefault(x => x.Id == id);
    //    }

    //    public async Task UpdateItem(int id, Author item)
    //    {
    //        var i = await GetById(id);
    //        if (i != null)
    //        {
    //            i.Name = item.Name;
    //            i.books = item.books;
    //            await _dbContext.Save();
    //        }

    //    }

    //}
}