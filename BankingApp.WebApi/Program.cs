using BankingApp.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var jsonPath = Path.Combine(builder.Environment.ContentRootPath, "Database", "data.json");

// Register services
builder.Services.AddSingleton<JsonService>();
builder.Services.AddSingleton(sp => new BankService(
    sp.GetRequiredService<JsonService>(),
    jsonPath
));


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
