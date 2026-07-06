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
    [RoutePrefix("api/vanbanthaythedongia")]
    [Authorize]
    public class VanBanThayTheDonGiaController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVanBanThayTheDonGiaRepository _vanBanThayTheDonGiaRepository;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;

        public VanBanThayTheDonGiaController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IVanBanThayTheDonGiaRepository vanBanThayTheDonGiaRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _vanBanThayTheDonGiaRepository = vanBanThayTheDonGiaRepository;
        }

        [Route("getbyid")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;
            //List<ListThayThe> lstThayThe = new List<ListThayThe>();

            var listidthaythe = _vanBanThayTheDonGiaRepository.GetMulti(x => x.IdDonGia == id).Select(y => y.IdThayThe).ToList();
            var listiddathaythe = _vanBanThayTheDonGiaRepository.GetMulti(x => x.IdThayThe == id).Select(y => y.IdDonGia).ToList();
            string join = string.Join(",", listidthaythe);

            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var parameters = new DynamicParameters();
                parameters.Add("@ListIdThayThe", join);


                var lstThayThe = await conn.QueryAsync<ListThayTheDG>("GetDonGiaThayThe", parameters, null, null, CommandType.StoredProcedure);
                response = request.CreateResponse(HttpStatusCode.OK, new
                {
                    lstThayThe,
                    listiddathaythe
                });

                return response;

            };
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, int idDonGia, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);
            var VanBanThayThe = new VanBanThayTheDonGias();

            _vanBanThayTheDonGiaRepository.DeleteMulti(x => x.IdDonGia == idDonGia);
            _unitOfWork.Commit();

            foreach (var item in list)
            {
                VanBanThayThe.IdDonGia = idDonGia;
                VanBanThayThe.IdThayThe = item;

                _vanBanThayTheDonGiaRepository.Add(VanBanThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, idDonGia);

            return response;
        }

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, int idDonGia, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);
            var VanBanThayThe = new VanBanThayTheDonGias();

            _vanBanThayTheDonGiaRepository.DeleteMulti(x => x.IdDonGia == idDonGia);
            _unitOfWork.Commit();

            foreach (var item in list)
            {
                VanBanThayThe.IdDonGia = idDonGia;
                VanBanThayThe.IdThayThe = item;

                _vanBanThayTheDonGiaRepository.Add(VanBanThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, idDonGia);

            return response;
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, int IdDonGia, string listid)
        {
            HttpResponseMessage response = null;

            var list = new JavaScriptSerializer().Deserialize<List<int>>(listid);

            foreach (var item in list)
            {
                _vanBanThayTheDonGiaRepository.DeleteMulti(x => x.IdDonGia == IdDonGia && x.IdThayThe == item);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.OK, list);

            return response;
        }
    }

    public class ListThayTheDG
    {
        public int IDDonGia { get; set; }
        public string Ten { get; set; }
    }
}