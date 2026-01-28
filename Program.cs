using System.Diagnostics;
using InventorySystem.Classes;
using InventorySystem.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<TokenValidationService>();
builder.Services.AddScoped<IAzureBlobStorageService, AzureBlobStorageService>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<TokenValidationFilter>();

// Register SqlDatabaseHandler with connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); // Assuming you have a connection string named "DefaultConnection" in your appsettings.json
builder.Services.AddScoped<SqlDatabaseHandler>(provider => new SqlDatabaseHandler(connectionString));

builder.Services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.AddDebug();
    builder.AddEventSourceLogger();
});

var app = builder.Build();

// Enable request logging for better visibility
app.Use(async (context, next) =>
{
    var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
    Console.WriteLine("Request TraceId: {TraceId} to {Path}" + traceId + context.Request.Path);
    await next.Invoke();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

//Updated 01/15/2025 Jayson Nonchalant