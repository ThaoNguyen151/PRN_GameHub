using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IAccountService
    {
        Task<User?> LoginAsync(string email, string password);
        Task<User> RegisterAsync(string email, string password, string role = "Player");

    }
}
