using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.Polygon
{
    public interface IPolygonService
    {
        Task<decimal> GetLatestStockPriceAsync(string ticker);
    }
}
