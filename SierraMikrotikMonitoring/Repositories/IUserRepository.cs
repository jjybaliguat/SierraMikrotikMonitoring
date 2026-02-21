using System;
using System.Collections.Generic;
using System.Text;
using SierraMikrotikMonitoring.Models;

namespace SierraMikrotikMonitoring.Repositories
{
    public interface IUserRepository
    {
        User GetByUsernameOrEmail(string usernameOrEmail);
        void Add(User user);
        bool isExists(string email, string username);
    }
}
