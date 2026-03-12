using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddSingleton<ICotacaoRepository>(sp =>
    new CotacaoRepository("/app/data/cotacoes.db"));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();

app.MapGet("/api/cotacoes/latest", async (ICotacaoRepository repo) =>
{
    var c = await repo.GetLatestAsync();
    return c is null ? Results.NotFound() : Results.Ok(c);
});

app.MapGet("/api/cotacoes/{data}", async (DateTime data, ICotacaoRepository repo) =>
{
    var c = await repo.GetByDateAsync(data);
    return c is null ? Results.NotFound() : Results.Ok(c);
});

app.MapGet("/health", () => "OK");

app.Run();
