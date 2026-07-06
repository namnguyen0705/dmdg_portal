using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Script.Serialization;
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
    [RoutePrefix("api/coquanbanhanh")]
    [Authorize]
    public class PortalCoQuanBanHanhController : ApiControllerBase
    {
        private readonly ICoQuanBanHanhRepository _linkWebRepository;
        private readonly IPortalCoQuanLoaiRepository _coQuanBanHanhDocumentCategoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalCoQuanBanHanhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ICoQuanBanHanhRepository linkWebRepository,
            IPortalCoQuanLoaiRepository coQuanBanHanhDocumentCategoryRepository
            ) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _linkWebRepository = linkWebRepository;
            _coQuanBanHanhDocumentCategoryRepository = coQuanBanHanhDocumentCategoryRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _linkWebRepository.GetAll().OrderBy(x => x.DisplayOrder);
                var modelVm = Mapper.Map<IEnumerable<PortalCoQuanBanHanh>, IEnumerable<PortalCoQuanBanHanhViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "COQUANBANHANH")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _linkWebRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.TenCoQuan).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.DisplayOrder).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalCoQuanBanHanh>, IEnumerable<PortalCoQuanBanHanhViewModel>>(model);

                PaginationSet<PortalCoQuanBanHanhViewModel> pagedSet = new PaginationSet<PortalCoQuanBanHanhViewModel>()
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
        [Permission(Action = "Read", Function = "COQUANBANHANH")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalCoQuanBanHanh, PortalCoQuanBanHanhViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getbyidnew/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "COQUANBANHANH")]
        public HttpResponseMessage GetByIdNew(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
            //var lstLoaiVanBans = _coQuanBanHanhDocumentCategoryRepository.GetMulti(x => x.IDCoQuanBanHanh == id);
            var model = _linkWebRepository.GetByID(id);
            var modelVm = Mapper.Map<PortalCoQuanBanHanh, PortalCoQuanBanHanhViewModel>(model);
            //modelVm.PortalCoQuanBanHanhDocumentCategories = lstLoaiVanBans;
            response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            //return request.CreateResponse(HttpStatusCode.OK, new
            //{
            //    data = response,
            //    lstLoaiVanBans = lstLoaiVanBans
            //});
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "COQUANBANHANH")]
        public HttpResponseMessage Create(HttpRequestMessage request, string listId, PortalCoQuanBanHanhViewModel linkWebVm)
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
                    var newCoQuanBanHanh = new PortalCoQuanBanHanh();
                    newCoQuanBanHanh.UpdateCoQuanBanHanh(linkWebVm);
                    newCoQuanBanHanh.CreatedDate = DateTime.Now;
                    newCoQuanBanHanh.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Cơ quan ban hành",
                        HanhDong = 0,
                        NoiDung = linkWebVm.TenCoQuan,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Add(newCoQuanBanHanh);
                    _unitOfWork.Commit();

                    var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);
                    foreach (var item in lst)
                    {
                        try
                        {
                            _coQuanBanHanhDocumentCategoryRepository.Add(new PortalCoQuanLoai()
                            {
                                IDCoQuanBanHanh = newCoQuanBanHanh.Id,
                                IDPortalDocumentCategory = item
                            });
                            _unitOfWork.Commit();
                        }
                        catch (Exception e)
                        {

                        }
                    }
                    //var responseData = Mapper.Map<CoQuanBanHanh, CoQuanBanHanhViewModel>(newCoQuanBanHanh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "COQUANBANHANH")]
        public HttpResponseMessage Update(HttpRequestMessage request, string listId, PortalCoQuanBanHanhViewModel linkWebVm)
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
                    var dbCoQuanBanHanh = _linkWebRepository.GetSingleById(linkWebVm.Id);
                    dbCoQuanBanHanh.UpdateCoQuanBanHanh(linkWebVm);
                    dbCoQuanBanHanh.UpdatedDate = DateTime.Now;
                    dbCoQuanBanHanh.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Cơ quan ban hành",
                        HanhDong = 1,
                        NoiDung = linkWebVm.TenCoQuan,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Update(dbCoQuanBanHanh);
                    _unitOfWork.Commit();

                    _coQuanBanHanhDocumentCategoryRepository.DeleteMulti(x => x.IDCoQuanBanHanh == dbCoQuanBanHanh.Id);
                    _unitOfWork.Commit();

                    var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);
                    foreach (var item in lst)
                    {
                        try
                        {
                            _coQuanBanHanhDocumentCategoryRepository.Add(new PortalCoQuanLoai()
                            {
                                IDCoQuanBanHanh = dbCoQuanBanHanh.Id,
                                IDPortalDocumentCategory = item
                            });
                            _unitOfWork.Commit();
                        }
                        catch (Exception e)
                        {

                        }
                    }

                    //var responseData = Mapper.Map<CoQuanBanHanh, CoQuanBanHanhViewModel>(dbCoQuanBanHanh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "LIBRARY")]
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
                        ChucNang = "Quản lý văn bản >> Cơ quan ban hành",
                        HanhDong = 1,
                        NoiDung = _linkWebRepository.GetSingleById(id).TenCoQuan,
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
