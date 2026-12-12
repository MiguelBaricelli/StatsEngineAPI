using DnsClient.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StatsEngineAPI.Domain.Interfaces.Infra.Statistics;
using StatsEngineAPI.Domain.Models.Infrastructure.MarketDataCentralizer.Ibovespa;
using StatsEngineAPI.Infrastructure.MarketDataCentralizer;
using StatsEngineAPI.Worker.Models;
using System.ComponentModel;
using System.Threading;
using ZstdSharp.Unsafe;

namespace StatsEngineAPI.Worker
{
    public class StatisticsWorker : BackgroundService
    {

        private readonly IMarketDataCentralizerIntegration _marketDataCentralizerIntegration;
        private readonly IStatisticsCollectionRepository _statisticsCollectionRepository;
        private readonly ILogger<StatisticsWorker> _logger;
        private readonly IConfiguration _configuration;

        public StatisticsWorker(IMarketDataCentralizerIntegration marketDataCentralizerIntegration,
            IStatisticsCollectionRepository statisticsCollectionRepository,
            ILogger<StatisticsWorker> logger,
            IConfiguration configuration)
        {
            _marketDataCentralizerIntegration = marketDataCentralizerIntegration;
            _statisticsCollectionRepository = statisticsCollectionRepository;
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("Iniciando processo de coleta de estatisticas");

                using var timer = new PeriodicTimer(
                TimeSpan.FromMinutes(10));

                await ExecuteStatisticCollectionData(stoppingToken);

                while (!stoppingToken.IsCancellationRequested)
                {
                    await ExecuteStatisticCollectionData(stoppingToken);
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no fluxo de coleta de dados para estatisticas");
                throw;
            }

        }

        public async Task ExecuteStatisticCollectionData(CancellationToken cancellationToken)
        {
            var getSection = _configuration
                .GetSection("SymbolsMarketByStatistics")
                .GetSection("Ibovespa");

            var symbols = getSection
                .GetChildren()
                .Select(x => x.Value)
                .ToList();

            if (symbols.Count() == 0)
            {
                _logger.LogWarning("[{Class}] [{Method}] Nenhum Ativo encontrado para coleta das estatistcas",
                    nameof(StatisticsWorker),
                    nameof(ExecuteStatisticCollectionData));

                return;
            }

            List<IbovespaApiResponse> resultList = new List<IbovespaApiResponse>();

            foreach (var symbol in symbols)
            {
                if (symbol != null)
                {
                    var data = await _marketDataCentralizerIntegration.GetIbovespaData(symbol, cancellationToken);

                    if (data.Results.Count() > 0)
                    {
                        _logger.LogInformation("[{Class}] [{Method}] Coleta de estatisticas para o ativo {Symbol} ",
                        nameof(StatisticsWorker),
                        nameof(ExecuteStatisticCollectionData),
                        symbol);

                        resultList.Add(data);
                    }

                }

                continue;
            }

            await _statisticsCollectionRepository.InsertManyAsync(resultList);

            _logger.LogInformation("[{Class}] [{Method}] Coleta de estatisticas finalizada com sucesso",
                nameof(StatisticsWorker),
                nameof(ExecuteStatisticCollectionData));

        }
    }
}
