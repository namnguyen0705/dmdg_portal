using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models.DienDan;
using Data.Repositories;
using Data.Repositories.DienDan;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DienDan;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api.DienDan
{
    [RoutePrefix("api/chude")]
    [Authorize]
    public class DienDanChuDeController : ApiControllerBase
    {
        private readonly IDienDanChuDeRepository _chuDeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DienDanChuDeController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDienDanChuDeRepository chuDeRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _chuDeRepository = chuDeRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _chuDeRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<DienDanChuDe>, IEnumerable<DienDanChuDeViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _chuDeRepository.GetMulti(x => !x.Delete, new []{"NhomChuDe"});
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                //var modelVm = Mapper.Map<IEnumerable<DienDanChuDe>, IEnumerable<DienDanChuDeViewModel>>(model);
                var modelVm = model.Select(item => new DienDanChuDeViewModel()
                {
                    Id = item.Id,
                    Ten = item.Ten,
                    Alias = item.Alias,
                    Icon = item.Icon,
                    MoTa = item.MoTa,
                    SoThuTu = item.SoThuTu,
                    Status = item.Status,
                    NhomChuDe = new DienDanNhomChuDeViewModel()
                    {
                        Ten = item.NhomChuDe?.Ten
                    }
                });
                PaginationSet<DienDanChuDeViewModel> pagedSet = new PaginationSet<DienDanChuDeViewModel>()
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
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _chuDeRepository.GetSingleById(id);
                var modelVm = Mapper.Map<DienDanChuDe, DienDanChuDeViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DDCHUDE")]
        public HttpResponseMessage Create(HttpRequestMessage request, DienDanChuDeViewModel dienDanChuDe)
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
                    var newDocument = new DienDanChuDe();
                    newDocument.UpdateChuDe(dienDanChuDe);
                    newDocument.SoBaiViet = 0;
                    newDocument.SoChuDe = 0;
                    newDocument.CreatedDate = DateTime.Now;
                    newDocument.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Chủ đề",
                        HanhDong = 0,
                        NoiDung = dienDanChuDe.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _chuDeRepository.Add(newDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(newDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DDCHUDE")]
        public HttpResponseMessage Update(HttpRequestMessage request, DienDanChuDeViewModel dienDanChuDe)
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
                    var dbDocument = _chuDeRepository.GetSingleById(dienDanChuDe.Id);
                    dbDocument.UpdateChuDe(dienDanChuDe);
                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Chủ đề",
                        HanhDong = 1,
                        NoiDung = dienDanChuDe.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _chuDeRepository.Update(dbDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(dbDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DDCHUDE")]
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
                        ChucNang = "Diễn đàn >> Chủ đề",
                        HanhDong = 2,
                        NoiDung = _chuDeRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _chuDeRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
