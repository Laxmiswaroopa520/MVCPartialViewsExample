using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();         //This helps Swagger discover your endpoints (controllers + methods).

builder.Services.AddSwaggerGen(c =>             //This registers Swagger generator:;;It creates swagger.json specification;;It describes all your endpoints and ;;It prepares the UI for documentation
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Library API", Version = "v1" });
});

var app = builder.Build();

// Enable Swagger UI always (for testing)
app.UseSwagger();                                   //Generates /swagger/v1/swagger.json using your API definitions.
app.UseSwaggerUI(c =>                               //Provides a full UI interface for testing your API.
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library API V1");
    c.RoutePrefix = string.Empty; // Swagger UI at root availabe at https://localhost:7148/   instead of https://localhost:7148/swagger/index.html

});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();




// output purpose::https://localhost:7148/api/books   get all
//   https://localhost:7148/api/books/1  getby id
// https://localhost:7148/index.html  run this after running the application:: Swagger will run   it will show all the details
