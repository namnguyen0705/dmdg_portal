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
    [System.Web.Mvc.Authorize]
    [System.Web.Mvc.RoutePrefix("de-xuat-dinh-muc")]
    public class DeXuatDinhMucController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DinhMucRepository _dinhMucRepository;
        private readonly IPortal_LoaiDinhMucRepository _loaiDinhMucRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;

        private readonly IPortal_DXDinhMucRepository _portal_DXDinhMucRepository;
        private readonly IPortal_DXDinhMucTapTinRepository _portal_DXDinhMucTapTinRepository;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;

        public ThongBaoController _thongBaoController;
        public DeXuatDinhMucController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            ThongBaoController thongBaoController,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            IPortal_DinhMucRepository dinhMucRepository,
            IPortal_LoaiDinhMucRepository loaiDinhMucRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
             IFileMauDeXuatRepository fileMauDeXuatRepository,
             IPortal_DXDinhMucRepository portal_DXDinhMucRepository,
             IPortal_DXDinhMucTapTinRepository portal_DXDinhMucTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _dinhMucRepository = dinhMucRepository;
            _appUserWebRepository = appUserWebRepository;
            _loaiDinhMucRepository = loaiDinhMucRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXDinhMucRepository = portal_DXDinhMucRepository;
            _portal_DXDinhMucTapTinRepository = portal_DXDinhMucTapTinRepository;
        }
        // GET: DeXuatDinhMuc
        [System.Web.Mvc.Route("dinh-muc.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListLoaiDinhMuc = _loaiDinhMucRepository.GetAll().ToList();
            ViewBag.ListDinhMuc = _portal_DXDinhMucRepository.GetAll().ToList();
            var dicFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "DMXDCT").TenTapTin;
            //var urlFiles = _fileMauDeXuatRepository.GetMulti(x => x.Ma.Contains("DM")).ToList();
            //Dictionary<int, string> dicFile = new Dictionary<int, string>();
            //dicFile.Add(4, urlFiles.Where(x => x.Ma == "DMXDCT").FirstOrDefault().TenTapTin);
            //dicFile.Add(5, urlFiles.Where(x => x.Ma == "DMCP").FirstOrDefault().TenTapTin);
            ViewBag.dicFile = dicFile;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var dinhMuc = id.HasValue
                ? _portal_DXDinhMucRepository.GetSingleById(id.Value)
                : new Portal_DXDinhMuc()
                {
                    Ten = string.Empty,
                    DuongDanFile = string.Empty,
                    NgayBanHanh = DateTime.Now,
                    SoBanHanh = string.Empty
                };
            return View(dinhMuc);
        }

        [System.Web.Mvc.Route("chua-phan-quyen.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> ChuaPhanQuyen()
        {
            return View();
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [System.Web.Mvc.HttpPost]
        [System.Web.Mvc.Route("dinh-muc.html")]
        public ActionResult Index(Portal_DXDinhMucViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dm = new Data.Models.Portal_DXDinhMuc();
            dm.UpdatePortalDXDinhMuc(model);
            dm.CreatedDate = DateTime.Now;
            dm.CreatedBy = User.Identity.GetUserId();
            _portal_DXDinhMucRepository.Add(dm);
            _portal_DXDinhMucRepository.SaveChange();

            var files = Request.Files;
            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatDinhMuc/";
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

                    Portal_DXDinhMucTapTins fdx = new Portal_DXDinhMucTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDDinhMuc = dm.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXDinhMucTapTinRepository.Add(fdx);
                    _portal_DXDinhMucTapTinRepository.SaveChange();
                }
                if (Request.Files.GetKey(i) == "FileImport")
                {
                    var fileImp = model.FileImport;
                    string fileNameImp = Path.GetFileName(fileImp.FileName);
                    string pathImp = Path.Combine(Server.MapPath(patchUpload), fileNameImp);
                    fileImp.SaveAs(pathImp);
                    dm.DuongDanFile = patchUpload + fileNameImp;
                }
            }

            _portal_DXDinhMucRepository.Update(dm);
            _portal_DXDinhMucRepository.SaveChange();

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất định mức",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Định mức mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/dm";
            newData.Status = 1;
            newData.CreatedDate = DateTime.Now;
            newData.CreatedBy = null;
            _thongBaoController.ThemThongBao(newData);
            return Json(dm.Id);
        }

        private void SaveFile(Portal_DinhMuc dinhMucModel)
        {
            var postedFile = dinhMucModel.FileImport;
            if (postedFile != null)
            {
                string path = Server.MapPath("~/UploadedFiles/DeXuatDinhMuc");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatDinhMuc");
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
                    string fname = string.Empty;
                    string result = string.Empty;
                    var count = files.Count;
                    Portal_FileDeXuat fileDeXuat = new Portal_FileDeXuat();
                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                    patchUpload = patchUpload + "/DeXuatDinhMuc/";
                    if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                    {
                        Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                    }
                    string sErr = "";
                    //for (int i = 0; i < count; i++)
                    //{
                    HttpPostedFileBase file = files[0];
                    string fileType = Path.GetExtension(file.FileName);
                    if (fileType != ".xlsx")
                    {
                        return Json(new { error = 1, result = "Tập tin dữ liệu không đúng định dạng" });
                    }


                    if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                    {
                        string[] testfiles = file.FileName.Split(new char[] { '\\' });
                        fname = $"{DateTime.Now:yyyyMMddhhmmsss}_{testfiles[testfiles.Length - 1]}";
                    }
                    else
                    {
                        fname = $"{DateTime.Now:yyyyMMddhhmmsss}_{file.FileName}";
                    }
                    filePath = Path.Combine(Server.MapPath(patchUpload), fname);
                    file.SaveAs(filePath);


                    int nSoCongViec = 0;

                    FileInfo existingFile = new FileInfo(filePath);
                    using (ExcelPackage package = new ExcelPackage(existingFile))
                    {
                        //get the first worksheet in the workbook
                        ExcelWorksheet worksheet1 = package.Workbook.Worksheets["DM1"];
                        if (worksheet1 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'DM1' trong tập tin dữ liệu." });
                        ExcelWorksheet worksheet2 = package.Workbook.Worksheets["DM2"];
                        if (worksheet2 == null)
                            return Json(new { error = 1, result = "Không tìm thấy sheet 'DM2' trong tập tin dữ liệu." });

                        int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                        int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                        List<string> cvLienQuan = new List<string>();
                        List<string> cvDM = new List<string>();
                        List<string> maDMCha = new List<string>();
                        string sErrFisrt = "";
                        List<string> maCM = new List<string>();
                        for (int row = 6; row <= rowCount1; row++)
                        {
                            string col1 = worksheet1.Cells[row, 1].Value?.ToString().Trim();
                            if (col1 != null && col1 != "")
                            {
                                if (!maCM.Contains(col1.Trim()))
                                {
                                    maCM.Add(col1.Trim());
                                }
                                else
                                {
                                    sErrFisrt += "Dòng: " + row.ToString() + " Mã Chương mục đã tồn tại; \n";
                                }
                            }
                            else
                            {
                                sErrFisrt += "Dòng: " + row.ToString() + " Mã Chương mục không được để trống; \n";
                            }
                            cvLienQuan.Add(col1);

                            string col2 = worksheet1.Cells[row, 2].Value?.ToString().Trim();
                            if (col2 == null && col2 == "")
                            {
                                sErrFisrt += "Dòng: " + row.ToString() + " Tên không được để trống; \n";
                            }

                            string col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim();
                            if (col5 != null && col2 != "")
                            {
                                if (!maDMCha.Contains(col5))
                                    maDMCha.Add(col5);
                            }

                        }

                        foreach (var item in maDMCha.Where(x => x != null))
                        {
                            if (!cvLienQuan.Contains(item))
                            {
                                sErrFisrt += "Mã chương mục cấp trên " + item + " không tồn tại; \n";
                            }
                        }
                        //get the second worksheet in the workbook

                        int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
                        int rowCount2 = worksheet2.Dimension.End.Row;     //get row count

                        for (int row = 6; row <= rowCount2; row++)
                        {
                            string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim();// mã cấp trên
                            string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim();// mã hiệu
                            string col3 = worksheet2.Cells[row, 3].Value?.ToString().Trim();// tên công tác
                            string col4 = worksheet2.Cells[row, 4].Value?.ToString().Trim();// đơn vị tính
                            string col5 = worksheet2.Cells[row, 5].Value?.ToString().Trim();// thành phần hao phí
                            string col6 = worksheet2.Cells[row, 6].Value?.ToString().Trim();// đơn vị
                            string col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim();// khối lượng
                            if (col1 == null && col2 == null && col3 == null && col4 == null && col5 == null && col6 == null && col7 == null)
                            {
                                sErrFisrt += "Dòng: " + row.ToString() + ";\n";
                            }
                        }
                        if (sErrFisrt == "")
                        {
                            for (int row = 6; row <= rowCount2; row++)
                            {
                                string err = "";
                                string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim(); // MÃ Chương mục
                                string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim(); // Mã hiệu
                                string col3 = worksheet2.Cells[row, 3].Value?.ToString().Trim(); // Tên công tác
                                string col4 = worksheet2.Cells[row, 4].Value?.ToString().Trim(); // Đơn vị tính
                                string col5 = worksheet2.Cells[row, 5].Value?.ToString().Trim(); // thành phần hao phí
                                string col6 = worksheet2.Cells[row, 6].Value?.ToString().Trim(); // Đơn vị
                                string col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim(); // Khối lượng 
                                string col8 = worksheet2.Cells[row, 8].Value?.ToString().Trim(); // Ký hiệu
                                if (col3 != null && col3 != "" && col1 != null && col1 != "")
                                {
                                    nSoCongViec++;
                                    if (!cvDM.Contains(col2))
                                    {
                                        cvDM.Add(col1);
                                    }
                                    else
                                    {
                                        err += "Mã hiệu công tác bị trùng lặp";
                                    }
                                    if (col3 == "" || col3 == null)
                                    {
                                        err += "Không có Tên công tác";
                                    }
                                    if (col4 == "" || col4 == null)
                                    {
                                        err += "Không có Đơn vị tính";
                                    }

                                }
                                else
                                {
                                    if (col2 != null || col3 != null)
                                    {
                                        err += "Không có Mã hiệu công tác";
                                    }
                                    else
                                    {
                                        if (col5 == "" || col5 == null)
                                        {
                                            err += "Không có Thành phần hao phí";
                                        }
                                        if (col6 == "" || col6 == null)
                                        {
                                            err += "Không có Đơn vị hao phí";
                                        }
                                        if (col7 == "" || col7 == null)
                                        {
                                            err += "Không có Khối lượng hao phí";
                                        }
                                        else
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col7, out f);
                                            if (!success)
                                                err += "Khối lượng Không đúng định dạng số";
                                        }
                                        if (col8 == "" || col8 == null)
                                        {
                                            err += "Không có Ký hiệu";
                                        }
                                    }
                                }
                                if (err != "")
                                {
                                    err = "Dòng: " + row.ToString() + ": " + err + "\n";
                                }

                                sErr += err;
                            }

                            // so sanh 2 ma
                            var a1 = cvLienQuan.Where(x => !cvDM.Contains(x)).ToList();
                            var a2 = cvDM.Where(x => !cvLienQuan.Contains(x)).ToList();
                            //if (a1.Count() > 0)
                            //{
                            //    sErr += "<b>Các công việc liên quan không tồn tại</b>: " + String.Join(";<br />", a1);
                            //}
                            if (a2.Count() > 0)
                            {
                                sErr += "<br /><b>Công việc không có chương mục: </b>" + String.Join(";<br />", a2);
                            }
                            if (sErr == "")
                            {
                                fileDeXuat.TenFile = file.FileName;
                                fileDeXuat.DuongDanFile = patchUpload + fname;
                                fileDeXuat.IsExcel = StringUtil.IsExcelFile(fname);
                                _portal_FileDeXuatRepository.Add(fileDeXuat);
                                _portal_FileDeXuatRepository.SaveChange();
                                result += fileDeXuat.Id;

                                return Json(new { error = 0, result = result });
                            }
                            else
                            {
                                return Json(new { error = 1, result = sErr });
                            }
                        }
                        else
                        {

                            return Json(new { error = 1, result = "Cần phải xóa các dòng dữ liệu trống trước: " + sErrFisrt });
                        }
                    }
                    //}
                }
                catch (Exception ex)
                {
                    return Json(new { error = 1, result = "Tập tin dữ liệu không đúng định dạng" });
                }
            }
            else
            {
                return Json(new { error = 1, result = "Không có tập tin dữ liệu" });
            }
        }

        //[System.Web.Mvc.HttpGet]
        //[System.Web.Mvc.Route("DownloadTemplate")]
        //public ActionResult DownloadTemplate(int idLoai)
        //{

        //    string path = "/UploadedFiles/FileMauDeXuat/";
        //    switch (idLoai)
        //    {
        //        case 4:
        //            path = Path.Combine(path, "01 Phu luc thong tu ve CSDL_dinh muc su dung vat lieu_bang 1.xlsx");
        //            break;
        //        case 5:
        //            path = Path.Combine(path, "02 Phu luc thong tu ve CSDL_dinh muc nang suat lao dong_bang 2.xlsx");
        //            break;
        //        default:
        //            path = Path.Combine(path, "06 Phu luc thong tu ve CSDL_dinh muc chi phi gian tiep_bang 8.xlsx");
        //            break;
        //    }
        //    //return Json(File(path, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),JsonRequestBehavior.AllowGet);
        //    return Json(path, JsonRequestBehavior.AllowGet);
        //}

        [System.Web.Mvc.HttpGet]
        [System.Web.Mvc.Route("DownloadTemplate")]
        public ActionResult DownloadTemplate(string ten)
        {
            string path = "/UploadedFiles/FileMauDeXuat/";
            path = Path.Combine(path, ten);
            return Json(path, JsonRequestBehavior.AllowGet);
        }
    }
}