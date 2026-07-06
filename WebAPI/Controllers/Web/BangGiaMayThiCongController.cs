using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Common;
using Dapper;
using Data.Models.BangGia;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class BangGiaMayThiCongController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;

        public BangGiaMayThiCongController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
        }
        // GET: BangGiaMayThiCong
        [Route("tc/bang-gia-thi-cong.html")]
        public async Task<ActionResult> Index(int? bangGia = null, int? loaiBangGia = null, int? nam = null, int? tinh = null, int? quyThang = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                var paramaters = new DynamicParameters();

                paramaters.Add("@IdBangGia", bangGia);
                var bangGiaViewModel = await conn.QuerySingleOrDefaultAsync<BgBangGiaViewModel>("bg_BangGia_GetById", paramaters, null, null, CommandType.StoredProcedure);
                var listLoaiBangGias = await conn.QueryAsync<Bg_DmLoaiBangGia>("bg_dmLoaiBangGia_GetAll", null, null, null, CommandType.StoredProcedure);
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                var userExcel = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                var traCuuBangGia = new TraCuuBangGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DmLoaiBangGias = listLoaiBangGias.ToList(),
                    //BangGias = listBangGias.ToList(),
                    BangGia = bangGiaViewModel,
                    IdBangGia = bangGia,
                    IdLoaiBangGia = loaiBangGia,
                    IdTinh = tinh,
                    Nam = nam,
                    IdQuyThang = quyThang,
                    TenTinh = listTinhThanh.Where(x => x.IDTinh == tinh).FirstOrDefault() != null ? listTinhThanh.Where(x => x.IDTinh == tinh).FirstOrDefault().Ten : "",
                    isExcel = userExcel == null ? false : userExcel.IsExcel
                };
                return View(traCuuBangGia);
            }
        }

        [Route("bang-gia-thi-cong.html")]
        [Audit]
        public async Task<ActionResult> IndexMayThiCong()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                DynamicParameters par = new DynamicParameters();
                par.Add("@Loai", 3);
                var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_BangGia_GetFilter", par, null, null, CommandType.StoredProcedure);
                var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                {
                    IDTinh = x.Key.IDTinh,
                    Ten = x.Key.TenTinh
                });
                var donvis = getFilter.GroupBy(x => new { x.IdDonViBanHanh, x.TenDonViBanHanh }).Select(x => new DonViBanHanhViewModel()
                {
                    Id = x.Key.IdDonViBanHanh,
                    Ten = x.Key.TenDonViBanHanh
                });
                var nams = getFilter.Where(x => x.Nam > 0).Select(x => x.Nam).Distinct().OrderBy(x => x);
                var nambanhanhs = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);
                var listLoaiBangGias = await conn.QueryAsync<Bg_DmLoaiBangGia>("bg_dmLoaiBangGia_GetAll", null, null, null, CommandType.StoredProcedure);
                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                //var listLoaiBangGias = await conn.QueryAsync<Bg_DmLoaiBangGia>("bg_dmLoaiBangGia_GetAll", null, null, null, CommandType.StoredProcedure);
                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);

                //DynamicParameters par = new DynamicParameters();
                //par.Add("@Loai", 3);
                //var nambanggias = await conn.QueryAsync<NamBangGia>("bg_BangGia_GetNam", par, null, null, CommandType.StoredProcedure);
                //var nams = nambanggias.Where(x => x.Nam != null).GroupBy(x => x.Nam).Select(x => x.Key.Value).OrderByDescending(x => x);
                //var nambanhanhs = nambanggias.Where(x => x.NamBanHanh != null).GroupBy(x => x.NamBanHanh).Select(x => x.Key.Value).OrderByDescending(x => x);

                var traCuuBangGia = new TraCuuBangGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DmLoaiBangGias = listLoaiBangGias.ToList(),
                    DonVis = donvis.ToList(),
                    Nams = nams.ToList(),
                    NamBanHanhs = nambanhanhs.ToList()
                };
                return View(traCuuBangGia);
            }
        }

        public async Task<ActionResult> SearchBangGiaMayThiCong(string tenMayThiCong = null, int? idBangGia = null, int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idLoaiBangGia = null, bool excel = false, int pageIndex = 1, int? nambanhanh = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                
                tenMayThiCong = string.IsNullOrEmpty(tenMayThiCong) ? null : tenMayThiCong;
                int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@TenMayThiCong", tenMayThiCong);
                paramaters.Add("@IdBangGia", idBangGia);
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@Nam", nam);
                paramaters.Add("@NamBanHanh", nambanhanh);
                paramaters.Add("@IdLoaiBangGia", idLoaiBangGia);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                try
                {
                    var listCongViecs = await conn.QueryAsync<KetQuaBangGiaMTCViewModel>("bg_BangGiaMTC_GetFilter", paramaters, null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var par = new DynamicParameters();
                    par.Add("@IdBangGia", idBangGia);
                    var bangGia = await conn.QuerySingleOrDefaultAsync<BgBangGiaViewModel>("bg_BangGia_GetThongTin", par,
                        null, null, CommandType.StoredProcedure);
                    var path = ExportExcelCongViec(listCongViecs.ToList(), bangGia);
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var dmDmCongViecViewModels = listCongViecs.ToList();
                    int? totalRow = dmDmCongViecViewModels.FirstOrDefault()?.TotalRow;
                    var checkTai = false;
                    var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                    if (idUser != null)
                    {
                        checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                    }
                    return Json(new
                    {
                        Items = dmDmCongViecViewModels,
                        TotalRow = totalRow ?? 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize,
                        IsDownload = checkTai
                    }, JsonRequestBehavior.AllowGet);
                }
                }
                catch (Exception ex)
                {
                    string aaaaa = ex.ToString();
                    return Json(new
                    {
                        Items = new List<BgBangGiaViewModel>(),
                        TotalRow = 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize,
                        IsDownload = false
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        private string ExportExcelCongViec(List<KetQuaBangGiaMTCViewModel> listBangGiaChiTiet, BgBangGiaViewModel bangGia)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/GiaCaMayNew.xlsx");
            var documentName = $"giamaythicong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
            var fullPath = Path.Combine(filePath, documentName);
            // Results Output
            try
            {
                // Read Template
                using (FileStream templateDocumentStream = System.IO.File.OpenRead(templateDocument))
                {
                    // Create Excel EPPlus Package based on template stream
                    using (ExcelPackage package = new ExcelPackage(templateDocumentStream))
                    {
                        // Grab the sheet with the template, sheet name is "BOL".
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Thông tin chung"];
                        // Data Acces, load order header data.

                        sheet.Cells["B4"].Value = bangGia.Ten;
                        sheet.Cells["B5"].Value = bangGia.TenTinh;
                        sheet.Cells["B6"].Value = bangGia.TemDonViBanHanh;
                        sheet.Cells["B7"].Value = bangGia.NgayBanHanh;
                        sheet.Cells["B8"].Value = bangGia.Ma;
                        sheet.Cells["B9"].Value = bangGia.HieuLuc;
                        sheet.Cells["B10"].Value = "";

                        ExcelWorksheet sheetMTC = package.Workbook.Worksheets["GCM"];
                        int rowIndex = 7;
                        foreach (var chiTiet in listBangGiaChiTiet)
                        {

                            //sheet.Cells[rowIndex, 1].Value = chiTiet.Ma;
                            sheetMTC.Cells[rowIndex, 1].Value = (chiTiet.Huyen == null || chiTiet.Huyen == "") ? bangGia.TenTinh : chiTiet.Huyen;
                            sheetMTC.Cells[rowIndex, 2].Value = chiTiet.Ma;
                            sheetMTC.Cells[rowIndex, 3].Value = chiTiet.TenNhom;
                            sheetMTC.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheetMTC.Cells[rowIndex, 5].Value = chiTiet.SoCaNam;
                            sheetMTC.Cells[rowIndex, 6].Value = chiTiet.KhauHao;
                            sheetMTC.Cells[rowIndex, 7].Value = chiTiet.SuaChua;
                            sheetMTC.Cells[rowIndex, 8].Value = chiTiet.ChiPhiKhac;
                            sheetMTC.Cells[rowIndex, 9].Value = chiTiet.DinhMucTieuHaoNhienLieuNangLuong;
                            sheetMTC.Cells[rowIndex, 10].Value = chiTiet.NhanCongDieuKhienMay;
                            sheetMTC.Cells[rowIndex, 11].Value = chiTiet.NguyenGia;
                            sheetMTC.Cells[rowIndex, 12].Value = chiTiet.ChiPhiNhienLieuNangLuong;
                            sheetMTC.Cells[rowIndex, 13].Value = chiTiet.ChiPhiTienLuong;
                            sheetMTC.Cells[rowIndex, 14].Value = chiTiet.Gia;

                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheetMTC.Cells["A7:N" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
                        }

                        package.SaveAs(new FileInfo(fullPath));
                    }
                    return folderReport + "/" + documentName;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}