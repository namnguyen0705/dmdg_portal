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
    [RoutePrefix("api/documentcategory")]
    [Authorize]
    public class PortalDocumentCategoryController : ApiControllerBase
    {
        private readonly IDocumentCategoryRepository _documentCategoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalDocumentCategoryController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDocumentCategoryRepository documentCategoryRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _documentCategoryRepository = documentCategoryRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _documentCategoryRepository.GetAll().OrderBy(x => x.DisplayOrder);
                var modelVm = Mapper.Map<IEnumerable<PortalDocumentCategory>, IEnumerable<PortalDocumentCategoryViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DOCUMENTCATEGORY")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _documentCategoryRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if (kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.DisplayOrder).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalDocumentCategory>, IEnumerable<PortalDocumentCategoryViewModel>>(model);

                PaginationSet<PortalDocumentCategoryViewModel> pagedSet = new PaginationSet<PortalDocumentCategoryViewModel>()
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
        [Permission(Action = "Read", Function = "DOCUMENTCATEGORY")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _documentCategoryRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalDocumentCategory, PortalDocumentCategoryViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DOCUMENTCATEGORY")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalDocumentCategoryViewModel DocumentCategoryVm)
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
                    var newDocumentCategory = new PortalDocumentCategory();
                    newDocumentCategory.UpdateDocumentCategory(DocumentCategoryVm);
                    newDocumentCategory.CreatedDate = DateTime.Now;
                    newDocumentCategory.CreatedBy = User.Identity.GetUserId();
                    _documentCategoryRepository.Add(newDocumentCategory);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Loại văn bản",
                        HanhDong = 0,
                        NoiDung = DocumentCategoryVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<DocumentCategory, DocumentCategoryViewModel>(newDocumentCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DOCUMENTCATEGORY")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalDocumentCategoryViewModel DocumentCategoryVm)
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
                    var dbDocumentCategory = _documentCategoryRepository.GetSingleById(DocumentCategoryVm.Id);
                    dbDocumentCategory.UpdateDocumentCategory(DocumentCategoryVm);
                    dbDocumentCategory.UpdatedDate = DateTime.Now;
                    dbDocumentCategory.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Loại văn bản",
                        HanhDong = 1,
                        NoiDung = dbDocumentCategory.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });


                    _documentCategoryRepository.Update(dbDocumentCategory);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<DocumentCategory, DocumentCategoryViewModel>(dbDocumentCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DOCUMENTCATEGORY")]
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
                        ChucNang = "Quản lý văn bản >> Loại văn bản",
                        HanhDong = 1,
                        NoiDung = _documentCategoryRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _documentCategoryRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
}
