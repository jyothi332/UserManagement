
using EmployeeModelPackage;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using UserManagement.Models.Application_Layer;

namespace UserManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManagementController : ControllerBase
    {
        private readonly UserManagementIL _usermanagementService;

        public UserManagementController()
        {
            _usermanagementService = new UserManagementAL();
        }

        
        [HttpGet("GetRegistrationDetails/{UserName}/{Password}")]
        public IActionResult GetRegistrationDetails(string UserName, string Password)
        {
            var response = _usermanagementService.GetRegistrationDetails(UserName , Password);
            return Ok(response);
        }

        
        [HttpPost("RegisterEmployee")]
        public IActionResult RegisterEmployee([FromBody] RegisterModel model)
        { 

            var result = _usermanagementService.SaveEmployee(model);
            return new JsonResult(result);
        }

        [HttpGet("IsUserExists/{UserName}")]
        public IActionResult IsUserExists(string UserName)
        {
            var response = _usermanagementService.IsUserExists(UserName);
            return Ok(response);
        }

        [HttpGet("PasswordChecking/{Password}")]
        public IActionResult PasswordChecking(string Password)
        {
            try
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] inputBytes = Encoding.UTF8.GetBytes(Password);
                    byte[] hashBytes = sha256.ComputeHash(inputBytes);
                    string hashedPassword = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

                    return new JsonResult(hashedPassword);
                }
            }
            catch (Exception ex)
            {
                return new JsonResult(ex.Message);
            }


        }
    }
}
