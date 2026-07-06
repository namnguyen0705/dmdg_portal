using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Script.Serialization;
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
    [RoutePrefix("api/coquanloai")]
    [Authorize]
    public class PortalCoQuanLoaiController : ApiControllerBase
    {
        private readonly IPortalCoQuanLoaiRepository _linkWebRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalCoQuanLoaiController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPortalCoQuanLoaiRepository linkWebRepository
            ) : base(unitOfWork, errorRepository)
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
                var modelVm = Mapper.Map<IEnumerable<PortalCoQuanLoai>, IEnumerable<PortalCoQuanLoaiViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getbycoquan/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "COQUANBANHANH")]
        public HttpResponseMessage GetByCoQuan(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetMulti(x => x.IDCoQuanBanHanh == id);
                var modelVm = Mapper.Map<IEnumerable<PortalCoQuanLoai>, IEnumerable< PortalCoQuanLoaiViewModel>>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
    }
}
