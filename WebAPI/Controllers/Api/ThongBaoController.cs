using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Script.Serialization;
using AutoMapper;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.SignalR;

namespace WebAPI.Controllers.Api
{

    [RoutePrefix("api/thongbao")]
    [Authorize]
    public class ThongBaoController : ApiControllerBase
    {
        public IAppRoleRepository _appRoleRepository;
        private readonly IThongBaoRepository _thongBaoRepository;
        private readonly IThongBaoUserRepository _thongBaoUserRepository;
        private readonly IUnitOfWork _unitOfWork;

        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;

        public ThongBaoController(IUnitOfWork unitOfWork, IErrorRepository errorRepository
            , IAppRoleRepository appRoleRepository
            , IThongBaoUserRepository thongBaoUserRepository
            , IThongBaoRepository thongBaoRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _appRoleRepository = appRoleRepository;
            _thongBaoRepository = thongBaoRepository;
            _thongBaoUserRepository = thongBaoUserRepository;
        }


        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;

            var data = _thongBaoRepository.GetAll();

            response = request.CreateResponse(HttpStatusCode.OK, data);

            return response;
        }


        [Route("danhdaudadoc")]
        [HttpGet]
        public HttpResponseMessage DanhDauDaDoc(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;

            var uID = User.Identity.GetUserId();
            var tbus = _thongBaoUserRepository.GetMulti(x => x.ThongBaoId == id && x.UserId == uID);
            foreach(var tbu in tbus)
            {
                tbu.HasRead = true;
                _thongBaoUserRepository.Update(tbu);
            }
            _unitOfWork.Commit();
            response = request.CreateResponse(HttpStatusCode.OK, id);

            return response;
        }

