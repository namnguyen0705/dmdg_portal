using AutoMapper;
using Dapper;
using Data.Abstract.DeXuat;
using Data.Enum;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuat;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Controllers.Api;
using WebAPI.Models;
using WebAPI.Models.Web.DeXuat;

namespace WebAPI.Controllers.Web
{
    [Authorize]
    //[RoutePrefix("de-xuat")]
    public class DeXuatController : Controller
    {
        private readonly IPortal_DeXuatDonGiaRepository _portal_DeXuatDonGiaRepository;
        private readonly IPortal_CongViecDonGiaRepository _portal_CongViecDonGiaRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_CongViecCaMayRepository _CongViecCaMayRepository;
        private readonly IPortal_CongViecChiSoGiaRepository _CongViecChiSoGiaRepository;
        private readonly IPortal_CongViecNhanCongRepository _CongViecNhanCongRepository;
        private readonly IPortal_CongViecQuanLyHopDongRepository _CongViecQuanLyHopDongRepository;
        private readonly IPortal_CongViecSuatVonDauTuRepository _CongViecSuatVonDauTuRepository;
        private readonly IPortal_CongViecVatLieuRepository _CongViecVatLieuRepository;
        private readonly IPortal_DeXuatChiSoGiaRepository _DeXuatChiSoGiaRepository;
        private readonly IPortal_DeXuatGiaCaMayRepository _DeXuatGiaCaMayRepository;
        private readonly IPortal_DeXuatGiaNhanCongRepository _DeXuatGiaNhanCongRepository;
        private readonly IPortal_DeXuatVatLieuRepository _DeXuatVatLieuRepository;
        private readonly IPortal_DeXuatXuatVonDauTuRepository _DeXuatXuatVonDauTuRepository;
        private readonly IPortal_DeXuatQuanLyHopDongRepository _DeXuatQuanLyHopDongRepository;
        private readonly IUnitOfWork _unitOfWork;

        string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public readonly string[] arrIgnore = new string[] { "CreatedDate", "CreatedBy", "UpdatedDate", "UpdatedBy", "IdDeXuat", "Order" };

