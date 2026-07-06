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
    [RoutePrefix("api/giaidoanduan")]
    [Authorize]
    public class GiaiDoanDuAnController : ApiControllerBase
    {
        private readonly IGiaiDoanDuAnRepository _giaiDoanDuAnRepository;
        private readonly IUnitOfWork _unitOfWork;
        public GiaiDoanDuAnController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IGiaiDoanDuAnRepository giaiDoanDuAnRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _giaiDoanDuAnRepository = giaiDoanDuAnRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _giaiDoanDuAnRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<GiaiDoanDuAn>, IEnumerable<GiaiDoanDuAnViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIAIDOANDUAN")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _giaiDoanDuAnRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<GiaiDoanDuAn>, IEnumerable<GiaiDoanDuAnViewModel>>(model);

                PaginationSet<GiaiDoanDuAnViewModel> pagedSet = new PaginationSet<GiaiDoanDuAnViewModel>()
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
        [Permission(Action = "Read", Function = "GIAIDOANDUAN")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _giaiDoanDuAnRepository.GetSingleById(id);
                var modelVm = Mapper.Map<GiaiDoanDuAn, GiaiDoanDuAnViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "GIAIDOANDUAN")]
        public HttpResponseMessage Create(HttpRequestMessage request, GiaiDoanDuAnViewModel pageVm)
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
                    var newGiaiDoanDuAn = new GiaiDoanDuAn();
                    newGiaiDoanDuAn.Ten = pageVm.Ten;
                    newGiaiDoanDuAn.CreatedDate = DateTime.Now;
                    newGiaiDoanDuAn.CreatedBy = User.Identity.GetUserId();
                    _giaiDoanDuAnRepository.Add(newGiaiDoanDuAn);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Giai đoạn dự án",
                        HanhDong = 0,
                        NoiDung = pageVm.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GiaiDoanDuAn, GiaiDoanDuAnViewModel>(newGiaiDoanDuAn);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "GIAIDOANDUAN")]
        public HttpResponseMessage Update(HttpRequestMessage request, GiaiDoanDuAnViewModel pageVm)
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
                    var dbGiaiDoanDuAn = _giaiDoanDuAnRepository.GetSingleById(pageVm.Id);
                    dbGiaiDoanDuAn.Ten = pageVm.Ten;
                    dbGiaiDoanDuAn.UpdatedDate = DateTime.Now;
                    dbGiaiDoanDuAn.UpdatedBy = User.Identity.GetUserId();
                    _giaiDoanDuAnRepository.Update(dbGiaiDoanDuAn);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Giai đoạn dự án",
                        HanhDong = 1,
                        NoiDung = dbGiaiDoanDuAn.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GiaiDoanDuAn, GiaiDoanDuAnViewModel>(dbGiaiDoanDuAn);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "GIAIDOANDUAN")]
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
                        ChucNang = "Quản lý Giai đoạn dự án",
                        HanhDong = 2,
                        NoiDung = _giaiDoanDuAnRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _giaiDoanDuAnRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