        [Route("getlistpaging")]
        [HttpGet]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int pageIndex, int pageSize, string keyword = null, string isRead = "")
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _thongBaoRepository.GetThongBaoTheoUser(User.Identity.GetUserId()).ToList();

                if (!string.IsNullOrEmpty(keyword))
                {
                    keyword = StringHelper.ConvertToUnString(keyword);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Title + " " + x.Content).Contains(keyword)).ToList();
                }
                if (isRead != "" && isRead != null)
                {
                    query = query.Where(x => x.HasRead == (isRead == "1" ? true : false)).ToList();
                }

                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.CreatedDate).Skip((pageIndex - 1) * pageSize).Take(pageSize);

                PaginationSet<ThongBaoDto> pagedSet = new PaginationSet<ThongBaoDto>()
                {
                    PageIndex = pageIndex,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = model,
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, ThongBaoViewModel vm)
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
                    var newData = new ThongBao();
                    newData.ThongBao(vm);
                    newData.CreatedDate = DateTime.Now;
                    newData.CreatedBy = User.Identity.GetUserId();

                    _thongBaoRepository.Add(newData);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, newData.Id);

                }
                return response;
            });
        }

        public async Task ThemThongBao(ThongBaoViewModel vm)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var newData = new ThongBao();
                    newData.ThongBao(vm);
                    newData.CreatedDate = DateTime.Now;
                    newData.CreatedBy = User.Identity.GetUserId();
                    _thongBaoRepository.Add(newData);
                    _unitOfWork.Commit();

                    //List<string> userAdmins = _appRoleRepository.GetAllUserQuanTri().Select(x => x.UserId).ToList();
                    //userAdmins.Add(User.Identity.GetUserId());
                    //userAdmins = userAdmins.Distinct().ToList();

                    string idUser = User.Identity.GetUserId();
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@Id", idUser);
                    var result = await conn.QueryAsync<string>("AppUserThongBao_GetNguoiNhan", paramaters, null, 1800, CommandType.StoredProcedure);
                    List<string> userAdmins = result.ToList();
                    userAdmins.Add(idUser);

                    foreach (string u in userAdmins)
                    {
                        ThongBaoUser tbuNew = new ThongBaoUser
                        {
                            ThongBaoId = newData.Id,
                            HasRead = false,
                            UserId = u
                        };
                        _thongBaoUserRepository.Add(tbuNew);

                    }
                    _unitOfWork.Commit();
                    DMDGWebHub.PushToUsers(userAdmins.ToArray(), Mapper.Map<ThongBao, ThongBaoViewModel>(newData), null);
                }
            }
            catch (Exception ex)
            {
                string aaa = ex.ToString();
            }


        }

        public async Task ThemThongBaoNoneLogin(ThongBaoViewModel vm)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var newData = new ThongBao();
                    newData.ThongBao(vm);
                    newData.CreatedDate = DateTime.Now;
                    newData.CreatedBy = User.Identity.GetUserId();
                    _thongBaoRepository.Add(newData);
                    _unitOfWork.Commit();

                    List<string> userAdmins = _appRoleRepository.GetAllUserQuanTri().Select(x => x.UserId).ToList();
                    userAdmins.Add(User.Identity.GetUserId());
                    userAdmins = userAdmins.Distinct().ToList();

                    //string idUser = User.Identity.GetUserId();
                    //var paramaters = new DynamicParameters();
                    //paramaters.Add("@Id", idUser);
                    //var result = await conn.QueryAsync<string>("AppUserThongBao_GetNguoiNhan", paramaters, null, 1800, CommandType.StoredProcedure);
                    //List<string> userAdmins = result.ToList();
                    //userAdmins.Add(idUser);

                    foreach (string u in userAdmins)
                    {
                        ThongBaoUser tbuNew = new ThongBaoUser
                        {
                            ThongBaoId = newData.Id,
                            HasRead = false,
                            UserId = u
                        };
                        _thongBaoUserRepository.Add(tbuNew);

                    }
                    _unitOfWork.Commit();
                    DMDGWebHub.PushToUsers(userAdmins.ToArray(), Mapper.Map<ThongBao, ThongBaoViewModel>(newData), null);
                }
            }
            catch (Exception ex)
            {
                string aaa = ex.ToString();
            }


        }


        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, ThongBaoViewModel vm)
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
                    var data = _thongBaoRepository.GetSingleById(vm.Id);
                    data.ThongBao(vm);

                    _thongBaoRepository.Update(data);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, string listid)
        {
            HttpResponseMessage response;
            var lst = listid.Split(','); // new JavaScriptSerializer().Deserialize<List<int>>(listid);
            foreach (var item in lst)
            {
                int c = _thongBaoUserRepository.CountThongBaoUser(Convert.ToInt32(item));
                int idTB = Convert.ToInt32(item);
                string uID = User.Identity.GetUserId();
                var tbu = _thongBaoUserRepository.GetSingleByCondition(x => x.ThongBaoId == idTB && x.UserId == uID);
                _thongBaoUserRepository.Delete(tbu.Id);

                if (c == 1)
                    _thongBaoRepository.Delete(Convert.ToInt32(item));

                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.OK);

            return response;
        }
        [Route("readall")]
        [HttpDelete]
        public HttpResponseMessage ReadAll(HttpRequestMessage request, string listid)
        {
            HttpResponseMessage response;
            var lst = listid.Split(','); //new JavaScriptSerializer().Deserialize<List<int>>(listid);
            foreach (var item in lst)
            {
                var uID = User.Identity.GetUserId();
                var tbus = _thongBaoUserRepository.GetMulti(x => x.ThongBaoId.ToString() == item && x.UserId == uID);
                foreach (var tbu in tbus)
                {
                    if (tbu != null)
                    {
                        tbu.HasRead = true;
                        _thongBaoUserRepository.Update(tbu);
                    }
                }
            }
            _unitOfWork.Commit();
            response = request.CreateResponse(HttpStatusCode.OK);

            return response;
        }

        [Route("getTopThongBao")]
        [HttpGet]
        public HttpResponseMessage GetTopThongBao(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;
            List<ThongBaoDto> model = _thongBaoRepository.GetThongBaoChuaDoc(User.Identity.GetUserId()).ToList();
            response = request.CreateResponse(HttpStatusCode.OK, model);
            return response;
        }
    }
}