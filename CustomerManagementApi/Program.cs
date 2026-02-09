var builder = WebApplication.CreateBuilder(args);


// to register controllers
builder.Services.AddControllers();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi ///openapi/v1.json //for swagger doc
builder.Services.AddOpenApi();

// Register application services
builder.Services.AddSingleton<ICustomerService, CustomerService>();

var app = builder.Build();
app.MapControllers(); 

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
