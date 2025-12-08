using DotNetApiStarter.Domain.Entities;
using DotNetApiStarter.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetApiStarter.Application.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;

        public async Task<User> RegisterAsync(string username, string password, string? role = "User")
        {
            var existing = await _repo.GetByUsernameAsync(username);
            if (existing != null)
                throw new InvalidOperationException("Username already taken");

            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Username = username,
                PasswordHash = hash,
                Role = role ?? "User",
                CreatedOn = DateTime.UtcNow
            };

            return await _repo.AddAsync(user);
        }

        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);
            if (user == null) return null;

            var valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            return valid ? user : null;
        }

        public async Task<User?> GetByIdAsync(int id)
            => await _repo.GetByIdAsync(id);
    }
}
