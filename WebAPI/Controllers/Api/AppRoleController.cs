using System;
using System.Collections.Generic;
using System.Configuration;

using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using AutoMapper;
using Common.Exceptions;
using Dapper;

using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DataContracts;
using WebAPI.Models.Systems;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/appRole")]
    [Authorize]
    public class AppRoleController : ApiControllerBase
    {
        private IPermissionRepository _permissionRepository;
        private IFunctionRepository _functionRepository;
        private IAppRoleRepository _appRoleRepository;
        private readonly IUnitOfWork _unitOfWork;
        string connectionString = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        public AppRoleController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPermissionRepository permissionRepository, IFunctionRepository functionRepository, IAppRoleRepository appRoleRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _permissionRepository = permissionRepository;
            _functionRepository = functionRepository;
            _appRoleRepository = appRoleRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ROLE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                int totalRow = 0;
                var query = AppRoleManager.Roles;
                if (!string.IsNullOrEmpty(filter))
                    query = query.Where(x => x.Description.Contains(filter) || x.Name.Contains(filter));
                totalRow = query.Count();

                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);

                IEnumerable<ApplicationRoleViewModel> modelVm = Mapper.Map<IEnumerable<AppRole>, IEnumerable<ApplicationRoleViewModel>>(model);

                PaginationSet<ApplicationRoleViewModel> pagedSet = new PaginationSet<ApplicationRoleViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm
                };

                response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        

        [Route("getlistall")]
        [HttpGet]
        [Permission(Action = "Get", Function = "ROLE")]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = AppRoleManager.Roles.ToList();
                if (!User.IsInRole("Admin"))
                {
                    var roles = AppUserManager.GetRoles(User.Identity.GetUserId()).ToList();
                    model = model.Where(x => roles.Contains(x.Name)).ToList();
                    //model = _appRoleRepository.GetAll().ToList();
                }
                IEnumerable<ApplicationRoleViewModel> modelVm = Mapper.Map<IEnumerable<AppRole>, IEnumerable<ApplicationRoleViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getalluserinrole")]
        [HttpGet]
        public HttpResponseMessage GetAllUserInRole(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = AppUserManager.Users.Where(x => x.Delete == false).ToList();

                var role = AppRoleManager.Roles.ToList();
                var lstRoleName = from s in role
                                  select s.Name;

                var lstUserRole = model.Select(x => new
                {
                    x.Id,
                    Role = AppUserManager.GetRoles(x.Id)
                }).ToList();
                var newlstUserRole = from x in lstUserRole
                                     where x.Role.Count > 0
                                     select x;

                foreach (var item in lstRoleName)
                {
                    var lstRole = from x in newlstUserRole
                                  where x.Role.ToString().Contains(item.ToString())
                                  select x;
                }
                response = request.CreateResponse(HttpStatusCode.OK, new {
                    lstRoleName,                    
                    newlstUserRole                    
                });

                return response;
            });
        }

        [Route("getAllPermission")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ROLE")]
        public HttpResponseMessage GetAllPermission(HttpRequestMessage request, string functionId, string idRole)
        {
            return CreateHttpResponse(request, () =>
            {
                List<PermissionViewModel> permissions = new List<PermissionViewModel>();
                var roles = AppRoleManager.Roles.Where(x => x.Name != "Admin" && x.Id == idRole).ToList();
                var listPermission = _permissionRepository.GetMulti(x => x.FunctionId == functionId && x.RoleId == idRole).ToList();
                if (listPermission.Count == 0)
                {
                    foreach (var item in roles)
                    {
                        permissions.Add(new PermissionViewModel()
                        {
                            RoleId = item.Id,
                            CanCreate = false,
                            CanDelete = false,
                            CanRead = false,
                            CanUpdate = false,
                            CanGet = false,
                            AppRole = new ApplicationRoleViewModel()
                            {
                                Id = item.Id,
                                Description = item.Description,
                                Name = item.Name
                            }
                        });
                    }
                }
                else
                {
                    permissions = Mapper.Map<List<Permission>, List<PermissionViewModel>>(listPermission);
                    foreach (var item in roles)
                    {
                        if (!listPermission.Any(x => x.RoleId == item.Id))
                        {
                            permissions.Add(new PermissionViewModel()
                            {
                                RoleId = item.Id,
                                CanCreate = false,
                                CanDelete = false,
                                CanRead = false,
                                CanUpdate = false,
                                CanGet = false,
                                AppRole = new ApplicationRoleViewModel()
                                {
                                    Id = item.Id,
                                    Description = item.Description,
                                    Name = item.Name
                                }
                            });
                        }
                    }
                }
                var p = permissions.OrderBy(x => x.RoleId);
                var response = request.CreateResponse(HttpStatusCode.OK, p);

                return response;
            });
        }

        [HttpPost]
        [Route("savePermission")]
        [Permission(Action = "Create", Function = "ROLE")]
        public HttpResponseMessage SavePermission(HttpRequestMessage request, SavePermissionRequest data)
        {
            if (ModelState.IsValid)
            {

                _permissionRepository.DeleteMulti(x => x.FunctionId == data.FunctionId && x.RoleId == data.IdRole);
                Permission permission = null;
                foreach (var item in data.Permissions)
                {
                    permission = new Permission();
                    permission.UpdatePermission(item);
                    permission.FunctionId = data.FunctionId;
                    _permissionRepository.Add(permission);


                }
                var functions = _functionRepository.GetMulti(x => x.ParentId == data.FunctionId).ToList();
                if (functions.Any())
                {
                    foreach (var item in functions)
                    {
                        _permissionRepository.DeleteMulti(x => x.FunctionId == data.FunctionId && x.RoleId == data.IdRole);

                        foreach (var p in data.Permissions)
                        {
                            var childPermission = new Permission
                            {
                                FunctionId = item.IdFunction,
                                RoleId = p.RoleId,
                                CanRead = p.CanRead,
                                CanCreate = p.CanCreate,
                                CanDelete = p.CanDelete,
                                CanUpdate = p.CanUpdate,
                                CanGet = p.CanGet
                            };
                            _permissionRepository.Add(childPermission);
                        }
                    }
                }
                try
                {
                    _unitOfWork.Commit();
                    return request.CreateResponse(HttpStatusCode.OK, "Lưu quyền thành cống");
                }
                catch (Exception ex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ROLE")]
        public HttpResponseMessage Details(HttpRequestMessage request, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, nameof(id) + " không có giá trị.");
            }
            AppRole appRole = AppRoleManager.FindById(id);
            if (appRole == null)
            {
                return request.CreateErrorResponse(HttpStatusCode.NoContent, "No group");
            }
            return request.CreateResponse(HttpStatusCode.OK, appRole);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [HttpPost]
        [Route("add")]
        [Permission(Action = "Create", Function = "ROLE")]
        public HttpResponseMessage Create(HttpRequestMessage request, ApplicationRoleViewModel applicationRoleViewModel)
        {
            if (ModelState.IsValid)
            {
                var newAppRole = new AppRole();
                newAppRole.UpdateApplicationRole(applicationRoleViewModel);
                try
                {
                    string idCongTy = null;
                    if (!User.IsInRole("Admin"))
                    {
                        idCongTy = ((ClaimsIdentity)User.Identity).FindFirst("idCongTy").Value;
                    }

                    newAppRole.Name = idCongTy + newAppRole.Name;
                    AppRoleManager.Create(newAppRole);

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hệ thống >> Nhóm quyền",
                        HanhDong = 0,
                        NoiDung = newAppRole.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    return request.CreateResponse(HttpStatusCode.OK, applicationRoleViewModel);
                }
                catch (NameDuplicatedException dex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPut]
        [Route("update")]
        [Permission(Action = "Update", Function = "ROLE")]
        public HttpResponseMessage Update(HttpRequestMessage request, ApplicationRoleViewModel applicationRoleViewModel)
        {
            if (ModelState.IsValid)
            {
                var appRole = AppRoleManager.FindById(applicationRoleViewModel.Id);
                try
                {
                    appRole.UpdateApplicationRole(applicationRoleViewModel, "update");
                    AppRoleManager.Update(appRole);

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hệ thống >> Nhóm quyền",
                        HanhDong = 1,
                        NoiDung = applicationRoleViewModel.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    return request.CreateResponse(HttpStatusCode.OK, appRole);
                }
                catch (NameDuplicatedException dex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpDelete]
        [Route("delete")]
        [Permission(Action = "Delete", Function = "ROLE")]
        public HttpResponseMessage Delete(HttpRequestMessage request, string id)
        {
            var appRole = AppRoleManager.FindById(id);

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Hệ thống >> Nhóm quyền",
                HanhDong = 2,
                NoiDung = appRole.Name,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            AppRoleManager.Delete(appRole);
            return request.CreateResponse(HttpStatusCode.OK, id);
        }
    }
}
