using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Configuration;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Xml;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using RestSharp;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/cauhinhsite")]
    [Authorize]
    public class CauHinhSiteController : ApiControllerBase
    {
        private readonly ICauHinhSiteRepository _cauHinhSiteRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CauHinhSiteController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ICauHinhSiteRepository cauHinhSiteRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _cauHinhSiteRepository = cauHinhSiteRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _cauHinhSiteRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<CauHinhSite>, IEnumerable<CauHinhSiteViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }


        [Route("getbyid")]
        [HttpGet]
        //[Permission(Action = "Read", Function = "CAUHINHSITE")]
        public HttpResponseMessage GetById(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _cauHinhSiteRepository.GetAll().FirstOrDefault();
                var modelVm = Mapper.Map<CauHinhSite, CauHinhSiteViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "CAUHINHSITE")]
        public HttpResponseMessage Update(HttpRequestMessage request, CauHinhSiteViewModel chs)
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
                    var dbDocument = _cauHinhSiteRepository.GetSingleById(chs.Id);
                    dbDocument.EmailKichHoat = chs.EmailKichHoat;
                    dbDocument.EmailDoiMatKhau = chs.EmailDoiMatKhau;
                    dbDocument.EmailKichHoatThanhCong = chs.EmailKichHoatThanhCong;
                    dbDocument.EmailNhanTin = chs.EmailNhanTin;
                    dbDocument.EmailTaiKhoanKhoa = chs.EmailTaiKhoanKhoa;
                    dbDocument.ThongBaoXacThuc = chs.ThongBaoXacThuc;
                    dbDocument.GiaHanTaiKhoan = chs.ThongBaoXacThuc;
                    dbDocument.SizeFileUpload = chs.SizeFileUpload;
                    dbDocument.EmailHeThong = chs.EmailHeThong;
                    dbDocument.PasswordEmail = chs.PasswordEmail;
                    dbDocument.AnalyticCode = chs.AnalyticCode;
                    dbDocument.SmtpHost = chs.SmtpHost;
                    dbDocument.SmtpPort = chs.SmtpPort;
                    dbDocument.AdminPass = chs.AdminPass;

                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();
                    _cauHinhSiteRepository.Update(dbDocument);
                    _unitOfWork.Commit();

                    Configuration config = WebConfigurationManager.OpenWebConfiguration(HttpContext.Current.Request.ApplicationPath);
                    AuthenticationSection authSection = config.SectionGroups["system.web"].Sections["authentication"] as AuthenticationSection;
                    if (authSection != null)
                    {
                        authSection.Mode = AuthenticationMode.Forms;
                        config.AppSettings.Settings.Remove("Mail");
                        config.AppSettings.Settings.Add("Mail", chs.EmailHeThong);

                        config.AppSettings.Settings.Remove("PassWordMail");
                        config.AppSettings.Settings.Add("PassWordMail", chs.PasswordEmail);

                        config.AppSettings.Settings.Remove("MaxSizeUpload");
                        config.AppSettings.Settings.Add("MaxSizeUpload", chs.SizeFileUpload);

                        config.AppSettings.Settings.Remove("SmtpHost");
                        config.AppSettings.Settings.Add("SmtpHost", chs.SmtpHost);

                        config.AppSettings.Settings.Remove("SmtpPort");
                        config.AppSettings.Settings.Add("SmtpPort", chs.SmtpPort);
                        //config.Save(ConfigurationSaveMode.Modified);
                        config.Save(ConfigurationSaveMode.Minimal);
                    }
                            


                    

                    //var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                    //var requestAPI = new RestRequest(Method.PUT);
                    //requestAPI.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    //requestAPI.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                    //requestAPI.AddParameter("password", ConfigHelper.GetByKey("Password"));
                    //requestAPI.AddParameter("grant_type", "password");
                    //IRestResponse responseAPI = client.Execute(requestAPI);
                    //if (responseAPI.StatusCode == HttpStatusCode.OK)
                    //{
                    //    var jsonBody = new JavaScriptSerializer().Serialize(chs);
                    //    var content = JsonConvert.DeserializeObject<AuthorViewModel>(responseAPI.Content);
                    //    var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/CauHinhSite/update");
                    //    var requestNew = new RestRequest(Method.PUT);
                    //    requestNew.AddHeader("content-type", "application/json");
                    //    requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                    //    requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                    //    IRestResponse responseNew = clientNew.Execute(requestNew);
                    //    if (responseNew.StatusCode != HttpStatusCode.OK)
                    //    {
                            
                    //    }
                    //}
                    //else
                    //{
                        
                    //}
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }
    }
}
