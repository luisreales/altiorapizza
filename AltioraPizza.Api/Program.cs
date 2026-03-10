using AltioraPizza.Application;
using AltioraPizza.Api.Middleware;
using AltioraPizza.Infrastructure; //1. add namespace for using the infraestructure
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// 2. Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//3. Register the Infrastructure layer
//// This will trigger the AddDbContext, JWT, and Repository registrations
builder.Services.AddInfrastructure(builder.Configuration);
//Add Application
builder.Services.AddApplication();
var app = builder.Build();

// --- ADD THIS LINE HERE (Right after app is built) ---
app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication(); //4. Ensure Auth middleware is added for your JWTs
app.UseAuthorization();
app.Run();

