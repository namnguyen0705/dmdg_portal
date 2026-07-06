using Common;
using Dapper;
using Data.Infrastructure;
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
using System.Web.Http;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/dongiathaythe")]
    [Authorize]
    public class DonGiaThayTheController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        public DonGiaThayTheController(IUnitOfWork unitOfWork, IErrorRepository errorRepository) : base(unitOfWork, errorRepository)
        {
        }

        [Route("getbyid")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var param = new DynamicParameters();
                param.Add("Id", id);
                var modelVm = await conn.QueryAsync<DonGiaThayTheCommon>("GetDanhSachDonGiaThayThe", param, null, 1800, CommandType.StoredProcedure);


                var modelThayThe = await conn.QueryAsync<int>("GetAllDonGiaThayThe", param, null, 1800, CommandType.StoredProcedure);
                modelThayThe.ToList().Union(modelVm.Select(x => x.IdDonGiaThayThe));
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
        public async Task<HttpResponseMessage> Add(HttpRequestMessage request, int id, List<DonGiaThayTheCommon> portalDocumentViewModels )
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
                    paramaters.Add("@IdDonGia", id);
                    paramaters.Add("@IdDonGiaThayThe", item.IdDonGiaThayThe);
                    paramaters.Add("@IdLoaiThayThe", item.IdLoaiThayThe);
                    await conn.ExecuteAsync("DonGiaThayThe_Insert", paramaters, null, null,
                        CommandType.StoredProcedure);
                }
            }
            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }

        [Route("update")]
        [HttpPut]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, int id, List<DonGiaThayTheCommon> portalDocumentViewModels)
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
                    paramaterDeletes.Add("@IdDonGia", id);
                    await conn.ExecuteAsync("DonGiaThayThe_DeleteByIdDonGia", paramaterDeletes, null, null, CommandType.StoredProcedure);

                    foreach (var item in portalDocumentViewModels)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IdDonGia", id);
                        paramaters.Add("@IdDonGiaThayThe", item.IdDonGiaThayThe);
                        paramaters.Add("@IdLoaiThayThe", item.IdLoaiThayThe);
                        await conn.ExecuteAsync("DonGiaThayThe_Insert", paramaters, null, null,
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
                        paramaterUpdates.Add("@IdDonGia", item.IdDonGiaThayThe);
                        paramaterUpdates.Add("@ThayThe", thaythe);
                        await conn.ExecuteAsync("DonGiaThayThe_UpdateDonGia", paramaterUpdates, null, null, CommandType.StoredProcedure);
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
        public async Task<HttpResponseMessage> DeleteById(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaterDeletes = new DynamicParameters();
                paramaterDeletes.Add("@Id", id);
                await conn.ExecuteAsync("DonGiaThayThe_DeleteById", paramaterDeletes, null, null, CommandType.StoredProcedure);
            }
            return request.CreateResponse(HttpStatusCode.OK, id);
        }
    }
}