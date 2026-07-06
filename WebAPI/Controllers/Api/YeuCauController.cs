using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/yeucau")]
    [Authorize]
    public class YeuCauController : ApiControllerBase
    {
        private readonly IYeuCauThayDoiRepository _yeuCauThayDoiRepository;
        private readonly IAppUserPhanMemRepository _appUserPhanMemRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPhanMemRepository _phanMemRepository;

        public YeuCauController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IYeuCauThayDoiRepository YeuCauThayDoiRepository, IAppUserPhanMemRepository appUserPhanMemRepository, IPhanMemRepository phanMemRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _yeuCauThayDoiRepository = YeuCauThayDoiRepository;
            _appUserPhanMemRepository = appUserPhanMemRepository;
            _phanMemRepository = phanMemRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "YEUCAUPHANMEM")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _yeuCauThayDoiRepository.GetMulti(x =>!x.Delete);
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<YeuCauThayDoi>, IEnumerable<YeuCauThayDoiViewModel>>(model);

                PaginationSet<YeuCauThayDoiViewModel> pagedSet = new PaginationSet<YeuCauThayDoiViewModel>()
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
        [Permission(Action = "Read", Function = "YEUCAUPHANMEM")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _yeuCauThayDoiRepository.GetById(id);
                var list = _phanMemRepository.GetByUser(model.IdUser).ToList();
                var listPhanMems = list.Select(item => new PhanMemViewModel()
                {
                    Id = item.Id,
                    Ten = item.Ten,
                    Checked = item.AppUserPhanMems?.Count > 0
                }).ToList();
                var listYeuCauPhanMems = _phanMemRepository.GetByYeuCau(model.Id).Select(item=> new PhanMemViewModel()
                {
                    Id = item.Id,
                    Ten = item.Ten,
                    Checked = item.YeuCauThayDoiPhanMems?.Count > 0
                }).ToList();
                var modelVm = Mapper.Map<YeuCauThayDoi, YeuCauThayDoiViewModel>(model);
                modelVm.PhanMemCus = listPhanMems;
                modelVm.PhanMems = listYeuCauPhanMems;
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("capnhatphanmem")]
        [HttpPut]
        [Permission(Action = "Update", Function = "YEUCAUPHANMEM")]
        public HttpResponseMessage Update(HttpRequestMessage request, YeuCauThayDoiViewModel yeuCauThayDoiViewModel)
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
                    _appUserPhanMemRepository.DeleteMulti(x=>x.IdUser == yeuCauThayDoiViewModel.IdUser);
                    foreach (var item in yeuCauThayDoiViewModel.PhanMems)
                    {
                        _appUserPhanMemRepository.Add(new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            IdUser = yeuCauThayDoiViewModel.IdUser
                        });
                    }

                    var yeuCau = _yeuCauThayDoiRepository.GetSingleById(yeuCauThayDoiViewModel.Id);
                    yeuCau.Status = true;
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<LinkWeb, LinkWebViewModel>(dbLinkWeb);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }
    }
}
