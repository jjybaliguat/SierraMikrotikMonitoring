using System;
using System.Collections.Generic;
using System.Text;

namespace SierraMikrotikMonitoring.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
