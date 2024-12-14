using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TopOptions.Data;
using TOOP.Infrastructure.Utility;
using TopOptions.Models.DTOs.Helpers;
using TopOptions.Models.DTOs.Role;
using TopOptions.Models.Exceptions;
using TopOptions.Models.ViewModel;
using TopOptions.Models.ViewModels.Role;
using TopOptions.Infrastructure.Utility;
using TopOptions.Models.DTOs.Permission;
using TopOptions.Models.Const;

namespace TopOptions.Infrastructure.Moduls.Role
{
    public class RoleService : IRoleService
    {

        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public RoleService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<bool> Active(int id, string userId)
        {
            var role = await _context.Role.FirstOrDefaultAsync(x => x.Id == id);
            if (role == null)
                throw new OFErrorException("ItemNotFound");
            if (role.IsDelete)
                throw new OFErrorException("ItemDeleted");
            role.IsActive = !role.IsActive;
            role.UpdatedBy = userId;
            role.UpdatedAt = DateTime.Now;
            _context.Role.Update(role);
            await _context.SaveChangesAsync();
            return role.IsActive;
        }
        public async Task<UpdateRoleDto> Get(int id)
        {
            var role = await _context.Role.FindAsync(id);
            if (role == null)
                throw new OFErrorException("ItemNotFound");
            if (role.IsDelete)
                throw new OFErrorException("ItemDeleted");
            return _mapper.Map<UpdateRoleDto>(role);
        }
        public async Task<ResponseDto> GetAll(Pagination pagination, Query query)
        {
            var skipValue = pagination.GetSkipValue();
            var queryString = _context.Role.Where(x => !x.IsDelete
            && (string.IsNullOrEmpty(query.GeneralSearch)
            || query.GeneralSearch.Contains(x.NameAr)) || query.GeneralSearch.Contains(x.NameAr));
            var dataCount = queryString.Count();
            var dataList = await queryString.Skip(skipValue).Take(pagination.PerPage)
                .Select(x => new RoleVm
                {
                    Id = x.Id,
                    CreatedAt = x.CreatedAt.HasValue ? x.CreatedAt.Value.ToString("dd/MM/yyyy") : "---",
                    Name = x.NameEn,
                    Permissions = x.Permissions,
                    IsActive = x.IsActive,
                }).ToListAsync();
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
        public async Task Create(CreateRoleDto input, string userId)
        {
            var role = _mapper.Map<TopOptions.Models.Moduls.Auth.Roles>(input);
            role.UpdatedAt = DateTime.Now;
            role.UpdatedBy = userId;
            role.CreatedAt = DateTime.Now;
            role.CreatedBy = userId;
            await _context.Role.AddAsync(role);
            await _context.SaveChangesAsync();
        }
        public async Task Update(UpdateRoleDto input, string userId)
        {
            var role = await _context.Role.FindAsync(input.Id);
            if (role == null)
                throw new OFErrorException("ItemNotFound");
            if (role.IsDelete)
                throw new OFErrorException("ItemDeleted");
            role.NameAr = input.NameAr;
            role.NameEn = input.NameEn;
            role.Permissions = input.Permissions;
            role.UpdatedAt = DateTime.Now;
            role.UpdatedBy = userId;
            _context.Role.Update(role);
            await _context.SaveChangesAsync();
        }
        public async Task Delete(int id, string userId)
        {
            var role = await _context.Role.FindAsync(id);
            if (role == null)
                throw new OFErrorException("ItemNotFound");
            if (role.IsDelete)
                throw new OFErrorException("ItemDeleted");
            role.IsDelete = true;
            role.UpdatedAt = DateTime.Now;
            role.UpdatedBy = userId;
            _context.Role.Update(role);
            await _context.SaveChangesAsync();

        }
        public async Task<List<BaseVm>> List()
        {
            return await _context.Role.Where(x => !x.IsDelete && x.IsActive)
                .Select(x => new BaseVm
                {
                    Id = x.Id,
                    Name = x.NameEn
                }).ToListAsync();
        }
        public List<PermissionDto> GetPermissions()
        {

            var list = new List<PermissionDto>
            {
                new PermissionDto
                {
                     Name = "Slider",
                     Key = AppPermission.Slider,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Slider",
                              Key = AppPermission.Create_Slider,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Slider",
                              Key = AppPermission.Update_Slider,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Slider",
                              Key = AppPermission.Delete_Slider,
                          },
                              new PermissionDto
                          {
                              Name = "Edit_Slider",
                              Key = AppPermission.Update_Slider,
                          },
                               new PermissionDto
                          {
                              Name = "Active_Slider",
                              Key = AppPermission.Active_Slider,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "Ads",
                     Key = AppPermission.Ads,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Ads",
                              Key = AppPermission.Create_Ads,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Ads",
                              Key = AppPermission.Update_Ads,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Ads",
                              Key = AppPermission.Delete_Ads,
                          },
                              new PermissionDto
                          {
                              Name = "Update_Ads",
                              Key = AppPermission.Update_Ads,
                          },
                               new PermissionDto
                          {
                              Name = "Active_Ads",
                              Key = AppPermission.Active_Ads,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "Stock",
                     Key = AppPermission.Stock,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Stock",
                              Key = AppPermission.Create_Stock,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Stock",
                              Key = AppPermission.Update_Stock,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Stock",
                              Key = AppPermission.Delete_Stock,
                          },
                           new PermissionDto
                          {
                              Name = "Active_Stock",
                              Key = AppPermission.Active_Stock,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "Accessories",
                     Key = AppPermission.Accessories,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Accessories",
                              Key = AppPermission.Create_Accessories,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Accessories",
                              Key = AppPermission.Update_Accessories,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Accessories",
                              Key = AppPermission.Delete_Accessories,
                          },
                          new PermissionDto
                          {
                              Name = "Active_Accessories",
                              Key = AppPermission.Active_Accessories,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "Ticket",
                     Key = AppPermission.Ticket,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Ticket",
                              Key = AppPermission.Create_Ticket,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Ticket",
                              Key = AppPermission.Update_Ticket,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Ticket",
                              Key = AppPermission.Delete_Ticket,
                          },
                          new PermissionDto
                          {
                              Name = "Active_Ticket",
                              Key = AppPermission.Active_Ticket,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "Blogs",
                     Key = AppPermission.Blogs,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Blogs",
                              Key = AppPermission.Create_Blogs,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Blogs",
                              Key = AppPermission.Update_Blogs,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Blogs",
                              Key = AppPermission.Delete_Blogs,
                          },
                          new PermissionDto
                          {
                              Name = "Active_Blogs",
                              Key = AppPermission.Active_Blogs,
                          },
                     }
                },

                new PermissionDto
                {
                     Name = "Analysis",
                     Key = AppPermission.Analysis,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Analysis",
                              Key = AppPermission.Create_Analysis,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Analysis",
                              Key = AppPermission.Update_Analysis,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Analysis",
                              Key = AppPermission.Delete_Analysis,
                          },
                          new PermissionDto
                          {
                              Name = "Active_Analysis",
                              Key = AppPermission.Active_Analysis,
                          },
                     }
                },
                new PermissionDto
                {
                     Name = "SingleRecommendations",
                     Key = AppPermission.SingleRecommendations,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_SingleRecommendations",
                              Key = AppPermission.Create_SingleRecommendations,
                          },
                          new PermissionDto
                          {
                              Name = "Update_SingleRecommendations",
                              Key = AppPermission.Update_SingleRecommendations,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_SingleRecommendations",
                              Key = AppPermission.Delete_SingleRecommendations,
                          },
                           new PermissionDto
                          {
                              Name = "Active_SingleRecommendations",
                              Key = AppPermission.Active_SingleRecommendations,
                          }

    }
                },
                new PermissionDto
                {
                     Name = "StrategicRecommendations",
                     Key = AppPermission.StrategicRecommendations,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_SingleRecommendations",
                              Key = AppPermission.Create_StrategicRecommendations,
                          },
                          new PermissionDto
                          {
                              Name = "Update_SingleRecommendations",
                              Key = AppPermission.Update_StrategicRecommendations,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_SingleRecommendations",
                              Key = AppPermission.Delete_StrategicRecommendations,
                          },
                           new PermissionDto
                          {
                              Name = "Active_SingleRecommendations",
                              Key = AppPermission.Active_StrategicRecommendations,
                          }

    }
                },
                new PermissionDto
                {
                     Name = "Plan",
                     Key = AppPermission.Plan,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Plan",
                              Key = AppPermission.Create_Plan,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Plan",
                              Key = AppPermission.Update_Plan,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Plan",
                              Key = AppPermission.Delete_Plan,
                          },
                           new PermissionDto
                          {
                              Name = "Active_Plan",
                              Key = AppPermission.Active_Plan,
                          }

    }
                },
                new PermissionDto
                {
                     Name = "Users",
                     Key = AppPermission.Users,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Users",
                              Key = AppPermission.Create_Users,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Plan",
                              Key = AppPermission.Update_Users,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Plan",
                              Key = AppPermission.Delete_Users,
                          },
                           new PermissionDto
                          {
                              Name = "Active_Plan",
                              Key = AppPermission.Active_Users,
                          }

    }
                },
                new PermissionDto
                {
                     Name = "FAQ",
                     Key = AppPermission.FAQ,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_FAQ",
                              Key = AppPermission.Create_FAQ,
                          },
                          new PermissionDto
                          {
                              Name = "Update_FAQ",
                              Key = AppPermission.Update_FAQ,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_FAQ",
                              Key = AppPermission.Delete_FAQ,
                          },
                           new PermissionDto
                          {
                              Name = "Active_FAQ",
                              Key = AppPermission.Active_FAQ,
                          }

    }
                },
                new PermissionDto
                {
                     Name = "Archives",
                     Key = AppPermission.Archives,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Plan",
                              Key = AppPermission.MultiRecommendations_Archives,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Plan",
                              Key = AppPermission.SingleRecommendations_Archives,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Plan",
                              Key = AppPermission.Stocks_Archives,
                          } 

    }
                }, 
                new PermissionDto
                {
                     Name = "Contact",
                     Key = AppPermission.Contact,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Show_Contact",
                              Key = AppPermission.Show_Contact,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Contact",
                              Key = AppPermission.Delete_Contact,
                          } 

    }
                }, 
                new PermissionDto
                {
                     Name = "Role",
                     Key = AppPermission.Role,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Create_Role",
                              Key = AppPermission.Create_Role,
                          },
                          new PermissionDto
                          {
                              Name = "Update_Role",
                              Key = AppPermission.Update_Role,
                          },
                          new PermissionDto
                          {
                              Name = "Delete_Role",
                              Key = AppPermission.Delete_Role,
                          },
                           new PermissionDto
                          {
                              Name = "Active_Role",
                              Key = AppPermission.Active_Role,
                          }

    }
                }, 
                new PermissionDto
                {
                     Name = "GeneralSettings",
                     Key = AppPermission.GeneralSettings,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Update_GeneralSettings",
                              Key = AppPermission.Update_GeneralSettings,
                          } 

    }
                },
                new PermissionDto
                {
                     Name = "Courses",
                     Key = AppPermission.Courses,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "Courses",
                              Key = AppPermission.Courses,
                          }

    }
                },
                  new PermissionDto
                {
                     Name = "MiniStatistics",
                     Key = AppPermission.MiniStatistics,
                     Permissions = new List<PermissionDto>
                     {
                          new PermissionDto
                          {
                              Name = "MiniStatistics",
                              Key = AppPermission.MiniStatistics,
                          }

    }
                },

                

            };
            return list;
        }
    }
}

 
