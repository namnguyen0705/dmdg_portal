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
    public class BangGiaVatLieuController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;

        public BangGiaVatLieuController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
        }
        // GET: BangGiaVatLieu
        [Route("tc/bang-gia-vat-lieu.html")]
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
                var idTinh = tinh != null ? tinh : bangGiaViewModel.IDTinh;
                try
                {
                    var traCuuBangGia = new TraCuuBangGiaViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        DmLoaiBangGias = listLoaiBangGias.ToList(),
                        //BangGias = listBangGias.ToList(),
                        BangGia = bangGiaViewModel,
                        IdBangGia = bangGia,
                        IdLoaiBangGia = loaiBangGia,
                        IdTinh = idTinh,
                        Nam = nam,
                        IdQuyThang = quyThang,
                        TenTinh = listTinhThanh.Where(x => x.IDTinh == idTinh).FirstOrDefault() != null ? listTinhThanh.Where(x => x.IDTinh == idTinh).FirstOrDefault().Ten : "",
                        isExcel = userExcel == null? false : userExcel.IsExcel
                    };
                    return View(traCuuBangGia);
                }
                catch(Exception ex)
                {
                    return View(new TraCuuBangGiaViewModel());
                }
            }
        }
        [Route("bang-gia-vat-lieu.html")]
        [Audit]
        public async Task<ActionResult> IndexBangGia()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                DynamicParameters par = new DynamicParameters();
                par.Add("@Loai", 1);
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
                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);              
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

        public async Task<ActionResult> TimKiemBangGia(int? idTinh = null, int? idDonVi = null, int? nam = null,
            int? idLoaiBangGia = null, string soVanBan = null, string tenBangGia = null, string tuNgay = null, string denNgay = null, int pageIndex = 1, int? loai=2, 
            int? hieuluc = null, int? nambanhanh = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tuNgay = string.IsNullOrEmpty(tuNgay) ? null : tuNgay;
                denNgay = string.IsNullOrEmpty(denNgay) ? null : denNgay;
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenBangGia = string.IsNullOrEmpty(tenBangGia) ? null : tenBangGia;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@IdDonVi", idDonVi);
                paramaters.Add("@Nam", nam);
                paramaters.Add("@NamBanHanh", nambanhanh);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenBangGia", tenBangGia);
                paramaters.Add("@IdLoaiBangGia", idLoaiBangGia);
                paramaters.Add("@Loai", loai);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@ConHieuLuc", hieuluc);
                var listBangGias = await conn.QueryAsync<BgBangGiaViewModel>("bg_BangGia_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listBangGias.FirstOrDefault()?.TotalRow;
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listBangGias)
                    {
                        item.TapTin = "false";
                    }
                }
                var checkTai = false;
                if (System.Web.HttpContext.Current != null)
                {
                    var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                    if (idUser != null)
                    {
                        checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                    }
                }
                return Json(new
                {
                    Items = listBangGias.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> GetDetail(int id)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdBangGia", id);
                var bangGia = await conn.QuerySingleOrDefaultAsync<BgBangGiaViewModel>("bg_BangGia_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IdBangGia", id);
                var taptins = await conn.QueryAsync<Dm_DinhMucTapTin>("bg_BangGiaTapTins_GetByIdBG", paramaterFiles,
                    null, null, CommandType.StoredProcedure);
                conn.Close();

                int Auth = 0;
                if (Request.IsAuthenticated)
                {
                    Auth = 1;
                }
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new { banggia = bangGia, taptin = taptins, auth = Auth, isdownload = checkTai }, JsonRequestBehavior.AllowGet);


            }
        }

        public async Task<ActionResult> GetBangGia(int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idLoaiBangGia = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }


                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@IdLoaiBangGia", idLoaiBangGia);
                var listDinhMucs = await conn.QueryAsync<Bg_BangGia>("bg_BangGia_GetFilter", paramaters,
                    null, null, CommandType.StoredProcedure);
                return Json(listDinhMucs, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> SearchBangGiaVatLieu(string tenVatLieu = null, int? idBangGia = null, int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idLoaiBangGia = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                    await conn.OpenAsync();
                tenVatLieu = string.IsNullOrEmpty(tenVatLieu) ? null : tenVatLieu;
                int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@TenVatLieu", tenVatLieu);
                paramaters.Add($"@IdBangGia", idBangGia);
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@IdLoaiBangGia", idLoaiBangGia);
                paramaters.Add($"@pageIndex", pageIndex);
                paramaters.Add($"@pageSize", pageSize);
                var listCongViecs = await conn.QueryAsync<KetQuaBangGiaVLViewModel>("bg_BangGiaVL_GetFilter", paramaters, null, null, CommandType.StoredProcedure);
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
                    return Json(new
                    {
                        Items = dmDmCongViecViewModels,
                        TotalRow = totalRow ?? 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize
                    }, JsonRequestBehavior.AllowGet);
                }
                
            }
        }

        private string ExportExcelCongViec(List<KetQuaBangGiaVLViewModel> listBangGiaChiTiet, BgBangGiaViewModel bangGia)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            var tenBangGia = bangGia.Ten;
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/GiaVatLieuNew.xlsx");
            var documentName = $"GiaVatLieu-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        sheet.Cells["C5"].Value = tenBangGia.ToUpper();
                        sheet.Cells["C6"].Value = bangGia.TenTinh;
                        sheet.Cells["C7"].Value = bangGia.TemDonViBanHanh;
                        sheet.Cells["C8"].Value = bangGia.NgayBanHanh;
                        sheet.Cells["C9"].Value = bangGia.Ma;
                        sheet.Cells["C10"].Value = bangGia.HieuLuc;


                        ExcelWorksheet sheetVL = package.Workbook.Worksheets["GVLCB"];
                        int rowIndex = 5;
                        foreach (var chiTiet in listBangGiaChiTiet)
                        {
                            sheetVL.Cells[rowIndex, 1].Value = chiTiet.Ma;
                            sheetVL.Cells[rowIndex, 2].Value = (chiTiet.Huyen == null || chiTiet.Huyen == "") ? bangGia.TenTinh : chiTiet.Huyen;
                            sheetVL.Cells[rowIndex, 3].Value = chiTiet.TenNhom;
                            sheetVL.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheetVL.Cells[rowIndex, 5].Value = chiTiet.DonViTinh;
                            sheetVL.Cells[rowIndex, 6].Value = chiTiet.ChiTieuKyThuat;
                            sheetVL.Cells[rowIndex, 7].Value = chiTiet.QuyCach;
                            sheetVL.Cells[rowIndex, 8].Value = chiTiet.ThuongHieu;
                            sheetVL.Cells[rowIndex, 9].Value = chiTiet.XuatXu;
                            sheetVL.Cells[rowIndex, 10].Value = chiTiet.Gia;
                            sheetVL.Cells[rowIndex, 11].Value = chiTiet.GiaVat;
                            sheetVL.Cells[rowIndex, 12].Value = chiTiet.DieuKienThuongMai;
                            sheetVL.Cells[rowIndex, 13].Value = chiTiet.VanChuyen;
                            sheetVL.Cells[rowIndex, 14].Value = chiTiet.GhiChu;
                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheetVL.Cells["A5:N" + rowIndex])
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
    public class UserRoleList
    {
        public string UserId { get; set; }
        public string RoleId { get; set; }
    }
    public class NamBangGia
    {
        public int? Nam { get; set; }
        public int? NamBanHanh { get; set; }
    }
}