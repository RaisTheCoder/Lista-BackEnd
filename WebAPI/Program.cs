var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the Dependency Injection (DI) container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Or builder.Services.AddOpenApi() in .NET 9+

// Example: Register custom services and Database Context
// builder.Services.AddScoped<IMyService, MyService>();
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 2. Configure the HTTP request pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Or app.MapOpenApi(); with Scalar UI in .NET 9+
}

// app.UseHttpsRedirection();

// app.UseAuthentication(); // Add before Authorization if using Auth
app.UseAuthorization();

// 3. Map endpoints
app.MapControllers();

// 4. Run the application
app.Run();