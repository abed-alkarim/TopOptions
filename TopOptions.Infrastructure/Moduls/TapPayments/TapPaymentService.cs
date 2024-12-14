
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

using TopOptions.Data;
using TopOptions.Models.General;
using TopOptions.Infrastructure.Moduls.HttpRequests;
using TopOptions.Models.Helpers;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.ViewModel.Plan;
using TopOptions.Models.Entities.Plan;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.ViewModels.User;
using TopOptions.Models.Entities.Stores;
using AutoMapper;
using RestSharp;

namespace TopOptions.Infrastructure.Moduls.TapPayments
{
    public class TapPaymentService : ITapPaymentService
    {
        private readonly IHttpRequestService _httpRequestService;
        private readonly ApplicationDbContext _context;
        private readonly TabSetting _tapSettings;
        private readonly IMapper _mapper;
        public TapPaymentService(IMapper mapper  ,IHttpRequestService httpRequestService, ApplicationDbContext context, IOptions<TabSetting> tapSettings)
        {
            _httpRequestService = httpRequestService;
			_mapper = mapper;
            _context = context;
        }
        public async Task CheckProductPayment(ResponseChargeApi dto)
        {
            var planSuccess = int.TryParse(dto.reference.order, out var planId);
            string UserId = dto.reference.transaction;
            if (planSuccess)
            {
                string values = $"Plan_{planId}_User_{dto.metadata.udf2}";
                if (values.VerifyHash(dto.metadata.udf1, _tapSettings.PublishableKey))
                {
                    var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == UserId);
                    var Plan = await _context.ProductPlan.FirstOrDefaultAsync(x => x.Id == planId);
                    User.ProductPlanId = planId;
                    await _context.PurchaseProductPlanHistory.AddAsync(new Models.Entities.Stores.PurchaseProductPlanHistory
                    {
                        UserId = UserId,
                        ProductPlanId = planId,
                        StartDate = DateTime.Now,
                        EndDate = (DateTime)GetPlanEndDate(Plan.Period),
                        PurchaseDate = DateTime.Now,
                        Amount = Plan.Price,
                        IsArchive = false,
                        IsActive = true,

                    });

                    _context.Update(User);
                    await _context.SaveChangesAsync();
                }
            }
        }

