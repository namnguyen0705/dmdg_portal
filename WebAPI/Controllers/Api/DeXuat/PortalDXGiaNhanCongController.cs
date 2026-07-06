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

    [RoutePrefix("api/portaldxgianhancong")]
    [Authorize]
    public class PortalDXGiaNhanCongController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly string[] arrIgnore;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_DXGiaNhanCongRepository _portal_DXGiaNhanCongRepository;
        private readonly IPortal_DXGiaNhanCongTapTinRepository _Portal_DXGiaNhanCongTapTinRepository;

        public PortalDXGiaNhanCongController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
        IPortal_DXGiaNhanCongRepository portal_DXGiaNhanCongRepository,
         IPortal_FileDeXuatRepository portal_FileDeXuatRepository, 
         IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, 
         IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
         IPortal_DXGiaNhanCongTapTinRepository Portal_DXGiaNhanCongTapTinRepository,
        IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _portal_DXGiaNhanCongRepository = portal_DXGiaNhanCongRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _LoaiDinhMucRepository = LoaiDinhMucRepository;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
            _Portal_DXGiaNhanCongTapTinRepository = Portal_DXGiaNhanCongTapTinRepository;

        }
        [Route("getlistpaging")]
        [HttpGet]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                
                filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                var query = _portal_DXGiaNhanCongRepository.GetListPagging();
                if (filter != null)
                {
                    query = _portal_DXGiaNhanCongRepository.GetListPagging().Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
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
                var model = _portal_DXGiaNhanCongRepository.GetSingleById(id);
                var taptins = _Portal_DXGiaNhanCongTapTinRepository.GetMulti(x => x.IDBangGia == id).ToList();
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
                    _portal_DXGiaNhanCongRepository.Delete(id);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage Update(HttpRequestMessage request, Portal_DXGiaNhanCongViewModel model)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var giaNhanCong = _portal_DXGiaNhanCongRepository.GetSingleById(model.Id);
                giaNhanCong.UpdateDeXuatGiaNhanCong(model);
                giaNhanCong.UpdatedDate = DateTime.Now;
                giaNhanCong.UpdatedBy = User.Identity.GetUserId();

                try
                {
                    _portal_DXGiaNhanCongRepository.Update(giaNhanCong);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                }
                return response;
            });
        }

        [Route("thamkhao")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage ThamKhao(HttpRequestMessage request, Portal_DXGiaNhanCongViewModel model)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var giaNhanCong = _portal_DXGiaNhanCongRepository.GetSingleById(model.Id);
                giaNhanCong.UpdatedDate = DateTime.Now;
                giaNhanCong.UpdatedBy = User.Identity.GetUserId();
                giaNhanCong.ThamKhaoDate = DateTime.Now;
                giaNhanCong.ThamKhaoBy = User.Identity.GetUserId();
                try
                {
                    string directory = string.Empty;
                    directory = "/";
                    string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), giaNhanCong.DuongDanFile.Substring(1, giaNhanCong.DuongDanFile.Length - 1));
                    
                    using (FileStream templateDocumentStream = File.OpenRead(path))
                    {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets["NCXD"];
                            if (sheet != null)
                            {
                                BulkInsert(sheet, giaNhanCong.Id);
                                giaNhanCong.DaImportFile = true;
                                giaNhanCong.IdTrangThai = 1;
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    _portal_DXGiaNhanCongRepository.Update(giaNhanCong);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                catch (Exception ex)
                {
                    string aaaaaaaa = ex.ToString();
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                }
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
                    var giaNhanCong = _portal_DXGiaNhanCongRepository.GetSingleById(id);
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
                                if (!string.IsNullOrEmpty(giaNhanCong.DuongDanFile))
                                {
                                    giaNhanCong.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                }
                                else
                                {
                                    giaNhanCong.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                }
                                _portal_DXGiaNhanCongRepository.Update(giaNhanCong);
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
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idGiaNhanCong, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var giaNhanCong = _portal_DXGiaNhanCongRepository.GetSingleById(idGiaNhanCong);
                    Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                    var filePath = portal_FileDeXuat.DuongDanFile;
                    if (File.Exists(filePath))
                    {
                        var arr = giaNhanCong.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                        giaNhanCong.DuongDanFile = string.Join(";", arr);
                        File.Delete(filePath);
                        _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                        _portal_DXGiaNhanCongRepository.Update(giaNhanCong);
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
        public string ExportExcelDeXuatDinhMuc(List<Portal_DXGiaVatLieuCommon> listDeXuatGiaNhanCong)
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
            var documentName = $"dexuatgianhancong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDeXuatGiaNhanCong)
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
        //            var giaNhanCong = _portal_DXGiaNhanCongRepository.GetSingleById(fileDeXuat.IdDinhMuc);
        //            using (FileStream templateDocumentStream = File.OpenRead(fileDeXuat.Portal_FileDeXuat.DuongDanFile))
        //            {
        //                using (var package = new ExcelPackage(templateDocumentStream))
        //                {
        //                    ExcelWorksheet sheet = package.Workbook.Worksheets.First();
        //                    if (sheet != null)
        //                    {
        //                        BulkInsert(giaNhanCong.Id, sheet, fileDeXuat.IdDinhMuc);
        //                        Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(fileDeXuat.Portal_FileDeXuat.Id);
        //                        if (portal_FileDeXuat != null)
        //                        {
        //                            portal_FileDeXuat.DaImport = true;
        //                            _portal_FileDeXuatRepository.Update(portal_FileDeXuat);
        //                        }
        //                        giaNhanCong.DaImportFile = true;
        //                        _portal_DXGiaNhanCongRepository.Update(giaNhanCong);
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
            var type = typeof(Portal_DXCongViecNhanCong);
            DataTable table = new DataTable();
            //table.Columns.Add("Id", typeof(int));
            table.Columns.Add("IDDeXuat", typeof(int));
            table.Columns.Add("MaHieu", typeof(string));
            table.Columns.Add("Vung", typeof(string));
            table.Columns.Add("KhuVuc", typeof(string));
            table.Columns.Add("Huyen", typeof(string));
            table.Columns.Add("Nhom", typeof(string));
            table.Columns.Add("Ten", typeof(string));
            table.Columns.Add("CapBac", typeof(string));
            table.Columns.Add("HeSoCapBac", typeof(string));
            table.Columns.Add("TrinhDo", typeof(string));
            table.Columns.Add("DieuKienLamViec", typeof(string));
            table.Columns.Add("DonVi", typeof(string));
            table.Columns.Add("DonGia", typeof(string));


            var rowsCount = sheet.Dimension.End.Row;
            var dicHeaders = new Dictionary<string, int>();
            var lstproperties = type.GetProperties().ToList();
            var lstType = new List<Type>();
            var lstDisplayName = new List<string>();
          
            var start = 6;

            for (var i = start; i <= rowsCount; i++)
            {
                var rng = sheet.Cells["A" + i + ":L" + i];
                bool isMerge = rng.Merge;
                if (!isMerge)
                {
                    DataRow row = table.NewRow();
                    row["IDDeXuat"] = idDX;
                    row["MaHieu"] = sheet.Cells[i, 1]?.Value ?? DBNull.Value;
                    row["Vung"] = sheet.Cells[i, 2]?.Value ?? DBNull.Value;
                    row["KhuVuc"] = sheet.Cells[i, 3]?.Value ?? DBNull.Value;
                    row["Huyen"] = sheet.Cells[i, 4]?.Value ?? DBNull.Value;
                    row["Nhom"] = sheet.Cells[i, 5]?.Value ?? DBNull.Value;
                    row["Ten"] = sheet.Cells[i, 6]?.Value ?? DBNull.Value;
                    row["CapBac"] = sheet.Cells[i, 7]?.Value ?? DBNull.Value;
                    row["HeSoCapBac"] = sheet.Cells[i, 8]?.Value ?? DBNull.Value;
                    row["TrinhDo"] = sheet.Cells[i, 9]?.Value ?? DBNull.Value;
                    row["DieuKienLamViec"] = sheet.Cells[i, 10]?.Value ?? DBNull.Value;
                    row["DonVi"] = sheet.Cells[i, 11]?.Value ?? DBNull.Value;
                    row["DonGia"] = sheet.Cells[i, 12]?.Value ?? DBNull.Value;
                    
                    table.Rows.Add(row);
                }
            }
            var dicMapping = new Dictionary<string, string>();
            for (int i = 0; i <= 12; i++)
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