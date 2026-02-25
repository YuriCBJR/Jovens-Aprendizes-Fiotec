using Projeto_Aprendizes.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurando o Banco (SQLite precisa saber o nome do arquivo aqui)
builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Configuração do Pipeline (A ordem aqui importa!)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection(); // Importante para o localhost seguro funcionar
app.UseAuthorization();

app.MapControllers();

// 3. O Run deve ser a ÚLTIMA LINHA do arquivo
app.Run();
