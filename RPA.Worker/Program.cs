using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Shared.Repositories;

Host.CreateDefaultBuilder(args)
    .UseSerilog((ctx, cfg) =>
    {
        cfg.WriteTo.Console();
        cfg.MinimumLevel.Debug();
    })
    .ConfigureServices((ctx, services) =>
    {
        services.AddSingleton<ICotacaoRepository>(sp =>
			new CotacaoRepository(Path.Combine(AppContext.BaseDirectory, "cotacoes.db")));

        services.AddHttpClient("cotacao");
        services.AddHostedService<WorkerService>();
    })
    .Build()
    .Run();
