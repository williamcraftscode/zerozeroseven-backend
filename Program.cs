using Backend.Extensions;
using Backend.Seeders;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["Database:DefaultConnection"] ?? "mongodb://localhost:27017";
var databaseName = builder.Configuration["Database:DatabaseName"];

builder.Services.AddDatabaseServices(builder.Configuration);
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddMailjetServices(builder.Configuration);

builder.Services.AddApplicationServices();
builder.Services.AddHttpServices();
builder.Services.AddValidationServices();
builder.Services.AddSwaggerServices();

var app = builder.Build();

app.UseGlobalExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    await DatabaseSeeder.SeedDevelopmentDataAsync(scope.ServiceProvider);
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Secret Agent API v1");
        options.RoutePrefix = string.Empty;
    });
}

// Initialize database indexes and setup
await app.Services.InitializeDatabaseAsync();

Console.WriteLine("🎯 Secret Agent HQ is ready for operations!");

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
