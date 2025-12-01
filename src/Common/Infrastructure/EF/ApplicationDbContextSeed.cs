using Core.Common;
using Core.Exceptions;
using Infrastructure.AggregatesModel.Master.Identity;
using Infrastructure.AggregatesModel.Master.SystemAdministration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EF
{
    public class ApplicationDbContextSeed
    {
        public async Task SeedAsync(IServiceProvider services, ApplicationDbContext context)
        {
            var userManager = (UserManager<ApplicationUser>)services.GetService(typeof(UserManager<ApplicationUser>));
            await AddPosition(context);
            await AddModule(context);
            await AddPage(context);
            await AddPermission(context);
            await AddMenu(context);
            await CreateUser(context, userManager);
        }


        private async Task AddModule(ApplicationDbContext context)
        {
            try
            {
                var listModule = new List<Module> {
                new Module { Id = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Code = "coremaster", Name = "Quản trị hệ thống" } ,
                new Module { Id = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Code = "system", Name = "Quản trị phân hệ" } ,
            };
                #region Xử lý thông tin
                var getListModule = await context.Modules.ToListAsync();
                var listModuleCheck = listModule.Where(x => !getListModule.Select(m => m.Code).ToList().Contains(x.Code)).ToList();
                if (listModuleCheck != null && listModuleCheck.Count > 0)
                {
                    await context.Modules.AddRangeAsync(listModuleCheck);
                    await context.SaveChangesAsync();
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }
        private async Task AddPage(ApplicationDbContext context)
        {
            try
            {
                var listPage = new List<Page> {

                    #region Quản trị hệ thống
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC001"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản trị hệ thống", Path = "hypercore" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC002"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý công ty", Path = "company" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC003"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý phòng ban", Path = "office" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC004"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý tổ/đội", Path = "team" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC005"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý chức vụ", Path = "position" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC006"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý nhóm quyền", Path = "roleGroup" } ,
                    new Page { Id = new Guid("1E0A058FD1323C46ABE6061A890DC007"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC001"), Name = "Quản lý Người dùng", Path = "user" } ,
                    #endregion
                    
                    #region Quản trị phân hệ
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC001"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản trị phân hệ", Path = "system" } ,
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC002"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản lý phân hệ", Path = "module" } ,
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC003"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản lý trang", Path = "page" } ,
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC004"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản lý quyền", Path = "permission" } ,
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC005"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản lý menu", Path = "menu" } ,
                    new Page { Id = new Guid("1E0A158FD1323C46ABE6061A890DC006"), ModuleId = new Guid("1E0A058FD1323C46ABE8061A890DC002"), Name = "Quản lý cài đặt", Path = "setting" } ,
                    #endregion
                };
                #region Xử lý thông tin
                var getListPage = await context.Pages.ToListAsync();
                var listPageCheck = listPage.Where(x => !getListPage.Select(m => m.Id).ToList().Contains(x.Id)).ToList();
                if (listPageCheck != null && listPageCheck.Count > 0)
                {
                    await context.Pages.AddRangeAsync(listPageCheck);
                    await context.SaveChangesAsync();
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }
        private async Task AddPermission(ApplicationDbContext context)
        {
            try
            {
                var listPermission = new List<Permission>
                {

                    #region Quản trị hệ thống
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC001"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC001") , Name = "Quản trị hệ thống" , Action = "hypercore"  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC002"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC002") , Name = "Xem" , Action = PermissionConstain.company_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC003"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC002") , Name = "Thêm" , Action = PermissionConstain.company_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC004"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC002") , Name = "Sửa" , Action = PermissionConstain.company_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC005"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC002") , Name = "Xoá" , Action = PermissionConstain.company_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC006"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC003") , Name = "Xem" , Action = PermissionConstain.office_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC007"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC003") , Name = "Thêm" , Action = PermissionConstain.office_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC008"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC003") , Name = "Sửa" , Action = PermissionConstain.office_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC009"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC003") , Name = "Xoá" , Action = PermissionConstain.office_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC010"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC004") , Name = "Xem" , Action = PermissionConstain.team_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC011"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC004") , Name = "Thêm" , Action = PermissionConstain.team_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC012"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC004") , Name = "Sửa" , Action = PermissionConstain.team_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC013"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC004") , Name = "Xoá" , Action = PermissionConstain.team_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC014"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC005") , Name = "Xem" , Action = PermissionConstain.position_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC015"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC005") , Name = "Thêm" , Action = PermissionConstain.position_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC016"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC005") , Name = "Sửa" , Action = PermissionConstain.position_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC017"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC005") , Name = "Xoá" , Action = PermissionConstain.position_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC018"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC006") , Name = "Xem" , Action = PermissionConstain.roleGroup_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC019"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC006") , Name = "Thêm" , Action = PermissionConstain.roleGroup_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC020"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC006") , Name = "Sửa" , Action = PermissionConstain.roleGroup_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC021"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC006") , Name = "Xoá" , Action = PermissionConstain.roleGroup_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC022"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC007") , Name = "Xem" , Action = PermissionConstain.user_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC023"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC007") , Name = "Thêm" , Action = PermissionConstain.user_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC024"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC007") , Name = "Sửa" , Action = PermissionConstain.user_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6062A890DC025"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC007") , Name = "Xoá" , Action = PermissionConstain.user_delete  } ,
                    #endregion

                    #region Quản trị phân hệ
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC022"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC001") , Name = "Quản trị phân hệ" , Action = "system"  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC023"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC002") , Name = "Xem" , Action = PermissionConstain.module_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC024"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC002") , Name = "Thêm" , Action = PermissionConstain.module_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC025"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC002") , Name = "Sửa" , Action = PermissionConstain.module_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC026"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC002") , Name = "Xoá" , Action = PermissionConstain.module_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC027"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC003") , Name = "Xem" , Action = PermissionConstain.page_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC028"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC003") , Name = "Thêm" , Action = PermissionConstain.page_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC029"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC003") , Name = "Sửa" , Action = PermissionConstain.page_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC030"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC003") , Name = "Xoá" , Action = PermissionConstain.page_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC031"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC004") , Name = "Xem" , Action = PermissionConstain.permission_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC032"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC004") , Name = "Thêm" , Action = PermissionConstain.permission_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC033"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC004") , Name = "Sửa" , Action = PermissionConstain.permission_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC034"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC004") , Name = "Xoá" , Action = PermissionConstain.permission_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC035"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC005") , Name = "Xem" , Action = PermissionConstain.menu_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC036"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC005") , Name = "Thêm" , Action = PermissionConstain.menu_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC037"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC005") , Name = "Sửa" , Action = PermissionConstain.menu_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC038"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC005") , Name = "Xoá" , Action = PermissionConstain.menu_delete  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC039"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC006") , Name = "Xem" , Action = PermissionConstain.setting_view  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC040"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC006") , Name = "Thêm" , Action = PermissionConstain.setting_add  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC041"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC006") , Name = "Sửa" , Action = PermissionConstain.setting_edit  } ,
                    new Permission { Id = new Guid("1E0A058FA1343C46ABE6061A890DC042"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC006") , Name = "Xoá" , Action = PermissionConstain.setting_delete  } ,
                    #endregion
                   
                };
                #region Xử lý thông tin
                var getListPermission = await context.Permissions.ToListAsync();
                var listPermissionCheck = listPermission.Where(x => !getListPermission.Select(m => m.Id).ToList().Contains(x.Id)).ToList();
                if (listPermissionCheck != null && listPermissionCheck.Count > 0)
                {
                    await context.Permissions.AddRangeAsync(listPermissionCheck);
                    await context.SaveChangesAsync();
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }
        private async Task AddMenu(ApplicationDbContext context)
        {
            try
            {
                var listMenu = new List<Menu>
                {
                    #region Quản trị hệ thống
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC001"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC001"), Name = "Quản trị hệ thống" ,SortOrder = 1 } ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC002"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC002"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý công ty", SortOrder = 2} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC006"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC003"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý phòng ban", SortOrder = 3} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC010"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC004"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý tổ/đội", SortOrder = 4} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC014"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC005"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý chức vụ", SortOrder = 5} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC018"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC006"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý nhóm quyền", SortOrder = 6} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6062A890DC022"), PageId = new Guid("1E0A058FD1323C46ABE6061A890DC007"), ParentId = new Guid("1E0A058FA1343C46EBE6062A890DC001"), Name = "Quản lý Người dùng", SortOrder = 7} ,
                    #endregion

                    #region Quản trị phân hệ
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC022"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC001"), Name = "Quản trị phân hệ" , SortOrder = 8} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC023"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC002"), ParentId = new Guid("1E0A058FA1343C46EBE6061A890DC022"), Name = "Quản lý phân hệ", SortOrder = 9} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC027"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC003"), ParentId = new Guid("1E0A058FA1343C46EBE6061A890DC022"), Name = "Quản lý trang",  SortOrder = 10} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC031"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC004"), ParentId = new Guid("1E0A058FA1343C46EBE6061A890DC022"), Name = "Quản lý quyền",  SortOrder = 11} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC035"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC005"), ParentId = new Guid("1E0A058FA1343C46EBE6061A890DC022"), Name = "Quản lý menu",  SortOrder = 12} ,
                    new Menu { Id = new Guid("1E0A058FA1343C46EBE6061A890DC039"), PageId = new Guid("1E0A158FD1323C46ABE6061A890DC006"), ParentId = new Guid("1E0A058FA1343C46EBE6061A890DC022"), Name = "Quản lý cài đặt", SortOrder = 13} ,
                    #endregion

                };
                #region Xử lý thông tin
                var getListMenu = await context.Menus.ToListAsync();
                var listMenuCheck = listMenu.Where(x => !getListMenu.Select(m => m.Id).ToList().Contains(x.Id)).ToList();
                if (listMenuCheck != null && listMenuCheck.Count > 0)
                {
                    await context.Menus.AddRangeAsync(listMenuCheck);
                    await context.SaveChangesAsync();
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }
        private async Task AddPosition(ApplicationDbContext context)
        {
            try
            {
                var listPosition = new List<Position> {
                new Position {
                    Id = new Guid("1E0A058FD1324C46ABE8061A890DC001"), Code = "ADMIN", Name = "Quản trị cấp cao" } ,
                };
                #region Xử lý thông tin
                var getListPosition = await context.Positions.ToListAsync();
                var listPositionCheck = listPosition.Where(x => !getListPosition.Select(m => m.Code).ToList().Contains(x.Code)).ToList();
                if (listPositionCheck != null && listPositionCheck.Count > 0)
                {
                    await context.Positions.AddRangeAsync(listPositionCheck);
                    await context.SaveChangesAsync();
                }
                #endregion
            }
            catch (Exception ex)
            {

            }
        }
        private async Task CreateUser(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            var user = await userManager.FindByNameAsync("admin");
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = "admin",
                    FullName = "admin",
                    Email = "admin@gmail.com",
                    PhoneNumber = "0123456789",
                    IsSuperAdmin = true,
                    Birthdate = DateTime.Now,
                    PositionId = new Guid("1E0A058FD1324C46ABE8061A890DC001")
                };
                try
                {
                    var createResult = await userManager.CreateAsync(user);
                    if (createResult.Succeeded)
                    {
                        var result = await userManager.AddPasswordAsync(user, "123456");
                    }
                }
                catch (Exception ex)
                {
                    throw new BusinessException(ex.Message, ex);
                }
                //if (createResult.Succeeded)
                //{
                //   // var result = await userManager.AddPasswordAsync(user, "123456");
                //}
                await context.SaveChangesAsync();

            }


        }
    }
}