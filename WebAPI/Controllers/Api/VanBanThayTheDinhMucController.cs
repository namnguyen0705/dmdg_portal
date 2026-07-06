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

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/vanbanthaythedinhmuc")]
    [Authorize]
    public class VanBanThayTheDinhMucController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly IVanBanThayTheDinhMucRepository _vanBanThayTheDinhMucRepository;
        public VanBanThayTheDinhMucController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IVanBanThayTheDinhMucRepository vanBanThayTheDinhMucRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _vanBanThayTheDinhMucRepository = vanBanThayTheDinhMucRepository;
        }

        [Route("getbyid")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;
            //List<ListThayThe> lstThayThe = new List<ListThayThe>();

            var listidthaythe = _vanBanThayTheDinhMucRepository.GetMulti(x => x.IdDinhMuc == id).Select(y => y.IdThayThe).ToList();
            var listiddathaythe = _vanBanThayTheDinhMucRepository.GetMulti(x => x.IdThayThe == id).Select(y => y.IdDinhMuc).ToList();
            string join = string.Join(",", listidthaythe);
                
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var parameters = new DynamicParameters();
                parameters.Add("@ListIdThayThe", join);

                        
                var lstThayThe = await conn.QueryAsync<ListThayThe>("GetDinhMucThayThe", parameters, null, null, CommandType.StoredProcedure);
                response = request.CreateResponse(HttpStatusCode.OK, new {
                    lstThayThe,
                    listiddathaythe
                } );
                       
                return response;

            };
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, int idDinhMuc, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);
            var VanBanThayThe = new VanBanThayTheDinhMucs();

            _vanBanThayTheDinhMucRepository.DeleteMulti(x => x.IdDinhMuc == idDinhMuc);
            _unitOfWork.Commit();

            foreach (var item in list)
            {
                VanBanThayThe.IdDinhMuc = idDinhMuc;
                VanBanThayThe.IdThayThe = item;

                _vanBanThayTheDinhMucRepository.Add(VanBanThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, idDinhMuc);

            return response;
        }

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, int idDinhMuc, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);
            var VanBanThayThe = new VanBanThayTheDinhMucs();

            _vanBanThayTheDinhMucRepository.DeleteMulti(x => x.IdDinhMuc == idDinhMuc);
            _unitOfWork.Commit();

            foreach (var item in list)
            {
                VanBanThayThe.IdDinhMuc = idDinhMuc;
                VanBanThayThe.IdThayThe = item;

                _vanBanThayTheDinhMucRepository.Add(VanBanThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, idDinhMuc);

            return response;
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, int IdDinhMuc, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);

            foreach (var item in list)
            {
                _vanBanThayTheDinhMucRepository.DeleteMulti(x => x.IdDinhMuc == IdDinhMuc && x.IdThayThe == item);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.OK, list);

            return response;
        }
    }

    public class ListThayThe
    {
        public int IDDinhMuc { get; set; }
        public string Ten { get; set; }
    }
}