using MyData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyData.Intereface
{
    public interface IUsers
    {
        Task<List<Users>> GetAllUsers();
        Task AddUsers(Users data);
        Task<Users> GetUserById(int id);
        Task EditUser (Users data);
        Task DeleteUser (int id);
    }
}
