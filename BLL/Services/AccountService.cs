using DAL.Models;
using DAL.Repositories;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            return await _accountRepository.LoginAsync(email, password);
        }

        public async Task<User> RegisterAsync(string email, string password, string role = "Player")
        {
            var newUser = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password), 
                Role = role,
                JoinDate = DateTime.UtcNow,
                IsActive = true
            };

            return await _accountRepository.RegisterAsync(newUser);
        }

        public bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
