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
    [RoutePrefix("api/phanmem")]
    [Authorize]
    public class PhanMemController : ApiControllerBase
    {
        private readonly IPhanMemRepository _chuDeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PhanMemController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPhanMemRepository chuDeRepository) : base(unitOfWork, errorRepository)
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
                var modelVm = Mapper.Map<IEnumerable<PhanMem>, IEnumerable<PhanMemViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "PHANMEM")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _chuDeRepository.GetMulti(x => !x.Delete);
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                //var modelVm = Mapper.Map<IEnumerable<PhanMem>, IEnumerable<PhanMemViewModel>>(model);
                var modelVm = model.Select(item => new PhanMemViewModel()
                {
                    Id = item.Id,
                    Ten = item.Ten,
                    Ma = item.Ma,
                    Status = item.Status
                });
                PaginationSet<PhanMemViewModel> pagedSet = new PaginationSet<PhanMemViewModel>()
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
        [Permission(Action = "Read", Function = "PHANMEM")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _chuDeRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PhanMem, PhanMemViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "PHANMEM")]
        public HttpResponseMessage Create(HttpRequestMessage request, PhanMemViewModel phanMem)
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
                    var newDocument = new PhanMem();
                    newDocument.UpdatePhanMem(phanMem);
                    newDocument.CreatedDate = DateTime.Now;
                    newDocument.CreatedBy = User.Identity.GetUserId();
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
        [Permission(Action = "Update", Function = "PHANMEM")]
        public HttpResponseMessage Update(HttpRequestMessage request, PhanMemViewModel phanMem)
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
                    var dbDocument = _chuDeRepository.GetSingleById(phanMem.Id);
                    dbDocument.UpdatePhanMem(phanMem);
                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();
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
        [Permission(Action = "Delete", Function = "PHANMEM")]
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
                    _chuDeRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
