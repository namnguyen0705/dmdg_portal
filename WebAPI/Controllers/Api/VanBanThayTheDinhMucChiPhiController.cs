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
    [RoutePrefix("api/vanbanthaythedinhmucchiphi")]
    [Authorize]
    public class VanBanThayTheDinhMucChiPhiController: ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IVanBanThayTheDinhMucChiPhiRepository _vanBanThayTheDinhMucChiPhiRepository;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;

        public VanBanThayTheDinhMucChiPhiController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IVanBanThayTheDinhMucChiPhiRepository vanBanThayTheDinhMucChiPhiRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _vanBanThayTheDinhMucChiPhiRepository = vanBanThayTheDinhMucChiPhiRepository;
        }

        [Route("getbyid")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id, int loai)
        {
            HttpResponseMessage response = null;
            //List<ListThayThe> lstThayThe = new List<ListThayThe>();

            var listidthaythe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdDinhMuc == id && x.LoaiDinhMuc == loai).Select(y =>new { y.IdThayThe, y.LoaiThayThe }).Distinct().ToList();
            var listiddathaythe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdThayThe == id && x.LoaiThayThe == loai).Select(y =>new { y.IdDinhMuc, y.LoaiDinhMuc }).Distinct().ToList();
            List<ListThayTheDmChiPhi> lstThayThe = new List<ListThayTheDmChiPhi>();

            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                try
                {
                    if(listidthaythe.Count > 0)
                    {
                        foreach (var item in listidthaythe)
                        {
                            var parameters = new DynamicParameters();
                            parameters.Add("@IDDinhMuc", item.IdThayThe);
                            parameters.Add("@Loai", item.LoaiThayThe);

                            var list = await conn.QueryAsync<ListThayTheDmChiPhi>("GetDinhMucChiPhiThayThe", parameters, null, null, CommandType.StoredProcedure);
                            lstThayThe.Add(list.FirstOrDefault());
                        }
                    }
                    
                }
                catch(Exception e)
                {

                }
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
        public HttpResponseMessage Add(HttpRequestMessage request, int idDinhMuc, int loai, List<ListThayTheDmChiPhi> lstThayThe)
        {
            HttpResponseMessage response = null;

            var DmThayThe = new VanBanThayTheDinhMucChiPhis();

            _vanBanThayTheDinhMucChiPhiRepository.DeleteMulti(x => x.IdDinhMuc == idDinhMuc && x.LoaiDinhMuc == loai);
            _unitOfWork.Commit();

            foreach(var item in lstThayThe)
            {
                DmThayThe.IdDinhMuc = idDinhMuc;
                DmThayThe.LoaiDinhMuc = loai;
                DmThayThe.IdThayThe = item.IdThayThe;
                DmThayThe.LoaiThayThe = item.LoaiThayThe;

                _vanBanThayTheDinhMucChiPhiRepository.Add(DmThayThe);
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.Created, new { idDinhMuc, loai });

            return response;
        }

        [Route("delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request, string ids)
        {
            HttpResponseMessage response = null;

            var idss = new JavaScriptSerializer().Deserialize<List<string>>(ids);

            foreach (string arrs in idss)
            {
                var arr = arrs.Split('-');
                int id = Convert.ToInt32(arr[0]);
                int loai = Convert.ToInt32(arr[1]);

                _vanBanThayTheDinhMucChiPhiRepository.DeleteMulti(x => (x.IdDinhMuc == id && x.LoaiDinhMuc == loai) || (x.IdThayThe == id && x.LoaiThayThe == loai));
                _unitOfWork.Commit();
            }

            response = request.CreateResponse(HttpStatusCode.OK, idss);

            return response;
        }
    }

    public class ListThayTheDmChiPhi
    {
        public string Ten { get; set; }
        public int IDDinhMuc { get; set; }
        public int? LoaiDinhMuc { get; set; }
        public int IdThayThe { get; set; }
        public int? LoaiThayThe { get; set; }

    }

    public class DmChiPhiThayThe
    {
        public int IDDinhMuc { get; set; }
        public int Loai { get; set; }

    }
}