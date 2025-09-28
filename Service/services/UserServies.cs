
using AutoMapper;
using Common.Dto;
using Repository.Entities;
using Repository.Interfaces;
using Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service.services
{
    public class UserServices : IUserServies
    {
        private readonly IRepository<User> IRepositoryInjection;
        private readonly IMapper mapper;

        public UserServices(IRepository<User> repository, IMapper mapper)
        {
            this.IRepositoryInjection = repository;
            this.mapper = mapper;
        }

        public async Task<UserDto> AddItem(UserDto item)
        {
            // Validation check: Ensure the user does not already exist
            var existingUsers = await IRepositoryInjection.GetAll();
            if (existingUsers.Any(u => u.Email == item.Email)) // Assuming Mail is unique for user identification
            {
                throw new InvalidOperationException("User already exists. Cannot register again.");
            }

            var userEntity = mapper.Map<UserDto, User>(item);
            var addedUser = await IRepositoryInjection.AddItem(userEntity);
            return mapper.Map<User, UserDto>(addedUser);
        }

        public async Task DeleteItem(int id)
        {
            var user = await IRepositoryInjection.GetById(id);
            if (user == null)
            {
                throw new Exception($"User with ID {id} not found.");
            }
            await IRepositoryInjection.DeleteItem(id);
        }

        public async Task<List<UserDto>> GetAll()
        {
            var users = await IRepositoryInjection.GetAll();
            return mapper.Map<List<User>, List<UserDto>>(users);
        }

        public async Task<UserDto> GetById(int id)
        {
            var user = await IRepositoryInjection.GetById(id);
            if (user == null)
            {
                throw new Exception($"User with ID {id} not found.");
            }
            return mapper.Map<User, UserDto>(user);
        }

        public async Task UpdateItem(int id, UserDto item)
        {
            var existingUser = await IRepositoryInjection.GetById(id);
            if (existingUser == null)
            {
                throw new Exception($"User with ID {id} not found.");
            }

            // Here you can use additional checks if necessary, e.g., ensuring the email does not change if it's a unique identifier
            var userEntity = mapper.Map<UserDto, User>(item);
            await IRepositoryInjection.UpdateItem(id, userEntity);
        }
        public async Task<UserDto> Authenticate(string email, string password)
        {
            var users = await IRepositoryInjection.GetAll();
            var user = users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
            {
                return null;
            }
            return mapper.Map<User, UserDto>(user);
        }

       
    }
}





//using AutoMapper; // Make sure to include AutoMapper for the IMapper interface
//using Common.Dto;
//using Repository.Entities;
//using Repository.Interfaces;
//using Service.Interfaces;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Service.services
//{
//    internal class UserServies : IServies<UserDto> // Removed nested class declaration
//    {
//        private readonly IRepository<User> IRepositoryInjection; // Update this to the correct type
//        private readonly IMapper mapper;

//        public UserServies(IRepository<User> repository, IMapper mapper) // Fixed the parameter name
//        {
//            this.IRepositoryInjection = repository; // Fixed assignment
//            this.mapper = mapper;
//        }

//        public async Task<UserDto> AddItem(UserDto item) // Corrected return type
//        {
//            var userEntity = mapper.Map<UserDto, User>(item);
//            var addedUser = await IRepositoryInjection.AddItem(userEntity);
//            return mapper.Map<User, UserDto>(addedUser);
//        }

//        public async Task DeleteItem(int id)
//        {
//            await IRepositoryInjection.DeleteItem(id);
//        }

//        public async Task<List<UserDto>> GetAll()
//        {
//            var users = await IRepositoryInjection.GetAll();
//            return mapper.Map<List<User>, List<UserDto>>(users);
//        }

//        public async Task<UserDto> GetById(int id) // Correctly indented and included method
//        {
//            var user = await IRepositoryInjection.GetById(id);
//            return mapper.Map<User, UserDto>(user);
//        }

//        public async Task Update(int id, UserDto item)
//        {
//            var userEntity = mapper.Map<UserDto, User>(item);
//            await IRepositoryInjection.UpdateItem(id, userEntity);
//        }
//    }
//}
