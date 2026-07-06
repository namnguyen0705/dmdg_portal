using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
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
    [RoutePrefix("de-xuat-hop-dong-xay-dung")]
    public class DeXuatHopDongXayDungController : Controller
    {
        private readonly IPortal_DanhMucHieuLucRepository _danhMucHieuLucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _danhMucTrangThaiRepository;
        private readonly IPortal_DXHopDongXayDungRepository _DXHopDongXayDungRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IFileMauDeXuatRepository _fileMauDeXuatRepository;
        private readonly IPortal_DXHopDongXayDungTapTinRepository _portal_DXHopDongXayDungTapTinRepository;
        public ThongBaoController _thongBaoController;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string _connectionDM = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DeXuatHopDongXayDungController(
            IPortal_DanhMucHieuLucRepository danhMucHieuLucRepository,
            IPortal_DanhMucTrangThaiRepository danhMucTrangThaiRepository,
            ThongBaoController thongBaoController,
            IPortal_DXHopDongXayDungRepository DXHopDongXayDungRepository,
            ICoQuanBanHanhRepository coQuanBanHanhRepository,
            IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IAppUserWebRepository appUserWebRepository,
            IFileMauDeXuatRepository fileMauDeXuatRepository,
            IPortal_DXHopDongXayDungTapTinRepository portal_DXHopDongXayDungTapTinRepository
            )
        {
            _thongBaoController = thongBaoController;
            _danhMucHieuLucRepository = danhMucHieuLucRepository;
            _danhMucTrangThaiRepository = danhMucTrangThaiRepository;
            _DXHopDongXayDungRepository = DXHopDongXayDungRepository;
            _appUserWebRepository = appUserWebRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _fileMauDeXuatRepository = fileMauDeXuatRepository;
            _portal_DXHopDongXayDungTapTinRepository = portal_DXHopDongXayDungTapTinRepository;
        }
        [System.Web.Mvc.Route("hop-dong-xay-dung.html")]
        [System.Web.Mvc.HttpGet]
        public async Task<ActionResult> Index(int? id)
        {
            ViewBag.ListHieuLuc = _danhMucHieuLucRepository.GetAll().ToList();
            ViewBag.ListTrangThai = _danhMucTrangThaiRepository.GetAll().ToList();
            ViewBag.ListGia = _DXHopDongXayDungRepository.GetAll().ToList();
            ViewBag.urlFile = _fileMauDeXuatRepository.GetSingleByCondition(x => x.Ma == "HD").TenTapTin;
            using (var conn = new SqlConnection(_connectionDM))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ListCoQuanBanHanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
            }
            var dinhMuc = id.HasValue
                ? _DXHopDongXayDungRepository.GetSingleById(id.Value)
                : new Portal_DXHopDongXayDung()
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
        [System.Web.Mvc.Route("hop-dong-xay-dung.html")]
        public ActionResult Index(Portal_DXHopDongXayDungViewModel model)
        {
            if (model.IdTrangThai == 0) model.IdTrangThai = 2; // Đề xuất
            var dg = new Portal_DXHopDongXayDung();
            dg.UpdateDeXuatHopDongXayDung(model);
            dg.CreatedDate = DateTime.Now;
            dg.CreatedBy = User.Identity.GetUserId();
            _DXHopDongXayDungRepository.Add(dg);
            _DXHopDongXayDungRepository.SaveChange();

            var files = Request.Files;


            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
            patchUpload = patchUpload + "/DeXuatHopDongXayDung/";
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

                    Portal_DXHopDongXayDungTapTins fdx = new Portal_DXHopDongXayDungTapTins();
                    fdx.TapTin = patchUpload + fileName;
                    fdx.IDHopDongXayDung = dg.Id;
                    fdx.TenTapTin = fileEx.FileName;
                    fdx.DungLuongTapTin = fileEx.ContentLength.ToString();
                    _portal_DXHopDongXayDungTapTinRepository.Add(fdx);
                    _portal_DXHopDongXayDungTapTinRepository.SaveChange();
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

            _DXHopDongXayDungRepository.Update(dg);
            _DXHopDongXayDungRepository.SaveChange();

         
            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Cổng thông tin >> Đề xuất giá vật liệu",
                HanhDong = 0,
                NoiDung = model.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            var newData = new ThongBaoViewModel();
            newData.Title = "Đề xuất Hợp đồng xây dựng mới";
            newData.Content = model.Ten;
            newData.Link = "/main/qldx/hdxd";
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatHopDongXayDung");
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
                string path = Server.MapPath("~/UploadedFiles/DeXuatHopDongXayDung");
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
                        if (package.Workbook.Worksheets.Where(x => x.Name == "DA").Count() == 0)
                        {
                            sErr = "File dữ liệu không chứa Sheet: 'DA'";
                        }
                        else
                        {
                            string sErrFisrt = "";

                            ExcelWorksheet worksheet = package.Workbook.Worksheets["DA"];
                            string col4 = worksheet.Cells["D4"].Value?.ToString().Trim();// Đơn vị cung cấp thông tin:	
                            string col5 = worksheet.Cells["D5"].Value?.ToString().Trim();// Địa chỉ đơn vị cung cấp thông tin:	
                            string col6 = worksheet.Cells["D6"].Value?.ToString().Trim();// Số điện thoại đơn vị cung cấp thông tin:
                            string col7 = worksheet.Cells["D7"].Value?.ToString().Trim();// Ngày tháng cung cấp thông tin:	
                            string col8 = worksheet.Cells["D8"].Value?.ToString().Trim();// Chủ đầu tư:
                            string col9 = worksheet.Cells["D9"].Value?.ToString().Trim();// Tên dự án / công trình:
                            string col10 = worksheet.Cells["D10"].Value?.ToString().Trim();// Địa chỉ chủ đầu tư:
                            string col11 = worksheet.Cells["D11"].Value?.ToString().Trim();// Hình thức đầu tư:	
                            string col12 = worksheet.Cells["D12"].Value?.ToString().Trim();// Địa điểm xây dựng:	
                            string col13 = worksheet.Cells["D13"].Value?.ToString().Trim();// Nhóm dự án:
                            string col14 = worksheet.Cells["D14"].Value?.ToString().Trim();// Cấp công trình:
                            string col15 = worksheet.Cells["D15"].Value?.ToString().Trim();// Nhóm công trình:
                            string col16 = worksheet.Cells["D16"].Value?.ToString().Trim();// Công suất
                            string col17 = worksheet.Cells["D17"].Value?.ToString().Trim();// Năng lực
                            string col18 = worksheet.Cells["D18"].Value?.ToString().Trim();// Số quyết định phê duyệt tổng mức đầu tư:
                            string col19 = worksheet.Cells["D19"].Value?.ToString().Trim();// Ngày tháng quyết định phê duyệt tổng mức đầu tư:	
                            string col20 = worksheet.Cells["D20"].Value?.ToString().Trim();// Nguồn vốn:	

                            if (col8 == null || col8 == "")
                            {
                                sErrFisrt += "Chủ đầu tư không được để trống";
                            }
                            if (col9 == null || col9 == "")
                            {
                                sErrFisrt += "Tên dự án / công trình không được để trống";
                            }


                            string col23 = worksheet.Cells["C23"].Value?.ToString().Trim();// Tổng mức đầu tư
                            string col24 = worksheet.Cells["C24"].Value?.ToString().Trim();// Chi phí bồi thường, hỗ trợ và tái định cư
                            string col25 = worksheet.Cells["C25"].Value?.ToString().Trim();// Chi phí xây dựng
                            string col26 = worksheet.Cells["C26"].Value?.ToString().Trim();// Chi phí thiết bị
                            string col27 = worksheet.Cells["C27"].Value?.ToString().Trim();// Chi phí quản lý dự án
                            string col28 = worksheet.Cells["C28"].Value?.ToString().Trim();// Chi phí tư vấn đầu tư xây dựng
                            string col29 = worksheet.Cells["C29"].Value?.ToString().Trim();// Chi phí khác
                            string col30 = worksheet.Cells["C30"].Value?.ToString().Trim();// Chi phí dự phòng

                            if (col23 == null || col23 == "")
                            {
                                sErrFisrt += "Tổng mức đầu tư không được để trống, ";
                            }
                            else
                            {
                                float f = 0;
                                bool success = float.TryParse(col23, out f);
                                if (!success)
                                    sErrFisrt += "Tổng mức đầu tư không đúng định dạng số";
                            }
                            if (col24 != null && col24 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col24, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí bồi thường, hỗ trợ và tái định cư không đúng định dạng số";
                            }
                            if (col25 != null && col25 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col25, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí xây dựng không đúng định dạng số";
                            }
                            if (col26 != null && col26 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col26, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí thiết bị không đúng định dạng số";
                            }
                            if (col27 != null && col27 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col27, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí quản lý dự án không đúng định dạng số";
                            }
                            if (col28 != null && col28 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col28, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí tư vấn đầu tư xây dựng không đúng định dạng số";
                            }
                            if (col29 != null && col29 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col29, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí khác không đúng định dạng số";
                            }
                            if (col30 != null && col30 != "")
                            {
                                float f = 0;
                                bool success = float.TryParse(col30, out f);
                                if (!success)
                                    sErrFisrt += "Chi phí dự phòng không đúng định dạng số";
                            }

                            if (sErrFisrt != "") sErrFisrt = "<b>Sheet DA</b><br />" + sErrFisrt;
                            sErr += sErrFisrt;
                        }

                        if (package.Workbook.Worksheets.Where(x => x.Name == "HĐ").Count() == 0)
                        {
                            sErr += "File dữ liệu không chứa Sheet: 'HĐ'";
                        }
                        else
                        {
                            ExcelWorksheet worksheet1 = package.Workbook.Worksheets["HĐ"];
                            int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                            int rowCount1 = worksheet1.Dimension.End.Row;     //get row count

                            string sErrFisrt1 = "";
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
                                    string col1 = worksheet1.Cells[row, 2].Value?.ToString().Trim();// Tên gói thầu
                                    string col2 = worksheet1.Cells[row, 3].Value?.ToString().Trim();//Giá gói thầu (đồng)
                                    string col3 = worksheet1.Cells[row, 4].Value?.ToString().Trim();//	Giá trúng thầu (đồng)
                                    string col4 = worksheet1.Cells[row, 5].Value?.ToString().Trim();//	Hình thức lựa chọn nhà thầu	Lĩnh vực đấu thầu
                                    string col5 = worksheet1.Cells[row, 6].Value?.ToString().Trim();//	Loại hợp đồng
                                    string col6 = worksheet1.Cells[row, 7].Value?.ToString().Trim();//	Giá hợp đồng (đồng)
                                    string col7 = worksheet1.Cells[row, 8].Value?.ToString().Trim();//	Tính chất hợp đồng
                                    string col8 = worksheet1.Cells[row, 9].Value?.ToString().Trim();//	Số và ký hiệu hợp đồng
                                    string col9 = worksheet1.Cells[row, 10].Value?.ToString().Trim();//	Ngày ký hợp đồng
                                    string col10 = worksheet1.Cells[row, 11].Value?.ToString().Trim();// Thời gian thực hiện trong hợp đồng
                                    string col11 = worksheet1.Cells[row, 12].Value?.ToString().Trim();// Giá trị quyết toán (đồng)
                                    string col12 = worksheet1.Cells[row, 13].Value?.ToString().Trim();// Ghi chú

                                    if (col1 == null || col1 == "")
                                    {
                                        err += "Gói thầu không được để trống, ";
                                    }
                                    if (col2 == null || col2 == "")
                                    {
                                        err += "Giá gói thầu không được để trống, ";
                                    }
                                    else
                                    {
                                        float f = 0;
                                        bool success = float.TryParse(col2, out f);
                                        if (!success)
                                            err += "Giá gói thầu không đúng định dạng số";
                                    }
                                    if (col3 == null || col3 == "")
                                    {
                                        err += "Giá trúng thầu không được để trống, ";
                                    }
                                    else
                                    {
                                        float f = 0;
                                        bool success = float.TryParse(col3, out f);
                                        if (!success)
                                            err += "Giá trúng thầu không đúng định dạng số";
                                    }

                                    if (col3 == null || col3 == "")
                                    {
                                        err += "Địa điểm không được để trống, ";
                                    }

                                    if (col7 == null || col7 == "")
                                    {
                                        err += "Giá hợp đồng không được để trống, ";
                                    }
                                    else
                                    {
                                        float f = 0;
                                        bool success = float.TryParse(col7, out f);
                                        if (!success)
                                            err += "Giá hợp đồng không đúng định dạng số";
                                    }

                                    if (col12 != null && col12 != "")
                                    {
                                        float f = 0;
                                        bool success = float.TryParse(col7, out f);
                                        if (!success)
                                            err += "Giá trị quyết toán không đúng định dạng số";
                                    }

                                    
                                    if (col10 == null || col10 == "")
                                    {
                                        err += "Ngày ký hợp đồng không được để trống, ";
                                    }
                                    else
                                    {
                                        string dt = col10.Split(' ')[0];
                                        if (!DateTime.TryParseExact(dt, "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime dateTime))
                                        {
                                            err += "Ngày ký hợp đồng không đúng định dạng dd/MM/yyyy, ";
                                        }
                                    }

                                    if (err != "")
                                    {
                                        err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                                    }
                                    sErrFisrt1 += err;
                                }
                                else
                                {
                                    sErrFisrt1 += "Dòng: " + row.ToString() + ": Cần phải được xóa <br />";
                                }
                            }
                            if (sErrFisrt1 != "") sErrFisrt1 = "<b>Sheet HĐ</b><br />" + sErrFisrt1;
                            sErr += sErrFisrt1;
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