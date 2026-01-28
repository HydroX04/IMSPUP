using System.Data;
using System.Diagnostics;
using InventorySystem.Classes;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    [ApiController] // Marks this controller as an API controller, enabling automatic response handling
    [Route("Manage")] // Sets the route for user management actions
    public class ManageController : Controller
    {
        private readonly ILogger<ManageController> _logger; // Logger for logging errors and information
        private readonly SqlDatabaseHandler _dbHandler; // Database handler for interacting with the SQL database
        private readonly BaseController _baseController; // Base controller to handle token validation

        // Constructor to initialize dependencies (logger, database handler, and base controller)
        public ManageController(ILogger<ManageController> logger, SqlDatabaseHandler dbHandler, TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _dbHandler = dbHandler;
            _baseController = new BaseController(tokenValidationService, httpContextAccessor);
        }

        // Action to return the user management page view
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "ManageUser"; // Set the active page for navigation
            return View();
        }

        // Action to add a new user (requires a valid token)
        [HttpPost("AddUser")]
        [ServiceFilter(typeof(TokenValidationFilter))] // Token validation filter is applied
        public IActionResult AddUser([FromBody] UsersModel user)
        {
            // Validate token using the base controller's ValidateToken method
            if (!_baseController.ValidateToken(out string errorMessage))
            {
                return Unauthorized(new { statusCode = 401, message = errorMessage }); // Return Unauthorized if token is invalid
            }

            // Proceed if the model is valid
            if (ModelState.IsValid)
            {
                // Generate a salt for password hashing
                string salt = TokenValidationService.GenerateSalt();

                // Hash the user's password with the salt
                string hashedPassword = TokenValidationService.HashPassword(user.Password, salt);
                hashedPassword += "@@" + salt; // Append salt to the hashed password

                // Prepare the user data for insertion into the database
                var userData = new Dictionary<string, object>
                {
                    { "UserType", user.UserType },
                    { "Email", user.Email },
                    { "Password", hashedPassword },
                    { "CreatedDate", DateTime.Now },
                    { "IsActive", true }
                };

                // Insert the user data into the database
                bool isInserted = _dbHandler.InsertIntoTable("Users", userData);

                // Return success or failure message based on insertion result
                if (isInserted)
                {
                    return Json(new { statusCode = 200, message = "User was successfully added." });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "There was an error inserting the user into the database." });
                }
            }

            // Return validation errors if the model is invalid
            var validationErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { statusCode = 400, message = string.Join(" ", validationErrors) });
        }

        // Action to update an existing user (requires a valid token)
        [HttpPost("UpdateUser")]
        [ServiceFilter(typeof(TokenValidationFilter))] // Token validation filter is applied
        public IActionResult UpdateUser([FromBody] UsersModel user)
        {
            // Proceed if the model is valid
            if (ModelState.IsValid)
            {
                var userData = new Dictionary<string, object>();

                // If a password is provided, hash it and add it to the update data
                if (!string.IsNullOrEmpty(user.Password))
                {
                    string salt = TokenValidationService.GenerateSalt();
                    string hashedPassword = TokenValidationService.HashPassword(user.Password, salt);
                    hashedPassword += "@@" + salt;
                    userData.Add("Password", hashedPassword);
                }

                // Add other fields like IsActive and UserType to the update data
                if (user.IsActive != null)
                {
                    userData.Add("IsActive", user.IsActive);
                }

                userData.Add("UserType", user.UserType);
                userData.Add("Email", user.Email);

                // Return an error if no fields are provided for updating
                if (userData.Count == 0)
                {
                    return Json(new { statusCode = 400, message = "No fields to update." });
                }

                // Update the user's record in the database
                bool isUpdated = _dbHandler.UpdateTable("Users", user.Id, userData);

                // Return success or failure message based on the update result
                if (isUpdated)
                {
                    return Json(new { statusCode = 200, message = "User was successfully updated." });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "There was an error updating the user." });
                }
            }

            // Return validation errors if the model is invalid
            var validationErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { statusCode = 400, message = string.Join(" ", validationErrors) });
        }

        // Action to retrieve all users (requires a valid token)
        [HttpGet("GetAllUsers")]
        [ServiceFilter(typeof(TokenValidationFilter))] // Token validation filter is applied
        public IActionResult GetAllUsers()
        {
            try
            {
                // Retrieve all users from the database
                DataTable usersTable = _dbHandler.SelectFromTable("Users");

                // If users exist in the table, map them to a list of UsersModel and return them
                if (usersTable != null && usersTable.Rows.Count > 0)
                {
                    var usersList = usersTable.AsEnumerable()
                                              .Select(row => new UsersModel
                                              {
                                                  Id = row.Field<int>("Id"),
                                                  UserType = row.Field<int>("UserType"),
                                                  Email = row.Field<string>("Email"),
                                                  Password = "", // Do not return password for security
                                                  CreatedDate = row.Field<DateTime>("CreatedDate"),
                                                  IsActive = row.Field<bool>("IsActive")
                                              }).ToList();

                    return Json(new { statusCode = 200, message = "Users retrieved successfully.", data = usersList });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "No users found in the database." });
                }
            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }

        // Action to retrieve a user by their ID
        [HttpGet("GetUserById/{id}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                // Retrieve user by ID from the database
                DataTable userTable = _dbHandler.SelectFromTableById("Users", id);

                // If the user exists, map the data to a UsersModel and return it
                if (userTable != null && userTable.Rows.Count > 0)
                {
                    var user = userTable.AsEnumerable()
                        .Select(row => new UsersModel
                        {
                            Id = row.Field<int>("Id"),
                            UserType = row.Field<int>("UserType"),
                            Email = row.Field<string>("Email"),
                            Password = "", // Do not return password for security
                            CreatedDate = row.Field<DateTime>("CreatedDate"),
                            IsActive = row.Field<bool>("IsActive")
                        }).FirstOrDefault();

                    return Json(new { statusCode = 200, message = "User retrieved successfully.", data = user });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "User not found." });
                }
            }
            catch (Exception ex)
            {
                // Return error message if an exception occurs
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }
    }
}
