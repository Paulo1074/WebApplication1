// === PROGRAMA PRINCIPAL ===
// Configura a aplicação e registra a injeção de dependência
using WebApplication1.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeção de dependência: sempre que pedir ICartaRepository, entrega CartaRepository
builder.Services.AddSingleton<ICartaRepository, CartaRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
