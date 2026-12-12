using StatsEngineAPI.Domain.Models.Infrastructure.MarketDataCentralizer.Ibovespa;
using StatsEngineAPI.Worker.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatsEngineAPI.Domain.Interfaces.Infra.Statistics
{
    public interface IStatisticsCollectionRepository
    {
        Task<IbovespaApiResponse?> GetAsync(Guid id);
        Task<List<IbovespaApiResponse>> GetAllAsync();
        Task InsertAsync(IbovespaApiResponse obj);
        Task InsertManyAsync(List<IbovespaApiResponse> objs);
        Task<bool> DeleteAsync(Guid id);
    }
}
