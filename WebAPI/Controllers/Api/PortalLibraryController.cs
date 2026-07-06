using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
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
    [RoutePrefix("api/library")]
    [Authorize]
    public class PortalLibraryController : ApiControllerBase
    {
        private readonly ILibraryRepository _linkWebRepository;
        private readonly ILibraryDetailRepository _libraryDetailRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalLibraryController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ILibraryRepository linkWebRepository, ILibraryDetailRepository libraryDetailRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _linkWebRepository = linkWebRepository;
            _libraryDetailRepository = libraryDetailRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _linkWebRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalLibrary>, IEnumerable<PortalLibraryViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "LINKWEB")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _linkWebRepository.GetAll();
                if (filter != null)
                {
                    query = query.Where(x => x.Name.Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalLibrary>, IEnumerable<PortalLibraryViewModel>>(model);

                PaginationSet<PortalLibraryViewModel> pagedSet = new PaginationSet<PortalLibraryViewModel>()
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
        [Permission(Action = "Read", Function = "LINKWEB")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetById(id);
                var modelVm = Mapper.Map<PortalLibrary, PortalLibraryViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "LINKWEB")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalLibraryViewModel linkWebVm)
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
                    var newLibrary = new PortalLibrary();
                    newLibrary.UpdateLibrary(linkWebVm);
                    newLibrary.CreatedDate = DateTime.Now;
                    newLibrary.CreatedBy = User.Identity.GetUserId();
                    _linkWebRepository.Add(newLibrary);
                    _unitOfWork.Commit();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Thư viện",
                        HanhDong = 0,
                        NoiDung = linkWebVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<Library, LibraryViewModel>(newLibrary);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "LINKWEB")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalLibraryViewModel linkWebVm)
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
                    _libraryDetailRepository.DeleteMulti(x=>x.IdLibrary == linkWebVm.Id);
                    var dbLibrary = _linkWebRepository.GetSingleById(linkWebVm.Id);
                    dbLibrary.UpdateLibrary(linkWebVm);
                    dbLibrary.UpdatedDate = DateTime.Now;
                    dbLibrary.UpdatedBy = User.Identity.GetUserId();
                    _linkWebRepository.Update(dbLibrary);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Thư viện",
                        HanhDong = 1,
                        NoiDung = dbLibrary.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<Library, LibraryViewModel>(dbLibrary);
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
                        ChucNang = "Quản lý thông tin Web >> Thư viện",
                        HanhDong = 2,
                        NoiDung = _linkWebRepository.GetSingleById(id).Name,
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
