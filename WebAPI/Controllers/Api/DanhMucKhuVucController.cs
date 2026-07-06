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
using System.Web.Script.Serialization;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/damhmuckhuvuc")]
    [Authorize]
    public class DanhMucKhuVucController : ApiControllerBase
    {
        private readonly IDanhMucKhuVucRepository _DanhMucKhuVucRepository;
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;

        public DanhMucKhuVucController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDanhMucKhuVucRepository DanhMucKhuVucRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _DanhMucKhuVucRepository = DanhMucKhuVucRepository;
        }

        [Route("getall")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAll(HttpRequestMessage request)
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
                    var result = await conn.QueryAsync<DanhMucKhuVucViewModel>("Dc_dmKhuVuc_GetAll", paramaters, null, 1800, CommandType.StoredProcedure);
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
        [Permission(Action = "Read", Function = "DANHMUCKHUVUC")]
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
                    paramaters.Add("@pageIndex", page);
                    paramaters.Add("@pageSize", pageSize);
                    var result = await conn.QueryAsync<DanhMucKhuVucViewModel>("Dc_dmKhuVuc_GetPagging", paramaters, null, 1800, CommandType.StoredProcedure);
                    PaginationSet<DanhMucKhuVucViewModel> pagedSet = new PaginationSet<DanhMucKhuVucViewModel>()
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
        [Permission(Action = "Read", Function = "DANHMUCKHUVUC")]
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
                var result = await conn.QueryFirstOrDefaultAsync<DanhMucKhuVucViewModel>("Dc_dmKhuVuc_GetById", paramaters, null, null, CommandType.StoredProcedure);
                return request.CreateResponse(HttpStatusCode.OK, result);
            }
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DANHMUCKHUVUC")]
        public async Task<HttpResponseMessage> Create(HttpRequestMessage request, DanhMucKhuVucViewModel vm)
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
                    paramaters.Add("@IDKhuVuc", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    //paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("Dc_dmKhuVuc_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idKhuVuc = paramaters.Get<int>("@IDKhuVuc");

                    var paramTinh = new DynamicParameters();
                    paramTinh.Add("@Ma", vm.Ma);
                    paramTinh.Add("@Ten", vm.Ten);
                    paramTinh.Add("@IsTinh", 1);
                    paramTinh.Add("@IDKhuVuc", idKhuVuc);
                    paramTinh.Add("@IDTinh", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    await conn.ExecuteAsync("Dc_dmTinh_InsertFromKhuVuc", paramTinh, null, 1800, CommandType.StoredProcedure);

                    return request.CreateResponse(HttpStatusCode.OK, idKhuVuc);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DANHMUCKHUVUC")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, DanhMucKhuVucViewModel vm)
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
                    paramaters.Add("@IDKhuVuc", vm.ID);
                    paramaters.Add("@Ma", vm.Ma);
                    paramaters.Add("@Ten", vm.Ten);
                    await conn.ExecuteAsync("Dc_dmKhuVuc_Update", paramaters, null, null, CommandType.StoredProcedure);

                    var paramTinh = new DynamicParameters();
                    paramTinh.Add("@Ma", vm.Ma);
                    paramTinh.Add("@Ten", vm.Ten);
                    paramTinh.Add("@IsTinh", 1);
                    paramTinh.Add("@IDKhuVuc", vm.ID);
                    await conn.ExecuteAsync("Dc_dmTinh_UpdateByMa", paramTinh, null, null, CommandType.StoredProcedure);

                    return request.CreateResponse(HttpStatusCode.OK, vm.ID);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DANHMUCKHUVUC")]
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
                    var paramGet= new DynamicParameters();
                    paramGet.Add("@ID", id);
                    var result = await conn.QueryFirstOrDefaultAsync<DanhMucKhuVucViewModel>("Dc_dmKhuVuc_GetById", paramGet, null, null, CommandType.StoredProcedure);

                    var paramTinh = new DynamicParameters();
                    paramTinh.Add("@Ma", result.Ma);
                    paramTinh.Add("@IDKhuVuc", result.ID);
                    await conn.ExecuteAsync("Dc_dmTinh_DeleteFromKhuVuc", paramTinh, null, 1800, CommandType.StoredProcedure);

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@ID", id);
                    await conn.ExecuteAsync("Dc_dmKhuVuc_Delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    
                    return request.CreateResponse(HttpStatusCode.OK, id);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("deletemulti/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DANHMUCKHUVUC")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, string listId)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    foreach (var id in lst)
                    {
                        var paramGet = new DynamicParameters();
                        paramGet.Add("@ID", id);
                        var result = await conn.QueryFirstOrDefaultAsync<DanhMucKhuVucViewModel>("Dc_dmKhuVuc_GetById", paramGet, null, null, CommandType.StoredProcedure);

                        var paramTinh = new DynamicParameters();
                        paramTinh.Add("@Ma", result.Ma);
                        paramTinh.Add("@IDKhuVuc", result.ID);
                        await conn.ExecuteAsync("Dc_dmTinh_DeleteFromKhuVuc", paramTinh, null, 1800, CommandType.StoredProcedure);

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@ID", id);
                        //paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("Dc_dmKhuVuc_Delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    }
                    return request.CreateResponse(HttpStatusCode.OK, "OK");
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        
    }
}
