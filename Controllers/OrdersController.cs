using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using InventorySystem.Classes;
using InventorySystem.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    [ApiController]
    [Route("Orders")]
    public class OrdersController : Controller
    {
        private readonly ILogger<OrdersController> _logger;
        private readonly SqlDatabaseHandler _dbHandler;
        private readonly BaseController _baseController;

        // Constructor: Initializes the controller with dependencies like logging, DB handler, and token validation service.
        public OrdersController(ILogger<OrdersController> logger, SqlDatabaseHandler dbHandler, TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _dbHandler = dbHandler;
            _baseController = new BaseController(tokenValidationService, httpContextAccessor);
        }

        // Default Index action for the Orders page.
        public IActionResult Index()
        {
            ViewData["ActivePage"] = "Orders";
            return View();
        }

        // Action to display the Orders list view.
        [Route("OrdersList")]
        public IActionResult OrdersList()
        {
            return View();
        }

        // Action to add an order
        [HttpPost("AddOrder")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Filters to validate token
        public IActionResult AddOrder([FromBody] OrderModel order)
        {
            // Validate token
            if (!_baseController.ValidateToken(out string errorMessage))
            {
                return Unauthorized(new { statusCode = 401, message = errorMessage });
            }

            // If model is valid, proceed to insert order
            if (ModelState.IsValid)
            {
                try
                {
                    // Loop through each product in the order and insert the data into the Orders table
                    foreach (var product in order.Products)
                    {
                        var orderItemData = new Dictionary<string, object>
                        {
                            { "OrderDate", DateTime.Now },
                            { "OrderId", order.OrderId },
                            { "ProductId", product.ProductId },
                            { "Quantity", product.Quantity },
                            { "BuyingPrice", product.BuyingPrice }
                        };

                        // Insert product data into the Orders table
                        bool isProductInserted = _dbHandler.InsertIntoTable("Orders", orderItemData);

                        if (!isProductInserted)
                        {
                            return Json(new { statusCode = 400, message = "Error inserting product data into the database." });
                        }
                        else
                        {
                            // After inserting the order, update the product quantity in the Products table
                            DataTable productTable = _dbHandler.SelectFromTableById("Products", product.ProductId);
                            int firstQuantity = Convert.ToInt32(productTable.Rows[0]["Quantity"]);

                            var productData = new Dictionary<string, object>();
                            productData.Add("Quantity", firstQuantity - product.Quantity);

                            // Update the product quantity in the database
                            bool isUpdated = _dbHandler.UpdateTable("Products", product.ProductId, productData);
                        }
                    }

                    // Return success response after order is successfully added
                    return Json(new { statusCode = 200, message = "Order was successfully added." });
                }
                catch (Exception ex)
                {
                    // Catch any exception and return error message
                    return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
                }
            }

            // Return validation errors if the model state is invalid
            var validationErrors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { statusCode = 400, message = string.Join(" ", validationErrors) });
        }

        // Action to retrieve order by OrderId
        [HttpGet("GetOrderByOrderId/{orderId}")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Filters to validate token
        public IActionResult GetOrderByOrderId(string orderId)
        {
            try
            {
                // Fetch the order data from the database using the OrderId
                DataTable orderTable = _dbHandler.SelectFromTableByField("Orders", orderId);

                if (orderTable != null && orderTable.Rows.Count > 0)
                {
                    // Map the order data from DataTable to OrderModel
                    var order = orderTable.AsEnumerable()
                        .Select(row => new OrderModel
                        {
                            OrderId = row.Field<string>("OrderId"),
                            OrderDate = row.Field<DateTime>("OrderDate"),
                            Products = GetOrderItems(row.Field<string>("OrderId"))
                        }).FirstOrDefault();

                    // Return success response with order data
                    return Json(new { statusCode = 200, message = "Order retrieved successfully.", data = order });
                }
                else
                {
                    // Return error if order is not found
                    return Json(new { statusCode = 400, message = "Order not found." });
                }
            }
            catch (Exception ex)
            {
                // Catch any exception and return error message
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }

        // Action to retrieve all orders
        [HttpGet("GetAllOrders")]
        [ServiceFilter(typeof(TokenValidationFilter))]  // Filters to validate token
        public IActionResult GetAllOrders()
        {
            try
            {
                // Fetch all distinct orders from the database
                DataTable ordersTable = _dbHandler.SelectFromTableByDistinct("Orders", "OrderId");

                if (ordersTable != null && ordersTable.Rows.Count > 0)
                {
                    // Map the orders data from DataTable to List of OrderModels
                    var ordersList = ordersTable.AsEnumerable()
                        .Select(row => new OrderModel
                        {
                            OrderId = row.Field<string>("OrderId"),
                            OrderDate = DateTime.Now,
                            Products = GetOrderItems(row.Field<string>("OrderId"))
                        }).ToList();

                    // Return success response with orders data
                    return Json(new { statusCode = 200, message = "Orders retrieved successfully.", data = ordersList });
                }
                else
                {
                    // Return error if no orders are found
                    return Json(new { statusCode = 400, message = "No orders found in the database." });
                }
            }
            catch (Exception ex)
            {
                // Catch any exception and return error message
                return Json(new { statusCode = 400, message = $"Error: {ex.Message}" });
            }
        }

        // Helper method to fetch order items for a given orderId
        private List<OrderItem> GetOrderItems(string orderId)
        {
            // Fetch order items data from the database
            DataTable orderItemsTable = _dbHandler.SelectFromTableByField("Orders", orderId);

            // Map the order items data from DataTable to List of OrderItem
            var orderItemsList = orderItemsTable.AsEnumerable()
                .Select(row => new OrderItem
                {
                    ProductId = row.Field<int>("ProductId"),
                    Quantity = row.Field<int>("Quantity"),
                    BuyingPrice = row.Field<decimal>("BuyingPrice")
                }).ToList();

            return orderItemsList;
        }
    }
}
