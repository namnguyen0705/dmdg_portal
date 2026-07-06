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
    [RoutePrefix("api/nhomchude")]
    [Authorize]
    public class DienDanNhomChuDeController : ApiControllerBase
    {
        private readonly IDienDanNhomChuDeRepository _nhomChuDeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DienDanNhomChuDeController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDienDanNhomChuDeRepository nhomChuDeRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _nhomChuDeRepository = nhomChuDeRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _nhomChuDeRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<DienDanNhomChuDe>, IEnumerable<DienDanNhomChuDeViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDNHOMCHUDE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _nhomChuDeRepository.GetMulti(x => !x.Delete);
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<DienDanNhomChuDe>, IEnumerable<DienDanNhomChuDeViewModel>>(model);

                PaginationSet<DienDanNhomChuDeViewModel> pagedSet = new PaginationSet<DienDanNhomChuDeViewModel>()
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
        [Permission(Action = "Read", Function = "DDNHOMCHUDE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _nhomChuDeRepository.GetSingleById(id);
                var modelVm = Mapper.Map<DienDanNhomChuDe, DienDanNhomChuDeViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DDNHOMCHUDE")]
        public HttpResponseMessage Create(HttpRequestMessage request, DienDanNhomChuDeViewModel dienDanNhomChuDe)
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
                    var newDocument = new DienDanNhomChuDe();
                    newDocument.UpdateNhomChuDe(dienDanNhomChuDe);
                    newDocument.CreatedDate = DateTime.Now;
                    newDocument.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Chủ đề",
                        HanhDong = 0,
                        NoiDung = dienDanNhomChuDe.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _nhomChuDeRepository.Add(newDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(newDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DDNHOMCHUDE")]
        public HttpResponseMessage Update(HttpRequestMessage request, DienDanNhomChuDeViewModel dienDanNhomChuDe)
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
                    var dbDocument = _nhomChuDeRepository.GetSingleById(dienDanNhomChuDe.Id);
                    dbDocument.UpdateNhomChuDe(dienDanNhomChuDe);
                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Chủ đề",
                        HanhDong = 1,
                        NoiDung = dienDanNhomChuDe.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _nhomChuDeRepository.Update(dbDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(dbDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DDNHOMCHUDE")]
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
                        NoiDung = _nhomChuDeRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _nhomChuDeRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
