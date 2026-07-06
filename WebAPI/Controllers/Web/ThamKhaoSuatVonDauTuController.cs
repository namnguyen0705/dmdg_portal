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
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.DeXuat;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class ThamKhaoSuatVonDauTuController : ControllerWeb
    {
        private readonly IAppUserRepository _appUserRepository;

        public ThamKhaoSuatVonDauTuController(IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }
        // GET: ThamKhaoSuatVonDauTu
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
                using (var connWeb = new SqlConnection(ConnectStringWeb))
                {
                    if (connWeb.State == ConnectionState.Closed)
                    {
                        await connWeb.OpenAsync();
                    }
                    var donvis = await connWeb.QueryAsync<ListCoQuan>("dx_SuatVonDauTu_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                    var res = donvis.Select(c => c.TenCoQuanBanHanh).ToList();
                    var joinStr = string.Join(", ", res);
                    //var nams = await connWeb.QueryAsync<int>("dx_SuatVonDauTu_GetNam", null, null, null, CommandType.StoredProcedure);
                    var getFilter = await connWeb.QueryAsync<TraCuuFilterViewModel>("dxSuatVonDauTu_GetFilter", null, null, null, CommandType.StoredProcedure);
                    var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                    {
                        IDTinh = x.Key.IDTinh,
                        Ten = x.Key.TenTinh
                    });
                    var nams = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);
                    var traCuuDonGia = new TraCuuDonGiaViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        Lst = Url.Encode(joinStr),
                        Nams = nams.ToList()
                    };
                    return View(traCuuDonGia);
                }
            }
        }

        public async Task<ActionResult> TimKiemSuatVonDauTu(string soVanBan, string tenSuatVonDauTu, string donViBanHanh, string donViDeXuat, int? nam = null, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenSuatVonDauTu = string.IsNullOrEmpty(tenSuatVonDauTu) ? null : tenSuatVonDauTu;
                donViBanHanh = string.IsNullOrEmpty(donViBanHanh) ? null : donViBanHanh;
                donViDeXuat = string.IsNullOrEmpty(donViDeXuat) ? null : donViDeXuat;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@TuNgay", null);
                paramaters.Add("@DenNgay", null);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenSuatVonDauTu", tenSuatVonDauTu);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@DonViDeXuat", donViDeXuat);
                var listSuatVonDauTus = await conn.QueryAsync<Portal_DXSuatVonDauTuViewModel>("dx_SuatVonDauTu_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listSuatVonDauTus.FirstOrDefault()?.TotalRow;
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listSuatVonDauTus)
                    {
                        item.TapTin = "false";
                    }
                }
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
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdSuatVonDauTu", suatVonDauTu);
                var suatVonDauTuViewModel = await conn.QuerySingleOrDefaultAsync<Portal_DXSuatVonDauTuViewModel>("dx_SuatVonDauTu_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);

                return View(suatVonDauTuViewModel);
            }
        }

        public async Task<ActionResult> GetPhamVi(int? idSuatVonDauTu, int loaiSuatVonDauTu)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramater1s = new DynamicParameters();
                paramater1s.Add("@IdSuatVonDauTu", idSuatVonDauTu);
                if (loaiSuatVonDauTu == 1)
                {
                    var suatVonDauTu = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("dx_SuatVonDauTuXayDung_GetPhamVi", paramater1s, null, null, CommandType.StoredProcedure);
                    return Json(new
                    {
                        //PhamVis = grpPhamVi,
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var suatVonDauTu = await conn.QueryAsync<Svdt_SuatVonDauTuCongTrinhViewModel>("dx_SuatVonDauTuBoPhan_GetPhamVi", paramater1s, null, null, CommandType.StoredProcedure);
                    return Json(new
                    {
                        //PhamVis = grpPhamVi,
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }


        public async Task<ActionResult> SearchSuatVonDauTu(int? idSuatVonDauTu, int loaiSuatVonDauTu, string tenLoaiCongTrinh = null, string phamvi = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tenLoaiCongTrinh = string.IsNullOrEmpty(tenLoaiCongTrinh) ? null : tenLoaiCongTrinh;
                phamvi = string.IsNullOrEmpty(phamvi) ? null : phamvi;
                int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdSuatVonDauTu", idSuatVonDauTu);
                paramaters.Add("@TenLoaiCongTrinh", tenLoaiCongTrinh);
                paramaters.Add("@LoaiSuatVonDauTu", loaiSuatVonDauTu);
                paramaters.Add("@KieuSuatVonDauTu", 1);
                paramaters.Add("@PhamVi", phamvi);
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
                        var suatVonDauTu = await conn.QueryAsync<Portal_DXSVDTXayDungViewModel>("dx_SuatVonDauTuXayDung_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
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
                        var suatVonDauTu = await conn.QueryAsync<Portal_DXSVDTBoPhanViewModel>("dx_SuatVonDauTuBoPhan_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                        var listSuatVonDauTus = suatVonDauTu.ToList();
                        var grpPhamVi = listSuatVonDauTus.GroupBy(x => x.PhamVi).Select(x => x.Key).ToList();
                        int? totalRow = listSuatVonDauTus.FirstOrDefault()?.TotalRow;
                        return Json(new
                        {
                            Items = listSuatVonDauTus,
                            TotalRow = totalRow ?? 0,
                            PageIndex = pageIndex,
                            PhamVis = grpPhamVi,
                            pageSize = pageSize
                        }, JsonRequestBehavior.AllowGet);
                    }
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


        public async Task<ActionResult> GetDetail(int id)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdSuatVonDauTu", id);
                var svdts = await conn.QuerySingleOrDefaultAsync<Portal_DXSuatVonDauTuViewModel>("dx_SuatVonDauTu_GetByIdWeb", paramaters,
                    null, null, CommandType.StoredProcedure);


                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IdSuatVonDauTu", id);
                var taptins = await conn.QueryAsync<Svdt_SuatVonDauTuTapTin>("dx_SuatVonDauTu_TapTin", paramaterFiles,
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
                return Json(new { svdt = svdts, taptin = taptins, auth = Auth, isdownload = checkTai }, JsonRequestBehavior.AllowGet);


            }
        }
    }
}