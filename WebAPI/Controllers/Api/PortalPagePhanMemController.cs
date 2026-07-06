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
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/pagephanmem")]
    [Authorize]
    public class PortalPagePhanMemController : ApiControllerBase
    {
        private readonly IPagePhanMemRepository _pagePhanMemRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PortalPagePhanMemController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPagePhanMemRepository PagePhanMemRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _pagePhanMemRepository = PagePhanMemRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _pagePhanMemRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalPagePhanMem>, IEnumerable<PortalPagePhanMemViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "PAGEPHANMEM")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _pagePhanMemRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalPagePhanMem>, IEnumerable<PortalPagePhanMemViewModel>>(model);

                PaginationSet<PortalPagePhanMemViewModel> pagedSet = new PaginationSet<PortalPagePhanMemViewModel>()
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
        [Permission(Action = "Read", Function = "PAGEPHANMEM")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _pagePhanMemRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalPagePhanMem, PortalPagePhanMemViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "PAGEPHANMEM")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalPagePhanMemViewModel pageVm)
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
                    var newPagePhanMem = new PortalPagePhanMem();
                    newPagePhanMem.UpdatePagePhanMem(pageVm);
                    newPagePhanMem.CreatedDate = DateTime.Now;
                    newPagePhanMem.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Trang phần mềm",
                        HanhDong = 0,
                        NoiDung = pageVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = newPagePhanMem.CreatedBy
                    });

                    _pagePhanMemRepository.Add(newPagePhanMem);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Page, PageViewModel>(newPage);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "PAGEPHANMEM")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalPagePhanMemViewModel pageVm)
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
                    var dbPagePhanMem = _pagePhanMemRepository.GetSingleById(pageVm.Id);
                    dbPagePhanMem.UpdatePagePhanMem(pageVm);
                    dbPagePhanMem.UpdatedDate = DateTime.Now;
                    dbPagePhanMem.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Trang phần mềm",
                        HanhDong = 1,
                        NoiDung = dbPagePhanMem.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //_pagePhanMemRepository.Update(dbPagePhanMem);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<PagePhanMem, PagePhanMemViewModel>(dbPagePhanMem);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "PAGEPHANMEM")]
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
                        ChucNang = "Quản lý thông tin Web >> Trang phần mềm",
                        HanhDong = 2,
                        NoiDung = _pagePhanMemRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
            });

                    _pagePhanMemRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
