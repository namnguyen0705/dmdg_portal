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
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/tunhaycam")]
    [Authorize]
    public class TuNhayCamController : ApiControllerBase
    {
        private readonly ITuNhayCamRepository _tuNhayCamRepository;
        private readonly IUnitOfWork _unitOfWork;
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        public TuNhayCamController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ITuNhayCamRepository tuNhayCamRepository): base(unitOfWork, errorRepository)
        {
            _tuNhayCamRepository = tuNhayCamRepository;
            _unitOfWork = unitOfWork;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Authorize]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _tuNhayCamRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<TuNhayCam>, IEnumerable<TuNhayCamViewModel>>(model);

                PaginationSet<TuNhayCamViewModel> pagedSet = new PaginationSet<TuNhayCamViewModel>()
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
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _tuNhayCamRepository.GetSingleById(id);
                var modelVm = Mapper.Map<TuNhayCam, TuNhayCamViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getbyidtunhaycam")]
        [HttpGet]
        public HttpResponseMessage GetByIdLoaiCongTrinh(HttpRequestMessage request, int? id = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var query = _tuNhayCamRepository.GetAll().ToList();
                if (id != null)
                {
                    query = query.Where(x => x.Id == id).ToList();
                }
                else
                {
                    query = _tuNhayCamRepository.GetAll().ToList();
                }
                var model = query.OrderBy(x => x.Id);
                var modelVm = Mapper.Map<IEnumerable<TuNhayCam>, IEnumerable<TuNhayCamViewModel>>(model);
                response = request.CreateResponse(HttpStatusCode.OK, model);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, TuNhayCamViewModel pageVm)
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
                    var newTuNhayCam = new TuNhayCam();
                    newTuNhayCam.Ten = pageVm.Ten;
                    _tuNhayCamRepository.Add(newTuNhayCam);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý từ nhạy cảm",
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
        [HttpPost]
        public HttpResponseMessage Update(HttpRequestMessage request, TuNhayCamViewModel pageVm)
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
                    var dbTuNhayCam = _tuNhayCamRepository.GetSingleById(pageVm.Id);
                    dbTuNhayCam.UpdateTuNhayCam(pageVm);
                    _tuNhayCamRepository.Update(dbTuNhayCam);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý từ nhạy cảm",
                        HanhDong = 1,
                        NoiDung = dbTuNhayCam.Ten,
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
                    foreach (var id in lst)
                    {
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý từ nhạy cảm",
                            HanhDong = 2,
                            NoiDung = _tuNhayCamRepository.GetSingleById(id).Ten,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        _tuNhayCamRepository.Delete(id);
                        _unitOfWork.Commit();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, lst);
                }

                return response;
            });
        }
    }
}