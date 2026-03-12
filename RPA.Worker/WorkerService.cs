using Microsoft.Extensions.Hosting;
using Polly;
using Polly.Retry;
using Serilog;
using Shared.Models;
using Shared.Repositories;
using System.Net.Http.Json;

public class WorkerService : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ICotacaoRepository _repo;
    private readonly AsyncRetryPolicy _retryPolicy;

    public WorkerService(IHttpClientFactory httpClientFactory, ICotacaoRepository repo)
    {
        _httpClientFactory = httpClientFactory;
        _repo = repo;

        _retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                (ex, ts) => Log.Warning("Falha ao buscar cotação. Tentando novamente..."));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _retryPolicy.ExecuteAsync(async () =>
            {
                var client = _httpClientFactory.CreateClient("cotacao");
                var result = await client.GetFromJsonAsync<ApiResponse>("https://api.frankfurter.app/latest?from=USD&to=BRL");

                if (result?.Rates == null || !result.Rates.ContainsKey("BRL"))
                {
                    Log.Warning("Falha na API. Usando fallback.");
                    await _repo.SaveAsync(new Cotacao
                    {
                        DataColeta = DateTime.UtcNow,
                        ValorUsdBrl = 5.00m
                    });
                    return;
                }

                var valor = result.Rates["BRL"];
                await _repo.SaveAsync(new Cotacao
                {
                    DataColeta = DateTime.UtcNow,
                    ValorUsdBrl = valor
                });

                Log.Information($"Cotação coletada: USD/BRL = {valor}");
            });

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private class ApiResponse
    {        
		public Dictionary<string, decimal>? Rates { get; set; }
    }
}
