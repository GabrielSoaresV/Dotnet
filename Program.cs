using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Parte_1_Entidades.Data;
using Parte_1_Entidades.Repository;
using Parte_1_Entidades.Handlers;

var builder = WebApplication.CreateBuilder(args);

// MySQL connection
var connectionString = "server=127.0.0.2;port=3306;database=Exercicio_1;user=root;password=123456";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Parte 1 Entidades API", Version = "v1" });
});

// Dependency Injection
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<CriarClienteHandler>();
builder.Services.AddScoped<AtualizarNomeClienteHandler>();
builder.Services.AddScoped<AtualizarEmailClienteHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
