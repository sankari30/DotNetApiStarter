using DotNetApiStarter.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetApiStarter.Domain.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync(string username, string password, string? role = "User");
        Task<User?> ValidateUserAsync(string username, string password);
        Task<User?> GetByIdAsync(int id);
    }
}
