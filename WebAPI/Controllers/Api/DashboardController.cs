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
using AutoMapper;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DienDan;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Common;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/dashboard")]
    [Authorize]
    public class DashboardController : ApiControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly IGTTTiepNhanRepository _gTTTiepNhanRepository;
        private readonly IFeedbackRepository _feedbackRepository;// ý kiến đóng góp
        private readonly IContactRepository _contactRepository;// nsd liên hệ
        private readonly ICommentRepository _commentRepository;// bình luận
        private readonly ILinkWebRepository _linkWebRepository;// bình luận
        private readonly IDienDanBaiVietRepository _dienDanBaiVietRepository;// nsd liên hệ
        private readonly IReceiveNewRepository _receiveNewRepository;// nsd liên hệ
        private readonly IDienDanBinhLuanRepository _dienDanBinhLuanRepository; //diễn đàn bình luận
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection1911 = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        public DashboardController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPostRepository postRepository,
            IGTTTiepNhanRepository gTTTiepNhanRepository,
            IFeedbackRepository feedbackRepository,
            IContactRepository contactRepository,
            ICommentRepository commentRepository,
            ILinkWebRepository linkWebRepository,
            IDienDanBaiVietRepository dienDanBaiVietRepository,
            IDienDanBinhLuanRepository dienDanBinhLuanRepository,
            IReceiveNewRepository receiveNewRepository,
            IDocumentRepository documentRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _postRepository = postRepository;
            _gTTTiepNhanRepository = gTTTiepNhanRepository;
            _feedbackRepository = feedbackRepository;// ý kiến đóng góp
            _contactRepository = contactRepository;// nsd liên hệ
            _commentRepository = commentRepository;// bình luận
            _linkWebRepository = linkWebRepository;// bình luận
            _dienDanBaiVietRepository = dienDanBaiVietRepository;// nsd liên hệ
            _receiveNewRepository = receiveNewRepository;// nsd liên hệ
            _dienDanBinhLuanRepository = dienDanBinhLuanRepository;
            _documentRepository = documentRepository;
        }

        [Route("getall")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAll(HttpRequestMessage request)
        {
            var d = DateTime.Now;
            int tinBaiChuaDuyet = _postRepository.GetMulti(x => x.Status == false).Count();
            int binhLuanChuaDuyet = _commentRepository.GetMulti(x => x.Status == false).Count();
            int yKienDongGop = _feedbackRepository.GetMulti(x => x.isView == false).Count();
            int nSDLienHe = _contactRepository.GetMulti(x => x.isView == false).Count();
            //int linkWeb = _linkWebRepository.GetMulti(x => x.TypeLink == 1 && x.ThoiGianHetHan < DateTime.Now).Count();
            int linkWeb = _linkWebRepository.GetAll().Where(x => x.ThoiGianHetHan < d && x.TypeLink == 1 && x.Status == true).Count();
            int dangKyNhanTin = _receiveNewRepository.GetMulti(x => x.Status == false).Count();

            int doanhNghiepGuiBaoGia = _gTTTiepNhanRepository.GetMulti(x => x.TrangThai == null || x.TrangThai == 0).Count();

            int baiVietChuDe = _dienDanBaiVietRepository.GetMulti(x => x.Delete == false && x.PheDuyet == 1).Count();

            var contactView = _contactRepository.GetAll().Where(x => x.isView == false).ToList();
            var feedBackView = _feedbackRepository.GetAll().Where(x => x.isView == false).ToList();

            int tinBaiViPham = _postRepository.GetMulti(x => x.isViPham == true).Count();
            int binhLuanViPham = _commentRepository.GetMulti(x => x.isViPham == true).Count();
            int dienDanBaiVietViPham = _dienDanBaiVietRepository.GetMulti(x => x.isViPham == true).Count();
            int dienDanBinhLuanViPham = _dienDanBinhLuanRepository.GetMulti(x => x.isViPham == true && x.Delete == false).Count();

            int vanBanChuaDuyet = _documentRepository.GetMulti(x => x.Status == false).Count();

            DashbBoardViewModel dash = new DashbBoardViewModel();
            dash.TinBaiChuaDuyet = tinBaiChuaDuyet;
            dash.BinhLuanChuaDuyet = binhLuanChuaDuyet;
            dash.YKienDongGop = yKienDongGop;
            dash.NSDLienHe = nSDLienHe;
            dash.LinkWeb = linkWeb;
            dash.DangKyNhanTin = dangKyNhanTin;
            dash.DoanhNghiepGuiBaoGia = doanhNghiepGuiBaoGia;
            dash.BaiVietChuDe = baiVietChuDe;
            dash.contactView = contactView.ToList();
            dash.feedBackView = feedBackView.ToList();
            dash.TinBaiViPham = tinBaiViPham;
            dash.BinhLuanViPham = binhLuanViPham;
            dash.DienDanBaiVietViPham = dienDanBaiVietViPham;
            dash.DienDanBinhLuanViPham = dienDanBinhLuanViPham;
            dash.VanBanChuaDuyet = vanBanChuaDuyet;
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var paramaters = new DynamicParameters();
                var result = await conn.QueryAsync<DashbBoardCSDLDXViewModel>("DashboardCSDL", paramaters, null, 1800, CommandType.StoredProcedure);
                var fData = result.FirstOrDefault();
                dash.DX_DinhMuc = fData.DinhMuc;
                dash.DX_DonGia = fData.DonGia;
                dash.DuAnCongTrinh = fData.DuAnCongTrinh;
                dash.DX_GiaVatLieu = fData.GiaVatLieu;
                dash.DX_GiaNhanCong = fData.GiaNhanCong;
                dash.DX_GiaMayThiCong = fData.GiaMayThiCong;
                dash.DX_ChiSoGia = fData.ChiSoGia;
                dash.DX_SuatVonDauTu = fData.SuatVonDauTu;
                dash.DX_HopDong = fData.HopDong;
            }

            using (var conn = new SqlConnection(_connection1911))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var paramaters = new DynamicParameters();
                var result = await conn.QueryAsync<DashbBoardCSDLViewModel>("DashboardCSDL", paramaters, null, 1800, CommandType.StoredProcedure);
                var fData = result.FirstOrDefault();
                dash.DinhMuc = fData.DinhMuc;
                dash.DonGia = fData.DonGia;
                dash.DinhMucChiPhi = fData.DinhMucChiPhi;
                dash.GiaVatLieu = fData.GiaVatLieu;
                dash.GiaNhanCong = fData.GiaNhanCong;
                dash.GiaMayThiCong = fData.GiaMayThiCong;
                dash.ChiSoGia = fData.ChiSoGia;
                dash.SuatVonDauTu = fData.SuatVonDauTu;
                dash.HopDong = fData.HopDong;
            }

            var response = request.CreateResponse(HttpStatusCode.OK, dash);
            return response;
        }

    }
}
