using System;
using System.Collections.Generic;
using System.Text;
using SierraMikrotikMonitoring.Repositories;
using BCrypt.Net;

namespace SierraMikrotikMonitoring.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public bool Login(string usernameOrEmail, string password)
        {
            var user = _userRepository.GetByUsernameOrEmail(usernameOrEmail);

            if(user == null)
            {
                return false;
            }

            return BCrypt.Net.BCrypt.Verify(password, user.Password);
        }

    }
}
