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
    [RoutePrefix("api/loaicongtrinh")]
    [Authorize]
    public class LoaiCongTrinhController : ApiControllerBase
    {
        private readonly ILoaiCongTrinhRepository _loaiCongTrinhRepository;
        private readonly IUnitOfWork _unitOfWork;
        public LoaiCongTrinhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ILoaiCongTrinhRepository loaiCongTrinhRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _loaiCongTrinhRepository = loaiCongTrinhRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _loaiCongTrinhRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<LoaiCongTrinh>, IEnumerable<LoaiCongTrinhViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "LOAICONGTRINH")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _loaiCongTrinhRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<LoaiCongTrinh>, IEnumerable<LoaiCongTrinhViewModel>>(model);

                PaginationSet<LoaiCongTrinhViewModel> pagedSet = new PaginationSet<LoaiCongTrinhViewModel>()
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
        [Permission(Action = "Read", Function = "LOAICONGTRINH")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _loaiCongTrinhRepository.GetSingleById(id);
                var modelVm = Mapper.Map<LoaiCongTrinh, LoaiCongTrinhViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "LOAICONGTRINH")]
        public HttpResponseMessage Create(HttpRequestMessage request, LoaiCongTrinhViewModel pageVm)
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
                    var newLoaiCongTrinh = new LoaiCongTrinh();
                    newLoaiCongTrinh.Ten = pageVm.Ten;
                    newLoaiCongTrinh.CreatedDate = DateTime.Now;
                    newLoaiCongTrinh.CreatedBy = User.Identity.GetUserId();
                    _loaiCongTrinhRepository.Add(newLoaiCongTrinh);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Loại công trình",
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
        [Permission(Action = "Update", Function = "LOAICONGTRINH")]
        public HttpResponseMessage Update(HttpRequestMessage request, LoaiCongTrinhViewModel pageVm)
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
                    var dbLoaiCongTrinh = _loaiCongTrinhRepository.GetSingleById(pageVm.Id);
                    dbLoaiCongTrinh.Ten = pageVm.Ten;
                    dbLoaiCongTrinh.UpdatedDate = DateTime.Now;
                    dbLoaiCongTrinh.UpdatedBy = User.Identity.GetUserId();
                    _loaiCongTrinhRepository.Update(dbLoaiCongTrinh);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Loại công trình",
                        HanhDong = 1,
                        NoiDung = dbLoaiCongTrinh.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<LoaiCongTrinh, LoaiCongTrinhViewModel>(dbLoaiCongTrinh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "LOAICONGTRINH")]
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
                        ChucNang = "Quản lý Loại công trình",
                        HanhDong = 2,
                        NoiDung = _loaiCongTrinhRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _loaiCongTrinhRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
