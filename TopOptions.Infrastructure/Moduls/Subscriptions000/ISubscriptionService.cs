using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TopOptions.Infrastructure.Moduls.Subscriptions
{
	public interface ISubscriptionService
	{
		Task<int> GetFeaturevValue(int storeId, string key);
		Task<bool> CheckRemoveAdsFeature(int storeId, string key, bool withThrow = true);
	}
}
