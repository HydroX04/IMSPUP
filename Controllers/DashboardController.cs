using System.Data;
using System.Diagnostics;
using InventorySystem.Classes;
using InventorySystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
    // This attribute specifies that this controller responds to API requests
    // and sets the base route to "Dashboard"
    [ApiController]
    [Route("Dashboard")]
    public class DashboardController : Controller
    {
        // Declaring dependencies that will be injected into the constructor
        private readonly ILogger<HomeController> _logger;  // Logger for logging messages
        private readonly SqlDatabaseHandler _dbHandler;    // Handles database queries
        private readonly BaseController _baseController;   // Base controller for token validation

        // Constructor that accepts the necessary dependencies for the controller
        public DashboardController(ILogger<HomeController> logger, SqlDatabaseHandler dbHandler, TokenValidationService tokenValidationService, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _dbHandler = dbHandler;
            _baseController = new BaseController(tokenValidationService, httpContextAccessor); // Initializing base controller
        }

        // Action method to render the dashboard page (GET request to "Dashboard/Index")
        [HttpGet("Index")]
        public IActionResult Index()
        {
            // Setting up a variable to track the active page
            ViewData["ActivePage"] = "Dashboard";

            // Creating a new DashboardModel to store the dashboard data
            DashboardModel dashboard = new DashboardModel();

            // Fetching data from various database tables
            DataTable ordersTable = _dbHandler.SelectFromTable("Orders");
            DataTable ProductTable = _dbHandler.SelectFromTable("Products");
            DataTable usersTable = _dbHandler.SelectFromTable("Users");

            // Converting DataTables to lists of models for easy processing
            var ordersList = ordersTable.AsEnumerable()
                .Select(row => new OrderItem
                {
                    Id = row.Field<int>("Id"),
                    Quantity = row.Field<int>("Quantity"),
                    BuyingPrice = row.Field<decimal>("BuyingPrice"),
                    ProductId = row.Field<int>("ProductId"),
                    OrderDate = row.Field<DateTime>("OrderDate")
                }).ToList();

            var productList = ProductTable.AsEnumerable()
                .Select(row => new InventoryModel
                {
                    Id = row.Field<int>("Id"),
                    ProductName = row.Field<string>("ProductName"),
                    BuyingPrice = row.Field<decimal>("BuyingPrice"),
                    Quantity = row.Field<int>("Quantity"),
                    Threshold = row.Field<int>("Threshold")
                }).ToList();

            var usersList = usersTable.AsEnumerable()
                .Select(row => new UsersModel
                {
                    Id = row.Field<int>("Id")
                }).ToList();

            // Calculating totals and inventory data
            decimal totalsales = 0;
            int purchaseditem = 0;
            int totalorders = ordersList.Count;
            foreach (var order in ordersList)
            {
                totalsales += (order.BuyingPrice * order.Quantity);  // Calculate total sales
                purchaseditem += order.Quantity;                      // Calculate total purchased items
            }

            decimal costtotal = 0;
            int totalinventory = 0;
            foreach (var product in productList)
            {
                costtotal += (product.Quantity * product.BuyingPrice);  // Calculate total cost of inventory
                totalinventory += product.Quantity;                     // Calculate total number of products in inventory
            }

            // Calculate current quantity in hand and number of users
            int quantityinhand = totalinventory;
            int numberofusers = usersList.Count;

            // Assigning calculated values to the dashboard model
            dashboard.Sales = totalsales;
            dashboard.Profit = totalsales;
            dashboard.PurchaseItem = purchaseditem;
            dashboard.Orders = totalorders;
            dashboard.Cost = costtotal;
            dashboard.QuantityInHand = quantityinhand;
            dashboard.NumberOfUsers = numberofusers;

            // Initializing a list to track low-stock items
            var lowstocks = new List<iteminventory>();

            // Creating a list to track product sales
            List<iteminventory> iteminventory = new List<iteminventory>();

            // Iterating through products and filtering orders for each product
            foreach (var product in productList)
            {
                var productfiltered = ordersList.Where(x => x.ProductId == product.Id).ToList();
                int totalquantityfiltered = 0;
                decimal totalsalesfiltered = 0;

                // Calculating total quantity sold and total sales for each product
                foreach (var item in productfiltered)
                {
                    totalquantityfiltered += item.Quantity;
                    totalsalesfiltered += (item.Quantity * item.BuyingPrice);
                }

                // Adding filtered data to the inventory list
                iteminventory.Add(new iteminventory()
                {
                    id = product.Id,
                    productname = product.ProductName,
                    stockleft = product.Quantity, // Remaining stock
                    totalsales = totalsalesfiltered // Total sales of the product
                });

                // Identifying products with low stock (below threshold)
                if (product.Quantity <= product.Threshold)
                {
                    lowstocks.Add(new iteminventory()
                    {
                        id = product.Id,
                        productname = product.ProductName,
                        stockleft = product.Quantity,
                        totalsales = totalsalesfiltered
                    });
                }
            }

            // Assigning low-stock items to the dashboard model
            dashboard.lowstocks = lowstocks;

            // Sorting products by total sales in descending order
            dashboard.sellingstocks = iteminventory.OrderByDescending(x => x.totalsales)
                .Where(x => x.totalsales > 0).ToList();

            // Preparing the list of the last 9 months for chart labels
            List<string> last9Months = new List<string>();

            // Loop to calculate the last 9 months (including the current one)
            for (int i = 0; i < 9; i++)
            {
                DateTime month = DateTime.Now.AddMonths(-i);
                last9Months.Add(month.ToString("MMM")); // Add abbreviated month names
            }
            dashboard.chartmonths = last9Months;

            // Initializing lists for total quantities and orders for the last 9 months
            List<int> totalQuantities = new List<int>();
            List<int> totalOrders = new List<int>();

            // Loop to calculate total orders and quantities for each of the last 9 months
            for (int i = 8; i >= 0; i--) // Reverse loop for chronological order
            {
                DateTime startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-i);
                DateTime endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

                var ordersInMonth = ordersList
                    .Where(o => o.OrderDate >= startOfMonth && o.OrderDate <= endOfMonth);

                // Calculating total quantity and total orders for each month
                totalQuantities.Add(ordersInMonth.Sum(o => o.Quantity));
                totalOrders.Add(ordersInMonth.Count());
            }

            // Assigning calculated values to the dashboard model
            dashboard.charttotalorders = totalOrders;
            dashboard.chartpurchaseditems = totalQuantities;

            // Reversing the order to match chronological order in the chart
            dashboard.charttotalorders.Reverse();
            dashboard.chartpurchaseditems.Reverse();

            // Returning the dashboard view with data
            return View(dashboard);
        }

        // Action method to fetch dashboard data (GET request to "Dashboard/getdash")
        [HttpGet("getdash")]
        public IActionResult DashBoard()
        {
            // The process here is similar to the "Index" method,
            // except this returns the data as JSON instead of rendering a view.

            DashboardModel dashboard = new DashboardModel();
            DataTable ordersTable = _dbHandler.SelectFromTable("Orders");
            DataTable ProductTable = _dbHandler.SelectFromTable("Products");
            DataTable usersTable = _dbHandler.SelectFromTable("Users");

            // Same data extraction and calculation process as in the Index method

            // Returning the dashboard data as a JSON response
            return Json(new { statusCode = 200, data = dashboard });
        }

        // Action method for rendering the privacy page
        public IActionResult Privacy()
        {
            return View();
        }

        // Error handling action method (for displaying error page)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
