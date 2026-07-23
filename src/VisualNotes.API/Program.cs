using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Configura o DbContext para usar SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=visualnotes.db"));

// 2. Libera o CORS para o Blazor conseguir fazer chamadas HTTP sem bloqueio
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("AllowBlazor");
app.UseAuthorization();
app.MapControllers();

app.Run();