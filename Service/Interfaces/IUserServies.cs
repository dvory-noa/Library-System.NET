using Common.Dto;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Interfaces
{
    public interface IUserServies : IServices<UserDto>
    {
        Task<UserDto> Authenticate(string email, string password);

    }
}
