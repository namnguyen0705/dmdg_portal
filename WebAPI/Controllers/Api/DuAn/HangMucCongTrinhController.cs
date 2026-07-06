using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DuAn;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DuAn;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api.DuAn
{
    [RoutePrefix("api/hangmuccongtrinh")]
    [Authorize]
    public class HangMucCongTrinhController : ApiControllerBase
    {
        private readonly ILoaiCongTrinhRepository _loaiCongTrinhRepository;
        private readonly IHangMucCongTrinhRepository _hangMucCongTrinhRepository;
        private readonly IUnitOfWork _unitOfWork;
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        public HangMucCongTrinhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ILoaiCongTrinhRepository loaiCongTrinhRepository, IHangMucCongTrinhRepository hangMucCongTrinhRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _loaiCongTrinhRepository = loaiCongTrinhRepository;
            _hangMucCongTrinhRepository = hangMucCongTrinhRepository;
        }
        
        [Route("getlistpaging")]
        [HttpGet]
        [Authorize]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _hangMucCongTrinhRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.TenHangMuc).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<HangMucCongTrinh>, IEnumerable<HangMucCongTrinhViewModel>>(model);

                PaginationSet<HangMucCongTrinhViewModel> pagedSet = new PaginationSet<HangMucCongTrinhViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm.OrderBy(x=>x.IdLoaiCongTrinh)
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _hangMucCongTrinhRepository.GetSingleById(id);
                var modelVm = Mapper.Map<HangMucCongTrinh, HangMucCongTrinhViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getbyidloaicongtrinh")]
        [HttpGet]
        public HttpResponseMessage GetByIdLoaiCongTrinh(HttpRequestMessage request, int? id = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var query = _hangMucCongTrinhRepository.GetAll().ToList();
                if (id != null)
                {
                    query = query.Where(x => x.IdLoaiCongTrinh == id).ToList();
                } else
                {
                    query = _hangMucCongTrinhRepository.GetAll().ToList();
                }
                var model = query.OrderBy(x => x.Id);
                var modelVm = Mapper.Map<IEnumerable<HangMucCongTrinh>, IEnumerable<HangMucCongTrinhViewModel>>(model);
                response = request.CreateResponse(HttpStatusCode.OK, model);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, HangMucCongTrinhViewModel pageVm)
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
                    var newHangMucCongTrinh = new HangMucCongTrinh();
                    newHangMucCongTrinh.IdLoaiCongTrinh = pageVm.IdLoaiCongTrinh;
                    newHangMucCongTrinh.TenHangMuc = pageVm.TenHangMuc;
                    newHangMucCongTrinh.CreatedDate = DateTime.Now;
                    newHangMucCongTrinh.CreatedBy = User.Identity.GetUserId();
                    _hangMucCongTrinhRepository.Add(newHangMucCongTrinh);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý tên loại công trình",
                        HanhDong = 0,
                        NoiDung = pageVm.TenHangMuc,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }


        [Route("update")]
        [HttpPost]
        public HttpResponseMessage Update(HttpRequestMessage request, HangMucCongTrinhViewModel pageVm)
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
                    var dbHangMucCongTrinh = _hangMucCongTrinhRepository.GetSingleById(pageVm.Id);
                    dbHangMucCongTrinh.UpdateHangMucCongTrinh(pageVm);
                    dbHangMucCongTrinh.UpdatedDate = DateTime.Now;
                    dbHangMucCongTrinh.UpdatedBy = User.Identity.GetUserId();
                    _hangMucCongTrinhRepository.Update(dbHangMucCongTrinh);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý tên loại công trình",
                        HanhDong = 1,
                        NoiDung = dbHangMucCongTrinh.TenHangMuc,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, string lstid)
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
                    var lst = new JavaScriptSerializer().Deserialize<List<int>>(lstid);
                    foreach(var id in lst)
                    {
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý tên loại công trình",
                            HanhDong = 2,
                            NoiDung = _hangMucCongTrinhRepository.GetSingleById(id).TenHangMuc,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        _hangMucCongTrinhRepository.Delete(id);
                        _unitOfWork.Commit();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, lst);
                }

                return response;
            });
        }
    }
}