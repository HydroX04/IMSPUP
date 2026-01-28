using System.Diagnostics;
using InventorySystem.Classes;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Data;
using Newtonsoft.Json;
using NuGet.Protocol;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;

namespace InventorySystem.Controllers
{
    [ApiController] // Marks this controller as an API controller, enabling automatic response handling
    [Route("Login")] // Sets the route for login-related actions
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger; // Logger for logging errors and information
        private readonly SqlDatabaseHandler _dbHandler; // Database handler for interacting with the SQL database

        // Constructor to initialize dependencies (logger and database handler)
        public LoginController(ILogger<LoginController> logger, SqlDatabaseHandler dbHandler)
        {
            _logger = logger;
            _dbHandler = dbHandler;
        }

        // Action to return the login page view
        public IActionResult Index()
        {
            return View();
        }

        // Action to handle error responses (for error views)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Action to validate user credentials (email and password)
        [HttpPost("ValidateCredentials")]
        public IActionResult ValidateCredentials([FromBody] LoginRequest loginRequest)
        {
            try
            {
                // Retrieve all users from the database using SqlDatabaseHandler's SelectFromTable method
                DataTable userTable = _dbHandler.SelectFromTable("Users");

                // If users exist in the table, proceed to find a matching user
                if (userTable != null && userTable.Rows.Count > 0)
                {
                    // Find the user that matches the provided email
                    var user = userTable.AsEnumerable()
                        .FirstOrDefault(row => row.Field<string>("Email") == loginRequest.Email);

                    // Check if user exists and validate password by hashing the provided password and comparing it
                    if (user != null)
                    {
                        // Split the stored hashed password to get the salt
                        string[] hash = user.Field<string>("Password").Split("@@");
                        // Hash the provided password with the salt
                        string hashedPassword = TokenValidationService.HashPassword(loginRequest.Password, hash[1]);
                        hashedPassword += "@@" + hash[1];

                        // If the hashed password doesn't match the stored password, return invalid credentials
                        if (hashedPassword != user.Field<string>("Password"))
                        {
                            return Json(new { statusCode = 401, message = "Invalid credentials." });
                        }
                    }

                    // Check if the user account is inactive
                    if (user != null)
                    {
                        if (!user.Field<bool>("isActive"))
                        {
                            return Json(new { statusCode = 401, message = "Invalid credentials." });
                        }
                    }

                    // If user is found and credentials are valid, generate an access token and update user data
                    if (user != null)
                    {
                        // Generate a new access token
                        string accessToken = GenerateAccessToken();
                        DateTime accessCreated = DateTime.Now;
                        DateTime accessExpiry = accessCreated.AddMinutes(5);
                        int userId = user.Field<int>("Id");

                        // Prepare the data to update the user's access token and expiry
                        var updateData = new Dictionary<string, object>
                        {
                            { "Access_Token", accessToken },
                            { "Access_Created", accessCreated },
                            { "Access_Expiry", accessExpiry }
                        };

                        // Update the user's record in the database with the new access token and expiry
                        bool isUpdated = _dbHandler.UpdateTable("Users", userId, updateData);

                        // If the update is successful, return the access token and user details
                        if (isUpdated)
                        {
                            return Json(new
                            {
                                statusCode = 200,
                                message = "User successfully authenticated.",
                                accessToken = accessToken,
                                data = new UsersModel()
                                {
                                    Id = user.Field<int>("Id"),
                                    UserType = user.Field<int>("UserType"),
                                    Email = user.Field<string>("Email"),
                                    IsActive = true,
                                    Password = "", // Don't send the password in the response
                                }
                            });
                        }
                        else
                        {
                            return Json(new { statusCode = 400, message = "Error updating user data." });
                        }
                    }
                    else
                    {
                        return Json(new { statusCode = 401, message = "Invalid credentials." });
                    }
                }
                else
                {
                    return Json(new { statusCode = 401, message = "Invalid credentials." });
                }
            }
            catch (Exception ex)
            {
                // In case of an exception, return a generic error message
                return Json(new { statusCode = 500, message = $"Error: {ex.Message}" });
            }
        }

        // Method to generate a unique access token
        private string GenerateAccessToken()
        {
            string guid = Guid.NewGuid().ToString();
            return $"SESS{guid}".ToUpper(); // Prefix with "SESS" for session-based tokens
        }
    }
}
