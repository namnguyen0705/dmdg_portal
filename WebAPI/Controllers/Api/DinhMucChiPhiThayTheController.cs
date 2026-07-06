using AutoMapper;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/dinhmucchiphithaythe")]
    [Authorize]
    public class DinhMucChiPhiThayTheController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly IUnitOfWork _unitOfWork;
        public DinhMucChiPhiThayTheController(IUnitOfWork unitOfWork, IErrorRepository errorRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
        }

        [Route("getbyid")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id, int loai)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var param = new DynamicParameters();
                param.Add("Id", id);
                param.Add("Loai", loai);
                var modelVm = await conn.QueryAsync<DinhMucThayTheCommon>("GetDanhSachDinhMucChiPhiThayThe", param, null, 1800, CommandType.StoredProcedure);


                var modelThayThe = await conn.QueryAsync<int>("GetAllDinhMucChiPhiThayThe", param, null, 1800, CommandType.StoredProcedure);
                modelThayThe.ToList().Union(modelVm.Select(x => x.IdDinhMucThayThe));
                var response = request.CreateResponse(HttpStatusCode.OK, new
                {
                    data = modelVm,
                    dathaythes = modelThayThe
                });
                return response;
            }
        }

        [Route("add")]
        [HttpPost]
        public async Task<HttpResponseMessage> Add(HttpRequestMessage request, int id, List<DinhMucThayTheCommon> portalDocumentViewModels )
        {
            HttpResponseMessage response = null;

            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                foreach (var item in portalDocumentViewModels)
                {
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IdDinhMuc", id);
                    paramaters.Add("@IdDinhMucThayThe", item.IdDinhMucThayThe);
                    paramaters.Add("@IdLoaiThayThe", item.IdLoaiThayThe);
                    await conn.ExecuteAsync("DinhMucThayThe_Insert", paramaters, null, null,
                        CommandType.StoredProcedure);
                }
            }
            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }

        [Route("update")]
        [HttpPut]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, int id, int loai, List<DinhMucThayTheCommon> portalDocumentViewModels)
        {
            HttpResponseMessage response = null;
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                try
                {
                    var paramaterDeletes = new DynamicParameters();
                    paramaterDeletes.Add("@IdDinhMuc", id);
                    paramaterDeletes.Add("@Loai", loai);
                    await conn.ExecuteAsync("DinhMucChiPhiThayThe_DeleteByIdDinhMuc", paramaterDeletes, null, null, CommandType.StoredProcedure);

                    foreach (var item in portalDocumentViewModels)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IdDinhMuc", id);
                        paramaters.Add("@IdDinhMucThayThe", item.IdDinhMucThayThe);
                        paramaters.Add("@IdLoaiThayThe", item.IdLoaiThayThe);
                        paramaters.Add("@Loai", loai);
                        await conn.ExecuteAsync("DinhMucChiPhiThayThe_Insert", paramaters, null, null,
                            CommandType.StoredProcedure);

                        int thaythe = 0;
                        if (item.IdLoaiThayThe == 1)
                        {
                            thaythe = 2;
                        }
                        if (item.IdLoaiThayThe == 2)
                        {
                            thaythe = 0;
                        }

                        var paramaterUpdates = new DynamicParameters();
                        paramaterUpdates.Add("@IdDinhMuc", item.IdDinhMucThayThe);
                        paramaterUpdates.Add("@ThayThe", thaythe);
                        paramaterUpdates.Add("@Loai", loai);
                        await conn.ExecuteAsync("DinhMucChiPhiThayThe_UpdateDinhMuc", paramaterUpdates, null, null, CommandType.StoredProcedure);
                    }
                }
                catch(Exception ex)
                {
                    string aaa = ex.ToString();
                }
            }
            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }

        [Route("deletebyid")]
        [HttpDelete]
        public async Task<HttpResponseMessage> DeleteById(HttpRequestMessage request, int id, int loai)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaterDeletes = new DynamicParameters();
                paramaterDeletes.Add("@Id", id);
                paramaterDeletes.Add("@Loai", loai);
                await conn.ExecuteAsync("DinhMucChiPhiThayThe_DeleteById", paramaterDeletes, null, null, CommandType.StoredProcedure);

                return request.CreateResponse(HttpStatusCode.OK, id);
            }
        }
    }
}