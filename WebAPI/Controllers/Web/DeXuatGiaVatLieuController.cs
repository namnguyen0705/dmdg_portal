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
    [RoutePrefix("de-xuat-gia-vat-lieu")]
    public class DeXuatGiaVatLieuController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXGiaVatLieuRepository _DXGiaVatLieuRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXGiaVatLieuTapTinRepository _portal_DXGiaVatLieuTapTinRepository;
        public ThongBaoController _thongBaoController;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DeXuatGiaVatLieuController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            ThongBaoController thongBaoController,
            IPortal_DXGiaVatLieuRepository DXGiaVatLieuRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
            IFileMauDeXuatRepository fileMauDeXuatRepository,
            IPortal_DXGiaVatLieuTapTinRepository portal_DXGiaVatLieuTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXGiaVatLieuRepository = DXGiaVatLieuRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXGiaVatLieuTapTinRepository = portal_DXGiaVatLieuTapTinRepository;
    }
        [System.Web.Mvc.Route("gia-vat-lieu.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListGia = _DXGiaVatLieuRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "GVL").TenTapTin;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var bangGia = id.HasValue
                ? _DXGiaVatLieuRepository.GetSingleById(id.Value)
                : new Portal_DXGiaVatLieu()
                {
                    Ten = string.Empty,
                    DuongDanFile = string.Empty,
                    NgayBanHanh = DateTime.Now,
                    SoBanHanh = string.Empty
                };
            return View(bangGia);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [System.Web.Mvc.HttpPost]
        [System.Web.Mvc.Route("gia-vat-lieu.html")]
        public ActionResult Index(Portal_DXGiaVatLieuViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Portal_DXGiaVatLieu();
            dg.UpdateDeXuatGiaVatLieu(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            _DXGiaVatLieuRepository.Add(dg);
            _DXGiaVatLieuRepository.SaveChange();

            var files = Request.Files;

            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatGiaVatLieu/";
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

                    Portal_DXGiaVatLieuTapTins fdx = new Portal_DXGiaVatLieuTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDBangGia = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXGiaVatLieuTapTinRepository.Add(fdx);
                    _portal_DXGiaVatLieuTapTinRepository.SaveChange();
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

            _DXGiaVatLieuRepository.Update(dg);
            _DXGiaVatLieuRepository.SaveChange();

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất giá vật liệu",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });


            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Giá vật liệu mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/gvl";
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatGiaVatLieu");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatGiaVatLieu");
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
                        if (package.Workbook.Worksheets.Where(x => x.Name == "GVLCB").Count() == 0)
                        {
                            sErr = "File dữ liệu không chứa Sheet: 'GVLCB'";
                        }
                        else
                        {
                            ExcelWorksheet worksheet1 = package.Workbook.Worksheets["GVLCB"];
                            worksheet1.Cells.DefaultIfEmpty();
                            int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                            int rowCount1 = worksheet1.Dimension.End.Row;     //get row count
                            for (int row = 5; row <= rowCount1; row++)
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
                                        string col4 = worksheet1.Cells[row, 4].Value?.ToString().Trim();// tên vật liệu
                                        string col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim();// đơn vị tính
                                        string col10 = worksheet1.Cells[row, 10].Value?.ToString().Trim();// giá chưa VAT
                                        string col11 = worksheet1.Cells[row, 11].Value?.ToString().Trim();// giá có VAT

                                        if (col4 == "" || col4 == null)
                                        {
                                            err += "Không có tên vật liệu, ";
                                        }
                                        if (col5 == "" || col5 == null)
                                        {
                                            err += "Không có Đơn vị tính, ";
                                        }

                                        if ((col10 == "" || col10 == null) && (col11 == "" || col11 == null))
                                        {
                                            err += "Không có Giá, ";
                                        }

                                        if (col10 != "" && col10 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col10, out f);
                                            if (!success)
                                                err += "Giá(Chưa VAT) Không đúng định dạng số, ";
                                        }

                                        if (col11 != "" && col11 != null)
                                        {
                                            float f = 0;
                                            bool success = float.TryParse(col11, out f);
                                            if (!success)
                                                err += "Giá(Có VAT) Không đúng định dạng số.";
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