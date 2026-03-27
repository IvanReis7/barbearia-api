using Microsoft.Extensions.Options;
using WebApi.Config;
using WebApi.Data;
using WebApi.Services;
using WebApi.Services.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔥 CONFIG DO MONGO
builder.Services.Configure<MongoSettings>(
    builder.Configuration.GetSection("MongoSettings"));

builder.Services.AddSingleton<MongoContext>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoSettings>>().Value;
    return new MongoContext(settings);
});

// 🔥 SERVICES
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<BarberService>();
builder.Services.AddScoped<BarbershopService>();
builder.Services.AddScoped<AuthService>();

// ✅ CORS (fica aqui em cima mesmo)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});


// 🚀 AQUI cria o app
var app = builder.Build();


// 👇 AGORA sim usa o CORS
app.UseCors("AllowAll");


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