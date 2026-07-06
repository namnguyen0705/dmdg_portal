using Common;
using Dapper;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class ThamKhaoDinhMucChiPhiController : ControllerWeb
    {
        [System.Web.Mvc.Route("tc/tra-cuu-dinh-muc-chi-phi.html")]
        public async Task<ActionResult> Index(int? idDinhMuc, int? idTinh, int? idNhomDinhMuc, int? nam, int? idQuyThang)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDinhMuc", idDinhMuc);
                var dinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetById",
                    paramaters, null, null, CommandType.StoredProcedure);
                var listNhomDinhMucs = await conn.QueryAsync<Dm_dmNhomDinhMucViewModel>("dm_dmNhomDinhMuc_GetAll", null, null, null, CommandType.StoredProcedure);
                var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    //DmDinhMucs = listDinhMucs.ToList(),
                    DmDmNhomDinhMucs = listNhomDinhMucs.ToList(),
                    DmDinhMuc = dinhMuc,
                    IdDinhMuc = idDinhMuc,
                    IdNhomDinhMuc = idNhomDinhMuc,
                    IdQuyThang = idQuyThang,
                    IdTinh = idTinh

                };
                return View(traCuuDinhMuc);
            }
        }

        [System.Web.Mvc.Route("tra-cuu-dinh-muc-chi-phi.html")]
        [Audit]
        public async Task<ActionResult> IndexDinhMuc()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                using (var connWeb = new SqlConnection(ConnectStringWeb))
                {
                    if (connWeb.State == ConnectionState.Closed)
                    {
                        connWeb.Open();
                    }

                    var donvis = await connWeb.QueryAsync<ListCoQuan>("dx_DinhMuc_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                    var res = donvis.Select(c => c.TenCoQuanBanHanh).ToList();
                    var joinStr = string.Join(", ", res);

                    var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                    var listNhomDinhMucs = await conn.QueryAsync<Dm_dmNhomDinhMucViewModel>("dm_dmNhomDinhMuc_GetAll", null, null, null, CommandType.StoredProcedure);
                    var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        DmDmNhomDinhMucs = listNhomDinhMucs.ToList(),
                        Lst = Url.Encode(joinStr)
                    };
                    return View(traCuuDinhMuc);
                }
                    
            }
        }

        public async Task<ActionResult> TimKiemDinhMuc(string soVanBan, string donViDeXuat, string tenDinhMuc, int? idNhomDinhMuc, int? idTinh = null, int? nam = null, int? idQuyThang = null, string tuNgay = null, string denNgay = null, int pageIndex = 1)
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
                tenDinhMuc = string.IsNullOrEmpty(tenDinhMuc) ? null : tenDinhMuc;
                donViDeXuat = string.IsNullOrEmpty(donViDeXuat) ? null : donViDeXuat;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenDinhMuc", tenDinhMuc);
                paramaters.Add("@IdNhomDinhMuc", idNhomDinhMuc);
                paramaters.Add("@KieuDinhMuc", 2);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@DonViDeXuat", donViDeXuat);
                var listDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetByFilter", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listDinhMucs.FirstOrDefault()?.TotalRow;
                return Json(new
                {
                    Items = listDinhMucs.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> SearchDinhMuc(string maCongViec = null, string tenCongViec = null, int? idDinhMuc = null, bool excel = false, int pageIndex = 1, bool isNext = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                maCongViec = string.IsNullOrEmpty(maCongViec) ? null : maCongViec;
                tenCongViec = string.IsNullOrEmpty(tenCongViec) ? null : tenCongViec;
                int pageSize = 1;
                if (!isNext)
                {
                    pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                }

                var paramaters = new DynamicParameters();
                paramaters.Add("@MaCongViec", maCongViec);
                paramaters.Add("@TenCongViec", tenCongViec);
                paramaters.Add("@IdDinhMuc", idDinhMuc);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                var listCongViecs = await conn.QueryAsync<Dm_dmCongViecViewModel>("dm_CongViecDinhMucGetFilter", paramaters, null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var path = ExportExcelCongViec(listCongViecs.ToList());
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

        private string ExportExcelCongViec(List<Dm_dmCongViecViewModel> listCongViecs)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/danhsachcongviec.xlsx");
            var documentName = $"danhsachcongviec-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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

        public async Task<ActionResult> GetDinhMuc(int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idNhomDinhMuc = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                string tuNgay = null;
                string denNgay = null;
                if (idQuyThang < 20)
                {
                    string thang = "00" + idQuyThang;
                    thang = thang.Substring(thang.Length - 3, 2);
                    tuNgay = "01/" + thang + "/" + nam;
                    denNgay = DateTime.DaysInMonth(nam.GetValueOrDefault(), idQuyThang.GetValueOrDefault()) +
                              "/" + thang + "/" + nam;
                }
                else if (idQuyThang > 20)
                {
                    string thangDau = "00" + ((idQuyThang - 1) * 3 + 1);
                    thangDau = thangDau.Substring(thangDau.Length - 3, 2);
                    tuNgay = "01/" + thangDau + "/" + nam;
                    string thangCuoi = "00" + (idQuyThang.GetValueOrDefault() * 3);
                    thangCuoi = thangCuoi.Substring(thangCuoi.Length - 3, 2);
                    denNgay = DateTime.DaysInMonth(nam.GetValueOrDefault(), idQuyThang.GetValueOrDefault() * 3) + "/" +
                              thangCuoi + "/" + nam;
                }

                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@IdNhomDinhMuc", idNhomDinhMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetByTinhThanh", paramaters,
                    null, null, CommandType.StoredProcedure);
                return Json(listDinhMucs, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> GetChuongMucByCongViec(int idChuongMuc, int idCongViec, bool excel = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDinhMuc", idChuongMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dm_ChuongMucDinhMucGetTree", paramaters,
                    null, null, CommandType.StoredProcedure);

                var paramaterHaoPhis = new DynamicParameters();
                paramaterHaoPhis.Add("@IdCongViecDinhMuc", idCongViec);
                var listHaoPhis = await conn.QueryAsync<HaoPhiViewModel>("HaoPhiCongViecDinhMucGetByCongViec", paramaterHaoPhis,
                    null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var path = ExportExcelHaoPhi(listDinhMucs.ToList(), listHaoPhis.ToList());
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList(),
                        HaoPhis = listHaoPhis.ToList()
                    }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        private string ExportExcelHaoPhi(List<Dm_ChuongMucDinhMucViewModel> listChuongMucs, List<HaoPhiViewModel> listHaoPhis)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/congviecdinhmuc.xlsx");
            var documentName = $"congviecdinhmuc-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        sheet.Cells[4, 2].Value = listChuongMucs.FirstOrDefault()?.Ma;
                        sheet.Cells[4, 3].Value = listChuongMucs.FirstOrDefault()?.Ten;
                        int rowIndex = 5;
                        int count = 1;
                        foreach (var chiTiet in listHaoPhis)
                        {

                            sheet.Cells[rowIndex, 4].Value = chiTiet.MaHieu;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TenHaoPhi;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.KhoiLuong;
                            if (!chiTiet.Nhom)
                            {
                                sheet.Cells[rowIndex, 1].Value = count.ToString();
                                count++;
                            }
                            else
                            {
                                sheet.Row(rowIndex).Style.Font.Bold = true;
                            }
                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:G" + rowIndex])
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