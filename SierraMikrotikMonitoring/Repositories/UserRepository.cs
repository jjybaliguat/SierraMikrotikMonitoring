using Microsoft.Data.SqlClient;
using SierraMikrotikMonitoring.Data;
using SierraMikrotikMonitoring.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SierraMikrotikMonitoring.Repositories
{
    public class UserRepository : IUserRepository
    {
        public User GetByUsernameOrEmail(string username)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"SELECT Id, Email, Username, Password
                                 FROM Users
                                 WHERE Username = @username
                                 OR Email = @username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.HasRows)
                            return null;

                        reader.Read();

                        return new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Email = reader["Email"].ToString(),
                            Username = reader["Username"].ToString(),
                            Password = reader["Password"].ToString()
                        };
                    }
                }
            }
        }

        public void Add(User user)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"INSERT INTO Users (Email, Username, Password, Created_At)
                                 VALUES (@Email, @Username, @Password, @Created_At)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = user.Email;
                    cmd.Parameters.Add("@Username", SqlDbType.VarChar).Value = user.Username;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = user.Password;
                    cmd.Parameters.Add("@Created_At", SqlDbType.DateTime).Value = DateTime.Now;

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool isExists(string email, string username)
        {
            using (SqlConnection conn = Database.GetConnection())
            {
                conn.Open();

                string query = @"SELECT COUNT(1)
                                 FROM Users
                                 WHERE Email = @email
                                 OR Username = @username";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                    cmd.Parameters.Add("@username", SqlDbType.VarChar).Value = username;

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
