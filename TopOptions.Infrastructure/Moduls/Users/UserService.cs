using AutoMapper; 
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using TopOptions.Data;
using TopOptions.Infrastructure.Moduls.Image;
using TopOptions.Infrastructure.Moduls.Users;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.Auth;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.User;
using TopOptions.Models.Enums;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModels.User;
using TopOptions.Infrastructure.Utility;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using TopOptions.Models.ViewModel.Plan;

namespace TopOptions.Infrastructure.Moduls.Users
{
	public class UserService : IUserService
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		private readonly IImageService _imageService;
		private readonly UserManager<TopOptionsUser> _userManager;
		private readonly SignInManager<TopOptionsUser> _signInManager;

		public UserService(ApplicationDbContext context, IMapper mapper, IImageService imageService, UserManager<TopOptionsUser> userManager, SignInManager<TopOptionsUser> signInManager)
		{
			_context = context;
			_mapper = mapper;
			_imageService = imageService;
			_userManager = userManager;
			_signInManager = signInManager;
		}

		public async Task<bool> Active(string id,  string userId)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (User == null)
				throw new OFErrorException("العنصر غير موجود");
			if (User.IsDelete)
				throw new OFErrorException("العنصر محذوف");
			User.IsLocked = !User.IsLocked;
			User.UpdatedBy = userId;
			User.UpdatedAt = DateTime.Now;
			_context.Users.Update(User);
			await _context.SaveChangesAsync();
			return User.IsLocked;
		}

		public async Task<bool> UpdateUser(string id, string userId)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (User == null)
				throw new OFErrorException("العنصر غير موجود");
			if (User.IsDelete)
				throw new OFErrorException("العنصر محذوف");
			User.IsFromManagement = !User.IsFromManagement;
			User.UpdatedBy = userId;
			User.UpdatedAt = DateTime.Now;
			_context.Users.Update(User);
			await _context.SaveChangesAsync();
			return User.IsFromManagement;
		}

		

		public async Task<UserVm> Create(CreateUserDto dto, UserType userType, string userId)
		{
			if (await _context.Users.AnyAsync(c => c.Email.ToLower().Equals(dto.Email.ToLower())))
				throw new OFErrorException("البريد الالكتروني موجود مسبقا"); 
			var user = _mapper.Map<CreateUserDto, TopOptionsUser>(dto);
			 
			 
			user.CreatedBy = userId;
			user.UserType = userType;
			user.IsActive = true;
			user.IsFromManagement = true;
			user.EmailConfirmed = true;
			user.IsDelete = false;
			user.UserPassword = dto.Password;
			await _userManager.CreateAsync(user, dto.Password);
			return _mapper.Map<TopOptionsUser, UserVm>(user);
		}
		public async Task<bool> Delete(string id, string userId)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id );
			if (User == null)
				throw new OFErrorException("ItemNotFound");
			if (User.IsDelete)
				throw new OFErrorException("ItemDeleted");
			if (UserType.Admin == User.UserType) { User.RolesId = 1; } else { User.RolesId = 2; }

			User.IsDelete = true;
			User.UpdatedBy = userId;
			User.UpdatedAt = DateTime.Now;
			_context.Users.Update(User);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> DeleteRole(string id, string userId)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (User == null)
				throw new OFErrorException("ItemNotFound");
			if (User.IsDelete)
				throw new OFErrorException("ItemDeleted");
			User.RolesId = null;
			User.UpdatedBy = userId;
			User.UpdatedAt = DateTime.Now;
			//User.IsFromManagement = false;
			_context.Users.Update(User);
			await _context.SaveChangesAsync();
			return true;
		}

		
		public async Task<ResponseDto> GetAll(Pagination pagination, bool IsFromManegent, Query query)
		{

            if (IsFromManegent)
            {
				var queryString = _context.Users
				.Where(x => x.IsFromManagement == true && (string.IsNullOrEmpty(query.GeneralSearch) || x.Email.Contains(query.GeneralSearch) || x.FullName.Contains(query.GeneralSearch) || x.UserName.Contains(query.GeneralSearch)));
				var dataCount = queryString.Count();
				var skipValue = pagination.GetSkipValue();

               
				var dataList = await queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
					.Select(x => new UserVm
					{
						Id = x.Id,
						CreatedAt = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy") : "---",
						FullName = x.FullName,
						IsActive = x.IsActive,
						IsLocked = x.IsLocked,
						PurchaseProductVm = _context.PurchaseProductPlanHistory.Include(d => d.ProductPlan).Where(p => p.UserId == x.Id)
						.Select(p => new PurchaseProductPlanHistoryVm
						{
							ProductPlanId = p.ProductPlanId,
							Amount = p.Amount,
							EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"),
							StartDate = p.StartDate.Value.ToString("dd/MM/yyyy"),
							PlanName = p.ProductPlan.Name,
							IsSubscribe = p.ProductPlanId > 0 ? true : false,
							DayesLeft = Math.Round((p.EndDate.Value - DateTime.Now).TotalDays).ToString()
						}).FirstOrDefault(),

						PurchaseCourseVm = _context.PurchaseCoursePlanHistory.Include(d => d.CoursePlan).Where(p => p.UserId == x.Id && p.IsArchive != true)
						.Select(p => new PurchaseCoursePlanHistoriesVm
						{
							CoursePlanId = p.CoursePlanId,
							IsSubscribe = p.CoursePlanId > 0 ? true : false,
							Amount = p.Amount,
							EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"),
							PurchaseDate = p.PurchaseDate.Value.ToString("dd/MM/yyyy"),
							PlanName = p.CoursePlan.Name,
							DayesLeft = Math.Round((p.EndDate.Value - DateTime.Now).TotalDays).ToString()
						}).FirstOrDefault(),

						LastSeen = x.LastSeen,
						Email = x.Email,
						UserPassword = x.UserPassword,
						PhoneNumber = x.PhoneNumber ?? "---",
						UserType = x.UserType.ToString(),
						RolesId = x.RolesId

					}).ToListAsync();
				var pages = pagination.GetPages(dataCount);
				return new ResponseDto
				{
					data = dataList,
					meta = new Models.DTOs.Helpers.Meta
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
				var queryString = _context.Users
				.Where(x => x.IsFromManagement != true && (string.IsNullOrEmpty(query.GeneralSearch) || x.Email.Contains(query.GeneralSearch) || x.FullName.Contains(query.GeneralSearch) || x.UserName.Contains(query.GeneralSearch)));
				var dataCount = queryString.Count();
				var skipValue = pagination.GetSkipValue();

				var dataList = await queryString.OrderByDescending(x => x.CreatedAt).Skip(skipValue).Take(pagination.PerPage)
					.Select(x => new UserVm
					{
						Id = x.Id,
						CreatedAt = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy") : "---",
						FullName = x.FullName,
						IsActive = x.IsActive,
						IsLocked = x.IsLocked, 
						LastSeen = x.LastSeen,
						Email = x.Email,
						UserPassword = x.UserPassword,
						PhoneNumber = x.PhoneNumber ?? "---",
						UserType = x.UserType.ToString(),
						PurchaseProductVm = _context.PurchaseProductPlanHistory.Include(d => d.ProductPlan).Where(p => p.UserId == x.Id) 
						.Select(p => new PurchaseProductPlanHistoryVm
						{
							ProductPlanId = p.ProductPlanId, 
							Amount = p.Amount,
							EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"), 
							StartDate = p.StartDate.Value.ToString("dd/MM/yyyy"),
							PlanName = p.ProductPlan.Name, 
							DayesLeft = Math.Round((p.EndDate.Value - DateTime.Now).TotalDays).ToString()
						}).FirstOrDefault(),

						PurchaseCourseVm = _context.PurchaseCoursePlanHistory.Include(d=>d.CoursePlan).Where(p => p.UserId == x.Id)
						.Select(p => new PurchaseCoursePlanHistoriesVm
						{
							CoursePlanId = p.CoursePlanId,
							Amount = p.Amount,
							EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"),
							PurchaseDate = p.PurchaseDate.Value.ToString("dd/MM/yyyy"),
							PlanName = p.CoursePlan.Name,
							DayesLeft = Math.Round((p.EndDate.Value - DateTime.Now).TotalDays).ToString()
						}).FirstOrDefault(),



					}).ToListAsync();
				var pages = pagination.GetPages(dataCount);
				return new ResponseDto
				{
					data = dataList,
					meta = new Models.DTOs.Helpers.Meta
					{
						page = pagination.Page,
						perpage = pagination.PerPage,
						pages = pages,
						total = dataCount,
					}
				};
			}

			
		}
		
	 
		public async Task<UpdateUserDto> Get(string id)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id );
			UpdateUserDto model = new UpdateUserDto()
			{
				RoleDrop = _context.Role.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.NameEn }).ToList()
			};

			if (User == null)
				throw new OFErrorException("ItemNotFound");
			if (User.IsDelete)
				throw new OFErrorException("ItemDeleted");
			return _mapper.Map<TopOptionsUser, UpdateUserDto>(User);
		}

		public async Task<UserVm> Details(string id)
		{
			var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (user == null) 
				throw new OFErrorException("ItemNotFound");
			
			if (user.IsDelete) 
				throw new OFErrorException("ItemDeleted");
			
			var purchaseCourse = await _context.PurchaseCoursePlanHistory
				.Include(d => d.CoursePlan)
				.Where(p => p.UserId == user.Id && p.IsArchive != true)
				.Select(p => new PurchaseCoursePlanHistoriesVm
				{
					CoursePlanId = p.CoursePlanId,
					IsSubscribe = p.CoursePlanId > 0 ? true : false,
					Amount = p.Amount,
					EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"),
					PurchaseDate = p.PurchaseDate.Value.ToString("dd/MM/yyyy"),
					PlanName = p.CoursePlan.Name,
					DayesLeft = ((p.EndDate.Value - p.PurchaseDate.Value).Days).ToString(),
				})
				.FirstOrDefaultAsync();

			var PurchaseProductVm = _context.PurchaseProductPlanHistory.Include(d => d.ProductPlan).Where(p => p.UserId == user.Id)
						.Select(p => new PurchaseProductPlanHistoryVm
						{
							ProductPlanId = p.ProductPlanId,
							Amount = p.Amount,
							EndDate = p.EndDate.Value.ToString("dd/MM/yyyy"),
							StartDate = p.StartDate.Value.ToString("dd/MM/yyyy"),
							PlanName = p.ProductPlan.Name,
							DayesLeft =   ((p.EndDate.Value - p.StartDate.Value).Days).ToString(),
							PurchaseDate = p.StartDate.Value.ToString("dd/MM/yyyy")
						}).FirstOrDefault();

			var userVm = _mapper.Map<TopOptionsUser, UserVm>(user);
			userVm.PurchaseCourseVm = purchaseCourse;
			userVm.PurchaseProductVm = PurchaseProductVm;

			return userVm;
		}




		public async Task<UpgradeProductDto> GetForProductPlan(string id)
		{
			var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (user == null)
				throw new OFErrorException("ItemNotFound");
			if (user.IsDelete)
				throw new OFErrorException("ItemDeleted");

			var model = _mapper.Map<TopOptionsUser, UpgradeProductDto>(user);
			var record = await _context.PurchaseProductPlanHistory.FirstOrDefaultAsync(d => d.UserId == user.Id && d.IsArchive != true);
			if (record != null && record.EndDate != null && record.StartDate != null)
			{
				model.Duration = (record.EndDate.Value - record.StartDate.Value).Days;
			}

			return model;
		}

		public async Task<UpgradeCourseDto> GetForCoursePlan(string id)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			  
			if (User == null)
				throw new OFErrorException("ItemNotFound");
			if (User.IsDelete)
				throw new OFErrorException("ItemDeleted");
			var model = _mapper.Map<TopOptionsUser, UpgradeCourseDto>(User);
			var record = await _context.PurchaseCoursePlanHistory.FirstOrDefaultAsync(d => d.UserId == User.Id && d.IsArchive != true);
			if (record != null && record.EndDate != null && record.PurchaseDate != null)
			{
				model.CourseDuration = (record.EndDate.Value - record.PurchaseDate.Value).Days;
			}
			return model;
		}


	 
		public async Task<bool> Update(UpdateUserDto dto, UserType userType, string UserEmail)
		{
			var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
			if (user == null)
				throw new OFErrorException("ItemNotFound");
			if (user.IsDelete)
				throw new OFErrorException("ItemDeleted");

			//if (await _context.Users.AnyAsync(c => c.Id != dto.Id && c.Email.ToLower().Equals(dto.Email.ToLower())))
			//	throw new OFErrorException("EmailAreadyExsist");

            user.FullName = dto.FullName;
            //user.PhoneNumber = dto.PhoneNumber;
            user.UserName = dto.Email;
			user.Email = dto.Email;
			user.NormalizedEmail = dto.Email.ToUpper();
			user.UpdatedBy = UserEmail;
			user.UpdatedAt = DateTime.Now;
			user.RolesId = dto.RolesId;
			user.UserType = userType;
			user.IsFromManagement = true;
			user.UserPassword = dto.Password;
			await _userManager.UpdateAsync(user);
			return true;
		}
	 
		public async Task<UserProfileVm> UserProfile(string id)
		{
			var User = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (User == null)
				throw new OFErrorException("ItemNotFound");
			if (User.IsDelete)
				throw new OFErrorException("ItemDeleted");
			return _mapper.Map<TopOptionsUser, UserProfileVm>(User);
		}

		public async Task<bool> UpdateProfile(string id, UserProfileVm dto)
		{
			var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (user == null)
				throw new OFErrorException("ItemNotFound");
			if (user.IsDelete)
				throw new OFErrorException("ItemDeleted");

			if (!await _context.Users.AnyAsync(x => x.UserName == dto.Email && x.Id != id))
			{
				bool needSignOut = false;
				user.FullName = dto.FullName;
				user.PhoneNumber = dto.PhoneNumber;
				user.DateOfBirdth = dto.DOP;

				 
				if (dto.Email != user.Email)
				{
					user.UserName = dto.Email;
					user.Email = dto.Email;
					user.NormalizedEmail = dto.Email;
					needSignOut = true;
				}


				_context.Users.Update(user);
				await _context.SaveChangesAsync();
				

				return true;
			}
			else
			{
				throw new OFErrorException("UserAreadyExsist");
			}
		}

		public async Task<bool> ChangePassword(string id, UserProfileVm dto)
		{
			var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
			if (user == null)
				throw new OFErrorException("ItemNotFound");
			if (user.IsDelete)
				throw new OFErrorException("ItemDeleted");

			if (dto.VerfiyPassword != dto.NewPassword)
				throw new OFErrorException("NonMatchPasswords");

			var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
			if (!result.Succeeded)
				throw new OFErrorException("InCorrectPassword");

			return false;
		}

		public async Task<bool> CheckEmail(string email)
		{
			return await _context.Users.AnyAsync(x => x.Email.ToLower().Equals(email));
		}
	}
}
