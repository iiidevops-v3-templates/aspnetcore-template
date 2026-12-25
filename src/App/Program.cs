using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks();
builder.Services.AddValidation();

var app = builder.Build();

// The container's health check calls this
app.MapHealthChecks("/health");

// The pages: / is Index in Controllers/HomeController.cs, with Views/Home/Index.cshtml
app.MapDefaultControllerRoute();

// An example of an API endpoint: replace it with your own
app.MapGet("/hello", ([StringLength(50, MinimumLength = 1)] string name = "World") => new { Message = $"Hello, {name}!" });

await app.RunAsync();
