using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspMySQL.Data;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// var host = builder.Configuration["DBHOST"] ?? "localhost";
// var port = builder.Configuration["DBPORT"] ?? "3333";
// var password = builder.Configuration["DBPASSWORD"] ?? "secret";
// var db = builder.Configuration["DBNAME"] ?? "aspnetDB";
// var user = builder.Configuration["DBUSER"] ?? "root";

// string connectionString = $"Server={host},{port};Database={db};User ID={user};Password={password};"
//         + $"TrustServerCertificate=True;";

// Console.WriteLine(connectionString);

// Add services to the container.
// Aspire injects the connection string as "aspnetDB" (the database name from AppHost)
var connectionString = builder.Configuration.GetConnectionString("aspnetDB") 
    ?? throw new InvalidOperationException("Connection string 'aspnetDB' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

builder.AddServiceDefaults();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

using (var scope = app.Services.CreateScope()) {
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<ApplicationDbContext>();    
    context.Database.Migrate();
}

app.Run();
