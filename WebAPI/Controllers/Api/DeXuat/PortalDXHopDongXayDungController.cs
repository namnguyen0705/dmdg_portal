using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuat;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models.DeXuat;
using WebAPI.Providers;
using WSClient;

namespace WebAPI.Controllers.Api.DeXuat
{
    namespace WebAPI.Controllers.Api.DeXuat
    {

        [RoutePrefix("api/portaldxhopdongxaydung")]
        [Authorize]
        public class PortalDXHopDongXayDungController : ApiControllerBase
        {
            readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
            string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
            private readonly string[] arrIgnore;
            private readonly IUnitOfWork _unitOfWork;
            private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
            private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
            private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
            private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
            private readonly IPortal_DXHopDongXayDungRepository _portal_DXHopDongXayDungRepository;
            private readonly IPortal_DXHopDongXayDungTapTinRepository _portal_DXHopDongXayDungTapTinRepository;

            public PortalDXHopDongXayDungController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DXHopDongXayDungRepository portal_DXHopDongXayDungRepository,
             IPortal_FileDeXuatRepository portal_FileDeXuatRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository,
             IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
             IPortal_DXHopDongXayDungTapTinRepository portal_DXHopDongXayDungTapTinRepository,
            IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository) : base(unitOfWork, errorRepository)
            {
                _unitOfWork = unitOfWork;
                _portal_DXHopDongXayDungRepository = portal_DXHopDongXayDungRepository;
                _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
                _LoaiDinhMucRepository = LoaiDinhMucRepository;
                _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
                _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
                _portal_DXHopDongXayDungTapTinRepository = portal_DXHopDongXayDungTapTinRepository;
                arrIgnore = CongViecDinhMucHelper.arrIgnore;

            }
            [Route("getlistpaging")]
            [HttpGet]
            public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
            {
                return CreateHttpResponse(request, () =>
                {
                    filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                    var query = _portal_DXHopDongXayDungRepository.GetListPagging();
                    if (filter != null)
                    {
                        query = _portal_DXHopDongXayDungRepository.GetListPagging().Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
                    }
                    if (tuNgay != null && tuNgay.Trim() != "null")
                    {
                        var dTuNgay = Convert.ToDateTime(tuNgay.Trim());
                        query = query.Where(x => dTuNgay <= x.CreatedDate || dTuNgay <= x.ThamKhaoDate).ToList();
                    }
                    if (denNgay != null && denNgay.Trim() != "null")
                    {
                        var dDenNgay = Convert.ToDateTime(denNgay.Trim());
                        query = query.Where(x => dDenNgay >= x.CreatedDate || dDenNgay >= x.ThamKhaoDate).ToList();
                    }
                    int totalRow = query.Count;
                    var model = query.OrderByDescending(x => x.NgayBanHanh).Skip((page - 1) * pageSize).Take(pageSize);
                    var modelFilter = query.OrderByDescending(x => x.NgayBanHanh).Take(totalRow);

                    var data = new
                    {
                        Items = model,
                        TotalItems = totalRow,
                        ItemsFilter = modelFilter
                    };
                    var response = request.CreateResponse(HttpStatusCode.OK, data);
                    return response;
                });
            }

