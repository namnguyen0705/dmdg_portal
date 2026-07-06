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
    [RoutePrefix("de-xuat-suat-von-dau-tu")]
    public class DeXuatSuatVonDauTuController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXSuatVonDauTuRepository _DXSuatVonDauTuRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXSuatVonDauTuTapTinRepository _portal_DXSuatVonDauTuTapTinRepository;
        public ThongBaoController _thongBaoController;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DeXuatSuatVonDauTuController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            ThongBaoController thongBaoController,
            IPortal_DXSuatVonDauTuRepository DXSuatVonDauTuRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
            IFileMauDeXuatRepository fileMauDeXuatRepository,
            IPortal_DXSuatVonDauTuTapTinRepository portal_DXSuatVonDauTuTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXSuatVonDauTuRepository = DXSuatVonDauTuRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXSuatVonDauTuTapTinRepository = portal_DXSuatVonDauTuTapTinRepository;
        }
        [System.Web.Mvc.Route("suat-von-dau-tu.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListGia = _DXSuatVonDauTuRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "SVDT").TenTapTin;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var dinhMuc = id.HasValue
                ? _DXSuatVonDauTuRepository.GetSingleById(id.Value)
                : new Portal_DXSuatVonDauTu()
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
        [System.Web.Mvc.Route("suat-von-dau-tu.html")]
        public ActionResult Index(Portal_DXSuatVonDauTuViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Portal_DXSuatVonDauTu();
            dg.UpdateDeXuatSuatVonDauTu(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            _DXSuatVonDauTuRepository.Add(dg);
            _DXSuatVonDauTuRepository.SaveChange();

            var files = Request.Files;


            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatSuatVonDauTu/";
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

                    Portal_DXSuatVonDauTuTapTins fdx = new Portal_DXSuatVonDauTuTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDSuatVonDauTu = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXSuatVonDauTuTapTinRepository.Add(fdx);
                    _portal_DXSuatVonDauTuTapTinRepository.SaveChange();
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

            _DXSuatVonDauTuRepository.Update(dg);
            _DXSuatVonDauTuRepository.SaveChange();

            

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất giá nhân công",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Suất vốn đầu tư mới";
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatSuatVonDauTu");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatSuatVonDauTu");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var pathSave = Path.Combine(path, $"{DateTime.Now:yyyyMMddhhmmsss}_" + Path.GetFileName(postedFileEx.FileName));
                postedFileEx.SaveAs(pathSave);
                dinhMucModel.DuongDanFileEx = pathSave;
            }
        }

        //[System.Web.Mvc.Route("UploadFile")]
        //[System.Web.Mvc.HttpPost]
        //public ActionResult UploadFiles1()
        //{
        //    if (Request.Files.Count > 0)
        //    {
        //        try
        //        {
        //            HttpFileCollectionBase files = Request.Files;
        //            string filePath = string.Empty;
                    
        //            string result = string.Empty;
                    
        //            string sErr = "";
        //            HttpPostedFileBase file = files[0];

        //            using (ExcelPackage package = new ExcelPackage(file.InputStream))
        //            {
        //                //get the first worksheet in the workbook
        //                ExcelWorksheet worksheet1 = package.Workbook.Worksheets[0];
        //                int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
        //                int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                       
        //                string sErrFisrt = ""; 
        //                for (int row = 4; row <= rowCount1; row++)
        //                {
        //                    bool chk = false;
        //                    for (int col = worksheet1.Dimension.Start.Column; col <= colCount1; col++)
        //                    {
        //                        var cellValue = worksheet1.Cells[row, col].Value;
        //                        if (cellValue != null)
        //                        {
        //                            chk = true;
        //                            break;
        //                        }
        //                    }
        //                    if (chk)
        //                    {
        //                        string err = "";
        //                        string col7 = worksheet1.Cells[row, 7].Value?.ToString().Trim();
        //                        string col8 = worksheet1.Cells[row, 8].Value?.ToString().Trim();
        //                        string col9 = worksheet1.Cells[row, 9].Value?.ToString().Trim();
        //                        string col10 = worksheet1.Cells[row, 10].Value?.ToString().Trim();
        //                        string col11 = worksheet1.Cells[row, 11].Value?.ToString().Trim();
        //                        string col12 = worksheet1.Cells[row, 12].Value?.ToString().Trim();
        //                        string col13 = worksheet1.Cells[row, 13].Value?.ToString().Trim();

        //                        if (col7 == null || col7 == "")
        //                        {
        //                            err += "Loại công trình không được để trống, ";
        //                        }
        //                        if (col8 == null || col8 == "")
        //                        {
        //                            err += "Nhóm công trình không được để trống, "; 
        //                        }
        //                        if (col9 == null || col9 == "")
        //                        {
        //                            err += "Công trình không được để trống, ";
        //                        }
        //                        if (col10 == null || col10 == "")
        //                        {
        //                            err += "Đơn vị không được để trống, ";
        //                        }
        //                        if (col11 == null || col11 == "")
        //                        {
        //                            err += "Suất vốn đầu tư không được để trống, ";
        //                        }
        //                        else
        //                        {
        //                            float f = 0;
        //                            bool success = float.TryParse(col11, out f);
        //                            if (!success)
        //                                err += "Suất vốn đầu tư không đúng định dạng số";
        //                        }
        //                        if (col12 == null || col12 == "")
        //                        {
        //                            err += "Chi phí xây dựng/Lắp đặt không được để trống, ";
        //                        }
        //                        else
        //                        {
        //                            float f = 0;
        //                            bool success = float.TryParse(col12, out f);
        //                            if (!success)
        //                                err += "Chi phí xây dựng/Lắp đặt không đúng định dạng số";
        //                        }
        //                        if (col13 == null || col13 == "")
        //                        {
        //                            err += "Chi phí thiết bị không được để trống, ";
        //                        }
        //                        else
        //                        {
        //                            float f = 0;
        //                            bool success = float.TryParse(col13, out f);
        //                            if (!success)
        //                                err += "Chi phí thiết bị không đúng định dạng số";
        //                        }
        //                        if (err != "")
        //                        {
        //                            err = "Dòng: " + row.ToString() + ": " + err + "<br />";
        //                        }
        //                        sErrFisrt += err;
        //                    }
        //                }
        //                if (sErrFisrt != "") sErrFisrt = "<b>Sheet 1</b><br />" + sErrFisrt;

        //                string sErrSecond = "";
        //                ExcelWorksheet worksheet2 = package.Workbook.Worksheets[1];
        //                int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
        //                int rowCount2 = worksheet2.Dimension.End.Row;     //get row count
        //                for (int row = 4; row <= rowCount2; row++)
        //                {
        //                    bool chk = false;
        //                    for (int col = worksheet2.Dimension.Start.Column; col <= colCount1; col++)
        //                    {
        //                        var cellValue = worksheet2.Cells[row, col].Value;
        //                        if (cellValue != null)
        //                        {
        //                            chk = true;
        //                            break;
        //                        }
        //                    }
        //                    if (chk)
        //                    {
        //                        string err = "";
        //                        string col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim();
        //                        string col8 = worksheet2.Cells[row, 8].Value?.ToString().Trim();
        //                        string col9 = worksheet2.Cells[row, 9].Value?.ToString().Trim();
        //                        string col10 = worksheet2.Cells[row, 10].Value?.ToString().Trim();
        //                        string col11 = worksheet2.Cells[row, 11].Value?.ToString().Trim();
        //                        string col12 = worksheet2.Cells[row, 12].Value?.ToString().Trim();

        //                        if (col7 == null || col7 == "")
        //                        {
        //                            err += "Loại công trình không được để trống, ";
        //                        }
        //                        if (col8 == null || col8 == "")
        //                        {
        //                            err += "Nhóm công trình không được để trống, ";
        //                        }
        //                        if (col9 == null || col9 == "")
        //                        {
        //                            err += "Công trình không được để trống, ";
        //                        }
        //                        if (col10 == null || col10 == "")
        //                        {
        //                            err += "Bộ phận kết cấu không được để trống, ";
        //                        }
        //                        if (col11 == null || col11 == "")
        //                        {
        //                            err += "Đơn vị không được để trống, ";
        //                        }
                                
        //                        if (col12 == null || col12 == "")
        //                        {
        //                            err += "Giá bộ phận kết cấu không được để trống, ";
        //                        }
        //                        else
        //                        {
        //                            float f = 0;
        //                            bool success = float.TryParse(col12, out f);
        //                            if (!success)
        //                                err += "Giá bộ phận kết cấu không đúng định dạng số";
        //                        }
        //                        if (err != "")
        //                        {
        //                            err = "Dòng: " + row.ToString() + ": " + err + "<br />";
        //                        }
        //                        sErrSecond += err;
        //                    }
        //                }
        //                if (sErrSecond != "") sErrSecond = "<b>Sheet 2</b><br />" + sErrSecond;

        //                sErr = sErrFisrt + sErrSecond;

        //                if (sErr == "")
        //                {
        //                    //fileDeXuat.TenFile = file.FileName;
        //                    //fileDeXuat.DuongDanFile = patchUpload + fname;
        //                    //fileDeXuat.IsExcel = StringUtil.IsExcelFile(fname);
        //                    //_portal_FileDeXuatRepository.Add(fileDeXuat);
        //                    //_portal_FileDeXuatRepository.SaveChange();
        //                    //result += fileDeXuat.Id;
        //                    return Json(new { error = 0, result = result });
        //                }
        //                else
        //                {
        //                    return Json(new { error = 1, result = sErr });
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            return Json(new { error = 1, result = ex.Message });
        //        }
        //    }
        //    else
        //    {
        //        return Json(new { error = 1, result = "Không có tập tin dữ liệu" });
        //    }
        //}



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
                        //thong tin chung

                        // loại công trình
                        ExcelWorksheet worksheet1 = package.Workbook.Worksheets["GC"];
                        int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                        int rowCount1 = worksheet1.Dimension.End.Row;     //get row count

                        string sErrFisrt = "";
                        List<string> allMaHieu_Sheet1 = new List<string>();
                        List<string> allMaCha_Sheet1 = new List<string>();
                        for (int row = 5; row <= rowCount1; row++)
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
                                string err = "";
                                string col1 = worksheet1.Cells[row, 1].Value?.ToString().Trim();// chương mục mã hiệu
                                string col2 = worksheet1.Cells[row, 2].Value?.ToString().Trim();// loại công trình
                                string col3 = worksheet1.Cells[row, 3].Value?.ToString().Trim();// nội dung
                                string col4 = worksheet1.Cells[row, 4].Value?.ToString().Trim();// ghi chú
                                string col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim();// mã cấp trên

                                if (!allMaCha_Sheet1.Contains(col5))
                                {
                                    allMaCha_Sheet1.Add(col5);
                                }

                                if (!allMaHieu_Sheet1.Contains(col1))
                                {
                                    allMaHieu_Sheet1.Add(col1);
                                }
                                else
                                {
                                    err += "Mã hiệu: " + col1 + " bị trùng, ";
                                }

                                if (col1 == null || col1 == "")
                                {
                                    err += "Mã hiệu không được để trống, ";
                                }
                                if (col2 == null || col2 == "")
                                {
                                    err += "Loại công trình không được để trống, ";
                                }
                                //if (col3 == null || col3 == "")
                                //{
                                //    err += "Nội dung không được để trống, ";
                                //}
                                if (err != "")
                                {
                                    err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                }
                                sErrFisrt += err;
                            }
                        }

                        var checkParentNotExisted = allMaCha_Sheet1.Where(x => x != null && allMaHieu_Sheet1.Contains(x) == false).ToList();
                        if (checkParentNotExisted.Count > 0)
                        {
                            foreach (var item in checkParentNotExisted)
                            {
                                sErrFisrt += "Mã cấp trên " + item + " không tồn tại";
                            }
                        }

                        if (sErrFisrt != "") sErrFisrt = "<b>Sheet GC</b><br />" + sErrFisrt;

                        string sErrSecond = "";
                        ExcelWorksheet worksheet2 = package.Workbook.Worksheets["SV"];
                        int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
                        int rowCount2 = worksheet2.Dimension.End.Row;     //get row count
                        for (int row = 5; row <= rowCount2; row++)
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
                                string err = "";
                                string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim();
                                string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim();
                                string col3 = worksheet2.Cells[row, 3].Value?.ToString().Trim();
                                string col4 = worksheet2.Cells[row, 4].Value?.ToString().Trim();
                                string col5 = worksheet2.Cells[row, 5].Value?.ToString().Trim();
                                string col6 = worksheet2.Cells[row, 6].Value?.ToString().Trim();
                                string col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim();

                                if (col1 == null || col1 == "")
                                {
                                    err += "Mã cấp trên không được để trống, ";
                                }
                                else
                                {
                                    if (!allMaHieu_Sheet1.Contains(col1))
                                    {
                                        err += "Mã cấp trên không tồn tại, ";
                                    }
                                }
                                if (col3 == null || col3 == "")
                                {
                                    err += "Công trình không được để trống, ";
                                }
                                if (col4 == null || col4 == "")
                                {
                                    err += "Đơn vị không được để trống, ";
                                }
                                if (col5 == null || col5 == "")
                                {
                                    err += "Suất vốn đầu tư không được để trống, ";
                                }
                                else
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col5, out f);
                                    if (!success)
                                        err += "Suất vốn đầu tư không đúng định dạng số";
                                }
                                if (col6 == null || col6 == "")
                                {
                                    //err += "Chi phí xây dựng không được để trống, ";
                                }
                                else
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col6, out f);
                                    if (!success)
                                        err += "Chi phí xây dựng/Lắp đặt không đúng định dạng số";
                                }
                                if (col7 == null || col7 == "")
                                {
                                    //err += "Chi phí thiết bị không được để trống, ";
                                }
                                else
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col7, out f);
                                    if (!success)
                                        err += "Chi phí thiết bị không đúng định dạng số";
                                }

                                if (err != "")
                                {
                                    err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                }
                                sErrSecond += err;
                            }
                        }
                        if (sErrSecond != "") sErrSecond = "<b>Sheet SV</b><br />" + sErrSecond;

                        string sErrThird = "";
                        ExcelWorksheet worksheet3 = package.Workbook.Worksheets["BPKC"];
                        int colCount3 = worksheet3.Dimension.End.Column;  //get Column Count
                        int rowCount3 = worksheet3.Dimension.End.Row;     //get row count
                        for (int row = 5; row <= rowCount3; row++)
                        {
                            bool chk = false;
                            for (int col = worksheet3.Dimension.Start.Column; col <= colCount1; col++)
                            {
                                var cellValue = worksheet3.Cells[row, col].Value;
                                if (cellValue != null)
                                {
                                    chk = true;
                                    break;
                                }
                            }
                            if (chk)
                            {
                                string err = "";
                                string col1 = worksheet3.Cells[row, 1].Value?.ToString().Trim();
                                string col2 = worksheet3.Cells[row, 2].Value?.ToString().Trim();
                                string col3 = worksheet3.Cells[row, 3].Value?.ToString().Trim();
                                string col4 = worksheet3.Cells[row, 4].Value?.ToString().Trim();
                                string col5 = worksheet3.Cells[row, 5].Value?.ToString().Trim();

                                if (col1 == null || col1 == "")
                                {
                                    err += "Mã cấp trên không được để trống, ";
                                }
                                else
                                {
                                    if (!allMaHieu_Sheet1.Contains(col1))
                                    {
                                        err += "Mã cấp trên không tồn tại, ";
                                    }
                                }
                                if (col3 == null || col3 == "")
                                {
                                    err += "Bộ phận kết cấu không được để trống, ";
                                }
                                if (col4 == null || col4 == "")
                                {
                                    err += "Đơn vị không được để trống, ";
                                }

                                if (col5 == null || col5 == "")
                                {
                                    err += "Giá bộ phận kết cấu không được để trống, ";
                                }
                                else
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col5, out f);
                                    if (!success)
                                        err += "Giá bộ phận kết cấu không đúng định dạng số";
                                }

                                if (err != "")
                                {
                                    err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                }
                                sErrThird += err;
                            }
                        }
                        if (sErrThird != "") sErrThird = "<b>Sheet BPKC</b><br />" + sErrThird;

                        sErr = sErrFisrt + sErrSecond + sErrThird;

                        if (sErr == "")
                        {
                            return Json(new { error = 0, result = result });
                        }
                        else
                        {
                            return Json(new { error = 1, result = sErr });
                        }

                    }
                }
                catch (Exception ex)
                {
                    //return Json(new { error = 1, result = ex.Message });
                    return Json(new { error = 1, result = "Tập tin dữ liệu không đúng định dạng" });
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
}