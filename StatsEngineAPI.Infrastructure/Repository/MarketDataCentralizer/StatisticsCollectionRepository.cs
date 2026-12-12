using Microsoft.Extensions.Logging;
using StatsEngineAPI.Domain.Interfaces.Infra.Statistics;
using StatsEngineAPI.Domain.Models.Infrastructure.MarketDataCentralizer.Ibovespa;
using StatsEngineAPI.Infrastructure.Mongo;
using StatsEngineAPI.Worker.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatsEngineAPI.Infrastructure.Repository.MarketDataCentralizer
{
    public class StatisticsCollectionRepository : IStatisticsCollectionRepository
    {
        private readonly IMongoDbIntegration _mongoDbIntegration;
        private readonly ILogger<StatisticsCollectionRepository> _logger;
        private string CollectionName => "StatisticsCollection";
        public StatisticsCollectionRepository(IMongoDbIntegration mongoDbIntegration,
            ILogger<StatisticsCollectionRepository> logger)
        {
            _mongoDbIntegration = mongoDbIntegration;
            _logger = logger;
        }

        public async Task<IbovespaApiResponse?> GetAsync(Guid id)
        {
            try
            {
                return await _mongoDbIntegration.GetAsync<IbovespaApiResponse>(
                    CollectionName,
                    x => x.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[{Class}] [{Method}] Erro ao consultar cripto {Symbol}",
                    nameof(StatisticsCollectionRepository),
                    nameof(GetAsync),
                    id);
                throw;
            }
        }

        public async Task<List<IbovespaApiResponse>> GetAllAsync()
        {
            try
            {
                return await _mongoDbIntegration.GetAllAsync<IbovespaApiResponse>(CollectionName);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[{Class}] [{Method}] Erro ao consultar todas os dados de Ibovespa no banco",
                    nameof(StatisticsCollectionRepository),
                    nameof(GetAllAsync));
                throw;
            }
        }

        public async Task InsertAsync(IbovespaApiResponse obj)
        {
            try
            {
                await _mongoDbIntegration.InsertAsync(CollectionName, obj);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[{Class}] [{Method}] Erro ao inserir cripto {Symbol}",
                    nameof(StatisticsCollectionRepository),
                    nameof(InsertAsync),
                    obj?.Results);
                throw;
            }
        }

        public async Task InsertManyAsync(List<IbovespaApiResponse> objs)
        {
            try
            {
                await _mongoDbIntegration.InsertManyAsync(CollectionName, objs);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[{Class}] [{Method}] Erro ao inserir múltiplas criptos",
                    nameof(StatisticsCollectionRepository),
                    nameof(InsertManyAsync));
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                return await _mongoDbIntegration.DeleteAsync<IbovespaApiResponse>(
                    CollectionName,
                    x => x.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "[{Class}] [{Method}] Erro ao deletar cripto {Symbol}",
                    nameof(StatisticsCollectionRepository),
                    nameof(DeleteAsync),
                    id);
                throw;

            }
        }
    }
}
