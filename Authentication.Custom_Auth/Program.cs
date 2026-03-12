using Authentication.Custom_Auth.Services.Auth;
using Authentication.Custom_Auth.Services.Product;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Custom Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use Custom Auth Middleware
app.UseMiddleware<Authentication.Custom_Auth.Middleware.CustomAuthMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
