using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using ImageResizer;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Systems;
using WebAPI.Providers;
using System.Web.Script.Serialization;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/file")]
    [Authorize]
    public class PortalFileController : ApiControllerBase
    {
        private readonly IFileRepository _fileRepository;
        private readonly IFolderRepository _folderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private IAppUserRepository _appUserRepository;

        public PortalFileController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IFileRepository fileRepository, IFolderRepository folderRepository, IAppUserRepository appUserRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _fileRepository = fileRepository;
            _folderRepository = folderRepository;
            _appUserRepository = appUserRepository;
        }


        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _fileRepository.GetAll();

                var modelVm = Mapper.Map<IEnumerable<PortalFile>, IEnumerable<PortalFileViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "QUANLYFILE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int idFolder, string filter = null, string duoifile = null, string userUploadFile = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow;
                var query = _fileRepository.GetMulti(x => x.IdFolder == idFolder);
                //var name = _appUserRepository.GetMulti(x => x.FullName.ToLower().Contains(userUploadFile.ToLower())).ToList();
                var name = _appUserRepository.GetMulti(x=>x.Delete == false).ToList();

                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => x.Name.Contains(filter));
                }

                if(duoifile != null)
                {
                    query = query.Where(x => x.Name.ToLower().Contains(duoifile.ToLower()));
                }

                
                if(userUploadFile != null)
                {
                    var nameId = from s in name
                                 where s.FullName.ToLower().Contains(userUploadFile.ToLower())
                                 select s.Id;
                    var idUserName = nameId.FirstOrDefault();
                    query = query.Where(x => x.CreatedBy == idUserName);
                }

                totalRow = query.Count();
                query = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalFile>, IEnumerable<PortalFileViewModel>>(query);

                PaginationSet<PortalFileViewModel> pagedSet = new PaginationSet<PortalFileViewModel>()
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
        [Permission(Action = "Read", Function = "QUANLYFILE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _fileRepository.GetSingleById(id);

                var responseData = Mapper.Map<PortalFile, PortalFileViewModel>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);

                return response;
            });
        }

        [Route("getbypath")]
        [HttpGet]
        public HttpResponseMessage GetById(HttpRequestMessage request, string pat)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _fileRepository.GetSingleByCondition(x => x.Path == pat);
               
                var response = request.CreateResponse(HttpStatusCode.OK, model != null ? model.IdFolder: 0);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "FILE")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalFileViewModel fileViewModel)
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
                    var newFile = new PortalFile();
                    newFile.UpdateFile(fileViewModel);
                    newFile.CreatedDate = DateTime.Now;
                    newFile.CreatedBy = User.Identity.GetUserId();
                    newFile.Status = true;
                    _fileRepository.Add(newFile);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Quản lý file / Tập tin",
                        HanhDong = 0,
                        NoiDung = fileViewModel.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });


                    var responseData = Mapper.Map<Data.Models.PortalFile, PortalFileViewModel>(newFile);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [HttpPost]
        [Route("UploadFile")]
        [Permission(Action = "Create", Function = "QUANLYFILE")]
        public HttpResponseMessage UploadFile()
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            try
            {

                var httpRequest = HttpContext.Current.Request;
                var type = httpRequest.Form["type"];
                var idFolder = int.Parse(httpRequest.Form["folder"]);
                foreach (string file in httpRequest.Files)
                {

                    var postedFile = httpRequest.Files[file];
                    
                    if (postedFile != null && postedFile.ContentLength > 0)
                    {
                        var maxContentLength = 1024 * 1024 * int.Parse(ConfigHelper.GetByKey("MaxSizeUpload")); //Size = 1 MB
                        var allowedFileExtensions = ConfigHelper.GetByKey("FileType").Split('|');
                        var ext = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.'));
                        var name = postedFile.FileName;
                        var extension = ext.ToLower();
                        if (!allowedFileExtensions.Contains(extension))
                        {

                            var message = string.Format("Chỉ nhận các file có định dạng " + ConfigHelper.GetByKey("FileType").Replace("|", ", "));

                            return Request.CreateResponse(HttpStatusCode.BadRequest, message);
                        }
                        if (postedFile.ContentLength > maxContentLength)
                        {

                            var message = "Vui lòng chọn file dung lượng nhỏ hơn " + ConfigHelper.GetByKey("MaxSizeUpload") + "MB";

                            return Request.CreateResponse(HttpStatusCode.BadRequest, message);
                        }
                        var patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        string directory;
                        switch (type)
                        {
                            case "file":
                                directory = patchUpload + "/";
                                var child = _folderRepository.GetSingleById(idFolder);
                                foreach (var item in FindAllParents(_folderRepository.GetAll().ToList(), child))
                                {
                                    directory = directory + StringHelper.ToUnsignString(item.Name) + "/";
                                }
                                directory = directory + StringHelper.ToUnsignString(child.Name) + "/";
                                break;
                            case "congviec":
                                directory = patchUpload + "/CongViec/" + httpRequest.Form["folder"] + "/";
                                break;
                            case "hopdong":
                                directory = patchUpload + "/hopdong/";
                                break;
                            default:
                                directory = patchUpload + "/Other";
                                break;
                        }
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                        }

                        var fileName = StringHelper.ToUnsignString(postedFile.FileName.Substring(0, postedFile.FileName.LastIndexOf('.')))
                                          + postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.'));

                        int i = 0;
                        while (System.IO.File.Exists(HttpContext.Current.Server.MapPath(directory + fileName)))
                        {
                            i = i + 1;
                            var vitri = fileName.LastIndexOf(".", StringComparison.Ordinal);
                            if (vitri != -1)
                            {
                                fileName = fileName.Substring(0, vitri) + "_" + i + fileName.Substring(vitri, fileName.Length - vitri);
                            }
                        }

                        string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), fileName);
                        //Userimage myfolder name where i want to save my image
                        postedFile.SaveAs(path);
                        string pathResize = Path.Combine(HttpContext.Current.Server.MapPath(directory), "thumb_" + fileName);
                        var fileThumb = "";
                        var isImage = false;
                        if (extension == ".jpg" || extension == ".png")
                        {
                            WebImage image = new WebImage(path);
                            int thumbSize = int.Parse(ConfigHelper.GetByKey("ThumbSize"));
                            int width = (int)(image.Width / ((double)image.Height / (double)thumbSize));

                            ImageBuilder.Current.Build(path, pathResize,
                                new ResizeSettings("width=" + width + "&height=" + thumbSize + "&crop=false"));
                            fileThumb = "thumb_";
                            isImage = true;
                        }
                        var newFile = new Data.Models.PortalFile()
                        {
                            IdFolder = idFolder,
                            Name = fileName,
                            Path = directory,
                            NameThumb = fileThumb + fileName,
                            NameFullSize = fileName,
                            CreatedBy = User.Identity.GetUserId(),
                            CreatedDate = DateTime.Now,
                            IsImage = isImage
                        };
                        _fileRepository.Add(newFile);
                        //return Request.CreateResponse(HttpStatusCode.OK, Path.Combine(directory, fileName));
                    }
                    //const string message1 = "Image Updated Successfully.";
                    //return Request.CreateErrorResponse(HttpStatusCode.Created, message1);
                }
                _unitOfWork.Commit();
                return Request.CreateResponse(HttpStatusCode.OK, "OK");

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex);

            }
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "QUANLYFILE")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalFileViewModel fileViewModel)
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
                    var newFile = _fileRepository.GetSingleById(fileViewModel.Id);
                    newFile.UpdateFile(fileViewModel);
                    newFile.UpdatedDate = DateTime.Now;
                    newFile.UpdatedBy = User.Identity.GetUserId();
                    _fileRepository.Update(newFile);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Quản lý file / Tập tin",
                        HanhDong = 1,
                        NoiDung = newFile.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var responseData = Mapper.Map<Data.Models.PortalFile, PortalFileViewModel>(newFile);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }
                return response;
            });
        }
        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "QUANLYFILE")]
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
                    foreach(var id in lst)
                    {
                        var file = _fileRepository.GetSingleById(id);
                        try
                        {
                            _systemHistorysAPIController.Create(new SystemHistorysViewModel
                            {
                                ChucNang = "Quản lý thông tin Web >> Quản lý file / Tập tin",
                                HanhDong = 2,
                                NoiDung = _fileRepository.GetSingleById(id).Name,
                                NgayThucHien = DateTime.Now,
                                NguoiThucHien = User.Identity.GetUserId()
                            });

                            var pathFullSiZe = HttpContext.Current.Server.MapPath(file.Path + file.NameFullSize);
                            var pathThumb = HttpContext.Current.Server.MapPath(file.Path + file.NameThumb);
                            if (System.IO.File.Exists(pathFullSiZe))
                            {
                                System.IO.File.Delete(pathFullSiZe);
                            }
                            if (System.IO.File.Exists(pathThumb))
                            {
                                System.IO.File.Delete(pathThumb);
                            }
                        }
                        catch (Exception e)
                        {
                            //return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);

                        }
                        _fileRepository.Delete(id);
                        _unitOfWork.Commit();

                    }
                        response = request.CreateResponse(HttpStatusCode.Created, lst);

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
