using AutoMapper;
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
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Web;
using System.IO;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/damhmuctinh")]
    [Authorize]
    public class DanhMucTinhController : ApiControllerBase
    {
        private readonly IDanhMucTinhRepository _DanhMucTinhRepository;
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;

        public DanhMucTinhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDanhMucTinhRepository DanhMucTinhRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _DanhMucTinhRepository = DanhMucTinhRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _DanhMucTinhRepository.GetMulti(x => x.IsTinh == 1);
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<Dc_dmTinh>, IEnumerable<Dc_dmTinhViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getallforcontrol")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAllForControl(HttpRequestMessage request)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IsTinh", 1);
                    var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("getallforgiatt")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAllForGiaTT(HttpRequestMessage request)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IsTinh", 1);
                    var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, result);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DANHMUCTINH")]
        public async Task<HttpResponseMessage> GetListPaging(HttpRequestMessage request, int page, int pageSize, int? IdTinh = null, string filter = null)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@Ten", filter);
                    paramaters.Add("@IsTinh", 1);
                    paramaters.Add("@pageIndex", page);
                    paramaters.Add("@pageSize", pageSize);
                    var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetPagging", paramaters, null, 1800, CommandType.StoredProcedure);
                    PaginationSet<Dc_dmTinhViewModel> pagedSet = new PaginationSet<Dc_dmTinhViewModel>()
                    {
                        PageIndex = page,
                        TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                        PageSize = pageSize,
                        Items = result.ToList()
                    };
                    return request.CreateResponse(HttpStatusCode.OK, pagedSet);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("getlistpagingtinhduan")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DANHMUCTINH")]
        public async Task<HttpResponseMessage> GetListPagingTinhDuAn(HttpRequestMessage request, int page, int pageSize, int? IdTinh = null, string filter = null)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IsTinh", 1);
                    var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", paramaters, null, 1800, CommandType.StoredProcedure);
                    PaginationSet<Dc_dmTinhViewModel> pagedSet = new PaginationSet<Dc_dmTinhViewModel>()
                    {
                        PageIndex = page,
                        TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                        PageSize = pageSize,
                        Items = result.ToList()
                    };
                    return request.CreateResponse(HttpStatusCode.OK, pagedSet);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }


        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DANHMUCTINH")]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@ID", id);
                var result = await conn.QueryFirstOrDefaultAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetById", paramaters, null, null, CommandType.StoredProcedure);
                return request.CreateResponse(HttpStatusCode.OK, result);
            }
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DANHMUCTINH")]
        public async Task<HttpResponseMessage> Create(HttpRequestMessage request, Dc_dmTinhViewModel vm)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@Ma", vm.Ma);
                    paramaters.Add("@Ten", vm.Ten);
                    paramaters.Add("@IsTinh", vm.IsTinh);
                    paramaters.Add("@IDKhuVuc", vm.IdDanhMucKhuVuc);
                    paramaters.Add("@IDTinh", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    //paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("Dc_dmTinh_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idTinh = paramaters.Get<int>("@IDTinh");
                    return request.CreateResponse(HttpStatusCode.OK, idTinh);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DANHMUCTINH")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, Dc_dmTinhViewModel vm)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDTinh", vm.IDTinh);
                    paramaters.Add("@Ma", vm.Ma);
                    paramaters.Add("@Ten", vm.Ten);
                    paramaters.Add("@IsTinh", vm.IsTinh);
                    paramaters.Add("@IDKhuVuc", vm.IdDanhMucKhuVuc);
                    //paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    try
                    {
                        await conn.ExecuteAsync("Dc_dmTinh_Update", paramaters, null, null,
                            CommandType.StoredProcedure);
                    }catch(Exception ex)
                    {

                    }
                    return request.CreateResponse(HttpStatusCode.OK, vm.IDTinh);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DANHMUCTinh")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, int id)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@ID", id);
                    //paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("Dc_dmTinh_Delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, id);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }
    }
}
