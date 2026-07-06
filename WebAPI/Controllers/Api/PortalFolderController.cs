using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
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
using WebAPI.Models.Systems;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/folder")]
    [Authorize]
    public class FolderController : ApiControllerBase
    {
        private readonly IFolderRepository _folderRepository;
        private readonly IUnitOfWork _unitOfWork;
        public FolderController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IFolderRepository folderRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _folderRepository = folderRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _folderRepository.GetAll().ToList();

                var modelVm = Mapper.Map<IEnumerable<PortalFolder>, IEnumerable<PortalFolderViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }
        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "QUANLYFILE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _folderRepository.GetSingleById(id);

                var responseData = Mapper.Map<PortalFolder, PortalFolderViewModel>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);

                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "QUANLYFILE")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalFolderViewModel folderViewModel)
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
                    var newFolder = new PortalFolder();
                    newFolder.UpdateFolder(folderViewModel);
                    newFolder.CreatedDate = DateTime.Now;
                    newFolder.CreatedBy = User.Identity.GetUserId();
                    newFolder.Status = true;
                    try
                    {
                        var directory = ConfigHelper.GetByKey("PatchUpload") + "/";
                        if (newFolder.ParentId != null)
                        {
                            var child = _folderRepository.GetSingleById(newFolder.ParentId.GetValueOrDefault());
                            directory = directory + FindAllParents(_folderRepository.GetAll().ToList(), child).Aggregate(directory, (current, item) => current + StringHelper.ToUnsignString(item.Name) + "/");
                        }
                        
                        directory = directory + StringHelper.ConvertToUnString(newFolder.Name);
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                        }

                        newFolder.Path = directory;
                    }
                    catch (Exception e)
                    {
                        return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
                    }

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Quản lý file / Thư mục",
                        HanhDong = 0,
                        NoiDung = folderViewModel.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _folderRepository.Add(newFolder);
                    _unitOfWork.Commit();

                    var responseData = Mapper.Map<PortalFolder, PortalFolderViewModel>(newFolder);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "QUANLYFILE")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalFolderViewModel folderViewModel)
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
                    var newFolder = _folderRepository.GetSingleById(folderViewModel.Id);
                    newFolder.UpdateFolder(folderViewModel);
                    newFolder.UpdatedDate = DateTime.Now;
                    newFolder.UpdatedBy = User.Identity.GetUserId();
                    _folderRepository.Update(newFolder);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Quản lý file / Thư mục",
                        HanhDong = 1,
                        NoiDung = newFolder.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var responseData = Mapper.Map<PortalFolder, PortalFolderViewModel>(newFolder);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }
                return response;
            });
        }
        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "QUANLYFILE")]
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
                        ChucNang = "Quản lý thông tin Web >> Quản lý file / Thư mục",
                        HanhDong = 2,
                        NoiDung = _folderRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _folderRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        private IEnumerable<PortalFolder> FindAllParents(List<PortalFolder> allData, PortalFolder child)
        {
            var parent = allData.FirstOrDefault(x => x.Id == child.ParentId);

            return parent == null ? Enumerable.Empty<PortalFolder>() : new[] { parent }.Concat(FindAllParents(allData, parent));
        }
    }
}
