using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using AutoMapper;
using Common;
using Common.Exceptions;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using RestSharp;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Common;
using WebAPI.Models.Systems;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/appUser")]
    public class AppUserController : ApiControllerBase
    {
        private readonly IAppUserRepository _appUserRepository;
        private readonly IAppRoleRepository _appRoleRepository;
        private readonly IChucNangWebRepository _chucNangWebRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IUnitOfWork _unitOfWork;
        public AppUserController(IErrorRepository errorRepository, IUnitOfWork unitOfWork, IAppUserRepository appUserRepository,
            IChucNangWebRepository chucNangWebRepository, IAppUserWebRepository appUserWebRepository, IAppRoleRepository appRoleRepository)
            : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _appRoleRepository = appRoleRepository;
            _chucNangWebRepository = chucNangWebRepository;
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "USER")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, bool? isSystem = null, bool? isTrangThai = null, string filter = null, string loaichucnang = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow;
                var model = AppUserManager.Users.Where(x=>x.Delete == false).ToList();
                if(isSystem != null)
                {
                    model = model.Where(x => x.IsSystem == isSystem).ToList();
                }

                if (isTrangThai != null)
                {
                    model = model.Where(x => x.Status == isTrangThai).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.UserName).Contains(filter) || StringHelper.ConvertToUnString(x.FullName).Contains(filter) || !string.IsNullOrEmpty(x.PhoneNumber) && x.PhoneNumber.Contains(filter)).ToList();
                }
                if (!string.IsNullOrEmpty(loaichucnang))
                {
                    int idCN = Convert.ToInt32(loaichucnang);
                    var lstUserWeb = _appUserWebRepository.GetMulti(x => x.IdChucNangWeb == idCN).Select(x => x.IdUser).ToList();
                    model = model.Where(x => lstUserWeb.Contains(x.Id)).ToList();
                }
                totalRow = model.Count();
                model= model.OrderByDescending(x=>x.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                var modelVm = Mapper.Map<IEnumerable<AppUser>, IEnumerable<AppUserViewModel>>(model);

                PaginationSet<AppUserViewModel> pagedSet = new PaginationSet<AppUserViewModel>()
                {
                    PageIndex = page,
                    PageSize = pageSize,
                    TotalRows = totalRow,
                    Items = modelVm,
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }


        [Route("getlistpagingphanquyen")]
        [HttpGet]
        [Permission(Action = "Read", Function = "USER")]
        public HttpResponseMessage GetListPagingPhanQuyen(HttpRequestMessage request, int page, int pageSize, bool? isSystem = null, bool? isTrangThai = null, string filter = null, string loaichucnang = null, string role = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow;
                var model = AppUserManager.Users.Where(x => x.Delete == false).ToList();
                if (isSystem != null)
                {
                    model = model.Where(x => x.IsSystem == isSystem).ToList();
                }

                if (isTrangThai != null)
                {
                    model = model.Where(x => x.Status == isTrangThai).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.UserName).Contains(filter) || StringHelper.ConvertToUnString(x.FullName).Contains(filter) || !string.IsNullOrEmpty(x.PhoneNumber) && x.PhoneNumber.Contains(filter)).ToList();
                }
                if (!string.IsNullOrEmpty(loaichucnang))
                {
                    int idCN = Convert.ToInt32(loaichucnang);
                    var lstUserWeb = _appUserWebRepository.GetMulti(x => x.IdChucNangWeb == idCN).Select(x => x.IdUser).ToList();
                    model = model.Where(x => lstUserWeb.Contains(x.Id)).ToList();
                }
                if (!string.IsNullOrEmpty(role))
                {
                    model = model.Where(x => AppUserManager.GetRoles(x.Id).Contains(role)).ToList();
                }
                var lstRoleUser = model.Select(x => new
                {
                    x.Id,
                    Role = string.Join("; ", AppUserManager.GetRoles(x.Id))
                }).ToList();
                totalRow = model.Count();
                model = model.OrderByDescending(x => x.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                var modelFilter = model.OrderByDescending(x => x.CreatedDate).Take(totalRow);
                var modelVm = Mapper.Map<IEnumerable<AppUser>, IEnumerable<AppUserViewModel>>(model);
                var modelVmFilter = Mapper.Map<IEnumerable<AppUser>, IEnumerable<AppUserViewModel>>(modelFilter);

                PaginationSet<AppUserViewModel> pagedSet = new PaginationSet<AppUserViewModel>()
                {
                    PageIndex = page,
                    PageSize = pageSize,
                    TotalRows = totalRow,
                    Items = modelVm,
                    FilterItems = modelVmFilter
                };

                var lstChucNang = _appUserWebRepository.GetAll(new string[] { "ChucNangWeb" }).GroupBy(x => x.IdUser).Select(x => new
                {
                    x.Key,
                    PM = string.Join("; ", x.Select(y => y.ChucNangWeb.Ten))
                });
                var response = request.CreateResponse(HttpStatusCode.OK, new
                {
                    lstChucNang,
                    pagedSet,
                    lstRoleUser
                });

                return response;
            });
        }

        [Route("exportexceltaikhoan")]
        [HttpPost]
        public string ExportExcelTaiKhoan(IEnumerable<AppUserViewModel> modelTaiKhoan)
        {
            var model = AppUserManager.Users.Where(x => x.Delete == false).ToList();
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/taikhoan.xlsx");
            var documentName = $"taikhoan-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
            var fullPath = Path.Combine(filePath, documentName);
            // Results Output
            try
            {
                // Read Template
                using (FileStream templateDocumentStream = System.IO.File.OpenRead(templateDocument))
                {
                    // Create Excel EPPlus Package based on template stream
                    using (ExcelPackage package = new ExcelPackage(templateDocumentStream))
                    {
                        // Grab the sheet with the template, sheet name is "BOL".
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];

                        int rowIndex = 4;
                        int indexBang = 1;
                        foreach (var chiTiet in modelTaiKhoan)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.UserName;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.FullName;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.PhoneNumber;
                            sheet.Cells[rowIndex, 6].Value = string.Join("; ", AppUserManager.GetRoles(chiTiet.Id));
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CreatedDate?.ToString();
                            sheet.Cells[rowIndex, 8].Value = chiTiet.Status == true ? "Kích hoạt" : "Khóa";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:H" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        }

                        package.SaveAs(new FileInfo(fullPath));
                    }
                    return folderReport + "/" + documentName;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        [Route("getallroles")]
        [HttpGet]
        public HttpResponseMessage GetAllRoles(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = AppRoleManager.Roles.ToList();

                response = request.CreateResponse(HttpStatusCode.OK, model);

                return response;
            });
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetList(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = AppUserManager.Users.Where(x=>x.Delete == false && x.Status);
                var modelVm = Mapper.Map<IEnumerable<AppUser>, IEnumerable<NhanVienViewModel>>(model).OrderBy(x=>x.FullName);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getalluser")]
        [HttpGet]
        public HttpResponseMessage GetUserList(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _appRoleRepository.GetAllUserQuanTri().Distinct();
                var response = request.CreateResponse(HttpStatusCode.OK, model.ToList());
                return response;
            });
        }

        [Route("getalluseradmin")]
        [HttpGet]
        public HttpResponseMessage GetUserAdminList(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = AppUserManager.Users.Where(x => x.Delete == false && x.Status);
                var modelVm = Mapper.Map<IEnumerable<AppUser>, IEnumerable<AppUserViewModel>>(model).OrderBy(x => x.FullName);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getchucnangweb")]
        [HttpGet]
        public HttpResponseMessage GetChucNangWeb(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _chucNangWebRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<ChucNangWeb>, IEnumerable<ChucNangWebViewModel>>(model).OrderBy(x => x.Id);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("detail/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "USER")]
        //[Authorize(Roles = "ViewUser")]
        public async Task<HttpResponseMessage> Details(HttpRequestMessage request, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, nameof(id) + " không có giá trị.");
            }
            var user = await AppUserManager.FindByIdAsync(id);
            if (user == null)
            {
                return request.CreateErrorResponse(HttpStatusCode.NoContent, "Không có dữ liệu");
            }
            var roles = await AppUserManager.GetRolesAsync(user.Id);

            var appUserWeb = _appUserWebRepository.GetMulti(x => x.IdUser == id).ToList();
            user.AppUserWebs = appUserWeb;
            var applicationUserViewModel = Mapper.Map<AppUser, AppUserViewModel>(user);
            applicationUserViewModel.Roles = roles;
            return request.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [HttpPost]
        [Route("add")]
        //[Authorize(Roles = "AddUser")]
        [Permission(Action = "Create", Function = "USER")]
        public async Task<HttpResponseMessage> Create(HttpRequestMessage requestportal, AppUserViewModel applicationUserViewModel)
        {
            if (ModelState.IsValid)
            {
                var newAppUser = new AppUser();
                var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                var request = new RestRequest(Method.PUT);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                request.AddParameter("grant_type", "password");
                IRestResponse response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var jsonBody = new JavaScriptSerializer().Serialize(applicationUserViewModel);
                    var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                    var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/add");
                    var requestNew = new RestRequest(Method.POST);
                    requestNew.AddHeader("content-type", "application/json");
                    requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                    requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                    IRestResponse responseNew = clientNew.Execute(requestNew);
                    if (responseNew.StatusCode != HttpStatusCode.OK)
                    {
                        return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, responseNew.ErrorMessage);
                    }
                }
                else
                {
                    return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, response.ErrorMessage);
                }
                newAppUser.UpdateUser(applicationUserViewModel);
                newAppUser.IsSystem = true;
                try
                {
                    newAppUser.Id = Guid.NewGuid().ToString();
                    newAppUser.CreatedBy = User.Identity.GetUserId();
                    newAppUser.CreatedDate = DateTime.Now;
                    var result = await AppUserManager.CreateAsync(newAppUser, applicationUserViewModel.Password);
                    if (result.Succeeded)
                    {
                        var r = applicationUserViewModel.Roles;
                        if (r != null)
                            await AppUserManager.AddToRolesAsync(newAppUser.Id, r.ToArray());
                        return requestportal.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                    }
                    return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", result.Errors));
                }
                catch (NameDuplicatedException dex)
                {
                    return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
                catch (Exception ex)
                {
                    return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
                }
            }
            return requestportal.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
        }

        [HttpPut]
        [Route("update")]
        //[Authorize(Roles = "UpdateUser")]
        [Permission(Action = "Update", Function = "USER")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, AppUserViewModel applicationUserViewModel)
        {
            if (ModelState.IsValid)
            {
                var appUser = await AppUserManager.FindByIdAsync(applicationUserViewModel.Id);
                try
                {
                    appUser.UpdateUser(applicationUserViewModel);
                    appUser.UpdatedBy = User.Identity.GetUserId();
                    appUser.UpdatedDate = DateTime.Now;
                    var result = await AppUserManager.UpdateAsync(appUser);
                    if (result.Succeeded)
                    {
                        var userRoles = await AppUserManager.GetRolesAsync(appUser.Id);
                        var selectedRole = applicationUserViewModel.Roles.ToArray();

                        selectedRole = selectedRole ?? new string[] { };

                        await AppUserManager.RemoveFromRolesAsync(appUser.Id, userRoles.Except(selectedRole).ToArray());
                        await AppUserManager.AddToRolesAsync(appUser.Id, selectedRole.Except(userRoles).ToArray());

                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Hệ thống >> Tài khoản",
                            HanhDong = 1,
                            NoiDung = applicationUserViewModel.UserName,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        if(applicationUserViewModel.AppUserWebs.Count() > 0)
                        {
                            _appUserWebRepository.DeleteMulti(x => x.IdUser == applicationUserViewModel.Id);

                            foreach(var item in applicationUserViewModel.AppUserWebs)
                            {
                                AppUserWeb newItem = new AppUserWeb();
                                newItem.IdUser = applicationUserViewModel.Id;
                                newItem.IdChucNangWeb = item.IdChucNangWeb;
                                _appUserWebRepository.Add(newItem);
                            }
                            _appUserWebRepository.SaveChange();
                        }
                        return request.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                    }
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", result.Errors));
                }
                catch (NameDuplicatedException dex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
            }
            return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
        }

        [HttpPut]
        [Route("kichhoat")]
        //[Authorize(Roles = "UpdateUser")]
        public async Task<HttpResponseMessage> KichHoat(HttpRequestMessage request, AppUserViewModel applicationUserViewModel)
        {
            if (ModelState.IsValid)
            {
                var appUser = await AppUserManager.FindByIdAsync(applicationUserViewModel.Id);
                try
                {

                    appUser.Status = applicationUserViewModel.Status;
                    appUser.UpdatedBy = User.Identity.GetUserId();
                    appUser.UpdatedDate = DateTime.Now;
                    var result = await AppUserManager.UpdateAsync(appUser);
                    if (result.Succeeded)
                    {
                        if (appUser.Status)
                        {
                            string content = System.IO.File.ReadAllText(HttpContext.Current.Server.MapPath("/assets/Template/activeuser.html"));
                            content = content.Replace("{FullName}", appUser.FullName);
                            content = content.Replace("{UserName}", appUser.UserName);

                            _systemHistorysAPIController.Create(new SystemHistorysViewModel
                            {
                                ChucNang = "Hệ thống >> Tài khoản >> Kích hoạt",
                                HanhDong = 1,
                                NoiDung = appUser.UserName,
                                NgayThucHien = DateTime.Now,
                                NguoiThucHien = User.Identity.GetUserId()
                            });

                            SendMail.Sendmail(appUser.Email, "Chào mừng bạn đến với Cổng thông tin Cục kinh tế - Bộ xây dựng", content);
                        }
                        return request.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                    }
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", result.Errors));
                }
                catch (NameDuplicatedException dex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
            }
            return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
        }

        [HttpDelete]
        [Route("delete")]
        [Permission(Action = "Delete", Function = "USER")]
        //[Authorize(Roles ="DeleteUser")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, string listId)
        {
            var listUsers = listId.Split(',');
            foreach (var id in listUsers)
            {
                var appUser = await AppUserManager.FindByIdAsync(id);

                _systemHistorysAPIController.Create(new SystemHistorysViewModel
                {
                    ChucNang = "Hệ thống >> Tài khoản",
                    HanhDong = 2,
                    NoiDung = appUser.UserName,
                    NgayThucHien = DateTime.Now,
                    NguoiThucHien = User.Identity.GetUserId()
                });
                _appUserRepository.DeleteMulti(x=>x.Id == id);
            }
            _unitOfWork.Commit();
            return request.CreateResponse(HttpStatusCode.OK, "OK");

        }

        [HttpDelete]
        [Route("disable")]
        [Permission(Action = "Delete", Function = "USER")]
        //[Authorize(Roles ="DeleteUser")]
        public async Task<HttpResponseMessage> Disable(HttpRequestMessage request, string id)
        {
            var appUser = await AppUserManager.FindByIdAsync(id);
            appUser.Delete = true;
            var result = await AppUserManager.UpdateAsync(appUser);
            if (result.Succeeded)
                return request.CreateResponse(HttpStatusCode.OK, id);
            return request.CreateErrorResponse(HttpStatusCode.OK, string.Join(",", result.Errors));
        }

        [HttpPut]
        [Route("updatepass")]
        public async Task<HttpResponseMessage> UpdatePass(HttpRequestMessage requestappi, ChangePasswordViewModel applicationUserViewModel)
        {
            if (ModelState.IsValid)
            {
                //try
                //{
                //    var result = await AppUserManager.ChangePasswordAsync(User.Identity.GetUserId(), applicationUserViewModel.CurrentPassword, applicationUserViewModel.Password);

                //    if (result.Succeeded)
                //    {
                //        return request.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                //    }
                //    return request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", result.Errors));
                //}
                //catch (NameDuplicatedException dex)
                //{
                //    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                //}
                var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                request.AddParameter("grant_type", "password");
                IRestResponse response = client.Execute(request);
                var userName = User.Identity.Name;
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var jsonBody = new JavaScriptSerializer().Serialize(new ChangePasswordViewModel()
                    {
                        UserName = userName,
                        Password = applicationUserViewModel.Password,
                        CurrentPassword = applicationUserViewModel.CurrentPassword
                    });
                    var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                    var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/updatePassByportal");
                    var requestNew = new RestRequest(Method.PUT);
                    requestNew.AddHeader("content-type", "application/json");
                    requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                    requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                    IRestResponse responseNew = clientNew.Execute(requestNew);
                    if (responseNew.StatusCode == HttpStatusCode.OK)
                    {
                        return requestappi.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                    }
                    else
                    {
                        return requestappi.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", responseNew.ErrorMessage));
                    }
                }
            }
            return requestappi.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
        }

        [HttpPut]
        [Route("updatePassByUser")]
        [Permission(Action = "Update", Function = "USER")]
        public async Task<HttpResponseMessage> UpdatePassByUser(HttpRequestMessage request, ChangePasswordViewModel applicationUserViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    AppUserManager.RemovePassword(applicationUserViewModel.Id);
                    var result = await AppUserManager.AddPasswordAsync(applicationUserViewModel.Id, applicationUserViewModel.Password);
                    if (result.Succeeded)
                    {
                        return request.CreateResponse(HttpStatusCode.OK, applicationUserViewModel);
                    }
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Join(",", result.Errors));
                }
                catch (NameDuplicatedException dex)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, dex.Message);
                }
            }
            return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
        }

        [HttpPost]
        [Authorize]
        [Route("logout")]
        public HttpResponseMessage Logout(HttpRequestMessage request)
        {
            var authenticationManager = HttpContext.Current.GetOwinContext().Authentication;
            authenticationManager.SignOut();
            return request.CreateResponse(HttpStatusCode.OK, new { success = true });
        }
    }
}
