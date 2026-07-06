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


    [RoutePrefix("api/portaldxgiamaythietbi")]
    [Authorize]
    public class PortalDXGiaMayThietBiController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly string[] arrIgnore;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_DXGiaMayThiCongRepository _portal_DXGiaMayThiCongRepository;
        private readonly IPortal_DXGiaMayThiCongTapTinRepository _Portal_DXGiaMayThiCongTapTinRepository;

        public PortalDXGiaMayThietBiController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
        IPortal_DXGiaMayThiCongRepository portal_DXGiaMayThiCongRepository,
         IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
         IPortal_LoaiDinhMucRepository LoaiDinhMucRepository,
         IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
         IPortal_DXGiaMayThiCongTapTinRepository Portal_DXGiaMayThiCongTapTinRepository,
        IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _portal_DXGiaMayThiCongRepository = portal_DXGiaMayThiCongRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _LoaiDinhMucRepository = LoaiDinhMucRepository;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _Portal_DXGiaMayThiCongTapTinRepository = Portal_DXGiaMayThiCongTapTinRepository;

        }
        [Route("getlistpaging")]
        [HttpGet]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                var query = _portal_DXGiaMayThiCongRepository.GetListPagging();
                if (filter != null)
                {
                    query = _portal_DXGiaMayThiCongRepository.GetListPagging().Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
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
                var model = _portal_DXGiaMayThiCongRepository.GetSingleById(id);
                var taptins = _Portal_DXGiaMayThiCongTapTinRepository.GetMulti(x => x.IDBangGia == id).ToList();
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
                    _portal_DXGiaMayThiCongRepository.Delete(id);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage Update(HttpRequestMessage request, Portal_DXGiaMayThiCongViewModel model)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var giaMayThiCong = _portal_DXGiaMayThiCongRepository.GetSingleById(model.Id);
                giaMayThiCong.UpdateDeXuatGiaMayThiCong(model);
                giaMayThiCong.UpdatedDate = DateTime.Now;
                giaMayThiCong.UpdatedBy = User.Identity.GetUserId();
                try
                {
                    _portal_DXGiaMayThiCongRepository.Update(giaMayThiCong);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.OK, "OK");
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                }
                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }

        [Route("thamkhao")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage ThamKhao(HttpRequestMessage request, Portal_DXGiaMayThiCongViewModel model)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var giaMayThiCong = _portal_DXGiaMayThiCongRepository.GetSingleById(model.Id);
                giaMayThiCong.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
                giaMayThiCong.UpdatedDate = DateTime.Now;
                giaMayThiCong.UpdatedBy = User.Identity.GetUserId();
                giaMayThiCong.ThamKhaoDate = DateTime.Now;
                giaMayThiCong.ThamKhaoBy = User.Identity.GetUserId();
                try
                {
                    string directory = string.Empty;
                    directory = "/";
                    string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), giaMayThiCong.DuongDanFile.Substring(1, giaMayThiCong.DuongDanFile.Length - 1));

                    using (FileStream templateDocumentStream = File.OpenRead(path))
                    {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets["GCM"];
                            if (sheet != null)
                            {
                                BulkInsert(sheet, giaMayThiCong.Id);
                                giaMayThiCong.DaImportFile = true;
                                giaMayThiCong.IdTrangThai = 1;
                                _unitOfWork.Commit();
                            }
                        }
                    }

                    _portal_DXGiaMayThiCongRepository.Update(giaMayThiCong);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                }
                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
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
                    var giaMayThiCong = _portal_DXGiaMayThiCongRepository.GetSingleById(id);
                    var httpRequest = HttpContext.Current.Request;
                    List<Portal_FileDeXuat> listFile = new List<Portal_FileDeXuat>();
                    if (httpRequest.Files.Count > 0)
                    {
                        var docfiles = new List<string>();
                        foreach (string file in httpRequest.Files)
                        {
                            var postedFile = httpRequest.Files[file];
                            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                            patchUpload = patchUpload + "/DeXuatGiaMayThiCong/";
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
                                if (!string.IsNullOrEmpty(giaMayThiCong.DuongDanFile))
                                {
                                    giaMayThiCong.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                }
                                else
                                {
                                    giaMayThiCong.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                }
                                _portal_DXGiaMayThiCongRepository.Update(giaMayThiCong);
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
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idGiaMayThiCong, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var giaMayThiCong = _portal_DXGiaMayThiCongRepository.GetSingleById(idGiaMayThiCong);
                    Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                    var filePath = portal_FileDeXuat.DuongDanFile;
                    if (File.Exists(filePath))
                    {
                        var arr = giaMayThiCong.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                        giaMayThiCong.DuongDanFile = string.Join(";", arr);
                        File.Delete(filePath);
                        _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                        _portal_DXGiaMayThiCongRepository.Update(giaMayThiCong);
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
        public string ExportExcelDeXuatDinhMuc(List<Portal_DXGiaVatLieuCommon> listDeXuatGiaMayThiCong)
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
            var documentName = $"dexuatgiamaythicong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDeXuatGiaMayThiCong)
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
            var type = typeof(Portal_DXCongViecGiaCaMayVaTBTC);
            DataTable table = new DataTable();
            table.Columns.Add("IDDeXuat", typeof(int));
            table.Columns.Add("Huyen", typeof(string));
            table.Columns.Add("MaHieu", typeof(string));
            table.Columns.Add("NhomMayVaThietBiThiCong", typeof(string));
            table.Columns.Add("MayVaThietBiThiCong", typeof(string));
            table.Columns.Add("SoCaNam", typeof(string));
            table.Columns.Add("KhauHao", typeof(string));
            table.Columns.Add("SuaChua", typeof(string));
            table.Columns.Add("ChiPhiKhac", typeof(string));
            table.Columns.Add("DinhMucTieuHaoNhienLieuNangLuong", typeof(string));
            table.Columns.Add("NhanCongDkMay", typeof(string));
            table.Columns.Add("NguyenGia", typeof(string));
            table.Columns.Add("CPNhienLieuNangLuong", typeof(string));
            table.Columns.Add("ChiNhanCongDieuKhienMay", typeof(string));
            table.Columns.Add("TongSo", typeof(string));

            var rowsCount = sheet.Dimension.End.Row;
            var dicHeaders = new Dictionary<int, string>();
            var lstproperties = type.GetProperties().ToList();
            var lstType = new List<Type>();
            var lstDisplayName = new List<string>();
            //foreach (var item1 in lstproperties)
            //{
            //    MemberInfo property = type.GetProperty(item1.Name);
            //    var dd = property.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute;
            //    var disPlayName = string.Empty;
            //    if (dd == null) continue;
            //    disPlayName = dd.Name;

            //    if (!string.IsNullOrEmpty(disPlayName) && !arrIgnore.Contains(disPlayName))
            //    {
            //        table.Columns.Add(item1.Name, Nullable.GetUnderlyingType(item1.PropertyType) ?? item1.PropertyType);
            //        lstType.Add(item1.PropertyType);
            //        lstDisplayName.Add(disPlayName);
            //    }
            //}
            var start = 8;
            var totalProp = 14;
            //for (var p = 1; p <= totalProp; p++)
            //{
            //    var value = sheet.Cells[rowHeader, p].Value;
            //    if (value != null) dicHeaders.Add(value.ToString().Trim(), p);
            //dicHeaders.Add(1, "Mã hiệu");
            //dicHeaders.Add(2, "Nhóm máy và thiết bị thi công");
            //dicHeaders.Add(3, "Máy và thiết bị thi công");
            //dicHeaders.Add(4, "Số ca năm");
            //dicHeaders.Add(5, "Khấu hao");
            //dicHeaders.Add(6, "Sửa chữa");
            //dicHeaders.Add(7, "Chi phí khác");
            //dicHeaders.Add(8, "Nhiên liệu");
            //dicHeaders.Add(9, "Số tiêu hao");
            //dicHeaders.Add(10, "Nhân công");
            //dicHeaders.Add(11, "Số tiêu hao");
            //dicHeaders.Add(12, "Nguyên giá");
            //dicHeaders.Add(13, "Chi phí nhiên liệu, năng lượng");
            //dicHeaders.Add(14, "Chi phí tiền lương");
            //dicHeaders.Add(15, "Tổng số");

            //}

            for (var i = start; i <= rowsCount; i++)
            {
                var rng = sheet.Cells["A" + i + ":N" + i];
                bool isMerge = rng.Merge;
                if (!isMerge)
                {
                    DataRow row = table.NewRow();
                    row["IDDeXuat"] = idDX;
                    row["Huyen"] = sheet.Cells[i, 1]?.Value ?? DBNull.Value;
                    row["MaHieu"] = sheet.Cells[i, 2]?.Value ?? DBNull.Value;
                    row["NhomMayVaThietBiThiCong"] = sheet.Cells[i, 3]?.Value ?? DBNull.Value;
                    row["MayVaThietBiThiCong"] = sheet.Cells[i, 4]?.Value ?? DBNull.Value;
                    row["SoCaNam"] = sheet.Cells[i, 5]?.Value ?? DBNull.Value;
                    row["KhauHao"] = sheet.Cells[i, 6]?.Value ?? DBNull.Value;
                    row["SuaChua"] = sheet.Cells[i, 7]?.Value ?? DBNull.Value;
                    row["ChiPhiKhac"] = sheet.Cells[i, 8]?.Value ?? DBNull.Value;
                    row["DinhMucTieuHaoNhienLieuNangLuong"] = sheet.Cells[i, 9]?.Value ?? DBNull.Value;
                    row["NhanCongDkMay"] = sheet.Cells[i, 10]?.Value ?? DBNull.Value;
                    row["NguyenGia"] = sheet.Cells[i, 11]?.Value ?? DBNull.Value;
                    row["CPNhienLieuNangLuong"] = sheet.Cells[i, 12]?.Value ?? DBNull.Value;
                    row["ChiNhanCongDieuKhienMay"] = sheet.Cells[i, 13]?.Value ?? DBNull.Value;
                    row["TongSo"] = sheet.Cells[i, 14]?.Value ?? DBNull.Value;
                    //for (var p = 0; p < totalProp; p++)
                    //{
                    //    var disPlayName = lstDisplayName[p];
                    //    var typepProp = lstType[p];
                    //    var name = table.Columns[p + 1].ColumnName;
                    //    if (dicHeaders.ContainsKey(p + 1))
                    //    {
                    //        row[name] = sheet.Cells[i, p + 1]?.Value ?? DBNull.Value;
                    //    }
                    //}
                    table.Rows.Add(row);
                }
            }
            var dicMapping = new Dictionary<string, string>();
            for (int i = 0; i <= totalProp; i++)
            {
                var item = table.Columns[i].ColumnName;
                dicMapping.Add(item, item);
            }
            BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
            bulk.BulkInsert(type.Name, table);
        }

        public class BaseDeXuat
        {
            public int Id { get; set; }
            public string Ten { get; set; }
            public string SoBanHanh { get; set; }
            public DateTime? NgayBanHanh { get; set; }
            public DateTime? HieuLuc { get; set; }
            public string DuongDanFile { get; set; }
            public string DuongDanFileEx { get; set; }
            public int IdCoQuanBanHanh { get; set; }
            public string TenCoQuanBanHanh { get; set; }
            public int IdHieuLucDinhMuc { get; set; }
            public int IdTrangThai { get; set; }
            public virtual Portal_DanhMucTrangThaiDinhMuc Portal_DanhMucTrangThaiDinhMuc { set; get; }
            public HttpPostedFileBase FileImport { get; set; }
            public HttpPostedFileBase FileImportEx { get; set; }
            public List<Portal_FileDeXuat> ListFile { get; set; }
            public bool DaImportFile { get; set; }
            public DateTime? CreatedDate { set; get; }
            public string CreatedBy { set; get; }
            public DateTime? UpdatedDate { set; get; }
            public string UpdatedBy { set; get; }
            public string MetaKeyword { set; get; }
            public string MetaDescription { set; get; }
            public bool Status { set; get; }
            public bool Delete { set; get; }
        }
    }
}