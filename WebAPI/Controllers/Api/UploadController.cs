using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using Common;
using Data.Infrastructure;
using Data.Repositories;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Controllers.Systems
{
    [RoutePrefix("api/upload")]
    [Authorize]
    public class UploadController : ApiControllerBase
    {
        public UploadController(IUnitOfWork unitOfWork, IErrorRepository errorRepository) : base(unitOfWork, errorRepository)
        {
        }

        [HttpPost]
        [Route("saveImage")]
        public HttpResponseMessage SaveImage(string type)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            try
            {

                var httpRequest = HttpContext.Current.Request;

                foreach (string file in httpRequest.Files)
                {
                    HttpResponseMessage response = Request.CreateResponse(HttpStatusCode.Created);

                    var postedFile = httpRequest.Files[file];
                    if (postedFile != null && postedFile.ContentLength > 0)
                    {
                        int siZe = int.Parse(ConfigHelper.GetByKey("MaxSizeUpload"));
                        int maxContentLength = 1024 * 1024 * siZe; //Size = 1 MB

                        //IList<string> allowedFileExtensions = new List<string> { ".jpg", ".gif", ".png" };
                        var allowedFileExtensions = ConfigHelper.GetByKey("FileType").Split('|');
                        var ext = postedFile.FileName.Substring(postedFile.FileName.LastIndexOf('.'));
                        var extension = ext.ToLower();
                        if (!allowedFileExtensions.Contains(extension))
                        {

                            var message = "Please Upload image of type .jpg,.gif,.png.";

                            dict.Add("error", message);
                            return Request.CreateResponse(HttpStatusCode.BadRequest, dict);
                        }
                        else if (postedFile.ContentLength > maxContentLength)
                        {

                            var message = string.Format("Vui lòng chọn tập tin nhỏ hơn " + siZe + "Mb.");

                            dict.Add("error", message);
                            return Request.CreateResponse(HttpStatusCode.BadRequest, dict);
                        }
                        else
                        {
                            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                            string directory;
                            if (type == "avatar")
                            {
                                directory = patchUpload + "/Avatars/";
                            }
                            else if (type == "product")
                            {
                                directory = patchUpload + "/Products/";
                            }
                            else if (type == "logo")
                            {
                                directory = patchUpload + "/Logo/";
                            }
                            else if (type == "file")
                            {
                                directory = patchUpload + "/FileDinhKem/";
                            }
                            else
                            {
                                directory = patchUpload + "/";
                            }
                            if (!Directory.Exists(HttpContext.Current.Server.MapPath(directory)))
                            {
                                Directory.CreateDirectory(HttpContext.Current.Server.MapPath(directory));
                            }

                            var fileName = postedFile.FileName;
                            var i = 0;
                            while (File.Exists(HttpContext.Current.Server.MapPath(directory + fileName)))
                            {
                                i += 1;
                                var vitri = fileName.LastIndexOf(".", StringComparison.Ordinal);
                                if (vitri != -1)
                                {
                                    fileName = fileName.Substring(0, vitri) + "_" + i + fileName.Substring(vitri, fileName.Length - vitri);
                                }
                            }
                            var path = Path.Combine(HttpContext.Current.Server.MapPath(directory), fileName);
                            //Userimage myfolder name where i want to save my image
                            postedFile.SaveAs(path);
                            return Request.CreateResponse(HttpStatusCode.OK, Path.Combine(directory, fileName));
                        }
                    }

                    var message1 = "Tải ảnh lên thành công.";
                    return Request.CreateErrorResponse(HttpStatusCode.Created, message1); ;
                }
                var res = "Vui lòng tải lên ảnh.";
                dict.Add("error", res);
                return Request.CreateResponse(HttpStatusCode.NotFound, dict);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ex); ;

            }
        }
    }
}
