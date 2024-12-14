//using AutoMapper;
 
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using TopOptions.Data;
//using TopOptions.Models.Exceptions;

//namespace TopOptions.Infrastructure.Moduls.Subscriptions
//{
//	public class SubscriptionService : ISubscriptionService
//	{
//		private readonly ApplicationDbContext _context;

//		public SubscriptionService(ApplicationDbContext context)
//		{
//			_context = context;
//		}

//		public async Task<bool> CheckFeature(int storeId, string key, bool withThrow = true)
//		{
//			var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == storeId && x.StoreType == StoreType.Subscriber);
//			if (store == null) return true;
//			var isExist = await _context.PlanFeatrues.AnyAsync(x => x.PlanId == store.PlanId && x.Key == key);
//			if (!isExist && withThrow)
//				throw new PlanErrorException(string.Format(MessageResource.FeatureNotFound, key));
//			return isExist;
//		}
		 
//		public async Task CheckProductFeature(int storeId)
//		{
//			var store = await _context.Stores.FindAsync(storeId);
//			var feature = await _context.PlanFeatrues
//				.FirstOrDefaultAsync(x => x.PlanId == store.PlanId && x.Key == AppFeatures.ActivatedProducts);

//			if (feature == null)
//				throw new PlanErrorException(string.Format(FeatureNotFound, AppFeatures.ActivatedProducts));

//			var productCount = await _context.Products
//				.CountAsync(x => x.StoreId == storeId && x.IsActive && !x.IsDelete && x.Type == Models.Enums.ItemType.Product);

//			if (productCount >= feature.Count)
//				throw new PlanErrorException(string.Format(MessageResource.FeatureCountExceeded, MessageResource.ActivatedProducts));
//		}
//		public async Task CheckDealtFeature(int storeId)
//		{
//			var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == storeId && x.StoreType == StoreType.Subscriber);
//			var feature = await _context.PlanFeatrues
//				.FirstOrDefaultAsync(x => x.PlanId == store.PlanId && x.Key == AppFeatures.ActivatedDeals);

//			if (feature == null)
//				throw new PlanErrorException(string.Format(MessageResource.FeatureNotFound, AppFeatures.ActivatedDeals));

//			var dealCount = await _context.Products
//				.CountAsync(x => x.StoreId == storeId && x.IsActive && !x.IsDelete && x.Type == Models.Enums.ItemType.Deal);

//			if (dealCount >= feature.Count)
//				throw new PlanErrorException(string.Format(MessageResource.FeatureCountExceeded, MessageResource.ActivatedDeals));

//		}
	 
//		public async Task<int> GetFeaturevValue(int storeId, string key)
//		{
//			var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == storeId);
//			var feature = await _context.PlanFeatrues
//				.FirstOrDefaultAsync(x => x.PlanId == store.PlanId && x.Key == key);
//			return feature?.Count ?? 0;
//		}
//	}
//}
