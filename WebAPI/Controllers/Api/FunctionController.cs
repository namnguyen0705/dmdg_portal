using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Systems;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/function")]
    public class FunctionController : ApiControllerBase
    {
        private readonly IFunctionRepository _functionRepository;
        private readonly IUnitOfWork _unitOfWork;
        public FunctionController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IFunctionRepository functionRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _functionRepository = functionRepository;
        }

        [Route("getlisthierarchy")]
        [HttpGet]
        public HttpResponseMessage GetAllHierachy(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                IEnumerable<Function> model;
                if (User.IsInRole("ADMIN"))
                {
                    model = _functionRepository.GetAll().Where(x => x.Menu).OrderBy(z => z.DisplayOrder).ToList();
                }
                else
                {
                    model = _functionRepository.GetListFunctionWithPermission(User.Identity.GetUserId()).Where(x => x.Menu).OrderBy(z => z.DisplayOrder).ToList();
                }

                //var modelVm = Mapper.Map<IEnumerable<Function>, IEnumerable<FunctionViewModel>>(model);
                var modelVm = model.Select(item => new FunctionViewModel()
                {
                    IdFunction = item.IdFunction,
                    ParentId = item.ParentId,
                    Name = item.Name,
                    IconCss = item.IconCss,
                    Url = item.Url,
                    Color = item.Color
                }).ToList();
                //var parents = modelVm.Where(x => x.Parent == null);
                //foreach (var parent in parents)
                //{
                //    parent.ChildFunctions = modelVm.Where(x => x.ParentId == parent.IdFunction).ToList();
                //}
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string idRole = null)
        {
            return CreateHttpResponse(request, () =>
            {
                string userId = null;
                if (!User.IsInRole("Admin"))
                {
                    userId = User.Identity.GetUserId();
                }
                var model = _functionRepository.GetListFunctionAndPermission(idRole, userId);

                var modelVm = model.Select(item => new FunctionViewModel()
                {
                    IdFunction = item.IdFunction,
                    ParentId = item.ParentId,
                    Name = item.Name,
                    Url = item.Url,
                    DisplayOrder = item.DisplayOrder,
                    IconCss = item.IconCss,
                    Color = item.Color,
                    Menu = item.Menu,
                    Status = item.Status,
                    Them = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanCreate,
                    Sua = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanUpdate,
                    Xoa = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanDelete,
                    Xem = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanRead
                });

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getbyparent")]
        [HttpGet]
        public HttpResponseMessage GetByParent(HttpRequestMessage request, string id, string idRole = null)
        {
            return CreateHttpResponse(request, () =>
            {
                string userId = null;
                if (!User.IsInRole("Admin"))
                {
                    userId = User.Identity.GetUserId();
                }
                var model = _functionRepository.GetListFunctionAndPermission(idRole, userId).ToList();
                var modelParent = model.Where(x => x.ParentId == id).ToList();
                List<FunctionViewModel> reList = new List<FunctionViewModel>();
                foreach (var item in modelParent)
                {
                    reList.Add(new FunctionViewModel()
                    {
                        IdFunction = item.IdFunction,
                        ParentId = item.ParentId,
                        Name = item.Name,
                        Url = item.Url,
                        DisplayOrder = item.DisplayOrder,
                        IconCss = item.IconCss,
                        Color = item.Color,
                        Menu = item.Menu,
                        Status = item.Status,
                        Them = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanCreate,
                        Sua = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanUpdate,
                        Xoa = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanDelete,
                        Xem = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanRead
                    });
                    RecursiveFunction(model, item.IdFunction, reList);
                }

                var response = request.CreateResponse(HttpStatusCode.OK, reList);

                return response;
            });
        }

         [Route("getallbyurl")]
        [HttpGet]
        public HttpResponseMessage GetAllByUrl(HttpRequestMessage request, string path, string idRole = null)
        {
            return CreateHttpResponse(request, () =>
            {
                string userId = null;
                if (!User.IsInRole("Admin"))
                {
                    userId = User.Identity.GetUserId();
                }
                var model = _functionRepository.GetListFunctionAndPermission(idRole, userId).OrderBy(x => x.DisplayOrder).ToList();
                string uRL = path.Replace(',', '/');
                Function mp = model.Where(x => x.Url == uRL).FirstOrDefault();
                if (mp != null)
                {
                    string idParent = GetParent(mp, model);
                    var modelParent = model.Where(x => x.ParentId == idParent).OrderBy(x => x.DisplayOrder).ToList();
                    List<FunctionViewModel> reList = new List<FunctionViewModel>();
                    foreach (var item in modelParent)
                    {
                        reList.Add(new FunctionViewModel()
                        {
                            IdFunction = item.IdFunction,
                            ParentId = item.ParentId,
                            Name = item.Name,
                            Url = item.Url,
                            DisplayOrder = item.DisplayOrder,
                            IconCss = item.IconCss,
                            Color = item.Color,
                            Menu = item.Menu,
                            Status = item.Status,
                            Them = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanCreate,
                            Sua = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanUpdate,
                            Xoa = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanDelete,
                            Xem = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanRead
                        });
                        RecursiveFunction(model, item.IdFunction, reList);
                    }

                    return request.CreateResponse(HttpStatusCode.OK, new
                    {
                        data = reList,
                        parent = idParent
                    });
                }
                else
                {
                    return request.CreateResponse(HttpStatusCode.OK, new
                    {
                        data = new List<FunctionViewModel>(),
                        parent = ""
                    });
                }
            });
        }
        public string GetParent(Function func, List<Function> model)
        {
            if(func.ParentId != null)
            {
                Function mp = model.Where(x => x.IdFunction.Trim() == func.ParentId.Trim()).FirstOrDefault();
                if (mp != null)
                    return GetParent(mp, model);
                else
                    return func.IdFunction;
            }
            else
            {
                return func.IdFunction;
            }
        }
        public void RecursiveFunction(List<Function> lstData, string idParent, List<FunctionViewModel> reList)
        {
            var modelChild = lstData.Where(x => x.ParentId == idParent).ToList();
            if (modelChild.Count() > 0)
            {
                foreach (var item in modelChild)
                {
                    reList.Add(new FunctionViewModel()
                    {
                        IdFunction = item.IdFunction,
                        ParentId = item.ParentId,
                        Name = item.Name,
                        Url = item.Url,
                        DisplayOrder = item.DisplayOrder,
                        IconCss = item.IconCss,
                        Color = item.Color,
                        Menu = item.Menu,
                        Status = item.Status,
                        Them = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanCreate,
                        Sua = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanUpdate,
                        Xoa = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanDelete,
                        Xem = item.Permissions == null ? false : item.Permissions.FirstOrDefault()?.CanRead
                    });
                    RecursiveFunction(lstData, item.IdFunction, reList);
                }
            }
        }

        [Route("detail/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "FUNCTION")]
        public HttpResponseMessage Details(HttpRequestMessage request, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, nameof(id) + " không có giá trị.");
            }
            var function = _functionRepository.GetSingleByCondition(x => x.IdFunction == id);
            if (function == null)
            {
                return request.CreateErrorResponse(HttpStatusCode.NoContent, "No data");
            }
            var modelVm = Mapper.Map<Function, FunctionViewModel>(function);

            return request.CreateResponse(HttpStatusCode.OK, modelVm);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [HttpPost]
        [Route("add")]
        [Permission(Action = "Create", Function = "FUNCTION")]
        public HttpResponseMessage Create(HttpRequestMessage request, FunctionViewModel functionViewModel)
        {
            if (ModelState.IsValid)
            {
                var newFunction = new Function();
                try
                {
                    if (_functionRepository.CheckContains(x => x.IdFunction == functionViewModel.IdFunction))
                    {
                        return request.CreateErrorResponse(HttpStatusCode.BadRequest, "ID đã tồn tại");
                    }
                    else
                    {
                        if (functionViewModel.ParentId == "") functionViewModel.ParentId = null;
                        newFunction.UpdateFunction(functionViewModel);

                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Hệ thống >> Chức năng",
                            HanhDong = 0,
                            NoiDung = functionViewModel.Name,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        _functionRepository.Add(newFunction);
                        _unitOfWork.Commit();
                        return request.CreateResponse(HttpStatusCode.OK, functionViewModel);
                    }
                }
                catch (Exception dex)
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
        [Permission(Action = "Update", Function = "FUNCTION")]
        public HttpResponseMessage Update(HttpRequestMessage request, FunctionViewModel functionViewModel)
        {
            if (ModelState.IsValid)
            {
                var function = _functionRepository.GetSingleByCondition(x => x.IdFunction == functionViewModel.IdFunction);
                try
                {
                    if (functionViewModel.ParentId == "") functionViewModel.ParentId = null;
                    function.UpdateFunction(functionViewModel);

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hệ thống >> Chức năng",
                        HanhDong = 1,
                        NoiDung = function.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _functionRepository.Update(function);
                    _unitOfWork.Commit();


                    return request.CreateResponse(HttpStatusCode.OK, function);
                }
                catch (Exception dex)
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
        [Permission(Action = "Delete", Function = "FUNCTION")]
        public HttpResponseMessage Delete(HttpRequestMessage request, string id)
        {

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Hệ thống >> Chức năng",
                HanhDong = 2,
                NoiDung = _functionRepository.GetSingleByCondition(x => x.IdFunction == id).Name,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            _functionRepository.DeleteMulti(x => x.IdFunction == id);
            _unitOfWork.Commit();

            return request.CreateResponse(HttpStatusCode.OK, id);
        }

    }
}