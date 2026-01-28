using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace InventorySystem.Controllers
{
    // This is the base controller class for your system, which inherits from ControllerBase.
    // The purpose of this class is to handle common functionality for all controllers that extend it.
    public class BaseController : ControllerBase
    {
        // Declaring two dependencies:
        private readonly TokenValidationService _tokenValidationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // The constructor injects the dependencies into the controller.
        // TokenValidationService will help to validate the access token,
        // and IHttpContextAccessor provides access to HTTP request context.
        public BaseController(TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor)
        {
            // Assigning the injected services to local variables so they can be used later.
            _tokenValidationService = tokenValidationService;
            _httpContextAccessor = httpContextAccessor;
        }

        // This method is used to validate the access token for the user.
        public bool ValidateToken(out string errorMessage)
        {
            try
            {
                // Accessing the token from the request headers (looking for "Access_Token").
                // The token is expected to be included in the request's headers.
                var token = _httpContextAccessor.HttpContext.Request.Headers["Access_Token"].FirstOrDefault();

                // If the token is not present, we set the error message and return false.
                if (string.IsNullOrEmpty(token))
                {
                    errorMessage = "Invalid session. Please login with your credentials";
                    return false;
                }

                // We validate the access token using the TokenValidationService.
                // If validation fails, we set the error message and return false.
                if (!_tokenValidationService.ValidateAccessToken(token, out int userId))
                {
                    errorMessage = "Invalid or expired session";
                    return false;
                }

                // If token is valid, we clear the error message and return true.
                errorMessage = string.Empty;
                return true;
            }
            catch (Exception)
            {
                // If an exception occurs (e.g., token validation fails or there is an error),
                // we set a generic error message and return false.
                errorMessage = "Invalid session. Please login with your credentials";
                return false;
            }
        }
    }
}
