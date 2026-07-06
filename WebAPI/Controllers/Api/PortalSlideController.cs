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
using WebAPI.Models.Common;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/slide")]
    [Authorize]
    public class PortalSlideController : ApiControllerBase
    {
        private readonly ISlideRepository _slideRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalSlideController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ISlideRepository slideRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _slideRepository = slideRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _slideRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalSlide>, IEnumerable<PortalSlideViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "SLIDE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _slideRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var  model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalSlide>, IEnumerable<PortalSlideViewModel>>(model);

                PaginationSet<PortalSlideViewModel> pagedSet = new PaginationSet<PortalSlideViewModel>()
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
        [Permission(Action = "Read", Function = "SLIDE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _slideRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalSlide, PortalSlideViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "SLIDE")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalSlideViewModel slideVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var duoiFile = slideVm.Image.Substring(slideVm.Image.LastIndexOf('.') + 1);
                bool name;
                string[] lstDuoiFileAnh = { "jpg", "png", "gif", "jpeg" };
                name = lstDuoiFileAnh.Contains(duoiFile);
                if (name == false)
                {
                    ModelState.AddModelError("Image", "Sai định dạng file");
                }
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var newSlide = new PortalSlide();
                    newSlide.UpdateSlide(slideVm);
                    newSlide.CreatedDate = DateTime.Now;
                    newSlide.CreatedBy = User.Identity.GetUserId();
                    _slideRepository.Add(newSlide);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Banner",
                        HanhDong = 0,
                        NoiDung = slideVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<Slide, SlideViewModel>(newSlide);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "SLIDE")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalSlideViewModel slideVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var duoiFile = slideVm.Image.Substring(slideVm.Image.LastIndexOf('.')+1);
                bool name;
                string[] lstDuoiFileAnh = { "jpg", "png", "gif", "jpeg" };
                name = lstDuoiFileAnh.Contains(duoiFile);
                if(name == false)
                {
                    ModelState.AddModelError("Image", "Sai định dạng file");
                }
                if (!ModelState.IsValid)
                {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var dbSlide = _slideRepository.GetSingleById(slideVm.Id);
                    dbSlide.UpdateSlide(slideVm);
                    dbSlide.UpdatedDate = DateTime.Now;
                    dbSlide.UpdatedBy = User.Identity.GetUserId();
                    _slideRepository.Update(dbSlide);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Banner",
                        HanhDong = 1,
                        NoiDung = slideVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<Slide, SlideViewModel>(dbSlide);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "SLIDE")]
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
                        ChucNang = "Quản lý thông tin Web >> Banner",
                        HanhDong = 2,
                        NoiDung = _slideRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _slideRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
