using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Models.ViewModels.PricingPlans;

namespace TOOP.Infrastructure.PricingPlans
{
    public interface IPricingPlansService
    {

        Task<IEnumerable<PricingPlansVM>> GetAll();
        Task<PricingPlansVM> Get(int id);
    }
}
