using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/linkweb")]
    [Authorize]
    public class PortalLinkWebController : ApiControllerBase
    {
        private readonly ILinkWebRepository _linkWebRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalLinkWebController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ILinkWebRepository linkWebRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _linkWebRepository = linkWebRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _linkWebRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getbythoigianhethan")]
        [HttpGet]
        public HttpResponseMessage GetByThoiGian(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var d = DateTime.Now;
                var model = _linkWebRepository.GetAll().Where(x=>x.ThoiGianHetHan < d).ToList();
                var modelVm = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "LINKWEB")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null, int? typelink = null, bool hethan = false)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _linkWebRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                if(typelink != null)
                {
                    query = query.Where(x => x.TypeLink == Convert.ToInt32(typelink)).ToList();
                }
                if(hethan)
                {
                    var d = DateTime.Now;
                    query = query.Where(x => x.ThoiGianHetHan < d && x.Status == true).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(model);

                PaginationSet<PortalLinkWebViewModel> pagedSet = new PaginationSet<PortalLinkWebViewModel>()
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
        [Permission(Action = "Read", Function = "LINKWEB")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalLinkWeb, PortalLinkWebGetViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "LINKWEB")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalLinkWebViewModel linkWebVm)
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
                    var newLinkWeb = new PortalLinkWeb();
                    newLinkWeb.UpdateLinkWeb(linkWebVm);
                    newLinkWeb.CreatedDate = DateTime.Now;
                    newLinkWeb.CreatedBy = User.Identity.GetUserId();
                    _linkWebRepository.Add(newLinkWeb);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Link web",
                        HanhDong = 0,
                        NoiDung = linkWebVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<LinkWeb, LinkWebViewModel>(newLinkWeb);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "LINKWEB")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalLinkWebViewModel linkWebVm)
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
                    var dbLinkWeb = _linkWebRepository.GetSingleById(linkWebVm.Id);
                    dbLinkWeb.UpdateLinkWeb(linkWebVm);
                    dbLinkWeb.UpdatedDate = DateTime.Now;
                    dbLinkWeb.UpdatedBy = User.Identity.GetUserId();
                    _linkWebRepository.Update(dbLinkWeb);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Link web",
                        HanhDong = 1,
                        NoiDung = dbLinkWeb.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<LinkWeb, LinkWebViewModel>(dbLinkWeb);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "LINKWEB")]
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
                        ChucNang = "Quản lý thông tin Web >> Link web",
                        HanhDong = 2,
                        NoiDung = _linkWebRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
