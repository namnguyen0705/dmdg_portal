using Antlr.Runtime.Misc;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;
using WebAPI.Infrastructure.Extensions;
using System.Web;
using System.IO;
using System.Web.Script.Serialization;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/filemau")]
    [Authorize]
    public class DeXuatFileMauController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;

        public DeXuatFileMauController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,  IFileMauDeXuatRepository fileMauDeXuatRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Create(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;

                FileMauDeXuatViewModel vm = new FileMauDeXuatViewModel();

                string directory = "~/UploadedFiles/FileMauDeXuat/";
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                vm.Ma = httpRequest.Form.Get("Ma");
                vm.Ten = httpRequest.Form.Get("Ten");
                if (httpRequest.Files.Count > 0)
                {

                    var postedFile = httpRequest.Files[0];
                    pathfile = "/UploadedFiles/FileMauDeXuat/" + $"{postedFile.FileName}";
                    var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDeXuat/" + $"{postedFile.FileName}");
                    if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                    {
                        Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                    }
                    else
                    {
                        File.Delete(filePath);
                    }
                    postedFile.SaveAs(filePath);
                    vm.TenTapTin = postedFile.FileName;
                    vm.TapTin = pathfile;
                }

                var db = new FileMauDeXuat();
                db.UpdateFileMauDeXuat(vm);
                _fileMauDeXuatRepository.Add(db);
                _unitOfWork.Commit();

                _systemHistorysAPIController.Create(new SystemHistorysViewModel
                {
                    ChucNang = "Quản lý thông tin Web >> Đề xuất tập tin mẫu",
                    HanhDong = 0,
                    NoiDung = vm.Ten,
                    NgayThucHien = DateTime.Now,
                    NguoiThucHien = User.Identity.GetUserId()
                });

                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }

        [Route("update")]
        [HttpPost]
        public HttpResponseMessage Update(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;

                FileMauDeXuatViewModel vm = new FileMauDeXuatViewModel();
               

                string directory = "~/UploadedFiles/FileMauDeXuat/";
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                vm.Ma = httpRequest.Form.Get("Ma");
                vm.Ten = httpRequest.Form.Get("Ten");
                vm.TenTapTin = httpRequest.Form.Get("TenTapTin");
                vm.Id = Convert.ToInt32(httpRequest.Form.Get("Id"));
                vm.TapTin = httpRequest.Form.Get("TapTin");
                if (httpRequest.Files.Count > 0)
                {
                    var postedFile = httpRequest.Files[0];
                    if (postedFile.FileName != vm.TapTin)
                    {
                        pathfile = "/UploadedFiles/FileMauDeXuat/" + $"{postedFile.FileName}";
                        var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDeXuat/" + $"{postedFile.FileName}");
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                        }
                        else
                        {
                            File.Delete(filePath);
                        }

                        if (vm.TenTapTin != "" && vm.TenTapTin != null)
                        {
                            var fileCurrent = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDeXuat/" + $"{vm.TenTapTin}");
                            File.Delete(fileCurrent);
                        }

                        postedFile.SaveAs(filePath);
                        vm.TenTapTin = postedFile.FileName;
                        vm.TapTin = pathfile;
                    }
                }

                var db = _fileMauDeXuatRepository.GetSingleById(vm.Id);
                db.UpdateFileMauDeXuat(vm);
                _fileMauDeXuatRepository.Update(db);
                _unitOfWork.Commit();
                _systemHistorysAPIController.Create(new SystemHistorysViewModel
                {
                    ChucNang = "Quản lý thông tin Web >> Đề xuất tập tin mẫu",
                        HanhDong = 1,
                    NoiDung = vm.Ten,
                    NgayThucHien = DateTime.Now,
                    NguoiThucHien = User.Identity.GetUserId()
                });
                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }


        [Route("getfiledexuat")]
        [HttpGet]
        public HttpResponseMessage GetMenuDeXuat(HttpRequestMessage request)
        {

            //var model = _MenuRepository.GetAll().Where(x => x.ParentId == 59).ToList();
            var fileModel = _fileMauDeXuatRepository.GetAll().ToList();

            //var modelVm = Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(model);

            var response = request.CreateResponse(HttpStatusCode.OK, new
            {
                //Menu = modelVm,
                File = fileModel
            });

            return response;
        }


        [Route("getbyid/{id}")]
        [HttpGet]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {

            var fileModel = _fileMauDeXuatRepository.GetSingleById(id);
            var response = request.CreateResponse(HttpStatusCode.OK, fileModel);
            return response;
        }


        [Route("savefile")]
        [HttpPost]
        public HttpResponseMessage SaveFile(HttpRequestMessage request, FileMauDeXuatViewModel fileMauDeXuatViewModel)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var file = new FileMauDeXuat();
                    //file.UpdateFile(fileMauDeXuatViewModel);
                    _fileMauDeXuatRepository.Add(file);
                    _unitOfWork.Commit();
                    var responseData = Mapper.Map<FileMauDeXuat, FileMauDeXuatViewModel>(file);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }
                return response;
            });

        }

        [Route("UploadFile/")]
        [HttpPost]
        public HttpResponseMessage UploadFile(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                //try
                //{
                string directory = "~/UploadedFiles/FileMauDeXuat/";
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count > 0)
                {
                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    foreach (string file in httpRequest.Files)
                    {
                        var postedFile = httpRequest.Files[file];
                        pathfile = "/UploadedFiles/FileMauDeXuat/" + $"{ timeStamp }" + "_" + $"{postedFile.FileName}";
                        var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDeXuat/" + $"{ timeStamp }" + "_" + $"{postedFile.FileName}");
                        if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                        {
                            Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                        }
                        else
                        {
                            File.Delete(filePath);
                        }

                        postedFile.SaveAs(filePath);
                    }
                }
                var data = new
                {
                    success = true,
                    filepath = pathfile
                };
                response = request.CreateResponse(HttpStatusCode.Created, data);
                return response;
            });
        }

        [Route("deletefile")]
        [HttpDelete]
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, string duongdantaptin)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var index = duongdantaptin.LastIndexOf("/");
                var tentaptin = duongdantaptin.Remove(0, index + 1);
                var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDeXuat/" + $"{tentaptin}");
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                response = request.CreateResponse(HttpStatusCode.OK, filePath);
                return response;
            });
        }

        //Xóa file trong table
        [Route("deletefilefromtable")]
        [HttpDelete]
        public HttpResponseMessage DeleteFromTable(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;
            //var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);
            //foreach (var id in lst)
            //{
                _fileMauDeXuatRepository.DeleteMulti(x => x.Id == id);
                _unitOfWork.Commit();
            //}
            response = request.CreateResponse(HttpStatusCode.OK, "OK");
            return response;
        }
    }
}