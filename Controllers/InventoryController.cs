using System.Data;
using System.Diagnostics;
using System.IO;
using InventorySystem.Classes;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    // API Controller for managing inventory
    [ApiController]
    [Route("Inventory")]
    public class InventoryController : Controller
    {
        // Injected dependencies: logger, database handler, token validation, blob storage service
        private readonly ILogger<InventoryController> _logger;
        private readonly SqlDatabaseHandler _dbHandler;
        private readonly BaseController _baseController;
        private readonly IAzureBlobStorageService _azureBlobStorageService;

        // Constructor to initialize the injected services
        public InventoryController(ILogger<InventoryController> logger, SqlDatabaseHandler dbHandler, TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor, IAzureBlobStorageService azureBlobStorageService)
        {
            _logger = logger;
            _dbHandler = dbHandler;
            _baseController = new BaseController(tokenValidationService, httpContextAccessor);
            _azureBlobStorageService = azureBlobStorageService;
        }

        // Action to load the Index view
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Inventory";  // Sets the active page to Inventory for UI purposes
            return View();
        }

        // Action to load the Items view (for managing items)
        [Route("Items")]
        public IActionResult Items()
        {
            return View();  // Loads Items view
        }

        // Action to handle product addition via POST request
        [HttpPost("AddProduct")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Token validation filter applied to this action
        public IActionResult AddProduct([FromBody] InventoryModel product)
        {
            string fileUrl = "";  // URL for the image (if uploaded)

            // Validate token for the request
            if (!_baseController.ValidateToken(out string errorMessage))
            {
                return Unauthorized(new { statusCode = 401, message = errorMessage });  // Return 401 if token is invalid
            }

            // Check if the model is valid
            if (ModelState.IsValid)
            {
                // Construct the dictionary to insert the product into the database
                var productData = new Dictionary<string, object>
                {
                    { "ProductName", product.ProductName },
                    { "Category", product.Category },
                    { "BuyingPrice", product.BuyingPrice },
                    { "Quantity", product.Quantity },
                    { "Unit", product.Unit },
                    { "ExpiryDate", product.ExpiryDate.AddDays(1) },  // Add a day to expiry date to ensure it’s correctly handled
                    { "ImageLink", fileUrl },
                    { "Threshold", product.Threshold }
                };

                // Insert the product into the database and return a success message
                bool isInserted = _dbHandler.InsertIntoTable("Products", productData);

                if (isInserted)
                {
                    return Json(new { statusCode = 200, message = "Product was successfully added." });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "There was an error inserting the product into the database." });
                }
            }

            // If model state is invalid, return validation errors
            var validationErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { statusCode = 400, message = string.Join(" ", validationErrors) });
        }

        // Action to handle product update via POST request
        [HttpPost("UpdateProduct")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Token validation filter applied to this action
        public IActionResult UpdateProduct([FromBody] InventoryModel product)
        {
            // Check if the model is valid
            if (ModelState.IsValid)
            {
                var productData = new Dictionary<string, object>();

                // Add fields to update if they have valid values
                if (!string.IsNullOrEmpty(product.ProductName))
                {
                    productData.Add("ProductName", product.ProductName);
                }

                if (!string.IsNullOrEmpty(product.Category))
                {
                    productData.Add("Category", product.Category);
                }

                if (product.Quantity >= 0)
                {
                    productData.Add("Quantity", product.Quantity);
                }

                if (product.BuyingPrice > 0)
                {
                    productData.Add("BuyingPrice", product.BuyingPrice);
                }

                if (product.Threshold >= 0)
                {
                    productData.Add("Threshold", product.Threshold);
                }

                if (!string.IsNullOrEmpty(product.Unit))
                {
                    productData.Add("Unit", product.Unit);
                }

                if (product.ExpiryDate != default)
                {
                    productData.Add("ExpiryDate", product.ExpiryDate.AddDays(1));  // Add a day to expiry date
                }

                // Check if there are any fields to update
                if (productData.Count == 0)
                {
                    return Json(new { statusCode = 400, message = "No fields to update." });
                }

                // Update the product in the database and return success message
                bool isUpdated = _dbHandler.UpdateTable("Products", product.Id, productData);

                if (isUpdated)
                {
                    return Json(new { statusCode = 200, message = "Product was successfully updated." });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "There was an error updating the product." });
                }
            }

            // Return validation errors if model state is invalid
            var validationErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { statusCode = 400, message = string.Join(" ", validationErrors) });
        }

        // Action to get all products via GET request
        [HttpGet("GetAllProducts")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Token validation filter applied to this action
        public IActionResult GetAllProducts()
        {
            try
            {
                // Retrieve all products from the database
                DataTable productsTable = _dbHandler.SelectFromTable("PRODUCTS");

                if (productsTable != null && productsTable.Rows.Count > 0)
                {
                    // Map the retrieved data to InventoryModel objects and return them
                    var productsList = productsTable.AsEnumerable()
                        .Select(row => new InventoryModel
                        {
                            Id = row.Field<int>("Id"),
                            ProductName = row.Field<string>("ProductName"),
                            Category = row.Field<string>("Category"),
                            BuyingPrice = row.Field<decimal>("BuyingPrice"),
                            Quantity = row.Field<int>("Quantity"),
                            Unit = row.Field<string>("Unit"),
                            Threshold = row.Field<int>("Threshold"),
                            ExpiryDate = row.Field<DateTime>("ExpiryDate"),
                            ImageLink = row.Field<string>("ImageLink")
                        }).ToList();

                    return Json(new { statusCode = 200, message = "Products retrieved successfully.", data = productsList });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "No products found in the database." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }

        // Action to get a specific product by its ID
        [HttpGet("GetProductById/{id}")]
        public IActionResult GetProductById(int id)
        {
            try
            {
                // Retrieve the product by its ID
                DataTable productTable = _dbHandler.SelectFromTableById("Products", id);

                if (productTable != null && productTable.Rows.Count > 0)
                {
                    // Map the retrieved data to an InventoryModel object and return it
                    var product = productTable.AsEnumerable()
                        .Select(row => new InventoryModel
                        {
                            Id = row.Field<int>("Id"),
                            ProductName = row.Field<string>("ProductName"),
                            Category = row.Field<string>("Category"),
                            BuyingPrice = row.Field<decimal>("BuyingPrice"),
                            Quantity = row.Field<int>("Quantity"),
                            Unit = row.Field<string>("Unit"),
                            Threshold = row.Field<int>("Threshold"),
                            ExpiryDate = row.Field<DateTime>("ExpiryDate"),
                            ImageLink = row.Field<string>("ImageLink")
                        }).FirstOrDefault();

                    return Json(new { statusCode = 200, message = "Product retrieved successfully.", data = product });
                }
                else
                {
                    return Json(new { statusCode = 400, message = "Product not found." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }
    }
}
