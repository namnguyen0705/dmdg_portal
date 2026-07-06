using Antlr.Runtime.Misc;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;
using WebAPI.Infrastructure.Extensions;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/menu")]
    [Authorize]
    public class PortalMenuController : ApiControllerBase
    {
        private readonly IMenuRepository _MenuRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalMenuController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IMenuRepository MenuRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _MenuRepository = MenuRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _MenuRepository.GetAll().OrderBy(z=>z.DisplayOrder);
                var modelVm = Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getnewlistpaging")]
        [HttpGet]
        public HttpResponseMessage GetNewListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _MenuRepository.GetAll().OrderBy(z => z.DisplayOrder).ToList();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).ToList();
                }
                if (kichhoat != null)
                {
                    model = model.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                var modelVm = Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "MENU")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _MenuRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(model);

                PaginationSet<PortalMenuViewModel> pagedSet = new PaginationSet<PortalMenuViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "MENU")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _MenuRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalMenu, PortalMenuViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "MENU")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalMenuViewModel MenuVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var newMenu = new PortalMenu();
                    newMenu.UpdateMenu(MenuVm);
                    newMenu.CreatedDate = DateTime.Now;
                    newMenu.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Menu trang Web",
                        HanhDong = 0,
                        NoiDung = MenuVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _MenuRepository.Add(newMenu);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Menu, MenuViewModel>(newMenu);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "MENU")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalMenuViewModel MenuVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var dbMenu = _MenuRepository.GetSingleById(MenuVm.Id);
                    dbMenu.UpdateMenu(MenuVm);
                    dbMenu.UpdatedDate = DateTime.Now;
                    dbMenu.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Menu trang Web",
                        HanhDong = 1,
                        NoiDung = MenuVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _MenuRepository.Update(dbMenu);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Menu, MenuViewModel>(dbMenu);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "MENU")]
        public HttpResponseMessage Delete(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Menu trang Web",
                        HanhDong = 2,
                        NoiDung = _MenuRepository.GetSingleByCondition(x => x.Id == id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _MenuRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
