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
    [Authorize]
    public class ThamKhaoQuanLyHopDongController : ControllerWeb
    {
        private readonly IAppUserRepository _appUserRepository;

        public ThamKhaoQuanLyHopDongController(IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }
        // GET: ThamKhaoQuanLyHopDong
        [Route("quan-ly-hop-dong.html")]
        [Audit]
        public async Task<ActionResult> Index()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                    if (userLogged.IsHopDong)
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            await conn.OpenAsync();
                        }
                        var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                        var traCuuDonGia = new TraCuuDonGiaViewModel()
                        {
                            DcDmTinhs = listTinhThanh.ToList()
                        };
                        return View(traCuuDonGia);
                    }
                    else
                    {
                        return Redirect("~/");
                    }
                }
                else
                {
                    return Redirect("~/");
                }

            }
        }

        public async Task<ActionResult> TimKiemHopDong(string tinh, string chuDauTu, string tenDuAn, int pageIndex = 1)
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsHopDong)
                {
                    using (var conn = new SqlConnection(ConnectStringWeb))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            await conn.OpenAsync();
                        }

                        tinh = string.IsNullOrEmpty(tinh) ? null : tinh;
                        chuDauTu = string.IsNullOrEmpty(chuDauTu) ? null : chuDauTu;
                        tenDuAn = string.IsNullOrEmpty(tenDuAn) ? null : tenDuAn;
                        int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@Tinh", tinh);
                        paramaters.Add("@ChuDauTu", chuDauTu);
                        paramaters.Add("@TenDuAn", tenDuAn);
                        paramaters.Add("@KieuHopDong", 2);
                        paramaters.Add("@pageIndex", pageIndex);
                        paramaters.Add("@pageSize", pageSize);
                        var listCongTrinhs = await conn.QueryAsync<Portal_DXHopDongXayDungViewModel>("dx_HopDongDuAn_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                        int? totalRow = listCongTrinhs.FirstOrDefault()?.TotalRow;
                        if (!Request.IsAuthenticated)
                        {
                            foreach (var item in listCongTrinhs)
                            {
                                item.TapTin = "false";
                            }
                        }
                        var checkTai = false;
                        if (idUser != null)
                        {
                            checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                        }
                        return Json(new
                        {
                            Items = listCongTrinhs.ToList(),
                            TotalRow = totalRow ?? 0,
                            PageIndex = pageIndex,
                            pageSize = pageSize,
                            IsDownload = checkTai
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
            }
        }

        [Route("tc/quan-ly-hop-dong.html")]
        public async Task<ActionResult> HopDongChiTiet(int? congTrinh)
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsHopDong)
                {
                    using (var conn = new SqlConnection(ConnectStringWeb))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            await conn.OpenAsync();
                        }
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDCongTrinh", congTrinh);
                        var congtrinhViewModel = await conn.QuerySingleOrDefaultAsync<Portal_DXHopDongXayDungViewModel>("dx_HopDong_GetById", paramaters,
                            null, null, CommandType.StoredProcedure);

                        return View(congtrinhViewModel);
                    }
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
            }
        }

        public async Task<ActionResult> SearchHopDongChiTiet(int? idCongTrinh, string goiThau = null, bool excel = false, int pageIndex = 1)
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsHopDong)
                {
                    using (var conn = new SqlConnection(ConnectStringWeb))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            await conn.OpenAsync();
                        }

                        goiThau = string.IsNullOrEmpty(goiThau) ? null : goiThau;
                        int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDDuAn", idCongTrinh);
                        paramaters.Add("@TenDuAn", "");
                        paramaters.Add("@TenGoiThau", goiThau);
                        paramaters.Add("@pageIndex", pageIndex);
                        paramaters.Add("@pageSize", pageSize);
                       IEnumerable<Portal_DXHopDongGoiThauViewModel> hopDongs = null;
                        try
                        {
                            hopDongs = await conn.QueryAsync<Portal_DXHopDongGoiThauViewModel>("dx_HopDongGoiThau_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                        }
                        catch (Exception ex)
                        {
                            string aaaa = ex.ToString();
                        }
                        if (excel)
                            {
                                //var path = ExportExcelCongViec(listCongViecs.ToList());
                                var path = "";
                                return Json(path, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                var listHopDongs = hopDongs.ToList();
                                int? totalRow = listHopDongs.FirstOrDefault()?.TotalRow;
                                return Json(new
                                {
                                    Items = listHopDongs,
                                    TotalRow = totalRow ?? 0,
                                    PageIndex = pageIndex,
                                    pageSize = pageSize
                                }, JsonRequestBehavior.AllowGet);
                            }
                        
                    }
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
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
                paramaters.Add("@ID", id);
                Portal_DXHopDongDuAnViewModel bangGia = new Portal_DXHopDongDuAnViewModel();
                try
                {
                    bangGia = await conn.QuerySingleOrDefaultAsync<WebAPI.Models.DeXuat.Portal_DXHopDongDuAnViewModel>("dx_HopDongDuAn_GetById", paramaters,
                        null, null, CommandType.StoredProcedure);
                }
                catch (Exception ex)
                {
                    string aaaa = ex.ToString();
                }

                var paramaterFiles = new DynamicParameters();
                    paramaterFiles.Add("@IDHopDongXayDung", bangGia.IDDeXuat);
                    var taptins = await conn.QueryAsync<Data.Models.Portal_DXHopDongXayDungTapTins>("dx_HopDong_TapTin", paramaterFiles,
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
    }
}