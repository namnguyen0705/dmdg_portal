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
    public class SuatVonDauTuController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;

        public SuatVonDauTuController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
        }
        // GET: SuatVonDauTu
        [Route("suat-von-dau-tu.html")]
        [Audit]
        public async Task<ActionResult> Index()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);
                //var nams = await conn.QueryAsync<int>("SuatVonDauTu_GetNam", null, null, null, CommandType.StoredProcedure);

                var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_SuatVonDauTu_GetFilter", null, null, null, CommandType.StoredProcedure);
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
                var nams = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);
                var traCuuDonGia = new TraCuuDonGiaViewModel()
                
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DonVis = donvis.ToList(),
                    Nams = nams.ToList()
                };
                return View(traCuuDonGia);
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
                paramaters.Add("@Id", id);
                var dinhmuc = await conn.QuerySingleOrDefaultAsync<Svdt_SuatVonDauTuViewModel>("SuatVonDauTu_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IDSuatVonDauTu", id);
                var taptins = await conn.QueryAsync<Svdt_SuatVonDauTuTapTin>("svdt_SuatVonDauTuTapTins_GetByIdCSG", paramaterFiles,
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
                return Json(new { dinhmuc = dinhmuc, taptin = taptins, auth = Auth, isdownload = checkTai }, JsonRequestBehavior.AllowGet);

            }
        }

        public async Task<ActionResult> TimKiemSuatVonDauTu(string soVanBan, string tenSuatVonDauTu, string donViBanHanh, int? idDonVi = null, int? nam = null, int pageIndex = 1, int? hieuluc = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
               
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenSuatVonDauTu = string.IsNullOrEmpty(tenSuatVonDauTu) ? null : tenSuatVonDauTu;
                donViBanHanh = string.IsNullOrEmpty(donViBanHanh) ? null : donViBanHanh;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@IdDonVi", idDonVi);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenSuatVonDauTu", tenSuatVonDauTu);
                paramaters.Add("@DonViBanHanh", donViBanHanh);
                paramaters.Add("@KieuSuatVonDauTu", 1);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@ConHieuLuc", hieuluc);
                var listSuatVonDauTus = await conn.QueryAsync<Svdt_SuatVonDauTuViewModel>("SuatVonDauTu_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listSuatVonDauTus.FirstOrDefault()?.TotalRow;
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new
                {
                    Items = listSuatVonDauTus.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [Route("tc/suat-von-dau-tu.html")]
        public async Task<ActionResult> TraCuuSuatVonDauTu(int? suatVonDauTu)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdSuatVonDauTu", suatVonDauTu);
                var suatVonDauTuViewModel = await conn.QuerySingleOrDefaultAsync<Svdt_SuatVonDauTuViewModel>("SuatVonDauTu_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);
                
                return View(suatVonDauTuViewModel);
            }
        }
        public async Task<ActionResult> GetPhamVi(int? idSuatVonDauTu, int loaiSuatVonDauTu, string tenLoaiCongTrinh = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tenLoaiCongTrinh = string.IsNullOrEmpty(tenLoaiCongTrinh) ? null : tenLoaiCongTrinh;
                var paramater1s = new DynamicParameters();
                paramater1s.Add("@IdSuatVonDauTu", idSuatVonDauTu);
                paramater1s.Add("@TenLoaiCongTrinh", tenLoaiCongTrinh);
                paramater1s.Add("@LoaiSuatVonDauTu", loaiSuatVonDauTu);
                paramater1s.Add("@KieuSuatVonDauTu", 1);
                if (loaiSuatVonDauTu == 1)
                {
                    var suatVonDauTu = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("SVDT_SuatVonDauTuCongTrinh_GetPhamVi", paramater1s, null, null, CommandType.StoredProcedure);
                    //var grpPhamVi = suatVonDauTu.GroupBy(x => x.PhamVi).OrderBy(x=> x.Key).Select(x => x.Key).ToList();
                    return Json(new
                    {
                        //PhamVis = grpPhamVi,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var suatVonDauTu = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("SVDT_GXDTHBoPhanKetCau_GetPhamVi", paramater1s, null, null, CommandType.StoredProcedure);
                    //var grpPhamVi = suatVonDauTu.GroupBy(x => x.PhamVi).Select(x => x.Key).ToList();
                    return Json(new
                    {
                        //PhamVis = grpPhamVi,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }
        public async Task<ActionResult> SearchSuatVonDauTu(int? idSuatVonDauTu, int loaiSuatVonDauTu, string tenLoaiCongTrinh = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tenLoaiCongTrinh = string.IsNullOrEmpty(tenLoaiCongTrinh) ? null : tenLoaiCongTrinh;
                int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdSuatVonDauTu", idSuatVonDauTu);
                paramaters.Add("@TenLoaiCongTrinh", tenLoaiCongTrinh);
                paramaters.Add("@LoaiSuatVonDauTu", loaiSuatVonDauTu);
                paramaters.Add("@KieuSuatVonDauTu", 1);
                //paramaters.Add("@PhamVi", phamvi);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                
                if (excel)
                {
                    //var path = ExportExcelCongViec(listCongViecs.ToList());
                    var path = "";
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (loaiSuatVonDauTu == 1)
                    {
                        var suatVonDauTu = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("SVDT_SuatVonDauTuCongTrinh_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                        var listSuatVonDauTus = suatVonDauTu.ToList();
                        int? totalRow = listSuatVonDauTus.FirstOrDefault()?.TotalRow;
                        return Json(new
                        {
                            Items = listSuatVonDauTus,
                            TotalRow = totalRow ?? 0,
                            PageIndex = pageIndex,
                            pageSize = pageSize
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        var suatVonDauTu = await conn.QueryAsync<Svdt_GXDTHBoPhanKetCauViewModel>("SVDT_GXDTHBoPhanKetCau_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                        var listSuatVonDauTus = suatVonDauTu.ToList();
                        int? totalRow = listSuatVonDauTus.FirstOrDefault()?.TotalRow;
                        return Json(new
                        {
                            Items = listSuatVonDauTus,
                            TotalRow = totalRow ?? 0,
                            PageIndex = pageIndex,
                            pageSize = pageSize
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

            }
        }

        public async Task<ActionResult> GetChuongMuc(int idChuongMuc, int loai, int? idCongViec = null, bool excel = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@Id", idChuongMuc);
                var listDinhMucs = await conn.QueryAsync<ChuongMucSuatVonDauTuViewModel>("dg_dmChuongMucSuatVonDauTu_GetTree", paramaters,
                    null, null, CommandType.StoredProcedure);


                var paramater1s = new DynamicParameters();
                paramater1s.Add("@Id", idCongViec);
                Svdt_SuatVonDauTuCongTrinhViewModel sv = new Svdt_SuatVonDauTuCongTrinhViewModel();
                Svdt_SuatVonDauTuBPKCCongTrinhViewModel bpkc = new Svdt_SuatVonDauTuBPKCCongTrinhViewModel();
                if (loai == 1)
                {
                    var detail = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("SVDT_SuatVonDauTuCongTrinh_GetById", paramater1s,
                 null, null, CommandType.StoredProcedure);
                    sv = detail.ToList()[0];
                }
                else
                {
                    var detail = await conn.QueryAsync<Svdt_SuatVonDauTuBPKCCongTrinhViewModel>("SVDT_SuatVonDauTuBPKCCongTrinh_GetById", paramater1s,
                  null, null, CommandType.StoredProcedure);
                    bpkc = detail.ToList()[0];
                }
                

                if (excel)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList(),
                        SV = sv,
                        BPKC = bpkc
                    }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        private string ExportExcelCongViec(List<DonGiaCongViecViewModel> listCongViecs)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/donggiacongviec.xlsx");
            var documentName = $"donggiacongviec-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];
                        // Data Acces, load order header data.

                        int rowIndex = 4;
                        int count = 1;
                        foreach (var chiTiet in listCongViecs)
                        {

                            sheet.Cells[rowIndex, 1].Value = count.ToString();
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DG_VatLieu;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.DG_NhanCong;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.DG_MayThiCong;
                            rowIndex++;
                            count++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:D" + rowIndex])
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