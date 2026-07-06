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
    [RoutePrefix("api/huongdan")]
    [Authorize]
    public class PortalHuongDanController : ApiControllerBase
    {
        private readonly IHuongDanRepository _linkWebRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalHuongDanController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IHuongDanRepository linkWebRepository) : base(unitOfWork, errorRepository)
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
                var modelVm = Mapper.Map<IEnumerable<PortalHuongDan>, IEnumerable<PortalHuongDanViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "HUONGDAN")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int? idDanhMuc = null, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _linkWebRepository.GetMulti(x=> idDanhMuc == null || x.IdDanhMuc == idDanhMuc);
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.TenHuongDan).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.TenHuongDan).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalHuongDan>, IEnumerable<PortalHuongDanViewModel>>(model);

                PaginationSet<PortalHuongDanViewModel> pagedSet = new PaginationSet<PortalHuongDanViewModel>()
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
        [Permission(Action = "Read", Function = "HUONGDAN")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalHuongDan, PortalHuongDanViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "HUONGDAN")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalHuongDanViewModel linkWebVm)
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
                    var newHuongDan = new PortalHuongDan();
                    newHuongDan.UpdateHuongDan(linkWebVm);
                    newHuongDan.CreatedDate = DateTime.Now;
                    newHuongDan.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hướng dẫn >> Hướng dẫn",
                        HanhDong = 0,
                        NoiDung = linkWebVm.TenHuongDan,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Add(newHuongDan);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<HuongDan, HuongDanViewModel>(newHuongDan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "HUONGDAN")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalHuongDanViewModel linkWebVm)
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
                    var dbHuongDan = _linkWebRepository.GetSingleById(linkWebVm.Id);
                    dbHuongDan.UpdateHuongDan(linkWebVm);
                    dbHuongDan.UpdatedDate = DateTime.Now;
                    dbHuongDan.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hướng dẫn >> Hướng dẫn",
                        HanhDong = 1,
                        NoiDung = linkWebVm.TenHuongDan,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Update(dbHuongDan);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<HuongDan, HuongDanViewModel>(dbHuongDan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "HUONGDAN")]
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
                        ChucNang = "Hướng dẫn >> Hướng dẫn",
                        HanhDong = 0,
                        NoiDung = _linkWebRepository.GetSingleById(id).TenHuongDan,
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
