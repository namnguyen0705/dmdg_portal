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
    [RoutePrefix("api/danhmuchuongdan")]
    [Authorize]
    public class PortalDanhMucHuongDanController : ApiControllerBase
    {
        private readonly IDanhMucHuongDanRepository _linkWebRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalDanhMucHuongDanController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDanhMucHuongDanRepository linkWebRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _linkWebRepository = linkWebRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _linkWebRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalDanhMucHuongDan>, IEnumerable<PortalDanhMucHuongDanViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DANHMUCHUONGDAN")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _linkWebRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalDanhMucHuongDan>, IEnumerable<PortalDanhMucHuongDanViewModel>>(model);

                PaginationSet<PortalDanhMucHuongDanViewModel> pagedSet = new PaginationSet<PortalDanhMucHuongDanViewModel>()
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
        [Permission(Action = "Read", Function = "DANHMUCHUONGDAN")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _linkWebRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalDanhMucHuongDan, PortalDanhMucHuongDanViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DANHMUCHUONGDAN")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalDanhMucHuongDanViewModel linkWebVm)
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
                    var newDanhMucHuongDan = new PortalDanhMucHuongDan();
                    newDanhMucHuongDan.UpdateDanhMucHuongDan(linkWebVm);
                    newDanhMucHuongDan.CreatedDate = DateTime.Now;
                    newDanhMucHuongDan.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hướng dẫn >> Danh mục hướng dẫn",
                        HanhDong = 0,
                        NoiDung = linkWebVm.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });


                    _linkWebRepository.Add(newDanhMucHuongDan);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<DanhMucHuongDan, DanhMucHuongDanViewModel>(newDanhMucHuongDan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DANHMUCHUONGDAN")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalDanhMucHuongDanViewModel linkWebVm)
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
                    var dbDanhMucHuongDan = _linkWebRepository.GetSingleById(linkWebVm.Id);
                    dbDanhMucHuongDan.UpdateDanhMucHuongDan(linkWebVm);
                    dbDanhMucHuongDan.UpdatedDate = DateTime.Now;
                    dbDanhMucHuongDan.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Hướng dẫn >> Danh mục hướng dẫn",
                        HanhDong = 1,
                        NoiDung = linkWebVm.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _linkWebRepository.Update(dbDanhMucHuongDan);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<DanhMucHuongDan, DanhMucHuongDanViewModel>(dbDanhMucHuongDan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DANHMUCHUONGDAN")]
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
                        ChucNang = "Hướng dẫn >> Danh mục hướng dẫn",
                        HanhDong = 2,
                        NoiDung = _linkWebRepository.GetSingleById(id).Ten,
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