        public async Task CheckCoursePayment(ResponseChargeApi dto)
        {
            var planSuccess = int.TryParse(dto.reference.order, out var planId);
            string UserId = dto.reference.transaction;
            if (planSuccess)
            {
                string values = $"Plan_{planId}_User_{dto.metadata.udf2}";
                if (values.VerifyHash(dto.metadata.udf1, _tapSettings.PublishableKey))
                {
                    var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == UserId);
                    var Plan = await _context.ProductPlan.FirstOrDefaultAsync(x => x.Id == planId);
                    User.CoursePlanId = planId;
                    await _context.PurchaseCoursePlanHistory.AddAsync(new Models.Entities.Stores.PurchaseCoursePlanHistory
                    {
                        UserId = UserId,
                        CoursePlanId = planId,
                        PurchaseDate = DateTime.Now,
                        EndDate = DateTime.Now.AddYears(1),
                        Amount = Plan.Price,
                        IsArchive = false,
                        IsActive = true,

                    });

                    _context.Update(User);
                    await _context.SaveChangesAsync();
                }
            }
        }


        

        public async Task<bool> DeleteUserProductPlan(string userid, string userEmail)
        {
            var obj = await _context.Users.FirstOrDefaultAsync(x => x.Id == userid);
            var planSub = await _context.PurchaseProductPlanHistory.FirstOrDefaultAsync(x => x.UserId == userid && x.IsArchive != true);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");

            obj.ProductPlanId = null;
            obj.UpdatedBy = userEmail;
            obj.UpdatedAt = DateTime.Now;
            _context.Users.Update(obj);
            planSub.IsArchive = true;
            planSub.IsDelete = true;
            _context.Users.Update(obj);
            _context.PurchaseProductPlanHistory.Remove(planSub);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteUserCoursePlan(string id, string userEmail)
        {
            var obj = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            var planSub = await _context.PurchaseCoursePlanHistory.FirstOrDefaultAsync(x => x.UserId == id && x.IsArchive != true);
            if (obj == null)
                throw new OFErrorException("ItemNotFound");
            if (obj.IsDelete)
                throw new OFErrorException("ItemDeleted");

            obj.CoursePlanId = null;
            obj.UpdatedBy = userEmail;
            obj.UpdatedAt = DateTime.Now;
            _context.Users.Update(obj);
            planSub.IsDelete = true;
            planSub.IsArchive = true;
            _context.Users.Update(obj);
            _context.PurchaseCoursePlanHistory.Remove(planSub);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpgradeProduct(UpgradeProductDto dto, string CreatedBy)
        {
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == dto.Id);
            var ProductPlanId = dto.ProductPlanId;
            string UserId = dto.Id;

            if (ProductPlanId != 0 && ProductPlanId != null)
                {
                    var ProPlan = await _context.ProductPlan.FirstOrDefaultAsync(x => x.Id == ProductPlanId);

                    if (User.ProductPlanId != ProductPlanId)
                    { 
                        User.ProductPlanId = ProductPlanId;
                        await _context.PurchaseProductPlanHistory.AddAsync(new Models.Entities.Stores.PurchaseProductPlanHistory
                        {
                            UserId = UserId,
                            ProductPlanId = ProPlan.Id,
                            StartDate = DateTime.Now,
                            EndDate = dto.Duration > 0 ? DateTime.Now.AddDays(dto.Duration) : (DateTime)GetPlanEndDate(ProPlan.Period),
                            PurchaseDate = DateTime.Now,
                            Amount = 0,
                            IsArchive = false,
                            IsActive = true,
                            CreatedBy = CreatedBy
                        });

                        _context.Update(User);
                    }
                    else
                    {
                        throw new Exception(" المستخدم لديه بالفعل مشترك بهذه الخطة  ");
                    }


                } 

                await _context.SaveChangesAsync();
                return true;
         
        }
        public async Task<bool> UpdateProduct(UpgradeProductDto dto, string CreatedBy)
        {
            var ProductPlanId = dto.ProductPlanId;
            string UserId = dto.Id;
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == UserId);
            if (User.ProductPlanId != 0 && User.ProductPlanId != null)
            {
                var ProPlan = await _context.ProductPlan.FirstOrDefaultAsync(x => x.Id == dto.ProductPlanId);
                User.ProductPlanId = ProductPlanId;
                var existingRecord = await _context.PurchaseProductPlanHistory.Where(d => d.UserId == UserId).FirstOrDefaultAsync();
                if (existingRecord != null)
                {
                    var NewProductDuration = DateTime.Now.AddDays(dto.Duration);
                    if (NewProductDuration != existingRecord.EndDate)
                    {
                        existingRecord.EndDate = dto.Duration > 0 ? DateTime.Now.AddDays(dto.Duration) : DateTime.Now.AddMonths(1);
                    }
                    if (existingRecord.ProductPlanId != dto.ProductPlanId)
                    {
                        existingRecord.ProductPlanId = dto.ProductPlanId;
                    }
                    existingRecord.UpdatedBy = CreatedBy;
                    _context.PurchaseProductPlanHistory.Update(existingRecord);
                }
                _context.Update(User);

            }
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> UpgradeCourse(UpgradeCourseDto dto, string CreatedBy) {

            var CoursePlanId = dto.CoursePlanId;
            string UserId = dto.Id;
            var Plan = await _context.CoursePlan.FirstOrDefaultAsync(x => x.Id == dto.CoursePlanId); 
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == UserId); 

            if (CoursePlanId != 0 && CoursePlanId != null)
            {
                if (User.CoursePlanId != CoursePlanId)
                { 
                    await _context.PurchaseCoursePlanHistory.AddAsync(new Models.Entities.Stores.PurchaseCoursePlanHistory
                    {
                        UserId = UserId,
                        CoursePlanId = CoursePlanId,
                        PurchaseDate = DateTime.Now,
                        EndDate = dto.CourseDuration > 0 ? DateTime.Now.AddDays(dto.CourseDuration) : DateTime.Now.AddYears(1),
                        Amount = 0,
                        IsArchive = false,
                        IsActive = true,
                        CreatedBy = CreatedBy

                    });
                    User.CoursePlanId = CoursePlanId;
                    _context.Update(User);
                }
                else
                {
                    throw new Exception(" المستخدم لديه بالفعل مشترك بهذه الخطة  ");
                }
            } 

            await _context.SaveChangesAsync();
            return true;

        } 
        public async  Task<bool> UpdateCourse(UpgradeCourseDto dto, string CreatedBy)
        {
            var CoursePlanId = dto.CoursePlanId;
            string UserId = dto.Id;
            var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == UserId);
            if (User.CoursePlanId != 0 && User.CoursePlanId != null)
            {
                User.CoursePlanId = dto.CoursePlanId;
                var existingCourseRecord = await _context.PurchaseCoursePlanHistory.Where(d => d.UserId == UserId && d.IsArchive != true).FirstOrDefaultAsync();
                if (existingCourseRecord != null)
                {
                    var NewCourseDuration = DateTime.Now.AddDays(dto.CourseDuration);
                    if (existingCourseRecord.EndDate != NewCourseDuration)
                    {
                        existingCourseRecord.EndDate = dto.CourseDuration > 0 ? DateTime.Now.AddDays(dto.CourseDuration) : DateTime.Now.AddYears(1);
                    }
                    if (existingCourseRecord.CoursePlanId != dto.CoursePlanId)
                    {
                        existingCourseRecord.CoursePlanId = dto.CoursePlanId;
                    }
                    existingCourseRecord.UpdatedBy = CreatedBy;
                    _context.PurchaseCoursePlanHistory.Update(existingCourseRecord);
                }
                _context.Update(User);
            }
            await _context.SaveChangesAsync();
            return true;


        }

       
         


        public DateTime? GetPlanEndDate(PlanPeriod? period)
        {
            DateTime? date;
            switch (period)
            {
                case PlanPeriod.Monthly:
                    date = DateTime.Now.AddMonths(1);
                    break;
                case PlanPeriod.Yearly:
                    date = DateTime.Now.AddYears(1);
                    break;
                case PlanPeriod.Weekly:
                    date = DateTime.Now.AddDays(7);
                    break;

                default:
                    date = null;
                    break;
            }
            return date;
        }

        public async Task<ResponseDto> GetAll(Pagination pagination, Query query, bool isProductPlans)
        {
            if (isProductPlans == true)
            {
                var queryString = _context.PurchaseProductPlanHistory
                .Where(x => !x.IsArchive && (x.ProductPlanId != 0 && x.ProductPlanId != null) && (string.IsNullOrEmpty(query.GeneralSearch)));

                var dataCount = queryString.Count();
                var skipValue = pagination.GetSkipValue();

                var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                    .Select(x => new PurchaseProductPlanHistoryVm
                    {
                        Id = x.Id,
                        Amount = x.Amount,
                        EndDate = x.EndDate.Value.ToString("dd/MM/yyyy"),
                        StartDate = x.StartDate.Value.ToString("dd/MM/yyyy"),
                        IsArchive = x.IsArchive,
                        PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
                        UserName = _context.Users.Where(d => d.Id == x.UserId).Select(d => d.UserName).FirstOrDefault(),
                        ProductPlanId = (int)x.ProductPlanId,
                        PlanName = _context.ProductPlan.Where(d => d.Id == x.ProductPlanId).Select(d => d.Name).FirstOrDefault(),
                        UserId = x.UserId,
                        DayesLeft = Math.Round((x.EndDate.Value - DateTime.Now).TotalDays).ToString()

            }).ToList();

                var pages = pagination.GetPages(dataCount);
                return new ResponseDto
                {
                    data = dataList,
                    meta = new Meta
                    {
                        page = pagination.Page,
                        perpage = pagination.PerPage,
                        pages = pages,
                        total = dataCount,
                    }
                };
            }
            else
            {
                var queryString = _context.PurchaseCoursePlanHistory
                .Where(x => x.IsActive == true && (x.CoursePlanId != 0 && x.CoursePlanId != null) && x.IsArchive == false && (string.IsNullOrEmpty(query.GeneralSearch)));

                var dataCount = queryString.Count();
                var skipValue = pagination.GetSkipValue();

                var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                    .Select(x => new PurchaseCoursePlanHistoriesVm
                    {
                        Id = x.Id,
                        Amount = x.Amount,
                        IsArchive = x.IsArchive,
                        PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
                        UserName = _context.Users.Where(d => d.Id == x.UserId).Select(d => d.UserName).FirstOrDefault(),
                        CoursePlanId = (int)x.CoursePlanId,
                        PlanName = _context.CoursePlan.Where(d => d.Id == x.CoursePlanId).Select(d => d.Name).FirstOrDefault(),
                        UserId = x.UserId,
                        EndDate = x.EndDate.Value.ToString("dd/MM/yyyy"),
                        DayesLeft = Math.Round((x.EndDate.Value - DateTime.Now).TotalDays).ToString()

                    }).ToList();

                var pages = pagination.GetPages(dataCount);
                return new ResponseDto
                {
                    data = dataList,
                    meta = new Meta
                    {
                        page = pagination.Page,
                        perpage = pagination.PerPage,
                        pages = pages,
                        total = dataCount,
                    }
                };
            }
        }

        public async Task<ResponseDto> CoursesArchived(Pagination pagination, Query query)
        {

            var queryString = _context.PurchaseCoursePlanHistory
            .Where(x => x.IsArchive == true && (x.CoursePlanId != 0 && x.CoursePlanId != null) && (string.IsNullOrEmpty(query.GeneralSearch)));

            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();

            var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new PurchaseCoursePlanHistoriesVm
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    IsArchive = x.IsArchive,
                    PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
                    UserName = _context.Users.Where(d => d.Id == x.UserId).Select(d => d.UserName).FirstOrDefault(),
                    CoursePlanId = (int)x.CoursePlanId,
                    PlanName = _context.CoursePlan.Where(d => d.Id == x.CoursePlanId).Select(d => d.Name).FirstOrDefault(),
                    UserId = x.UserId,

                }).ToList();

            var pages = pagination.GetPages(dataCount);
            return new ResponseDto
            {
                data = dataList,
                meta = new Meta
                {
                    page = pagination.Page,
                    perpage = pagination.PerPage,
                    pages = pages,
                    total = dataCount,
                }
            };


        }

        public async Task<ResponseDto> ProductArchived(Pagination pagination, Query query)
        {


            var queryString = _context.PurchaseProductPlanHistory
            .Where(x => x.IsArchive == true && (x.ProductPlanId != 0 && x.ProductPlanId != null) && (string.IsNullOrEmpty(query.GeneralSearch)));

            var dataCount = queryString.Count();
            var skipValue = pagination.GetSkipValue();

            var dataList = queryString.OrderByDescending(x => x.Id).Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new PurchaseProductPlanHistoryVm
                {
                    Id = x.Id,
                    Amount = x.Amount,
                    EndDate = x.EndDate.Value.ToString("dd/MM/yyyy"),
                    StartDate = x.StartDate.Value.ToString("dd/MM/yyyy"),
                    IsArchive = x.IsArchive,
                    PurchaseDate = x.PurchaseDate.Value.ToString("dd/MM/yyyy"),
                    UserName = _context.Users.Where(d => d.Id == x.UserId).Select(d => d.UserName).FirstOrDefault(),
                    ProductPlanId = (int)x.ProductPlanId,
                    PlanName = _context.ProductPlan.Where(d => d.Id == x.ProductPlanId).Select(d => d.Name).FirstOrDefault(),
                    UserId = x.UserId,

                }).ToList();

            var pages = pagination.GetPages(dataCount);
            return new ResponseDto
            {
                data = dataList,
                meta = new Meta
                {
                    page = pagination.Page,
                    perpage = pagination.PerPage,
                    pages = pages,
                    total = dataCount,
                }
            };

        }

        public async Task<string> CreateTapUrlCoursePayment(int planId, string userId, string url)
        {
            var plan = await _context.CoursePlan.FirstOrDefaultAsync(x => x.Id == planId);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            string values = $"Plan_{plan.Id}_User_{userId}_";
            var key = values.GenerateHashString(_tapSettings.PublishableKey);
            var reqBody = new ChargeRequestDto
            {
                amount = (decimal)plan.Price,
                currency = "USD",
                threeDSecure = true,
                save_card = false,
                description = $" ! المتميزة    {plan.Name}    شراء   ",
                statement_descriptor = "statement_descriptor",
                metadata = new Metadata
                {
                    udf1 = key,
                    udf2 = userId
                },
                reference = new Reference
                {
                    transaction = userId + "",
                    order = plan.Id + ""
                },
                receipt = new Receipt
                {
                    email = true,
                    sms = false
                },
                customer = new Customer
                {
                    first_name = user.FullName,
                    middle_name = user.FullName,
                    last_name = user.FullName,
                    email = user.Email,
                    //phone = new Phone
                    //{
                    //    country_code = "970", //user.PhoneNumber.Substring(0,3),
                    //    number = "595168028" //user.PhoneNumber.Substring(3)
                    //}
                },
                merchant = new Merchant
                {
                    id = ""
                },
                source = new Source
                {
                    id = "src_all"
                },
                post = new Post
                {
                    url = url + "/Plan/CheckPayment",
                },
                redirect = new Redirect
                {
                    url = url
                }
            };

            var client = new RestClient(_tapSettings.ChargeLink);
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("content-type", "application/json");
            request.AddHeader("authorization", "Bearer " + _tapSettings.SecretKey);
            request.AddParameter("application/json", JsonConvert.SerializeObject(reqBody), ParameterType.RequestBody);
            var response = client.Execute(request);
            var res = JsonConvert.DeserializeObject<ResponseChargeApi>(response.Content);
            return res.transaction.url;
        }

        public async Task<string> CreateTapUrlPrdouctPayment(int planId, string userId, string url)
        {
            var plan = await _context.ProductPlan.FirstOrDefaultAsync(x => x.Id == planId);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            string values = $"Plan_{plan.Id}_User_{userId}_";
            var key = values.GenerateHashString(_tapSettings.PublishableKey);
            var reqBody = new ChargeRequestDto
            {
                amount = (decimal)plan.Price,
                currency = "USD",
                threeDSecure = true,
                save_card = false,
                description = $" ! المتميزة    {plan.Name}    شراء   ",
                statement_descriptor = "statement_descriptor",
                metadata = new Metadata
                {
                    udf1 = key,
                    udf2 = userId
                },
                reference = new Reference
                {
                    transaction = userId + "",
                    order = plan.Id + ""
                },
                receipt = new Receipt
                {
                    email = true,
                    sms = false
                },
                customer = new Customer
                {
                    first_name = user.FullName,
                    middle_name = user.FullName,
                    last_name = user.FullName,
                    email = user.Email,
                    //phone = new Phone
                    //{
                    //    country_code = "970", //user.PhoneNumber.Substring(0,3),
                    //    number = "595168028" //user.PhoneNumber.Substring(3)
                    //}
                },
                merchant = new Merchant
                {
                    id = ""
                },
                source = new Source
                {
                    id = "src_all"
                },
                post = new Post
                {
                    url = url + "/Plan/CheckPayment",
                },
                redirect = new Redirect
                {
                    url = url
                }
            };

            var client = new RestClient(_tapSettings.ChargeLink);
            var request = new RestRequest();
            request.Method = Method.Post;
            request.AddHeader("content-type", "application/json");
            request.AddHeader("authorization", "Bearer " + _tapSettings.SecretKey);
            request.AddParameter("application/json", JsonConvert.SerializeObject(reqBody), ParameterType.RequestBody);
            var response = client.Execute(request);
            var res = JsonConvert.DeserializeObject<ResponseChargeApi>(response.Content);
            return res.transaction.url;
        }

        public async Task ArchiveExpiredCoursePlansAsync()
        {
            var now = DateTime.Now;

            var expiredPlans = await _context.PurchaseCoursePlanHistory
                .Where(p => p.IsArchive == false && p.EndDate <= now)
                .ToListAsync();

            foreach (var plan in expiredPlans)
            {
                plan.IsArchive = true;
                _context.PurchaseCoursePlanHistory.Update(plan);
            }

            await _context.SaveChangesAsync();
        }
        public async Task ArchiveExpiredProductPlansAsync()
        {
            var now = DateTime.Now;

            var expiredPlans = await _context.PurchaseProductPlanHistory
                .Where(p => p.IsArchive == false && p.EndDate <= now)
                .ToListAsync();

            foreach (var plan in expiredPlans)
            {
                plan.IsArchive = true;
                _context.PurchaseProductPlanHistory.Update(plan);
            }

            await _context.SaveChangesAsync();
        }
    }
}
