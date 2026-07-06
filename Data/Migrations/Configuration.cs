using System.Collections.Generic;
using Data.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace Data.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Data.DataContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Data.DataContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data.
            //var manager = new UserManager<AppUser>(new UserStore<AppUser>(new DataContext()));

            //var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new DataContext()));
            //var user = new AppUser()
            //{
            //    UserName = "Admin",
            //    Email = "Admin@gmail.com",
            //    EmailConfirmed = true,
            //    BirthDay = DateTime.Now,
            //    FullName = "Administrator",
            //    Avatar = "/UploadedFiles/Avatars/avatar.png",
            //    Status = true

            //};

            //manager.Create(user, "Abc@123");

            //if (!roleManager.Roles.Any())
            //{
            //    roleManager.Create(new AppRole {Name = "Admin", Description = "Quản trị viên", Status = true});
            //    roleManager.Create(new AppRole {Name = "User", Description = "Nhân viên", Status = true});
            //}

            //if (!context.Functions.Any())
            //{
            //    context.Functions.AddRange(new List<Function>()
            //    {
            //        new Function()
            //        {
            //            IdFunction = "SYSTEM", Name = "Hệ thống", Url = "/main/system", DisplayOrder = 1, ParentId = null,
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "FUNCTION", Name = "Chức năng", Url = "/main/system/function", DisplayOrder = 1, ParentId = "SYSTEM",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "USER", Name = "Tài khoản", Url = "/main/system/user", DisplayOrder = 2, ParentId = "SYSTEM",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "ROLE", Name = "Nhóm quyền", Url = "/main/system/role", DisplayOrder = 3, ParentId = "SYSTEM",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "ACTIVITY", Name = "Nhật ký", Url = "/main/system/activity", DisplayOrder = 4, ParentId = "SYSTEM",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "POST", Name = "Bài viết", Url = "/main/post", DisplayOrder = 2, ParentId = null,
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "POSTCATEGORY", Name = "Danh mục bài viết", Url = "/main/post/postcategory", DisplayOrder = 1, ParentId = "POST",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "POSTLIST", Name = "Bài viết", Url = "/main/post/postlist", DisplayOrder = 2, ParentId = "POST",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "UTILITY", Name = "Tiện ích", Url = "/main/utility", DisplayOrder = 3, ParentId = null,
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "FEEDBACK", Name = "Phản hồi", Url = "/main/utility/feedback", DisplayOrder = 1, ParentId = "UTILITY",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "CONTACT", Name = "Thông tin liên hệ", Url = "/main/utility/contact", DisplayOrder = 2, ParentId = "UTILITY",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "PAGE", Name = "Trang", Url = "/main/utility/page", DisplayOrder = 3, ParentId = "UTILITY",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        },
            //        new Function()
            //        {
            //            IdFunction = "SLIDE", Name = "Slide", Url = "/main/utility/slide", DisplayOrder = 4, ParentId = "UTILITY",
            //            Status = true, Menu = true, Color = "#ce6d0c", IconCss = "fa fa-gear"
            //        }
            //    });
            //}

            //if (!context.PortalContactDetails.Any())
            //{
            //    context.PortalContactDetails.Add(new PortalContactDetail()
            //        {Name = "Cổng thông tin", Address = "Hà Nội", Phone = "0912345678"});
            //}

            //var adminUser = manager.FindByEmail("Admin@gmail.com");

            //manager.AddToRoles(adminUser.Id, new string[] { "Admin", "User" });
        }
    }
}
