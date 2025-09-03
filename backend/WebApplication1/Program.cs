using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

//Define CORS policy correctly
builder.Services.AddCors(o =>
o.AddPolicy("CorsPolicy", builder =>
{
    builder
     .WithOrigins(
        "http://localhost:4200",
        "http://localhost:4202",
        "http://localhost:8100",
        "http://localhost:8400"
       )
     .AllowAnyMethod()
     .AllowAnyHeader()
     .AllowCredentials();
}));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.Configure<OpenAiSettings>(builder.Configuration.GetSection("OpenAI"));
//builder.Services.AddHttpClient();


builder.Services.AddDbContext<AppDbContext>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("CorsPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
