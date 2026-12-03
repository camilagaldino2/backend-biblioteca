using backendbiblioteca.Data;
using backendbiblioteca.Repositories;
using backendbiblioteca.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<ConexaoBanco>();

builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<LivroRepository>();

builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<LivroService>();

WebApplication app = builder.Build();
app.MapControllers();
app.Run();