using Dapper;
using EmployeeModelPackage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace UserManagement.Models.Business_Layer
{
    public class UserManagementBL
    {
        private readonly string _connectionString;

        public UserManagementBL()
        {
            _connectionString = new ConfigurationBuilder().AddJsonFile("appsettings.json", true, false).Build().GetSection("ConnectionStrings:EmployeePortal").Value;
        }

        //public RegisterModel GetRegistrationDetails(string UserName, string Password)
        //{
        //    try
        //    {
        //        var pass = string.Empty;
        //        var EncryptPassword = EncryptStringAES(Password,"authToken");
        //        using (IDbConnection db = new SqlConnection(_connectionString))
        //        {
        //            string query = @$"select * from UserInformation where Username = '{UserName}' and Password = '{EncryptPassword}'";
        //            var employees = db.Query<RegisterModel>(query).FirstOrDefault();
        //            employees.Password =  DecryptStringAES(employees.Password, "authToken");
        //            return employees;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error fetching employee list: " + ex.Message);
        //        return new RegisterModel();
        //    }
        //}

        public RegisterModel GetRegistrationDetails(string UserName, string Password)
        {
            try
            {
                var EncryptPassword = EncryptStringAES(Password, "authToken");

                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    string query = @$"SELECT * FROM UserInformation 
                              WHERE Username = @UserName AND Password = @Password";

                    var employee = db.Query<RegisterModel>(query, new { UserName, Password = EncryptPassword }).FirstOrDefault();

                    if (employee != null)
                    {
                        employee.Password = DecryptStringAES(employee.Password, "authToken");
                        return employee;
                    }
                    return null; 
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching employee: " + ex.Message);
                return null; 
            }
        }

        public bool SaveEmployee(RegisterModel model)
        {
            try
            {
                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    string insertQuery = @"INSERT INTO UserInformation (Username, Email, PhoneNumber,Password)
                                   VALUES (@Username, @Email, @PhoneNumber,@Password)";

                    int rowsAffected = db.Execute(insertQuery, new
                    {
                        Username = model.Username,
                        Email = model.Email,
                        PhoneNumber = model.PhoneNumber,
                        Password = model.Password
                    });

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving employee: " + ex.Message);
                return false;
            }
        }
        public bool IsUserExists(string UserName)
        {
            try
            {
                using (IDbConnection db = new SqlConnection(_connectionString))
                {

                    var query = "SELECT COUNT(*) FROM UserInformation WHERE UserName = @UserName";
                    int count = db.QuerySingle<int>(query, new { UserName });
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }

        public string EncryptStringAES(string plainText, string key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16]; // simple fixed IV (for demo only, use random IV in production)

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                return Convert.ToBase64String(cipherBytes);
            }
        }

        public string DecryptStringAES(string cipherText, string key)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
                aes.IV = new byte[16]; // must match the IV used in encryption

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                return Encoding.UTF8.GetString(plainBytes);
            }
        }
    }
}





