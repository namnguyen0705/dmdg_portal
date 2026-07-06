using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuat;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models.DeXuat;
using WebAPI.Providers;
using WSClient;

namespace WebAPI.Controllers.Api.DeXuat
{
    [RoutePrefix("api/portaldxdinhmuc")]
    [Authorize]
    public class PortalDXDinhMucController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly string[] arrIgnore;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_DXDinhMucRepository _portal_DXDinhMucRepository;
        private readonly IPortal_DXCMDinhMucRepository _portal_DXCMDinhMucRepository;
        private readonly IPortal_DXDinhMucTapTinRepository _portal_DXDinhMucTapTinRepository;

        public PortalDXDinhMucController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPortal_DXDinhMucRepository portal_DXDinhMucRepository,
        IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
        IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository,
        IPortal_DXDinhMucTapTinRepository portal_DXDinhMucTapTinRepository,
        IPortal_DXCMDinhMucRepository portal_DXCMDinhMucRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _portal_DXDinhMucRepository = portal_DXDinhMucRepository;
             _portal_DXDinhMucTapTinRepository = portal_DXDinhMucTapTinRepository;
            _LoaiDinhMucRepository = LoaiDinhMucRepository;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            _portal_DXCMDinhMucRepository = portal_DXCMDinhMucRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;

        }
        [Route("getlistpaging")]
        [HttpGet]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                string[] includes = new string[] { "Portal_DanhMucTrangThaiDinhMuc" };
                filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                var query = _portal_DXDinhMucRepository.GetListPagging().Where(x => (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
                if (filter != null && filter != "")
                {
                    query = query.Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter)))).ToList();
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
                var model = _portal_DXDinhMucRepository.GetSingleById(id);
                var taptins = _portal_DXDinhMucTapTinRepository.GetMulti(x => x.IDDinhMuc == id).ToList();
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
                    _portal_DXCMDinhMucRepository.DeleteMulti(x => x.IdDinhMuc == id);
                    _portal_DXDinhMucRepository.Delete(id);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPost]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request, Portal_DXDinhMucViewModel model)
        {

            var donGia = _portal_DXDinhMucRepository.GetSingleById(model.Id);
            donGia.Ten = model.Ten;
            donGia.TenCoQuanBanHanh = model.TenCoQuanBanHanh;
            if (model.NgayBanHanh != null)
            {
                donGia.NgayBanHanh = DateTime.ParseExact(model.NgayBanHanh, "dd/mm/yyyy", CultureInfo.InvariantCulture);
            }
            donGia.SoBanHanh = model.SoBanHanh;
            if (model.HieuLuc != null)
            {
                donGia.HieuLuc = DateTime.ParseExact(model.HieuLuc, "dd/mm/yyyy", CultureInfo.InvariantCulture);
            }
            donGia.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
            donGia.UpdatedDate = DateTime.Now;
            donGia.UpdatedBy = User.Identity.GetUserId();
            try
            {
                _portal_DXDinhMucRepository.Update(donGia);
                _unitOfWork.Commit();

                return request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception ex)
            {
                return request.CreateResponse(HttpStatusCode.InternalServerError, ex.ToString());
            }

        }

        [Route("thamkhao")]
        [HttpPost]
        public async Task<HttpResponseMessage> ThamKhao(HttpRequestMessage request, Portal_DXDinhMucViewModel model)
        {
            
            var dm = _portal_DXDinhMucRepository.GetSingleById(model.Id);

            using (var connn = new SqlConnection(_connection))
            {
                string sql = "delete h from Portal_DXHPDinhMuc h left join Portal_DXCVDinhMuc c on h.IdCongViec = c.Id left join Portal_DXCMDinhMuc m on c.IDChuongMuc = m.Id where m.IdDinhMuc = " + dm.Id  + ";" +
                    "delete c from Portal_DXCVDinhMuc c left join Portal_DXCMDinhMuc m on c.IDChuongMuc = m.Id where m.IdDinhMuc = " + dm.Id + ";" +
                    "delete from Portal_DXCMDinhMuc where IdDinhMuc = " + dm.Id + ";";
                connn.Query(sql);
            }

            dm.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
            dm.UpdatedDate = DateTime.Now;
            dm.UpdatedBy = User.Identity.GetUserId();
            dm.ThamKhaoBy = User.Identity.GetUserId();
            dm.ThamKhaoDate = DateTime.Now;
            try
            {
                string directory = string.Empty;
                directory = "/";
                string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), dm.DuongDanFile.Substring(1, dm.DuongDanFile.Length - 1));

                using (FileStream templateDocumentStream = File.OpenRead(path))
                {
                    using (var package = new ExcelPackage(templateDocumentStream))
                    {
                        ExcelWorksheet sheet = package.Workbook.Worksheets["DM1"];
                        Dictionary<string, int> dicChuongMuc = new Dictionary<string, int>();
                        if (sheet != null)
                        {
                            //using (var conn = new SqlConnection(_connection))
                            //{
                            var type = typeof(Portal_DXCongViecNhanCong);
                            DataTable table = new DataTable();
                            table.Columns.Add("IDDeXuat", typeof(int));
                            var rowsCount = sheet.Dimension.End.Row;
                            var dicHeaders = new Dictionary<string, int>();
                            var lstType = new List<Type>();
                            var lstDisplayName = new List<string>();
                            var start = 6;
                            List<DXExChuongMucDG> lstExChuongMuc = new List<DXExChuongMucDG>();
                            for (var i = start; i <= rowsCount; i++)
                            {
                                var szMa = sheet.Cells[i, 1].Value != null ? sheet.Cells[i, 1].Value.ToString() : "";
                                var szTen = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                                var szNoiDung = sheet.Cells[i, 3].Value != null ? sheet.Cells[i, 3].Value.ToString() : "";
                                var szGhiChu = sheet.Cells[i, 4].Value != null ? sheet.Cells[i, 4].Value.ToString() : "";
                                var szMaCha = sheet.Cells[i, 5].Value != null ? sheet.Cells[i, 5].Value.ToString() : null;
                                lstExChuongMuc.Add(new DXExChuongMucDG
                                {
                                    Ma = szMa,
                                    Ten = szTen,
                                    NoiDung = szNoiDung,
                                    GhiChu = szGhiChu,
                                    MaCha = szMaCha,
                                });
                            }
                            var lstRoot = lstExChuongMuc.Where(x => x.MaCha == null).ToList();
                            foreach (var root in lstRoot)
                            {
                                Portal_DXCMDinhMuc newDB = new Portal_DXCMDinhMuc
                                {
                                    IdDinhMuc = dm.Id,
                                    ParentId = null,
                                    Ma = root.Ma,
                                    Ten = root.Ten,
                                    NoiDung = root.NoiDung,
                                    CreatedBy = User.Identity.GetUserId(),
                                    Status = true
                                };
                                _portal_DXCMDinhMucRepository.Add(newDB);
                                _unitOfWork.Commit();
                                dicChuongMuc.Add(root.Ma.Trim(), newDB.Id);

                                var lstChild = lstExChuongMuc.Where(x => x.MaCha == root.Ma).ToList();
                                if (lstChild.Count() > 0)
                                {
                                    InsertChildChuongMuc(dicChuongMuc, lstExChuongMuc, lstChild, dm.Id, newDB.Id);
                                }
                            }
                            //}
                            dm.DaImportFile = true;
                            dm.IdTrangThai = 1;
                            _unitOfWork.Commit();
                        }
                        ExcelWorksheet sheetCV = package.Workbook.Worksheets["DM2"];
                        string szMaCVCurrent = "";
                        if (sheetCV != null)
                        {
                            using (var conn = new SqlConnection(_connection))
                            {
                                DataTable table = new DataTable();
                                table.Columns.Add("IDChuongMuc", typeof(int));
                                table.Columns.Add("Ma", typeof(string));
                                table.Columns.Add("Ten", typeof(string));
                                table.Columns.Add("DonVi", typeof(string));

                                var rowsCount = sheetCV.Dimension.End.Row;
                                var start = 6;
                                string maCurrent = "";
                                List<DXHPDinhMuc> lstDXHPDinhMuc = new List<DXHPDinhMuc>();
                                
                                for (var i = start; i <= rowsCount; i++)
                                {
                                    var szMaCM = sheetCV.Cells[i, 1].Value != null ? sheetCV.Cells[i, 1].Value.ToString().Trim() : "";

                                    var szMaCV = sheetCV.Cells[i, 2].Value != null ? sheetCV.Cells[i, 2].Value.ToString().Trim() : "";
                                    if (szMaCV != null && szMaCV != "")
                                        szMaCVCurrent = szMaCV;

                                    
                                    
                                    var szTenTPHP = sheetCV.Cells[i, 5].Value != null ? sheetCV.Cells[i, 5].Value.ToString().Trim() : "";
                                    if (szMaCM != "")
                                    {
                                        if (dicChuongMuc.ContainsKey(szMaCM))
                                        {
                                            maCurrent = szMaCM;
                                            DataRow row = table.NewRow();
                                            var szMa = sheetCV.Cells[i, 2].Value != null ? sheetCV.Cells[i, 2].Value.ToString() : "";
                                            var szTen = sheetCV.Cells[i, 3].Value != null ? sheetCV.Cells[i, 3].Value.ToString() : "";
                                            var szDonVi = sheetCV.Cells[i, 4].Value != null ? sheetCV.Cells[i, 4].Value.ToString() : "";
                                            row["IDChuongMuc"] = dicChuongMuc[szMaCM];
                                            row["Ma"] = szMa;
                                            row["Ten"] = szTen;
                                            row["DonVi"] = szDonVi;
                                            table.Rows.Add(row);
                                        }
                                    }
                                    else if (szTenTPHP != "")
                                    {
                                        int nLoai = 1;
                                        string loai = sheetCV.Cells[i, 8].Value != null ? sheetCV.Cells[i, 8].Value.ToString() : "";
                                        switch (loai)
                                        {
                                            case "VL":
                                                {
                                                    nLoai = 1;
                                                    break;
                                                }
                                            case "NC":
                                                {
                                                    nLoai = 2;
                                                    break;
                                                }
                                            case "M":
                                                {
                                                    nLoai = 3;
                                                    break;
                                                }

                                        }
                                        lstDXHPDinhMuc.Add(new DXHPDinhMuc
                                        {
                                            MaCV = szMaCVCurrent,
                                            ThanhPhanHaoPhi = szTenTPHP,
                                            DonVi = sheetCV.Cells[i, 6].Value != null ? sheetCV.Cells[i, 6].Value.ToString() : "",
                                            KhoiLuong = sheetCV.Cells[i, 7].Value != null ? Convert.ToDouble(sheetCV.Cells[i, 7].Value.ToString()) : 0,
                                            LoaiHaoPhi = nLoai
                                        });
                                    }

                                }
                                var dicMapping = new Dictionary<string, string>();
                                for (int i = 0; i <= 3; i++)
                                {
                                    var item = table.Columns[i].ColumnName;
                                    dicMapping.Add(item, item);
                                }

                                BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                                bulk.BulkInsert("Portal_DXCVDinhMuc", table);

                                string sql = "select  c.Id,  c.Ma from Portal_DXCVDinhMuc c left join Portal_DXCMDinhMuc m on c.IDChuongMuc = m.Id where m.IdDinhMuc = " + dm.Id;
                                var cvInserted = conn.Query<DXCVDinhMuc>(sql).ToDictionary(x => x.Ma, x=> x.Id);

                                DataTable tableHP = new DataTable();
                                tableHP.Columns.Add("Ten", typeof(string));
                                tableHP.Columns.Add("DonVi", typeof(string));
                                tableHP.Columns.Add("KhoiLuong", typeof(float));
                                tableHP.Columns.Add("LoaiHaoPhi", typeof(int));
                                tableHP.Columns.Add("IDCongViec", typeof(int));
                                try
                                {
                                    foreach (var item in lstDXHPDinhMuc)
                                    {
                                        if (cvInserted.ContainsKey(item.MaCV))
                                        {
                                            DataRow row = tableHP.NewRow();
                                            row["Ten"] = item.ThanhPhanHaoPhi;
                                            row["DonVi"] = item.DonVi;
                                            row["KhoiLuong"] = Math.Round(item.KhoiLuong,2);
                                            row["LoaiHaoPhi"] = item.LoaiHaoPhi;
                                            row["IDCongViec"] = cvInserted[item.MaCV];
                                            tableHP.Rows.Add(row);
                                        }
                                    }
                                    var dicMappingHP = new Dictionary<string, string>();
                                    for (int i = 0; i <= 4; i++)
                                    {
                                        var item = tableHP.Columns[i].ColumnName;
                                        dicMappingHP.Add(item, item);
                                    }

                                    BulkUploaderToDb bulkHP = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMappingHP);
                                    bulkHP.BulkInsert("Portal_DXHPDinhMuc", tableHP);
                                }catch(Exception ex)
                                {
                                    string aaaa = ex.ToString();
                                }
                            }
                        }
                    }
                }
                dm.DaImportFile = true;
                _portal_DXDinhMucRepository.Update(dm);
                _unitOfWork.Commit();

                return request.CreateResponse(HttpStatusCode.OK, "OK");
            }
            catch (Exception ex)
            {
                return request.CreateResponse(HttpStatusCode.InternalServerError, ex.ToString());
            }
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
                    var donGia = _portal_DXDinhMucRepository.GetSingleById(id);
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
                                //_portal_FileDeXuatRepository.Add(portal_FileDeXuat);
                                //_portal_FileDeXuatRepository.SaveChange();
                                listFile.Add(portal_FileDeXuat);
                                if (!string.IsNullOrEmpty(donGia.DuongDanFile))
                                {
                                    donGia.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                }
                                else
                                {
                                    donGia.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                }
                                _portal_DXDinhMucRepository.Update(donGia);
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
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idDinhMuc, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var donGia = _portal_DXDinhMucRepository.GetSingleById(idDinhMuc);
                    //Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                    //var filePath = portal_FileDeXuat.DuongDanFile;
                    //if (File.Exists(filePath))
                    //{
                    //    var arr = donGia.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                    //    donGia.DuongDanFile = string.Join(";", arr);
                    //    File.Delete(filePath);
                    //    _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                    //    _portal_DXDinhMucRepository.Update(donGia);
                    //    _unitOfWork.Commit();
                    //}
                    //else
                    //{
                    //    return request.CreateResponse(HttpStatusCode.BadRequest, "File không tồn tại");
                    //}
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
        public string ExportExcelDeXuatDinhMuc(List<Portal_DXDinhMucCommon> listDeXuatDinhMuc)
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
            var documentName = $"dexuatdinhmuc-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDeXuatDinhMuc)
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
        [HttpGet]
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


        private async Task InsertChildChuongMuc(Dictionary<string, int> dicChuongMuc, List<DXExChuongMucDG> chuongMucs, List<DXExChuongMucDG> childs, int IdDinhMuc, int idParent)
        {
            foreach (var child in childs)
            {
                //var paramaters = new DynamicParameters();
                //paramaters.Add("@IdDinhMuc", IdDinhMuc);
                //paramaters.Add("@ParentId", idParent);
                //paramaters.Add("@Ma", child.Ma);
                //paramaters.Add("@Ten", child.Ten);
                //paramaters.Add("@NoiDung", child.GhiChu);
                //paramaters.Add("@CreatedBy", User.Identity.GetUserId());
                //paramaters.Add("@Status", 1);
                //paramaters.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
                //await conn.ExecuteAsync("DXDinhMucChuongMuc_Insert", paramaters, null, null,
                //    CommandType.StoredProcedure);
                //var newId = paramaters.Get<int>("@Id");

                Portal_DXCMDinhMuc newDB = new Portal_DXCMDinhMuc
                {
                    IdDinhMuc = IdDinhMuc,
                    ParentId = idParent,
                    Ma = child.Ma,
                    Ten = child.Ten,
                    NoiDung = child.NoiDung,
                    CreatedBy = User.Identity.GetUserId(),
                    Status = true
                };
                _portal_DXCMDinhMucRepository.Add(newDB);
                _unitOfWork.Commit();

                dicChuongMuc.Add(child.Ma.Trim(), newDB.Id);

                var lstChild = chuongMucs.Where(x => x.MaCha == child.Ma).ToList();
                if (lstChild.Count() > 0)
                {
                    InsertChildChuongMuc(dicChuongMuc, chuongMucs, lstChild, IdDinhMuc, newDB.Id);
                }
            }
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

        public class DXExChuongMucDG
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string NoiDung { get; set; }
            public string GhiChu { get; set; }
            public string CongViecLienQuan { get; set; }
            public string MaCha { get; set; }
        }

        public class DXHPDinhMuc
        {
            public string MaCV { get; set; }
            public string ThanhPhanHaoPhi { get; set; }
            public string DonVi { get; set; }
            public double KhoiLuong { get; set; }
            public int LoaiHaoPhi { get; set; }
        }
        public class DXCVDinhMuc
        {
            public string Ma { get; set; }
            public int Id { get; set; }
        }
    }
}