            [Route("getbyid/{id}")]
            [HttpGet]
            [Permission(Action = "Read", Function = "DXDM")]
            public HttpResponseMessage GetById(HttpRequestMessage request, int id = 0)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response;
                    var model = _portal_DXHopDongXayDungRepository.GetSingleById(id);
                    var taptins = _portal_DXHopDongXayDungTapTinRepository.GetMulti(x => x.IDHopDongXayDung == id).ToList();
                    model.ListFile = taptins;
                    response = request.CreateResponse(HttpStatusCode.OK, new { DinhMuc = model, CongViecs = new List<object>() });
                    return response;
                });
            }

            [Route("delete")]
            [HttpDelete]
            public HttpResponseMessage Delete(HttpRequestMessage request, int id)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;
                    if (!ModelState.IsValid)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                    }
                    else
                    {
                        _portal_DXHopDongXayDungRepository.Delete(id);
                        _unitOfWork.Commit();
                        response = request.CreateResponse(HttpStatusCode.Created, id);
                    }

                    return response;
                });
            }

            [Route("update")]
            [HttpPut]
            //[Permission(Action = "Update", Function = "DXDM")]
            public HttpResponseMessage Update(HttpRequestMessage request, Portal_DXHopDongXayDungViewModel model)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response;
                    var HopDongXayDung = _portal_DXHopDongXayDungRepository.GetSingleById(model.Id);
                    HopDongXayDung.UpdateDeXuatHopDongXayDung(model);
                    HopDongXayDung.UpdatedDate = DateTime.Now;
                    HopDongXayDung.UpdatedBy = User.Identity.GetUserId();
                    try
                    {
                        _portal_DXHopDongXayDungRepository.Update(HopDongXayDung);
                        _unitOfWork.Commit();
                        response = request.CreateResponse(HttpStatusCode.Created, "OK");
                    }
                    catch (Exception ex)
                    {
                        response = request.CreateResponse(HttpStatusCode.Created, ex.ToString());
                    }
                    return response;
                });
            }


            [Route("thamkhao")]
            [HttpPut]
            //[Permission(Action = "Update", Function = "DXDM")]
            public async Task<HttpResponseMessage> ThamKhao(HttpRequestMessage request, Portal_DXHopDongXayDungViewModel model)
            {
                HttpResponseMessage response;
                var HopDongXayDung = _portal_DXHopDongXayDungRepository.GetSingleById(model.Id);
                HopDongXayDung.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
                HopDongXayDung.UpdatedDate = DateTime.Now;
                HopDongXayDung.UpdatedBy = User.Identity.GetUserId();
                HopDongXayDung.ThamKhaoDate = DateTime.Now;
                HopDongXayDung.ThamKhaoBy = User.Identity.GetUserId();
                try
                {

                    string directory = string.Empty;
                    directory = "/";
                    string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), HopDongXayDung.DuongDanFile.Substring(1, HopDongXayDung.DuongDanFile.Length - 1));

                    using (FileStream templateDocumentStream = File.OpenRead(path))
                    {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            using (var conn = new SqlConnection(_connection))
                            {

                                var parID = new DynamicParameters();
                                parID.Add("@IDDeXuat", HopDongXayDung.Id);
                                await conn.ExecuteAsync("Portal_DXHopDongDuAn_Delete", parID, null, 1800, CommandType.StoredProcedure);


                                ExcelWorksheet sheetDA = package.Workbook.Worksheets["DA"];
                                string col4 = sheetDA.Cells["D4"].Value?.ToString().Trim();// Đơn vị cung cấp thông tin:	
                                string col5 = sheetDA.Cells["D5"].Value?.ToString().Trim();// Địa chỉ đơn vị cung cấp thông tin:	
                                string col6 = sheetDA.Cells["D6"].Value?.ToString().Trim();// Số điện thoại đơn vị cung cấp thông tin:
                                string col7 = sheetDA.Cells["D7"].Value?.ToString().Trim();// Ngày tháng cung cấp thông tin:	
                                string col8 = sheetDA.Cells["D8"].Value?.ToString().Trim();// Chủ đầu tư:
                                string col9 = sheetDA.Cells["D9"].Value?.ToString().Trim();// Tên dự án / công trình:
                                string col10 = sheetDA.Cells["D10"].Value?.ToString().Trim();// Địa chỉ chủ đầu tư:
                                string col11 = sheetDA.Cells["D11"].Value?.ToString().Trim();// Hình thức đầu tư:	
                                string col12 = sheetDA.Cells["D12"].Value?.ToString().Trim();// Địa điểm xây dựng:	
                                string col13 = sheetDA.Cells["D13"].Value?.ToString().Trim();// Nhóm dự án:
                                string col14 = sheetDA.Cells["D14"].Value?.ToString().Trim();// Cấp công trình:
                                string col15 = sheetDA.Cells["D15"].Value?.ToString().Trim();// Nhóm công trình:
                                string col16 = sheetDA.Cells["D16"].Value?.ToString().Trim();// Công suất
                                string col17 = sheetDA.Cells["D17"].Value?.ToString().Trim();// Năng lực
                                string col18 = sheetDA.Cells["D18"].Value?.ToString().Trim();// Số quyết định phê duyệt tổng mức đầu tư:
                                string col19 = sheetDA.Cells["D19"].Value?.ToString().Trim();// Ngày tháng quyết định phê duyệt tổng mức đầu tư:	
                                string col20 = sheetDA.Cells["D20"].Value?.ToString().Trim();// Nguồn vốn:	
                                string col23 = sheetDA.Cells["C23"].Value?.ToString().Trim();// Tổng mức đầu tư
                                string col24 = sheetDA.Cells["C24"].Value?.ToString().Trim();// Chi phí bồi thường, hỗ trợ và tái định cư
                                string col25 = sheetDA.Cells["C25"].Value?.ToString().Trim();// Chi phí xây dựng
                                string col26 = sheetDA.Cells["C26"].Value?.ToString().Trim();// Chi phí thiết bị
                                string col27 = sheetDA.Cells["C27"].Value?.ToString().Trim();// Chi phí quản lý dự án
                                string col28 = sheetDA.Cells["C28"].Value?.ToString().Trim();// Chi phí tư vấn đầu tư xây dựng
                                string col29 = sheetDA.Cells["C29"].Value?.ToString().Trim();// Chi phí khác
                                string col30 = sheetDA.Cells["C30"].Value?.ToString().Trim();// Chi phí dự phòng
                                string col23_GC = sheetDA.Cells["D23"].Value?.ToString().Trim();// Tổng mức đầu tư ghi chú
                                string col24_GC = sheetDA.Cells["D24"].Value?.ToString().Trim();// Chi phí bồi thường, hỗ trợ và tái định cư ghi chú
                                string col25_GC = sheetDA.Cells["D25"].Value?.ToString().Trim();// Chi phí xây dựng ghi chú
                                string col26_GC = sheetDA.Cells["D26"].Value?.ToString().Trim();// Chi phí thiết bị ghi chú
                                string col27_GC = sheetDA.Cells["D27"].Value?.ToString().Trim();// Chi phí quản lý dự án ghi chú
                                string col28_GC = sheetDA.Cells["D28"].Value?.ToString().Trim();// Chi phí tư vấn đầu tư xây dựng ghi chú
                                string col29_GC = sheetDA.Cells["D29"].Value?.ToString().Trim();// Chi phí khác ghi chú
                                string col30_GC = sheetDA.Cells["D30"].Value?.ToString().Trim();// Chi phí dự phòng ghi chú

                                var paramaters = new DynamicParameters();
                                paramaters.Add("@IDDeXuat", HopDongXayDung.Id);
                                paramaters.Add("@DonViCungCapThongTin", col4);
                                paramaters.Add("@DiaChiDonViCungCapThongTin", col5);
                                paramaters.Add("@SoDienThoaiDonViCungCapThongTin", col6);
                                paramaters.Add("@NgayThangCungCapThongTin", col7);
                                paramaters.Add("@ChuDauTu", col8);
                                paramaters.Add("@TenCongTrinh", col9);
                                paramaters.Add("@DiaChiChuDauTu", col10);
                                paramaters.Add("@HinhThucDauTu", col11);
                                paramaters.Add("@DiaDiem", col12);
                                paramaters.Add("@NhomDuAn", col13);
                                paramaters.Add("@CapCongTrinh", col14);
                                paramaters.Add("@NhomCongTrinh", col15);
                                paramaters.Add("@CongSuat", col16);
                                paramaters.Add("@NangLuc", col17);
                                paramaters.Add("@SoQuyetDinh", col18);
                                paramaters.Add("@NgayQuyetDinh", col19);
                                paramaters.Add("@NguonVon", col20);
                                paramaters.Add("@TongMucDauTu", col23);
                                paramaters.Add("@TongMucDauTu_GhiChu", col23_GC);
                                paramaters.Add("@CPBoiThuongHoTroTaiDinhCu", col24);
                                paramaters.Add("@CPBoiThuongHoTroTaiDinhCu_GhiChu", col24_GC);
                                paramaters.Add("@CPXayDung", col25);
                                paramaters.Add("@CPXayDung_GhiChu", col25_GC);
                                paramaters.Add("@CPThietBi", col26);
                                paramaters.Add("@CPThietBi_GhiChu", col26_GC);
                                paramaters.Add("@CPQuanLyDuAn", col27);
                                paramaters.Add("@CPQuanLyDuAn_GhiChu", col27_GC);
                                paramaters.Add("@CPTuVanDauTuXayDung", col28);
                                paramaters.Add("@CPTuVanDauTuXayDung_GhiChu", col28_GC);
                                paramaters.Add("@CPKhac", col29);
                                paramaters.Add("@CPKhac_GhiChu", col29_GC);
                                paramaters.Add("@CPDuPhong", col30);
                                paramaters.Add("@CPDuPhong_GhiChu", col30_GC);
                                paramaters.Add("@IdDuAn", dbType: DbType.Int32, direction: ParameterDirection.Output);

                                await conn.ExecuteAsync("Portal_DXHopDongDuAn_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                                var idDuan = paramaters.Get<int>("@IdDuAn");

                                ExcelWorksheet sheet = package.Workbook.Worksheets["HĐ"];
                                if (sheet != null)
                                {
                                    BulkInsert(sheet, idDuan);
                                    HopDongXayDung.DaImportFile = true;
                                    HopDongXayDung.IdTrangThai = 1;
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                    }
                    _portal_DXHopDongXayDungRepository.Update(HopDongXayDung);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ex.ToString());
                }
                return response;
            }

            [Route("UploadFile/{id}")]
            [HttpPost]
            [Permission(Action = "Write", Function = "DXDM")]
            public HttpResponseMessage UploadFile(HttpRequestMessage request, int id)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;
                    try
                    {
                        var HopDongXayDung = _portal_DXHopDongXayDungRepository.GetSingleById(id);
                        var httpRequest = HttpContext.Current.Request;
                        List<Portal_FileDeXuat> listFile = new List<Portal_FileDeXuat>();
                        if (httpRequest.Files.Count > 0)
                        {
                            var docfiles = new List<string>();
                            foreach (string file in httpRequest.Files)
                            {
                                var postedFile = httpRequest.Files[file];
                                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                                patchUpload = patchUpload + "/DeXuatDinhMuc/";
                                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                                {
                                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                                }
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{DateTime.Now:yyyyMMddhhmmsss}_{postedFile.FileName}");
                                if (!File.Exists(filePath))
                                {
                                    postedFile.SaveAs(filePath);
                                    Portal_FileDeXuat portal_FileDeXuat = new Portal_FileDeXuat();
                                    portal_FileDeXuat.DuongDanFile = patchUpload + postedFile.FileName;
                                    portal_FileDeXuat.TenFile = postedFile.FileName;
                                    portal_FileDeXuat.IsExcel = StringUtil.IsExcelFile(filePath);
                                    _portal_FileDeXuatRepository.Add(portal_FileDeXuat);
                                    _portal_FileDeXuatRepository.SaveChange();
                                    listFile.Add(portal_FileDeXuat);
                                    if (!string.IsNullOrEmpty(HopDongXayDung.DuongDanFile))
                                    {
                                        HopDongXayDung.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                    }
                                    else
                                    {
                                        HopDongXayDung.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                    }
                                    _portal_DXHopDongXayDungRepository.Update(HopDongXayDung);
                                    _unitOfWork.Commit();
                                }
                                else
                                {
                                    return request.CreateResponse(HttpStatusCode.BadRequest, "File đã tồn tại");
                                }
                            }
                        }
                        response = request.CreateResponse(HttpStatusCode.Created, new { success = true, ListFile = listFile });
                    }
                    catch (Exception ex)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                    }

                    return response;
                });
            }

            [Route("DeleteFile")]
            [HttpDelete]
            [Permission(Action = "Delete", Function = "DXDM")]
            public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idHopDongXayDung, int id)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;
                    try
                    {
                        var HopDongXayDung = _portal_DXHopDongXayDungRepository.GetSingleById(idHopDongXayDung);
                        Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                        var filePath = portal_FileDeXuat.DuongDanFile;
                        if (File.Exists(filePath))
                        {
                            var arr = HopDongXayDung.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                            HopDongXayDung.DuongDanFile = string.Join(";", arr);
                            File.Delete(filePath);
                            _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                            _portal_DXHopDongXayDungRepository.Update(HopDongXayDung);
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            return request.CreateResponse(HttpStatusCode.BadRequest, "File không tồn tại");
                        }
                        response = request.CreateResponse(HttpStatusCode.Created, "Ok");
                    }
                    catch (Exception ex)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                    }

                    return response;
                });
            }

            [Route("exportexceldexuatdinhmuc")]
            [HttpPost]
            public string ExportExcelDeXuatDinhMuc(List<Portal_DXHopDongXayDungCommon> listDeXuatHopDongXayDung)
            {
                var danhmuc = _DanhMucTrangThaiRepository.GetAll();
                List<Dc_dmTinh> dmTinhs = new List<Dc_dmTinh>();
                using (var conn = new SqlConnection(connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "SELECT IDTinh,Ma,Ten FROM dbo.dc_dmTinh where IsActive = 1";
                    dmTinhs = conn.Query<Dc_dmTinh>(sql).ToList();
                    conn.Close();
                }
                const string folderReport = "/ReportFolder";
                string filePath = HttpContext.Current.Server.MapPath(folderReport);
                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }
                // Template File
                string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/dexuatdinhmuc.xlsx");
                var documentName = $"dexuathopdong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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

                            int rowIndex = 4;
                            int indexBang = 1;
                            foreach (var chiTiet in listDeXuatHopDongXayDung)
                            {

                                sheet.Cells[rowIndex, 1].Value = indexBang;
                                sheet.Cells[rowIndex, 2].Value = chiTiet.SoBanHanh;
                                if (chiTiet.NgayBanHanh != null)
                                    sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                                sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                                sheet.Cells[rowIndex, 5].Value = from tinh in dmTinhs
                                                                 where tinh.IDTinh == chiTiet.IdCoQuanBanHanh
                                                                 select tinh.Ten;
                                if (chiTiet.HieuLuc != null)
                                    sheet.Cells[rowIndex, 6].Value = chiTiet.HieuLuc;
                                sheet.Cells[rowIndex, 7].Value = chiTiet.NguoiGui != null ? chiTiet.NguoiGui.ToString() : "";
                                if (chiTiet.CreatedDate != null)
                                    sheet.Cells[rowIndex, 8].Value = chiTiet.CreatedDate;
                                sheet.Cells[rowIndex, 9].Value = chiTiet.ThamKhaoTen != null ? chiTiet.ThamKhaoTen.ToString() : "";
                                if (chiTiet.ThamKhaoDate != null)
                                    sheet.Cells[rowIndex, 10].Value = chiTiet.ThamKhaoDate;
                                sheet.Cells[rowIndex, 11].Value = from item in danhmuc
                                                                  where item.Id == chiTiet.IdTrangThai
                                                                  select item.TenTrangThai;

                                rowIndex++;
                                indexBang++;
                            }

                            rowIndex = rowIndex - 1;
                            //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                            using (ExcelRange rng = sheet.Cells["A4:K" + rowIndex])
                            {
                                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                rng.Style.WrapText = true;
                                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            }
                            //sheet.Column(5).Style.Numberformat.Format = "#,##0";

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

            //[Route("ImportExcel")]
            //[HttpPost]
            ////[Permission(Action = "Read", Function = "DXDM")]
            //public HttpResponseMessage ImportExcel(HttpRequestMessage request, FileFileDeXuat fileDeXuat)
            //{
            //    return CreateHttpResponse(request, () =>
            //    {
            //        HttpResponseMessage response = null;
            //        try
            //        {
            //            var HopDongXayDung = _portal_DXHopDongXayDungRepository.GetSingleById(fileDeXuat.IdDinhMuc);
            //            using (FileStream templateDocumentStream = File.OpenRead(fileDeXuat.Portal_FileDeXuat.DuongDanFile))
            //            {
            //                using (var package = new ExcelPackage(templateDocumentStream))
            //                {
            //                    ExcelWorksheet sheet = package.Workbook.Worksheets.First();
            //                    if (sheet != null)
            //                    {
            //                        BulkInsert(HopDongXayDung.Id, sheet, fileDeXuat.IdDinhMuc);
            //                        Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(fileDeXuat.Portal_FileDeXuat.Id);
            //                        if (portal_FileDeXuat != null)
            //                        {
            //                            portal_FileDeXuat.DaImport = true;
            //                            _portal_FileDeXuatRepository.Update(portal_FileDeXuat);
            //                        }
            //                        HopDongXayDung.DaImportFile = true;
            //                        _portal_DXHopDongXayDungRepository.Update(HopDongXayDung);
            //                        _unitOfWork.Commit();
            //                    }
            //                }
            //            }
            //            response = request.CreateResponse(HttpStatusCode.Created, "Ok");
            //        }
            //        catch (Exception ex)
            //        {
            //            response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            //        }

            //        return response;
            //    });
            //}

            [Route("getallcoquanbanhanh")]
            [HttpPost]
            public HttpResponseMessage GetAllCoQuanBanHanh(HttpRequestMessage request)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;

                    List<Dc_dmTinh> dmTinhs = new List<Dc_dmTinh>();

                    using (var conn = new SqlConnection(connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        string sql = "SELECT IDTinh,Ma,Ten FROM dbo.dc_dmTinh where IsActive = 1";
                        dmTinhs = conn.Query<Dc_dmTinh>(sql).ToList();
                        conn.Close();
                    }

                    response = request.CreateResponse(HttpStatusCode.OK, dmTinhs);

                    return response;
                });
            }

            [Route("GetAllLoai")]
            [HttpGet]
            [Permission(Action = "Read", Function = "DXDM")]
            public HttpResponseMessage GetAllLoai(HttpRequestMessage request)
            {
                return CreateHttpResponse(request, () =>
                {
                    return request.CreateResponse(HttpStatusCode.OK, _LoaiDinhMucRepository.GetAll());
                });
            }

            [Route("GetAllTrangThai")]
            [HttpGet]
            [Permission(Action = "Read", Function = "DXDM")]
            public HttpResponseMessage GetAllTrangThai(HttpRequestMessage request)
            {
                var lst = _DanhMucTrangThaiRepository.GetAll().ToList();
                return CreateHttpResponse(request, () =>
                {
                    return request.CreateResponse(HttpStatusCode.OK, _DanhMucTrangThaiRepository.GetAll());
                });
            }

            [Route("GetAllHieuLuc")]
            [HttpGet]
            [Permission(Action = "Read", Function = "DXDM")]
            public HttpResponseMessage GetAllHieuLuc(HttpRequestMessage request)
            {
                return CreateHttpResponse(request, () =>
                {
                    return request.CreateResponse(HttpStatusCode.OK, _portal_DanhMucHieuLucRepository.GetAll());
                });
            }

            private void BulkInsert(ExcelWorksheet sheet, int idDX)
            {
                try { 
                var type = typeof(Portal_DXHopDongGoiThau);
                DataTable table = new DataTable();
                table.Columns.Add("TenGoiThau", typeof(string));
                table.Columns.Add("GiaGoiThau", typeof(double));
                table.Columns.Add("GiaTrungThau", typeof(double));
                table.Columns.Add("HinhThucLuaChonNhaThau", typeof(string));
                table.Columns.Add("LinhVucDauThau", typeof(string));
                table.Columns.Add("LoaiHopDong", typeof(string));
                table.Columns.Add("GiaHopDong", typeof(double));
                table.Columns.Add("TinhChatHopDong", typeof(string));
                table.Columns.Add("SoHopDong", typeof(string));
                table.Columns.Add("NgayKyHopDong", typeof(string));
                table.Columns.Add("ThoiGianThucHienHopDong", typeof(string));
                table.Columns.Add("GiaTriQuyetToan", typeof(double));
                table.Columns.Add("GhiChu", typeof(string));
                table.Columns.Add("IDDuAn", typeof(int));

                var rowsCount = sheet.Dimension.End.Row;
                var start = 5;
                for (var i = start; i <= rowsCount; i++)
                {
                    var rng = sheet.Cells["A" + i + ":J" + i];
                    bool isMerge = rng.Merge;
                    if (!isMerge)
                    {
                        DataRow row = table.NewRow();
                        row["TenGoiThau"] = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString().Trim() : "";
                        row["GiaGoiThau"] = sheet.Cells[i, 3].Value != null ? Convert.ToDouble(sheet.Cells[i, 3].Value.ToString().Trim()) : 0;
                        row["GiaTrungThau"] = sheet.Cells[i, 5].Value != null ? Convert.ToDouble(sheet.Cells[i, 4].Value.ToString().Trim()) : 0;
                        row["HinhThucLuaChonNhaThau"] = sheet.Cells[i, 6].Value != null ? sheet.Cells[i, 5].Value.ToString().Trim() : "";
                        row["LinhVucDauThau"] = sheet.Cells[i, 7].Value != null ? sheet.Cells[i, 6].Value.ToString().Trim() : "";
                        row["LoaiHopDong"] = sheet.Cells[i, 8].Value != null ? sheet.Cells[i, 7].Value.ToString().Trim() : "";
                        row["GiaHopDong"] = sheet.Cells[i, 9].Value != null ? Convert.ToDouble(sheet.Cells[i, 8].Value.ToString().Trim()) : 0;
                        row["TinhChatHopDong"] = sheet.Cells[i, 9].Value != null ? sheet.Cells[i, 9].Value.ToString().Trim() : "";
                        row["SoHopDong"] = sheet.Cells[i, 10].Value != null ? sheet.Cells[i, 10].Value.ToString().Trim() : "";
                        row["NgayKyHopDong"] = sheet.Cells[i, 11].Value != null ? sheet.Cells[i, 11].Value.ToString().Trim() : "";
                        row["ThoiGianThucHienHopDong"] = sheet.Cells[i, 12].Value != null ? sheet.Cells[i, 12].Value.ToString().Trim() : "";
                        row["GiaTriQuyetToan"] = sheet.Cells[i, 13].Value != null ? Convert.ToDouble(sheet.Cells[i, 13].Value.ToString().Trim()) : 0;
                        row["GhiChu"] = sheet.Cells[i, 14].Value != null ? sheet.Cells[i, 14].Value.ToString().Trim() : "";
                        row["IDDuAn"] = idDX;
                        table.Rows.Add(row);
                    }
                }
                var dicMapping = new Dictionary<string, string>();
                for (int i = 0; i < 14; i++)
                {
                    var item = table.Columns[i].ColumnName;
                    dicMapping.Add(item, item);
                }
                BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                bulk.BulkInsert(type.Name, table);
                }
                catch (Exception ex)
                {
                    var aaa = ex.ToString();
                }
            }
        }
    }
}