        public DeXuatController(
            IPortal_DeXuatDonGiaRepository portal_DeXuatDonGiaRepository,
            IPortal_CongViecDonGiaRepository portal_CongViecDonGiaRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_CongViecCaMayRepository CongViecCaMayRepository,
            IPortal_CongViecChiSoGiaRepository CongViecChiSoGiaRepository,
            IPortal_CongViecNhanCongRepository CongViecNhanCongRepository,
            IPortal_CongViecQuanLyHopDongRepository CongViecQuanLyHopDongRepository,
            IPortal_CongViecSuatVonDauTuRepository CongViecSuatVonDauTuRepository,
            IPortal_CongViecVatLieuRepository CongViecVatLieuRepository,
            IPortal_DeXuatChiSoGiaRepository DeXuatChiSoGiaRepository,
            IPortal_DeXuatGiaCaMayRepository DeXuatGiaCaMayRepository,
            IPortal_DeXuatGiaNhanCongRepository DeXuatGiaNhanCongRepository,
            IPortal_DeXuatVatLieuRepository DeXuatVatLieuRepository,
            IPortal_DeXuatXuatVonDauTuRepository DeXuatXuatVonDauTuRepository,
            IPortal_DeXuatQuanLyHopDongRepository DeXuatQuanLyHopDongRepository,
            IUnitOfWork unitOfWork
            )
        {
            _portal_DeXuatDonGiaRepository = portal_DeXuatDonGiaRepository;
            _portal_CongViecDonGiaRepository = portal_CongViecDonGiaRepository;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _DeXuatChiSoGiaRepository = DeXuatChiSoGiaRepository;
            _DeXuatGiaCaMayRepository = DeXuatGiaCaMayRepository;
            _DeXuatGiaNhanCongRepository = DeXuatGiaNhanCongRepository;
            _DeXuatQuanLyHopDongRepository = DeXuatQuanLyHopDongRepository;
            _DeXuatVatLieuRepository = DeXuatVatLieuRepository;
            _DeXuatXuatVonDauTuRepository = DeXuatXuatVonDauTuRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _CongViecCaMayRepository = CongViecCaMayRepository;
            _CongViecChiSoGiaRepository = CongViecChiSoGiaRepository;
            _CongViecNhanCongRepository = CongViecNhanCongRepository;
            _CongViecQuanLyHopDongRepository = CongViecQuanLyHopDongRepository;
            _CongViecSuatVonDauTuRepository = CongViecSuatVonDauTuRepository;
            _CongViecVatLieuRepository = CongViecVatLieuRepository;
            _unitOfWork = unitOfWork;
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatVatLieu()
        {
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
                ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatGiaVatLieu();
            ViewBag.ListDeXuat = _DeXuatVatLieuRepository.GetAll(includes);
            return View("Index",new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.GiaVatLieu });
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatDonGia()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatDonGia();
            ViewBag.ListDeXuat = _portal_DeXuatDonGiaRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.DonGia });
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatNhanCong()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatGIaNhanCong();
            ViewBag.ListDeXuat = _DeXuatGiaNhanCongRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.GiaNhanCong });
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatMayThiCong()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatCaMayVaTBTC();
            ViewBag.ListDeXuat = _DeXuatGiaCaMayRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.GiaCaMayVaThietBiThiCong });
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatChiSoGia()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatChiSoGia();
            ViewBag.ListDeXuat = _DeXuatChiSoGiaRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.ChiSoGia });
        }

        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> DeXuatQuanLyHopDong()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatQuanLyHopDongXayDung();
            ViewBag.ListDeXuat = _DeXuatQuanLyHopDongRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.QuanLyHopDongXayDung });
        }

        public async Task<ActionResult> DeXuatSuatVon()
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            //ViewBag.ListCoQuanBanHanh = _coQuanBanHanhRepository.GetAll().ToList();
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            DeXuatBaseModel model;
            string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
            model = new Portal_DeXuatSuatVonDauTu();
            ViewBag.ListDeXuat = _DeXuatXuatVonDauTuRepository.GetAll(includes);
            return View("Index", new DeXuatViewModel() { LoaiDeXuat = ELoaiDeXuat.SuatVonDauTu });
        }


        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [System.Web.Mvc.HttpPost]
        public ActionResult Index(DeXuatViewModel data)
        {
            string sChucNang = "Cổng thông tin >> Đề xuất thông tin >> ";
            data.IdTrangThaiDinhMuc = 2; // Đề xuất
            switch (data.IdLoaiDeXuat)
            {
                case (int)ELoaiDeXuat.DonGia:
                    var donGia = Mapper.Map<DeXuatViewModel, Portal_DeXuatDonGia>(data);
                    sChucNang += "Đơn giá";
                    _portal_DeXuatDonGiaRepository.Add(donGia);
                    break;
                case (int)ELoaiDeXuat.GiaVatLieu:
                    var vatLieu = Mapper.Map<DeXuatViewModel, Portal_DeXuatGiaVatLieu>(data);
                    sChucNang += "Giá vật liệu";
                    _DeXuatVatLieuRepository.Add(vatLieu);
                    break;
                case (int)ELoaiDeXuat.GiaNhanCong:
                    var nhanCong = Mapper.Map<DeXuatViewModel, Portal_DeXuatGIaNhanCong>(data);
                    sChucNang += "Giá nhân công";
                    _DeXuatGiaNhanCongRepository.Add(nhanCong);
                    break;
                case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                    var may = Mapper.Map<DeXuatViewModel, Portal_DeXuatCaMayVaTBTC>(data);
                    sChucNang += "Giá ca máy và thiết bị thi công";
                    _DeXuatGiaCaMayRepository.Add(may);
                    break;
                case (int)ELoaiDeXuat.ChiSoGia:
                    var chiSoGia = Mapper.Map<DeXuatViewModel, Portal_DeXuatChiSoGia>(data);
                    sChucNang += "Chỉ số giá";
                    _DeXuatChiSoGiaRepository.Add(chiSoGia);
                    break;
                case (int)ELoaiDeXuat.SuatVonDauTu:
                    var suatVon = Mapper.Map<DeXuatViewModel, Portal_DeXuatSuatVonDauTu>(data);
                    sChucNang += "Suất vốn đầu tư";
                    _DeXuatXuatVonDauTuRepository.Add(suatVon);
                    break;
                case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                    var quanLyHopDong = Mapper.Map<DeXuatViewModel, Portal_DeXuatQuanLyHopDongXayDung>(data);
                    sChucNang += "Quản lý hợp đồng xây dựng";
                    _DeXuatQuanLyHopDongRepository.Add(quanLyHopDong);
                    break;
                default:
                    break;
            }
            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = sChucNang,
                HanhDong = 0,
                NoiDung = data.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });
            _unitOfWork.Commit();
            return Json(data);
        }

        [System.Web.Mvc.HttpGet]
        [System.Web.Mvc.Route("DownloadTemplate")]
        public ActionResult DownloadTemplate(int idLoai)
        {
            //string path = Server.MapPath("~/Templates/DeXuat/");
            string path = "/Templates/DeXuat/";
            switch (idLoai)
            {
                case (int)ELoaiDeXuat.DonGia:
                    path = Path.Combine(path, "11 Phu luc thong tu ve CSDL_don gia xay dung cong trinh_bang 22,23,24.xlsx");
                    break;
                case (int)ELoaiDeXuat.ChiSoGia:
                    path = Path.Combine(path, "12 Phu luc thong tu ve CSDL_chi so gia_bang 25 den 29.xlsx");
                    break;
                case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                    path = Path.Combine(path, "10 Phu luc thong tu ve CSDL_don gia may thi cong_bang 16 den 21.xlsx");
                    break;
                case (int)ELoaiDeXuat.GiaNhanCong:
                    path = Path.Combine(path, "09 Phu luc thong tu ve CSDL_don gia nhan cong_bang 14,15.xlsx");
                    break;
                case (int)ELoaiDeXuat.GiaVatLieu:
                    path = Path.Combine(path, "08 Phu luc thong tu ve CSDL_gia vat lieu_bang 12,13.xlsx");
                    break;
                case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                    path = Path.Combine(path, "13 Phu luc thong tu ve CSDL_du an DTXD va hop dong xay dung_bang 30.xlsx");
                    break;
                default:
                    path = Path.Combine(path, "07 Phu luc thong tu ve CSDL_suat von dau tu_bang 9,10,11.xlsx");
                    break;
            }
            return Json(path, JsonRequestBehavior.AllowGet);
        }

        [System.Web.Mvc.HttpPost]
        public ActionResult UploadFiles()
        {
            if (Request.Files.Count > 0)
            {
                try
                {
                    HttpFileCollectionBase files = Request.Files;
                    string filePath = string.Empty;
                    string fname = string.Empty;
                    string result = string.Empty;
                    var count = files.Count;
                    Portal_FileDeXuat fileDeXuat = new Portal_FileDeXuat();
                    for (int i = 0; i < count; i++)
                    {
                        HttpPostedFileBase file = files[i];

                        if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles = file.FileName.Split(new char[] { '\\' });
                            fname = testfiles[testfiles.Length - 1];
                        }
                        else
                        {
                            fname = file.FileName;
                        }
                        filePath = Path.Combine(Server.MapPath("~/UploadedFiles/DeXuatDinhMuc"), $"{DateTime.Now:yyyyMMddhhmmsss}_{fname}");
                        file.SaveAs(filePath);

                        fileDeXuat.TenFile = fname;
                        fileDeXuat.DuongDanFile = filePath;
                        fileDeXuat.IsExcel = StringUtil.IsExcelFile(fname);
                        _portal_FileDeXuatRepository.Add(fileDeXuat);
                        _portal_FileDeXuatRepository.SaveChange();
                        result += fileDeXuat.Id;
                        if (i < count - 1) result += ";";
                    }
                    return Json(result);
                }
                catch (Exception ex)
                {
                    return Json("" + ex.Message);
                }
            }
            else
            {
                return Json("");
            }
        }       
    }
}