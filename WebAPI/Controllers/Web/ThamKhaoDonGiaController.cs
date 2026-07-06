using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Common;
using Dapper;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Controllers.Api.DeXuat;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.DeXuat;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class ThamKhaoDonGiaController : ControllerWeb
    {
        private readonly IAppUserRepository _appUserRepository;
        public ThamKhaoDonGiaController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }

        // GET: ThamKhaoDonGia
        [Route("tra-cuu-don-gia.html")]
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
                
                var listLoaiDonGiaViewModels = await conn.QueryAsync<Dg_dmLoaiDonGiaViewModel>("dg_dmLoaiDonGiaGetAll", null, null, null, CommandType.StoredProcedure);
                using (var connWeb = new SqlConnection(ConnectStringWeb))
                {
                    if(connWeb.State == ConnectionState.Closed)
                    {
                        connWeb.Open();
                    }
                    var getFilter = await connWeb.QueryAsync<TraCuuFilterViewModel>("dxDonGia_GetFilter", null, null, null, CommandType.StoredProcedure);
                    var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                    {
                        IDTinh = x.Key.IDTinh,
                        Ten = x.Key.TenTinh
                    });
                    var nams = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);

                    var donvis = await connWeb.QueryAsync<ListCoQuan>("dx_DonGia_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                    //var nams = await connWeb.QueryAsync<int>("dx_DonGia_GetNam", null, null, null, CommandType.StoredProcedure);
                    var res = donvis.Select(c => c.TenCoQuanBanHanh).ToList();
                    var joinStr = string.Join(", ", res);
                    var traCuuDonGia = new PortalTraCuu_DonGiaViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        Lst = Url.Encode(joinStr),
                        Nams = nams.ToList()
                    };
                    return View(traCuuDonGia);
                }
            }
        }

        public async Task<ActionResult> TimKiemDonGia(string soVanBan, string donViDeXuat, string tenDonGia, int? idLoaiDonGia, int? idTinh = null, int? nam = null, int? idQuyThang = null, string tuNgay = null, string denNgay = null, int? idDonVi = null,
             int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tuNgay = string.IsNullOrEmpty(tuNgay) ? null : tuNgay;
                denNgay = string.IsNullOrEmpty(denNgay) ? null : denNgay;
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenDonGia = string.IsNullOrEmpty(tenDonGia) ? null : tenDonGia;
                donViDeXuat = string.IsNullOrEmpty(donViDeXuat) ? null : donViDeXuat;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdCoQuanBanHanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenDonGia", tenDonGia);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@DonViDeXuat", donViDeXuat);
                try
                {
                    var listDonGias = await conn.QueryAsync<Portal_DXDonGiaViewModel>("dx_DonGia_GetFilter", paramaters, null, null, CommandType.StoredProcedure);
                    int? totalRow = listDonGias.FirstOrDefault()?.TotalRow;
                    if (!Request.IsAuthenticated)
                    {
                        foreach (var item in listDonGias)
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
                        Items = listDonGias.ToList(),
                        TotalRow = totalRow ?? 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize,
                        IsDownload = checkTai
                    }, JsonRequestBehavior.AllowGet);
                }catch(Exception ex)
                {
                    return Json(new
                    {
                        Error = ex.ToString()
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [Route("tc/tra-cuu-don-gia.html")]
        public async Task<ActionResult> TraCuuCongViec(int? idDonGia, int? idTinh, int? nam)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDonGia", idDonGia);
                var donGia = await conn.QuerySingleOrDefaultAsync<Portal_DXDonGiaViewModel>("dx_DonGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);
                var traCuuDonGia = new PortalTraCuu_DonGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DonGia = donGia,
                    IdDonGia = idDonGia,
                    IdTinh = idTinh

                };
                return View(traCuuDonGia);
            }
        }

        public async Task<ActionResult> SearchDonGiaCongViec(string maCongViec = null, string tenCongViec = null, int? idDonGia = null, bool excel = false, int pageIndex = 1, bool isNext = false)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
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
                paramaters.Add("@IdDonGia", idDonGia);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                var listCongViecs = await conn.QueryAsync<Portal_DXCVDonGiaViewModel>("dx_DonGia_CongViec_Filter", paramaters, null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var path = ExportExcelCongViec(listCongViecs.ToList());
                    //var path = "";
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

        public async Task<ActionResult> GetChuongMucDonGia(int idChuongMuc, int? idCongViec = null, bool excel = false)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDonGia", idChuongMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dx_DonGia_ChuongMucDonGia_GetTree", paramaters,
                    null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList(),
                    }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        private string ExportExcelCongViec(List<Portal_DXCVDonGiaViewModel> listCongViecs)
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
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonVi;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.VatLieu;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.NhanCong;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.MayThiCong;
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
                paramaters.Add("@IdDonGia", id);
                var donGia = await conn.QuerySingleOrDefaultAsync<Portal_DXDonGiaViewModel>("dx_DonGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IDDonGia", id);
                var taptins = await conn.QueryAsync<Portal_DXDonGiaTapTins>("dx_DonGia_TapTin", paramaterFiles,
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
                return Json(new { dongia = donGia, taptin = taptins, auth = Auth, isdownload = checkTai }, JsonRequestBehavior.AllowGet);

            }
        }
    }
}