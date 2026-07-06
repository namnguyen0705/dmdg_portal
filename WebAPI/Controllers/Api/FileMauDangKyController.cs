using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/filemaudangky")]
    [Authorize]
    public class FileMauDangKyController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IContactDetailRepository _contactDetailRepository;

        public FileMauDangKyController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IContactDetailRepository contactDetailRepository): base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _contactDetailRepository = contactDetailRepository;
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Create(HttpRequestMessage request, int idportalcontact)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;

                FileMauDeXuatViewModel vm = new FileMauDeXuatViewModel();

                string directory = "~/UploadedFiles/FileMauDangKy/";
                if(!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                if (httpRequest.Files.Count > 0)
                {

                    var postedFile = httpRequest.Files[0];
                    pathfile = "/UploadedFiles/FileMauDangKy/" + $"{postedFile.FileName}";
                    var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/FileMauDangKy/" + $"{postedFile.FileName}");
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


                    var db = new PortalContactDetail();
                    db.FileMauDangKyUrl = pathfile;
                    db.TenFileMau = postedFile.FileName;


                }

                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }
    }
}