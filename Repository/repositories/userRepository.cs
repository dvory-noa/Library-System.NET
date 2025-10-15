using Repository.Entities;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Repository.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private readonly IContext _dbcontext;

        public UserRepository(IContext context)
        {
            this._dbcontext = context;
        }

        public async Task<User> AddItem(User item)
        {
            await _dbcontext.Users.AddAsync(item);
            await _dbcontext.Save();
            return item;
        }

        public async Task DeleteItem(int id)
        {
            var user = await GetById(id);
            if (user != null)
            {
                _dbcontext.Users.Remove(user);
                await _dbcontext.Save();
            }
        }

        public async Task<List<User>> GetAll()
        {
            return await _dbcontext.Users.ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            return await _dbcontext.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateItem(int id, User item)
        {
            var existingUser = await GetById(id);
            if (existingUser != null)
            {
                existingUser.Name = item.Name;
                existingUser.Email = item.Email;
                existingUser.Password = item.Password;

                await _dbcontext.Save();
            }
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
//{
//    internal class UserRepository
//    {
//        //1/ database db=new database();
//        private readonly IContext _dbcontext;
//        public UserRepository(IContext context)
//        {
//            //new database();
//            this._dbcontext = context;
//        }
//        public async Task<user> AddItem(user item)
//        {
//            await _dbcontext.user.Add(item);
//            await _dbcontext.Save();
//            return item;
//        }

//        public async Task DeleteItem(int id)
//        {
//            var user = GetById(id);
//        if (user != null)
//        {
//            await _dbcontext.user.Remove(user);
//            await _dbcontext.Save();
//        }

//    }

//    public async Task<List<user>> GetAll()
//    {
//        return await _dbcontext.user.ToList();
//    }

//    public async Task<user> GetById(int id)
//    {
//        return await _dbcontext.user.FirstOrDefault(x => x.Id == id);
//    }

//    public async Task UpdateItem(int id, user item)
//    {
//        var i = await GetById(id);
//        if (i != null)
//        {
//            i.Name = item.Name;
//            i.Email = item.Email;
//            i.Phone = item.Phone;
//            i.Password = item.Password;

//            await _dbcontext.Save();
//        }

//    }

//}


