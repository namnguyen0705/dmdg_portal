using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using WebAPI.Providers;
using WebAPI.Models;
using System.Globalization;
using Microsoft.AspNet.Identity;
using WebAPI.Models.Systems;
using System.Web.Script.Serialization;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using System.Threading.Tasks;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/portalsendemailuser")]
    [Authorize]
    public class PortalSendEmailUserController: ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortalSendEmailUserRepository _portalSendEmailUserRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly ISendMailHistoryRepository _sendMailHistoryRepository;
        readonly string _connectionApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
        public PortalSendEmailUserController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPortalSendEmailUserRepository portalSendEmailUserRepository,
            IAppUserRepository appUserRepository, IAppUserWebRepository appUserWebRepository, ISendMailHistoryRepository sendMailHistoryRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _portalSendEmailUserRepository = portalSendEmailUserRepository;
            _appUserRepository = appUserRepository;
            _appUserWebRepository = appUserWebRepository;
            _sendMailHistoryRepository = sendMailHistoryRepository;
        }
        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _portalSendEmailUserRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalSendEmailUser>, IEnumerable<PortalSendEmailUserViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        //[Permission(Action = "Read", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _portalSendEmailUserRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Subject).Contains(filter));
                }
                if (kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalSendEmailUser>, IEnumerable<PortalSendEmailUserViewModel>>(model);

                PaginationSet<PortalSendEmailUserViewModel> pagedSet = new PaginationSet<PortalSendEmailUserViewModel>()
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
        //[Permission(Action = "Read", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _portalSendEmailUserRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalSendEmailUser, PortalSendEmailUserViewModel>(model);
                var history = _sendMailHistoryRepository.GetSingleByCondition(x => x.IdMail == id).UserName;
                response = request.CreateResponse(HttpStatusCode.OK, new {
                    modelVm,
                    history
                } );
                return response;
            });
        }

        [Route("getlistpaginguser")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetListPagingUser(HttpRequestMessage request, int page, int pageSize, string iddonvi = null, string filter = null, string idtinh = null)
        {            
            using(var conn = new SqlConnection(_connectionApp))
            {
                if(conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var model = await conn.QueryAsync<UserApp>("GetUserForPortal", null, null, null, CommandType.StoredProcedure);
                int totalRow;
                if (iddonvi != null)
                {
                    model = model.Where(x => x.IdDonViBanHanh == Convert.ToInt32(iddonvi)).ToList();
                }
                if (idtinh != null)
                {
                    model = model.Where(x => x.IdTinh == Convert.ToInt32(idtinh)).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.UserName).Contains(filter) || StringHelper.ConvertToUnString(x.FullName).Contains(filter)).ToList();
                }
                totalRow = model.Count();
                //model = model.OrderByDescending(x => x.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                model = model.OrderByDescending(x => x.CreatedDate);
                var modelVm = Mapper.Map<IEnumerable<UserApp>, IEnumerable<UserApp>>(model);

                PaginationSet<UserApp> pagedSet = new PaginationSet<UserApp>()
                {
                    PageIndex = page,
                    PageSize = pageSize,
                    TotalRows = totalRow,
                    Items = modelVm,
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            }
        }

        [Route("getlisthistory")]
        [HttpGet]
        [AllowAnonymous]
        public HttpResponseMessage GetListHistory(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;

            var model = _sendMailHistoryRepository.GetAll().Where(x => x.IdMail == id);

            var modelVm = Mapper.Map<IEnumerable<SendMailHistory> , IEnumerable<SendMailHistoryViewModel>>(model);

            response = request.CreateResponse(HttpStatusCode.OK, modelVm);

            return response;
        }

        [Route("getdonvibanhanh")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetDonViBanHanh(HttpRequestMessage request)
        {
            
            HttpResponseMessage response = null;

            using(var conn = new SqlConnection(_connectionApp))
            {
                if(conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var resultDonVi = await conn.QueryAsync<DonViBanHanh>("DonViBanHanh_GetAll", null, null, null, CommandType.StoredProcedure);
                var resultTinh = await conn.QueryAsync<Tinh>("Tinh_GetAll", null, null, null, CommandType.StoredProcedure);

                response = request.CreateResponse(HttpStatusCode.OK, new { 
                    resultDonVi,
                    resultTinh
                });

                return response;
            }
        }

        [Route("add")]
        [HttpPost]
        //[Permission(Action = "Create", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalSendEmailUserViewModel sendEmailVm)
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
                    var newSendEmail = new PortalSendEmailUser();
                    newSendEmail.Subject = sendEmailVm.Subject;
                    newSendEmail.Body = sendEmailVm.Body;
                    if (sendEmailVm.SentDate != null)
                    {
                        newSendEmail.SentDate = DateTime.ParseExact(sendEmailVm.SentDate, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    newSendEmail.CreatedDate = DateTime.Now;
                    newSendEmail.Status = true;
                    //                    newSendEmail.CreatedBy = User.Identity.GetUserId();
                    _portalSendEmailUserRepository.Add(newSendEmail);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, newSendEmail.Id);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalSendEmailUserViewModel sendEmailVm)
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
                    var dbSendEmail = _portalSendEmailUserRepository.GetSingleById(sendEmailVm.Id);
                    dbSendEmail.Subject = sendEmailVm.Subject;
                    dbSendEmail.Body = sendEmailVm.Body;
                    if (sendEmailVm.SentDate != null)
                    {
                        dbSendEmail.SentDate = DateTime.ParseExact(sendEmailVm.SentDate, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    dbSendEmail.UpdatedDate = DateTime.Now;
                    dbSendEmail.UpdatedBy = User.Identity.GetUserId();
                    _portalSendEmailUserRepository.Update(dbSendEmail);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }


        [Route("sentmail")]
        [HttpGet]
        //[Permission(Action = "Update", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage SentMail(HttpRequestMessage request, int id, string lstEmail, string lstUserName)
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
                    lstEmail = lstEmail.Substring(1, lstEmail.Length - 2);
                    List<string> lst = lstEmail.Split(',').ToList();
                    lstUserName = lstUserName.Substring(1, lstUserName.Length - 2);
                    List<string> lstUser = lstUserName.Split(',').ToList();
                    var dbSendEmail = _portalSendEmailUserRepository.GetSingleById(id);
                    var time = DateTime.Now;
                    dbSendEmail.SentDate = time;
                    var joinMail = String.Join(",", lst).Replace("" + '"' + "", String.Empty);
                    var joinUserName = String.Join(", ", lstUser).Replace("" + '"' + "", String.Empty);
                    SendMail.Sendmail(joinMail, dbSendEmail.Subject, dbSendEmail.Body);
                    
                    //Lịch sử gửi thư
                    _sendMailHistoryRepository.DeleteMulti(x => x.IdMail == id);
                    SendMailHistory history = new SendMailHistory();
                    history.IdMail = id;
                    history.UserName = joinUserName;
                    history.SentDate = time;
                    history.CreatedBy = User.Identity.GetUserId();
                    _sendMailHistoryRepository.Add(history);

                    _portalSendEmailUserRepository.Update(dbSendEmail);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }


        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("delete/")]
        [HttpDelete]
        //[Permission(Action = "Delete", Function = "RECEIVEEMAIL")]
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
                        ChucNang = "Quản lý thông tin Web >> Gửi email cho user",
                        HanhDong = 2,
                        NoiDung = _portalSendEmailUserRepository.GetSingleById(id).Subject,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _portalSendEmailUserRepository.Delete(id);
                    _sendMailHistoryRepository.DeleteMulti(x => x.IdMail == id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
    }
    public class ListUserEmail
    {
        public string Email { get; set; }
    }
    public class DonViBanHanh
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string Ma { get; set; }
        public string KieuDonVi { get; set; }
    }
    public class Tinh
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string Ma { get; set; }
    }
    public class UserApp
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int IdDonViBanHanh { get; set; }
        public int IdTinh { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}