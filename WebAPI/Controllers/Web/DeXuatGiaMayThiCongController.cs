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
    [RoutePrefix("de-xuat-gia-may-thi-cong")]
    public class DeXuatGiaMayThiCongController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXGiaMayThiCongRepository _DXGiaMayThiCongRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXGiaMayThiCongTapTinRepository _portal_DXGiaMayThiCongTapTinRepository;
        public ThongBaoController _thongBaoController;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DeXuatGiaMayThiCongController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            IPortal_DXGiaMayThiCongRepository DXGiaMayThiCongRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
             IFileMauDeXuatRepository fileMauDeXuatRepository,
            IPortal_DXGiaMayThiCongTapTinRepository portal_DXGiaMayThiCongTapTinRepository
            )
        {
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXGiaMayThiCongRepository = DXGiaMayThiCongRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXGiaMayThiCongTapTinRepository = portal_DXGiaMayThiCongTapTinRepository;
        }
        [System.Web.Mvc.Route("gia-may-thi-cong.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListGia = _DXGiaMayThiCongRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "GMTC").TenTapTin;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var dinhMuc = id.HasValue
                ? _DXGiaMayThiCongRepository.GetSingleById(id.Value)
                : new Portal_DXGiaMayThiCong()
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
        [System.Web.Mvc.Route("gia-may-thi-cong.html")]
        public ActionResult Index(Portal_DXGiaMayThiCongViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Portal_DXGiaMayThiCong();
            dg.UpdateDeXuatGiaMayThiCong(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            dg.DuongDanFile = model.DuongDanFile;
            _DXGiaMayThiCongRepository.Add(dg);
            _DXGiaMayThiCongRepository.SaveChange();

            var files = Request.Files;
            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatGiaMayThiCong/";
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

                    Portal_DXGiaMayThiCongTapTins fdx = new Portal_DXGiaMayThiCongTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDBangGia = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXGiaMayThiCongTapTinRepository.Add(fdx);
                    _portal_DXGiaMayThiCongTapTinRepository.SaveChange();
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

            _DXGiaMayThiCongRepository.Update(dg);
            _DXGiaMayThiCongRepository.SaveChange();

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất giá nhân công",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Giá máy thi công mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/gcm";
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatGiaMayThiCong");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatGiaMayThiCong");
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
                        if (package.Workbook.Worksheets.Where(x => x.Name == "GCM").Count() == 0)
                        {
                            sErr = "File dữ liệu không chứa Sheet: 'GCM'";
                        }
                        else
                        {
                            ExcelWorksheet worksheet1 = package.Workbook.Worksheets["GCM"];
                            worksheet1.Cells.DefaultIfEmpty();
                            int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                            int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                            for (int row = 7; row <= rowCount1; row++)
                            {
                                bool chkMerge = worksheet1.Cells["A" + row + ":N" + row].Merge;
                                if (!chkMerge)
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

                                        string col2 = worksheet1.Cells[row, 2].Value?.ToString().Trim();
                                        string col4 = worksheet1.Cells[row, 4].Value?.ToString().Trim();
                                        string col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim();
                                        string col6 = worksheet1.Cells[row, 6].Value?.ToString().Trim();
                                        string col7 = worksheet1.Cells[row, 7].Value?.ToString().Trim();
                                        string col8 = worksheet1.Cells[row, 8].Value?.ToString().Trim();
                                        string col11 = worksheet1.Cells[row, 11].Value?.ToString().Trim();
                                        string col12 = worksheet1.Cells[row, 12].Value?.ToString().Trim();
                                        string col13 = worksheet1.Cells[row, 13].Value?.ToString().Trim();
                                        string col14 = worksheet1.Cells[row, 14].Value?.ToString().Trim();


                                        if (col2 == "" || col2 == null)
                                        {
                                            err += "Không có Mã hiệu, ";
                                        }
                                        if (col4 == "" || col4 == null)
                                        {
                                            err += "Không có Tên máy thi công, ";
                                        }
                                        if (col5 == "" || col5 == null)
                                        {
                                            err += "Không có Số ca năm, ";
                                        }
                                        else
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col5, out f);
                                            if (!success)
                                                err += "Số ca năm Không đúng định dạng số, ";
                                        }
                                        
                                        if (col6 != "" && col6!= null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col6, out f);
                                            if (!success)
                                                err += "Khấu hao Không đúng định dạng số.";
                                        }
                                        if (col7 != "" && col7 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col7, out f);
                                            if (!success)
                                                err += "Sửa chữa Không đúng định dạng số.";
                                        }
                                        if (col8 != "" && col8 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col8, out f);
                                            if (!success)
                                                err += "Chi phí khác Không đúng định dạng số.";
                                        }

                                        if (col11 != "" && col11 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col11, out f);
                                            if (!success)
                                                err += "Nguyên giá Không đúng định dạng số.";
                                        }
                                        if (col12 != "" && col12 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col12, out f);
                                            if (!success)
                                                err += "Chi phí nhiên liệu, năng lượng (đồng/ca) Không đúng định dạng số.";
                                        }
                                        if (col13 != "" && col13 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col13, out f);
                                            if (!success)
                                                err += "Chi phí nhân công điều khiển máy (đồng/ca) Không đúng định dạng số.";
                                        }
                                        if (col14 == "" || col14 == null)
                                        {
                                            err += "Không có Tổng số, ";
                                        }
                                        else
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col14, out f);
                                            if (!success)
                                                err += "Tổng số Không đúng định dạng số.";
                                        }
                                        if (err != "")
                                        {
                                            err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                        }
                                        sErr += err;
                                    }
                                }
                            }
                        }
                    }
                    if (sErr == "")
                    {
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
        public ActionResult DownloadTemplate(int idLoai)
        {
            string path = "/Templates/DeXuat/";
            switch (idLoai)
            {
                case (int)EDeXuatDinhMuc.DinhMucVatLieu:
                    path = Path.Combine(path, "01 Phu luc thong tu ve CSDL_dinh muc su dung vat lieu_bang 1.xlsx");
                    break;
                case (int)EDeXuatDinhMuc.DinhMucNhanCong:
                    path = Path.Combine(path, "02 Phu luc thong tu ve CSDL_dinh muc nang suat lao dong_bang 2.xlsx");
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