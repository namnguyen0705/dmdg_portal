using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.UI;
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
    [RoutePrefix("api/nhomcongtrinh")]
    [Authorize]
    public class NhomCongTrinhController : ApiControllerBase
    {
        private readonly INhomCongTrinhRepository _nhomCongTrinhRepository;
        private readonly IUnitOfWork _unitOfWork;
        public NhomCongTrinhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, INhomCongTrinhRepository nhomCongTrinhRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _nhomCongTrinhRepository = nhomCongTrinhRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _nhomCongTrinhRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<NhomCongTrinh>, IEnumerable<NhomCongTrinhViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "NHOMCONGTRINH")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _nhomCongTrinhRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<NhomCongTrinh>, IEnumerable<NhomCongTrinhViewModel>>(model);

                PaginationSet<NhomCongTrinhViewModel> pagedSet = new PaginationSet<NhomCongTrinhViewModel>()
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
        [Permission(Action = "Read", Function = "NHOMCONGTRINH")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _nhomCongTrinhRepository.GetSingleById(id);
                var modelVm = Mapper.Map<NhomCongTrinh, NhomCongTrinhViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "NHOMCONGTRINH")]
        public HttpResponseMessage Create(HttpRequestMessage request, NhomCongTrinhViewModel pageVm)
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
                    var newNhomCongTrinh = new NhomCongTrinh();
                    newNhomCongTrinh.Ten = pageVm.Ten;
                    newNhomCongTrinh.CreatedDate = DateTime.Now;
                    newNhomCongTrinh.CreatedBy = User.Identity.GetUserId();
                    _nhomCongTrinhRepository.Add(newNhomCongTrinh);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Nhóm công trình",
                        HanhDong = 0,
                        NoiDung = pageVm.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "NHOMCONGTRINH")]
        public HttpResponseMessage Update(HttpRequestMessage request, NhomCongTrinhViewModel pageVm)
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
                    var dbNhomCongTrinh = _nhomCongTrinhRepository.GetSingleById(pageVm.Id);
                    dbNhomCongTrinh.Ten = pageVm.Ten;
                    dbNhomCongTrinh.UpdatedDate = DateTime.Now;
                    dbNhomCongTrinh.UpdatedBy = User.Identity.GetUserId();
                    _nhomCongTrinhRepository.Update(dbNhomCongTrinh);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Nhóm công trình",
                        HanhDong = 1,
                        NoiDung = dbNhomCongTrinh.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<NhomCongTrinh, NhomCongTrinhViewModel>(dbNhomCongTrinh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "NHOMCONGTRINH")]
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
                        ChucNang = "Quản lý Nhóm công trình",
                        HanhDong = 2,
                        NoiDung = _nhomCongTrinhRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _nhomCongTrinhRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
