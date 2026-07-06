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
    [System.Web.Mvc.RoutePrefix("de-xuat-don-gia")]

    public class DeXuatDonGiaController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXDonGiaRepository _DXDonGiaRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXDonGiaTapTinRepository _portal_DXDonGiaTapTinRepository;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;

        public ThongBaoController _thongBaoController;

        public DeXuatDonGiaController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            IPortal_DXDonGiaRepository DXDonGiaRepository,
            ThongBaoController thongBaoController,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
             IFileMauDeXuatRepository fileMauDeXuatRepository,
             IPortal_DXDonGiaTapTinRepository portal_DXDonGiaTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXDonGiaRepository = DXDonGiaRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXDonGiaTapTinRepository = portal_DXDonGiaTapTinRepository;
        }
        [System.Web.Mvc.Route("don-gia.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListDonGia = _DXDonGiaRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "DG").TenTapTin;
            var donGia = id.HasValue
                ? _DXDonGiaRepository.GetSingleById(id.Value)
                : new Data.Models.Portal_DXDonGia()
                {
                    Ten = string.Empty,
                    DuongDanFile = string.Empty,
                    NgayBanHanh = DateTime.Now,
                    SoBanHanh = string.Empty
                };
            return View(donGia);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [System.Web.Mvc.HttpPost]
        [System.Web.Mvc.Route("don-gia.html")]
        public ActionResult Index(Portal_DXDonGiaViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Data.Models.Portal_DXDonGia();
            dg.UpdateDeXuatDonGia(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            _DXDonGiaRepository.Add(dg);
            _DXDonGiaRepository.SaveChange();

            var files = Request.Files;

            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatDonGia/";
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

                    Portal_DXDonGiaTapTins fdx = new Portal_DXDonGiaTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDDonGia = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXDonGiaTapTinRepository.Add(fdx);
                    _portal_DXDonGiaTapTinRepository.SaveChange();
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

            _DXDonGiaRepository.Update(dg);
            _DXDonGiaRepository.SaveChange();

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất đơn giá",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Đơn giá mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/dg";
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatDonGia");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatDonGia");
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
                        //get the first worksheet in the workbook
                        string sErrFisrt = "";
                        ExcelWorksheet worksheet1 = package.Workbook.Worksheets["DG1"];
                        if(worksheet1 == null)
                            return Json(new { error = 1, result = "Không tìm thấy Sheet 'DG1' trong tập tin dữ liệu." });
                        ExcelWorksheet worksheet2 = package.Workbook.Worksheets["DG2"];
                        if (worksheet2 == null)
                            return Json(new { error = 1, result = "Không tìm thấy Sheet 'DG2' trong tập tin dữ liệu." });

                        int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                        int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                        List<string> cvLienQuan = new List<string>();
                        
                        
                        List<string> maCM = new List<string>();
                        List<string> maCMCha = new List<string>();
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
                                    sErrFisrt += "Dòng: " + row.ToString() + " Mã Chương mục đã tồn tại;<br />";
                                }
                            }
                            else
                            {
                                sErrFisrt += "Dòng: " + row.ToString() + " Mã Chương mục không được để trống;<br />";
                            }

                            string col2 = worksheet1.Cells[row, 2].Value?.ToString().Trim();
                            if (col2 == null && col2 == "")
                            {
                                sErrFisrt += "Dòng: " + row.ToString() + " Tên Chương mục không được để trống;<br />";
                            }

                            string col6 = worksheet1.Cells[row, 6].Value?.ToString().Trim();
                            if(col6 != null && col6 != "")
                            {
                                if (!maCMCha.Contains(col6.Trim()))
                                {
                                    maCMCha.Add(col6.Trim());
                                }
                            }
                        }
                        foreach(string mc in maCMCha)
                        {
                            if(!maCM.Contains(mc))
                                sErrFisrt += "Mã chương mục cha: " + mc + " không tồn tại;<br />";
                        }
                        if (sErrFisrt != "") sErrFisrt = "<b>Sheet 2</b><br />" + sErrFisrt;
                        //get the second worksheet in the workbook
                        
                        int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
                        int rowCount2 = worksheet2.Dimension.End.Row;     //get row count
                        int check = 0;
                        for (int row = 6; row <= rowCount2; row++)
                        {
                            string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim();// mã cha
                            string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim();// mã hiệu
                            string col2_1 = worksheet2.Cells[row, 3].Value?.ToString().Trim();// mã định mức
                            string col2_2 = worksheet2.Cells[row, 4].Value?.ToString().Trim();// mã vữa
                            string col3 = worksheet2.Cells[row, 5].Value?.ToString().Trim();// công tác
                            string col4 = worksheet2.Cells[row, 6].Value?.ToString().Trim();// đơn vị
                            string col5 = worksheet2.Cells[row, 7].Value?.ToString().Trim();// vật liệu
                            string col6 = worksheet2.Cells[row, 8].Value?.ToString().Trim();// nhân công
                            string col7 = worksheet2.Cells[row, 9].Value?.ToString().Trim();// máy thi công
                            if (col1 == null && col2 == null && col3 == null && col4 == null && col5 == null && col6 == null && col7 == null)
                            {
                                check++;
                                if (check == 1)
                                {
                                    sErrFisrt += "<b>Sheet 3</b><br />";
                                }
                                sErrFisrt += "Dòng cần xóa: " + row.ToString() + ";<br />";
                            }
                        }

                        List<string> cvDM = new List<string>();
                        List<string> maChaTrongCongViec = new List<string>();

                        if (sErrFisrt == "")
                        {
                            for (int row = 6; row <= rowCount2; row++)
                            {
                                string err = "";
                                string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim();// mã cha
                                string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim();// mã hiệu
                                string col2_1 = worksheet2.Cells[row, 3].Value?.ToString().Trim();// mã định mức
                                string col2_2 = worksheet2.Cells[row, 4].Value?.ToString().Trim();// mã vữa
                                string col3 = worksheet2.Cells[row, 5].Value?.ToString().Trim();// công tác
                                string col4 = worksheet2.Cells[row, 6].Value?.ToString().Trim();// đơn vị
                                string col5 = worksheet2.Cells[row, 7].Value?.ToString().Trim();// vật liệu
                                string col6 = worksheet2.Cells[row, 8].Value?.ToString().Trim();// nhân công
                                string col7 = worksheet2.Cells[row, 9].Value?.ToString().Trim();// máy thi công

                                if (col1 == null && col1 == "")
                                {
                                    err += "Mã chương mục không được để trống, ";
                                }
                                else
                                {
                                    if(!maCM.Contains(col1))
                                        err += "Mã chương mục không tồn tại, ";
                                }
                                if (col2 == null || col2 == "")
                                {
                                    err += "Mã hiệu công tác không được để trống, ";
                                }
                                else
                                {
                                    if (!cvDM.Contains(col2))
                                    {
                                        cvDM.Add(col2);
                                    }
                                    else
                                    {
                                        err += "Mã hiệu công tác bị trùng lặp, ";
                                    }
                                }
                                if (col3 == "" || col3 == null)
                                {
                                    err += "Không có Tên công tác, ";
                                }
                                if (col4 == "" || col4 == null)
                                {
                                    err += "Không có Đơn vị tính, ";
                                }
                                if (col5 != "" || col5 != null)
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col5, out f);
                                    if (!success)
                                        err += "Khối lượng vật liệu Không đúng định dạng số, ";
                                }
                                if (col6 != "" || col6 != null)
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col6, out f);
                                    if (!success)
                                        err += "Khối lượng nhân công Không đúng định dạng số, ";
                                }
                                if (col7 != "" || col7 != null)
                                {
                                    float f = 0;
                                    bool success = float.TryParse(col7, out f);
                                    if (!success)
                                        err += "Khối lượng máy thi công Không đúng định dạng số, ";
                                }

                                if (err != "")
                                {
                                    err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                }

                                sErr += err;
                            }
                            if(sErr != "") sErr = "<b>Sheet 3</b><br />" + sErr;
                        }
                        else
                        {
                            sErr = sErrFisrt;
                        }
                    }
                    if (sErr == "")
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
                        return Json(new { error = 1, result = sErr });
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
        public ActionResult DownloadTemplate(string ten)
        {
            string path = "/UploadedFiles/FileMauDeXuat/";
            path = Path.Combine(path, ten);
            return Json(path, JsonRequestBehavior.AllowGet);
        }
    }
}

