using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Common;
using Dapper;
using Data.Enum;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuat;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Controllers.Api;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DeXuat;

namespace WebAPI.Controllers.Web
{
    [Authorize]
    [RoutePrefix("de-xuat-chi-so-gia")]
    public class DeXuatChiSoGiaController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXChiSoGiaRepository _DXChiSoGiaRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXChiSoGiaTapTinRepository _portal_DXChiSoGiaTapTinRepository;
        public ThongBaoController _thongBaoController;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DeXuatChiSoGiaController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
             ThongBaoController thongBaoController,
            IPortal_DXChiSoGiaRepository DXChiSoGiaRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
            IFileMauDeXuatRepository fileMauDeXuatRepository,
            IPortal_DXChiSoGiaTapTinRepository portal_DXChiSoGiaTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXChiSoGiaRepository = DXChiSoGiaRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXChiSoGiaTapTinRepository = portal_DXChiSoGiaTapTinRepository;
        }
        [System.Web.Mvc.Route("chi-so-gia.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListGia = _DXChiSoGiaRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "CSG").TenTapTin;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var dinhMuc = id.HasValue
                ? _DXChiSoGiaRepository.GetSingleById(id.Value)
                : new Portal_DXChiSoGia()
                {
                    Ten = string.Empty,
                    DuongDanFile = string.Empty,
                    NgayBanHanh = DateTime.Now,
                    SoBanHanh = string.Empty
                };
            return View(dinhMuc);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [System.Web.Mvc.HttpPost]
        [System.Web.Mvc.Route("chi-so-gia.html")]
        public ActionResult Index(Portal_DXChiSoGiaViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Portal_DXChiSoGia();
            dg.UpdateDeXuatChiSoGia(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            _DXChiSoGiaRepository.Add(dg);
            _DXChiSoGiaRepository.SaveChange();

            var files = Request.Files;

            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatChiSoGia/";
            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
            {
                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
            }

            for (int i = 0; i < files.Count; i++)
            {
                HttpPostedFileBase file = files[i];
                if (Request.Files.GetKey(i) == "FileImportEx")
                {
                    var fileEx = model.FileImportEx[i];
                    string fileName = Path.GetFileName(fileEx.FileName);
                    fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                    string path = Path.Combine(Server.MapPath(patchUpload), fileName);
                    fileEx.SaveAs(path);

                    Portal_DXChiSoGiaTapTins fdx = new Portal_DXChiSoGiaTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDChiSoGia = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXChiSoGiaTapTinRepository.Add(fdx);
                    _portal_DXChiSoGiaTapTinRepository.SaveChange();
                }
                if (Request.Files.GetKey(i) == "FileImport")
                {
                    var fileImp = model.FileImport;
                    string fileNameImp = Path.GetFileName(fileImp.FileName);
                    string pathImp = Path.Combine(Server.MapPath(patchUpload), fileNameImp);
                    fileImp.SaveAs(pathImp);
                    dg.DuongDanFile = patchUpload + fileNameImp;
                }
            }

            _DXChiSoGiaRepository.Update(dg);
            _DXChiSoGiaRepository.SaveChange();


            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất giá nhân công",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Chỉ số giá mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/svdt";
            newData.Status = 1;
            newData.CreatedDate = DateTime.Now;
            newData.CreatedBy = null;
            _thongBaoController.ThemThongBao(newData);

            return Json(dg.Id);
        }

        private void SaveFile(Portal_DinhMuc dinhMucModel)
        {
            var postedFile = dinhMucModel.FileImport;
            if (postedFile != null)
            {
                string path = Server.MapPath("~/UploadedFiles/DeXuatChiSoGia");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var pathSave = Path.Combine(path, $"{DateTime.Now:yyyyMMddhhmmsss}_" + Path.GetFileName(postedFile.FileName));
                postedFile.SaveAs(pathSave);
                dinhMucModel.DuongDanFile = pathSave;
            }

            var postedFileEx = dinhMucModel.FileImportEx;
            if (postedFileEx != null)
            {
                string path = Server.MapPath("~/UploadedFiles/DeXuatChiSoGia");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var pathSave = Path.Combine(path, $"{DateTime.Now:yyyyMMddhhmmsss}_" + Path.GetFileName(postedFileEx.FileName));
                postedFileEx.SaveAs(pathSave);
                dinhMucModel.DuongDanFileEx = pathSave;
            }
        }

        [System.Web.Mvc.Route("UploadFile")]
        [System.Web.Mvc.HttpPost]
        public ActionResult UploadFiles()
        {
            if (Request.Files.Count > 0)
            {
                try
                {
                    HttpFileCollectionBase files = Request.Files;
                    string filePath = string.Empty;
                    string result = string.Empty;
                    
                    string sErr = "";
                    HttpPostedFileBase file = files[0];
                    string fileType = Path.GetExtension(file.FileName);
                    if (fileType != ".xlsx")
                    {
                        return Json(new { error = 1, result = "Tập tin dữ liệu không đúng định dạng" });
                    }

                    using (ExcelPackage package = new ExcelPackage(file.InputStream))
                    {
                        List<CSGCheckFile> fileCheck = new List<CSGCheckFile>();
                        //get the first worksheet in the workbook
                        
                        ExcelWorksheet worksheet0 = package.Workbook.Worksheets["Thông tin chung"];
                        if (worksheet0 == null)
                        {
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'Thông tin chung' trong tập tin dữ liệu." });
                        }
                        else
                        {
                            var szNamApDung = worksheet0.Cells[11, 3].Value;
                            var szNamGoc = worksheet0.Cells[12, 3].Value;
                            if(szNamApDung == null || szNamApDung == "")
                            {
                                return Json(new { error = 1, result = "Dữ liệu Năm áp dụng trong sheet 'Thông tin chung' không có hoặc không đúng dòng 11" });
                            }
                            else
                            {
                                int nNamApDung;
                                if(!int.TryParse(szNamApDung.ToString(), out nNamApDung)){
                                    return Json(new { error = 1, result = "Dữ liệu Năm áp dụng trong sheet 'Thông tin chung' không đúng định dạng hoặc không đúng dòng 11" });
                                }
                            }
                            if (szNamGoc == null || szNamGoc == "")
                            {
                                return Json(new { error = 1, result = "Dữ liệu Năm gốc trong sheet 'Thông tin chung' không có hoặc không đúng dòng 12" });
                            }
                            else
                            {
                                int nNamGoc;
                                if (!int.TryParse(szNamGoc.ToString(), out nNamGoc))
                                {
                                    return Json(new { error = 1, result = "Dữ liệu Năm gốc trong sheet 'Thông tin chung' không đúng định dạng hoặc không đúng dòng 12" });
                                }
                            }
                        }

                        ExcelWorksheet worksheet1 = package.Workbook.Worksheets["CSG"];
                        if(worksheet1 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'CSG' trong tập tin dữ liệu." });
                        ExcelWorksheet worksheet2 = package.Workbook.Worksheets["XD"];
                        if (worksheet2 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'XD' trong tập tin dữ liệu." });
                        ExcelWorksheet worksheet4 = package.Workbook.Worksheets["VLNCMTC"];
                        if (worksheet4 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'VLNCMTC' trong tập tin dữ liệu." });
                        ExcelWorksheet worksheet5 = package.Workbook.Worksheets["VLXD"];
                        if (worksheet5 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'VLXD' trong tập tin dữ liệu." });


                        int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                        int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                        string errDongTrang = "";
                        string errDongTrang1 = "";
                        string errDongTrang2 = "";
                        string errDongTrang4 = "";
                        string errDongTrang5 = "";
                        for (int row = 8; row <= rowCount1; row++)
                        {
                            bool chk = false;
                            for (int col = worksheet1.Dimension.Start.Column; col <= colCount1; col++)
                            {
                                var cellValue = worksheet1.Cells[row, col].Value;
                                if (cellValue != null)
                                {
                                    chk = true;
                                    break;
                                }
                            }
                            if (chk)
                            {
                                fileCheck.Add(new CSGCheckFile
                                {
                                    Sheet = "CSG",
                                    Row = row,
                                    KhuVuc = worksheet1.Cells[row, 2].Value?.ToString().Trim(),
                                    col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim(),
                                    col6 = worksheet1.Cells[row, 6].Value?.ToString().Trim(),
                                    col7 = worksheet1.Cells[row, 7].Value?.ToString().Trim(),
                                    col8 = worksheet1.Cells[row, 8].Value?.ToString().Trim(),
                                    col9 = worksheet1.Cells[row, 9].Value?.ToString().Trim(),
                                    col10 = worksheet1.Cells[row, 10].Value?.ToString().Trim(),
                                    col11 = worksheet1.Cells[row, 11].Value?.ToString().Trim(),
                                    col12 = worksheet1.Cells[row, 12].Value?.ToString().Trim(),
                                    col13 = worksheet1.Cells[row, 13].Value?.ToString().Trim(),
                                    col14 = worksheet1.Cells[row, 14].Value?.ToString().Trim()
                                });
                            }
                            else
                            {
                                errDongTrang1 += "Dòng " + row + " cần phải xóa. <br />";
                            }
                        }
                        if(errDongTrang1 != "")
                        {
                            errDongTrang1 = "<b>Sheet 1:</b> <br/>" + errDongTrang1;
                        }
                        //----------------------------------------------------------------------------------
                        
                        int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
                        int rowCount2 = worksheet2.Dimension.End.Row;     //get row count
                        for (int row = 8; row <= rowCount2; row++)
                        {
                            bool chk = false;
                            for (int col = worksheet2.Dimension.Start.Column; col <= colCount1; col++)
                            {
                                var cellValue = worksheet2.Cells[row, col].Value;
                                if (cellValue != null)
                                {
                                    chk = true;
                                    break;
                                }
                               
                            }
                            if (chk)
                            {
                                fileCheck.Add(new CSGCheckFile
                                {
                                    Sheet = "XD",
                                    Row = row,
                                    KhuVuc = worksheet2.Cells[row, 2].Value?.ToString().Trim(),
                                    col5 = worksheet2.Cells[row, 5].Value?.ToString().Trim(),
                                    col6 = worksheet2.Cells[row, 6].Value?.ToString().Trim(),
                                    col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim(),
                                    col8 = worksheet2.Cells[row, 8].Value?.ToString().Trim(),
                                    col9 = worksheet2.Cells[row, 9].Value?.ToString().Trim(),
                                    col10 = worksheet2.Cells[row, 10].Value?.ToString().Trim(),
                                    col11 = worksheet2.Cells[row, 11].Value?.ToString().Trim(),
                                    col12 = worksheet2.Cells[row, 12].Value?.ToString().Trim(),
                                    col13 = worksheet2.Cells[row, 13].Value?.ToString().Trim(),
                                    col14 = worksheet2.Cells[row, 14].Value?.ToString().Trim()
                                });
                            }
                            else
                            {
                                errDongTrang2 += "Dòng " + row + " cần phải xóa <br/>";
                            }
                        }
                        if (errDongTrang2 != "")
                        {
                            errDongTrang2 = "<b>Sheet 2:</b> <br/>" + errDongTrang2;
                        }
                        //----------------------------------------------------------------------------------

                        int colCount4 = worksheet4.Dimension.End.Column;  //get Column Count
                        int rowCount4 = worksheet4.Dimension.End.Row;     //get row count
                        for (int row = 9; row <= rowCount4; row++)
                        {
                            bool chk = false;
                            for (int col = worksheet4.Dimension.Start.Column; col <= colCount1; col++)
                            {
                                var cellValue = worksheet4.Cells[row, col].Value;
                                if (cellValue != null)
                                {
                                    chk = true;
                                    break;
                                }
                               
                            }
                            if (chk)
                            {
                                fileCheck.Add(new CSGCheckFile
                                {
                                    Sheet = "VLNCMTC",
                                    Row = row,
                                    KhuVuc = worksheet4.Cells[row, 2].Value?.ToString().Trim(),
                                    col5 = worksheet4.Cells[row, 5].Value?.ToString().Trim(),
                                    col6 = worksheet4.Cells[row, 6].Value?.ToString().Trim(),
                                    col7 = worksheet4.Cells[row, 7].Value?.ToString().Trim(),
                                    col8 = worksheet4.Cells[row, 8].Value?.ToString().Trim(),
                                    col9 = worksheet4.Cells[row, 9].Value?.ToString().Trim(),
                                    col10 = worksheet4.Cells[row, 10].Value?.ToString().Trim(),
                                    col11 = worksheet4.Cells[row, 11].Value?.ToString().Trim(),
                                    col12 = worksheet4.Cells[row, 12].Value?.ToString().Trim(),
                                    col13 = worksheet4.Cells[row, 13].Value?.ToString().Trim(),
                                    col14 = worksheet4.Cells[row, 14].Value?.ToString().Trim(),
                                    col15 = worksheet4.Cells[row, 15].Value?.ToString().Trim(),
                                    col16 = worksheet4.Cells[row, 16].Value?.ToString().Trim(),
                                    col17 = worksheet4.Cells[row, 17].Value?.ToString().Trim(),
                                    col18 = worksheet4.Cells[row, 18].Value?.ToString().Trim(),
                                    col19 = worksheet4.Cells[row, 19].Value?.ToString().Trim(),
                                    col20 = worksheet4.Cells[row, 20].Value?.ToString().Trim(),
                                    col21 = worksheet4.Cells[row, 21].Value?.ToString().Trim(),
                                    col22 = worksheet4.Cells[row, 22].Value?.ToString().Trim(),
                                    col23 = worksheet4.Cells[row, 23].Value?.ToString().Trim(),
                                    col24 = worksheet4.Cells[row, 24].Value?.ToString().Trim(),
                                    col25 = worksheet4.Cells[row, 25].Value?.ToString().Trim(),
                                    col26 = worksheet4.Cells[row, 26].Value?.ToString().Trim(),
                                    col27 = worksheet4.Cells[row, 27].Value?.ToString().Trim(),
                                    col28 = worksheet4.Cells[row, 28].Value?.ToString().Trim(),
                                    col29 = worksheet4.Cells[row, 29].Value?.ToString().Trim(),
                                    col30 = worksheet4.Cells[row, 30].Value?.ToString().Trim(),
                                    col31 = worksheet4.Cells[row, 31].Value?.ToString().Trim(),
                                    col32 = worksheet4.Cells[row, 32].Value?.ToString().Trim(),
                                    col33 = worksheet4.Cells[row, 33].Value?.ToString().Trim(),
                                    col34 = worksheet4.Cells[row, 34].Value?.ToString().Trim()
                                });
                            }
                            else
                            {
                                errDongTrang4 += "Dòng " + row + " cần phải xóa  <br/>";
                            }
                        }
                        if (errDongTrang4 != "")
                        {
                            errDongTrang4 = "<b>Sheet 4:</b> <br/>" + errDongTrang4;
                        }
                        //----------------------------------------------------------------------------------
                        int colCount5 = worksheet5.Dimension.End.Column;  //get Column Count
                        int rowCount5 = worksheet5.Dimension.End.Row;     //get row count
                        for (int row = 8; row <= rowCount5; row++)
                        {
                            bool chk = false;
                            for (int col = worksheet5.Dimension.Start.Column; col <= colCount1; col++)
                            {
                                var cellValue = worksheet4.Cells[row, col].Value;
                                if (cellValue != null)
                                {
                                    chk = true;
                                    break;
                                }
                                
                            }
                            if (chk)
                            {
                                fileCheck.Add(new CSGCheckFile
                                {
                                    Sheet = "VLXD",
                                    Row = row,
                                    KhuVuc = worksheet5.Cells[row, 2].Value?.ToString().Trim(),
                                    col4 = worksheet5.Cells[row, 4].Value?.ToString().Trim(),
                                    col5 = worksheet5.Cells[row, 5].Value?.ToString().Trim(),
                                    col6 = worksheet5.Cells[row, 6].Value?.ToString().Trim(),
                                    col7 = worksheet5.Cells[row, 7].Value?.ToString().Trim(),
                                    col8 = worksheet5.Cells[row, 8].Value?.ToString().Trim(),
                                    col9 = worksheet5.Cells[row, 9].Value?.ToString().Trim(),
                                    col10 = worksheet5.Cells[row, 10].Value?.ToString().Trim(),
                                    col11 = worksheet5.Cells[row, 11].Value?.ToString().Trim(),
                                    col12 = worksheet5.Cells[row, 12].Value?.ToString().Trim(),
                                    col13 = worksheet5.Cells[row, 13].Value?.ToString().Trim()
                                });
                            }
                            else
                            {
                                errDongTrang5 += "Dòng " + row + " cần phải xóa. <br/>";
                            }
                        }
                        if (errDongTrang5 != "")
                        {
                            errDongTrang5 = "<b>Sheet 5:</b> <br/>" + errDongTrang4;
                        }
                        errDongTrang = errDongTrang1 + errDongTrang2 + errDongTrang4 + errDongTrang5;
                        if (errDongTrang == "")
                        {

                            string err = "";
                            string checkSoHieu = "";
                            foreach (var item in fileCheck)
                            {
                                double csg;

                                if (item.Sheet == "VLXD")
                                {
                                    if (item.col4 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col4, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 4 sai định dạng Số;<br />";
                                        }
                                    }
                                }
                                if (item.col5 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col5, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 5 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col6 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col6, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 6 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col7 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col7, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 7 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col8 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col8, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 8 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col9 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col9, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 9 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col10 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col10, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 10 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col11 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col11, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai cột 11 định dạng Số;<br />";
                                    }
                                }
                                if (item.col12 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col12, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 12 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.col13 != null)
                                {
                                    bool isCSG = Double.TryParse(item.col13, out csg);
                                    if (!isCSG)
                                    {
                                        err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 13 sai định dạng Số;<br />";
                                    }
                                }
                                if (item.Sheet != "VLXD")
                                {
                                    if (item.col14 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col14, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 14 sai định dạng Số;<br />";
                                        }
                                    }
                                }
                                if (item.Sheet == "VLNCMTC")
                                {
                                    if (item.col15 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col15, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 15 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col16 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col16, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 16 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col17 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col17, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 17 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col18 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col18, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 18 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col19 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col19, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 19 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col20 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col20, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 20 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col21 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col21, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 21 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col22 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col22, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 22 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col23 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col23, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 23 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col24 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col24, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 24 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col25 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col25, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 25 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col26 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col26, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 26 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col27 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col27, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 27 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col28 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col28, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 28 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col29 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col29, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 29 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col30 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col30, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 30 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col31 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col31, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 31 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col32 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col32, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 32 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col33 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col33, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 33 sai định dạng Số;<br />";
                                        }
                                    }
                                    if (item.col34 != null)
                                    {
                                        bool isCSG = Double.TryParse(item.col34, out csg);
                                        if (!isCSG)
                                        {
                                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " cột 34 sai định dạng Số;<br />";
                                        }
                                    }
                                }
                            }
                            if (err == "")
                            {
                                //fileDeXuat.TenFile = file.FileName;
                                //fileDeXuat.DuongDanFile = patchUpload + fname;
                                //fileDeXuat.IsExcel = StringUtil.IsExcelFile(fname);
                                //_portal_FileDeXuatRepository.Add(fileDeXuat);
                                //_portal_FileDeXuatRepository.SaveChange();
                                //result += fileDeXuat.Id;
                                return Json(new { error = 0, result = result });
                            }
                            else
                            {
                                return Json(new { error = 1, result = err });
                            }
                        }
                        else
                        {
                            return Json(new { error = 1, result = errDongTrang });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { error = 1, result = ex.Message });
                }
            }
            else
            {
                return Json(new { error = 1, result = "Không có tập tin dữ liệu" });
            }
        }


        [System.Web.Mvc.HttpGet]
        [System.Web.Mvc.Route("DownloadTemplate")]
        public ActionResult DownloadTemplate(int idLoai)
        {
            string path = "/Templates/DeXuat/";
            switch (idLoai)
            {
                case (int)EDeXuatDinhMuc.DinhMucVatLieu:
                    path = Path.Combine(path, "01 Phu luc thong tu ve CSDL_dinh muc su dung vat lieu_bang 1.xlsx");
                    break;
                case (int)EDeXuatDinhMuc.DinhMucMayThiCong:
                    path = Path.Combine(path, "03 Phu luc thong tu ve CSDL_dinh muc nang suat may va tbtc_bang 3.xlsx");
                    break;
                case (int)EDeXuatDinhMuc.DinhMucDuToan:
                    path = Path.Combine(path, "04 Phu luc thong tu ve CSDL_dinh muc du toan XDCT_bang 4,5.xlsx");
                    break;
                case (int)EDeXuatDinhMuc.DinhMucChiPhiQuanLy:
                    path = Path.Combine(path, "05 Phu luc thong tu ve CSDL_dinh muc chi phi QLDA va TVDTXD_bang 6,7.xlsx");
                    break;
                default:
                    path = Path.Combine(path, "06 Phu luc thong tu ve CSDL_dinh muc chi phi gian tiep_bang 8.xlsx");
                    break;
            }
            return Json(path, JsonRequestBehavior.AllowGet);
        }

    }

    public class CSGCheckFile
    {
        public string Sheet { get; set; }
        public int Row { get; set; }
        public string KhuVuc { get; set; }
        public string col4 { get; set; }
        public string col5 { get; set; }
        public string col6 { get; set; }
        public string col7 { get; set; }
        public string col8 { get; set; }
        public string col9 { get; set; }

        public string col10 { get; set; }
        public string col11 { get; set; }
        public string col12 { get; set; }
        public string col13 { get; set; }
        public string col14 { get; set; }

        public string col15 { get; set; }
        public string col16 { get; set; }
        public string col17 { get; set; }
        public string col18 { get; set; }
        public string col19 { get; set; }
        public string col20 { get; set; }
        public string col21 { get; set; }
        public string col22 { get; set; }
        public string col23 { get; set; }
        public string col24 { get; set; }
        public string col25 { get; set; }

        public string col26 { get; set; }
        public string col27 { get; set; }
        public string col28 { get; set; }
        public string col29 { get; set; }

        public string col30 { get; set; }
        public string col31 { get; set; }
        public string col32 { get; set; }
        public string col33 { get; set; }
        public string col34 { get; set; }
    }
}