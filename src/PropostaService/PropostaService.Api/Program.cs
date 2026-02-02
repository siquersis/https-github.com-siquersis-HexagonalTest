
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropostaService.Application.Ports;
using PropostaService.Application.UseCases;
using PropostaService.Infrastructure;
using PropostaService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=propostas.db"));
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();
builder.Services.AddScoped<CriarPropostaUseCase>();
builder.Services.AddScoped<AlterarStatusUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.RoutePrefix = string.Empty; 
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Teste Proposta API v1");
    });
}

app.MapPost("/propostas", async (CriarPropostaUseCase uc, [FromQuery] string cliente) =>
{
    var id = await uc.ExecuteAsync(cliente);
    return Results.Ok(new { id });
});

app.MapPut("/propostas/{id:guid}/status", async (
    Guid id,
    AlterarStatusUseCase uc,
    AlterarStatusRequest request) =>
{
    await uc.ExecuteAsync(id, request.Status);
    return Results.NoContent();
});

app.Run();
