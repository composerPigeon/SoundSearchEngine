using WebAPI.Domain;
using WebAPI.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<System.Threading.Lock>();
builder.Services.AddTransient<IIndexRepository, IndexLocalStorageRepository>();
builder.Services.AddTransient<IBucketRepository, BucketLocalStorageRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();
