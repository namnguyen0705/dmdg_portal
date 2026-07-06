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
using Data.Models.BangGia;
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
    public class ThamKhaoBangGiaVatLieuController : ControllerWeb
    {
        private readonly IAppUserRepository _appUserRepository;

        public ThamKhaoBangGiaVatLieuController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }

        // GET: ThamKhaoBangGiaVatLieu
        [Route("tc/bang-gia-vat-lieu.html")]
        public async Task<ActionResult> Index(int? bangGia = null, int? nam = null, int? tinh = null)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);                

                var paramaters = new DynamicParameters();
                paramaters.Add("@IdBangGia", bangGia);
                try
                {
                    var bangGiaViewModel = await conn.QuerySingleOrDefaultAsync<Portal_DXGiaVatLieuViewModel>("dx_GiaVatLieu_GetById", paramaters, null, null, CommandType.StoredProcedure);
                    var traCuuBangGia = new TraCuuBangGiaThamKhaoViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        BangGia = bangGiaViewModel,
                        IdBangGia = bangGia,
                        IdTinh = tinh,
                        Nam = nam
                    };
                    return View(traCuuBangGia);
                }
                catch(Exception ex)
                {
                    return View();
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
                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                var listLoaiBangGias = await conn.QueryAsync<Bg_DmLoaiBangGia>("bg_dmLoaiBangGia_GetAll", null, null, null, CommandType.StoredProcedure);
                using (var connWeb = new SqlConnection(ConnectStringWeb))
                {
                    if(connWeb.State == ConnectionState.Closed)
                    {
                        await connWeb.OpenAsync();
                    }
                    var donvis = await connWeb.QueryAsync<ListCoQuan>("dx_GiaVatLieu_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                    var res = donvis.Select(c => c.TenCoQuanBanHanh).ToList();
                    var joinStr = string.Join(", ", res);


                    var getFilter = await connWeb.QueryAsync<TraCuuFilterViewModel>("dxBGVatLieu_GetFilter", null, null, null, CommandType.StoredProcedure);
                    var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                    {
                        IDTinh = x.Key.IDTinh,
                        Ten = x.Key.TenTinh
                    });
                    var nams = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);

                    //var nams = await connWeb.QueryAsync<int>("dx_GiaVatLieu_GetNam", null, null, null, CommandType.StoredProcedure);

                    var traCuuBangGia = new TraCuuBangGiaThamKhaoViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        Lst = Url.Encode(joinStr),
                        Nams = nams.ToList()
                    };
                    return View(traCuuBangGia);
                }
            }
        }

        public async Task<ActionResult> TimKiemBangGia(int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idLoaiBangGia = null, string donViDeXuat = null, string soVanBan = null, string tenBangGia = null, string tuNgay = null, string denNgay = null, int pageIndex = 1)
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
                tenBangGia = string.IsNullOrEmpty(tenBangGia) ? null : tenBangGia;
                donViDeXuat = string.IsNullOrEmpty(donViDeXuat) ? null : donViDeXuat;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenBangGia", tenBangGia);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@DonViDeXuat", donViDeXuat);
                var listBangGias = await conn.QueryAsync<Portal_DXGiaVatLieuViewModel>("dx_GiaVatLieu_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listBangGias.FirstOrDefault()?.TotalRow;
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listBangGias)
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
                    Items = listBangGias.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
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

        public async Task<ActionResult> SearchBangGiaVatLieu(string tenVatLieu = null, int? idBangGia = null, int? idTinh = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                tenVatLieu = string.IsNullOrEmpty(tenVatLieu) ? null : tenVatLieu;
                int pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@TenVatLieu", tenVatLieu);
                paramaters.Add("@IdBangGia", idBangGia);
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                try
                {
                    var listCongViecs = await conn.QueryAsync<Portal_DXCongViecVatLieuViewModel>("dx_GiaVatLieu_GetFilter", paramaters, null, null, CommandType.StoredProcedure);
                    //if (excel)
                    //{
                    //    //var path = ExportExcelCongViec(listCongViecs.ToList());
                    //    return Json(path, JsonRequestBehavior.AllowGet);
                    //}
                    //else
                    //{
                    var dmDmCongViecViewModels = listCongViecs.ToList();
                    int? totalRow = dmDmCongViecViewModels.FirstOrDefault()?.TotalRow;
                    return Json(new
                    {
                        Items = dmDmCongViecViewModels,
                        TotalRow = totalRow ?? 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize
                    }, JsonRequestBehavior.AllowGet);
                    //}
                }
                catch(Exception ex)
                {
                    return Json(new
                    {
                        Items = new List<Portal_DXCongViecVatLieuViewModel>(),
                        TotalRow = 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        private string ExportExcelCongViec(List<KetQuaBangGiaVLViewModel> listBangGiaChiTiet)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/GiaVatLieu.xlsx");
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
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];
                        // Data Acces, load order header data.

                        int rowIndex = 4;
                        int count = 1;
                        foreach (var chiTiet in listBangGiaChiTiet)
                        {

                            sheet.Cells[rowIndex, 1].Value = count.ToString();
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 3].Value = null;
                            sheet.Cells[rowIndex, 4].Value = null;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.Huyen;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.TenNhom;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 8].Value = null;
                            sheet.Cells[rowIndex, 9].Value = null;
                            sheet.Cells[rowIndex, 10].Value = chiTiet.DieuKienThuongMai;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 12].Value = chiTiet.Gia;

                            rowIndex++;
                            count++;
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

        public async Task<ActionResult> GetDetail(int id)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdBangGia", id);
                var bangGia = await conn.QuerySingleOrDefaultAsync<Portal_DXGiaVatLieuViewModel>("dx_GiaVatLieu_GetByIdWeb", paramaters,
                    null, null, CommandType.StoredProcedure);
                

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IdBangGia", id);
                var taptins = await conn.QueryAsync<Portal_DXGiaVatLieuTapTins>("dx_GiaVatLieu_TapTin", paramaterFiles,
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