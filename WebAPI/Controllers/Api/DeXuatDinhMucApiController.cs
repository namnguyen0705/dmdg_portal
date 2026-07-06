using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common;
using Dapper;
using Data.Abstract;
using Data.Enum;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Api.DeXuatDinhMuc;
using WebAPI.Providers;
using WSClient;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/DeXuatDinhMucApi")]
    [Authorize]
    public class DeXuatDinhMucApiController : ApiControllerBase
    {
        private readonly IPortal_DinhMucRepository _dinhMucRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        public DeXuatDinhMucApiController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DinhMucRepository dinhMucRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository, ICoQuanBanHanhRepository coQuanBanHanhRepository, IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository, IPortal_FileDeXuatRepository portal_FileDeXuatRepository) : base(unitOfWork, errorRepository)
        {
            _dinhMucRepository = dinhMucRepository;
            _unitOfWork = unitOfWork;
            _LoaiDinhMucRepository = LoaiDinhMucRepository;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idLoaiDinhMuc = 0, int idTrangThaiDinhMuc = 0)
        {
            return CreateHttpResponse(request, () =>
            {
                filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                //var query = _dinhMucRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.TenDinhMuc) && x.TenDinhMuc.ToLower().Contains(filter))) && (idLoaiDinhMuc == 0 || x.IdLoaiDinhMuc == idLoaiDinhMuc) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), new string[] { "Portal_DanhMucHieuLucDinhMuc", "Portal_DanhMucTrangThaiDinhMuc" }).ToList();
                var queryAll = _dinhMucRepository.GetDinhMuc();
                var query = queryAll.Where(x => (string.IsNullOrEmpty(filter) || 
                (!string.IsNullOrEmpty(x.TenDinhMuc) && (x.TenDinhMuc + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && 
                (idLoaiDinhMuc == 0 || x.IdLoaiDinhMuc == idLoaiDinhMuc) && 
                (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc)).ToList();

                int totalRow = query.Count;
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);
                foreach (var item in model)
                {
                    if (!string.IsNullOrEmpty(item.DuongDanFile))
                    {
                        var lstFileId = item.DuongDanFile.Split(';');
                        item.ListFile = _portal_FileDeXuatRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).Select(x => new ListFileDeXuatCommon
                        {
                            Id = x.Id,
                            DuongDanFile = x.DuongDanFile,
                            TenFile = x.TenFile,
                            IsExcel = x.IsExcel,
                            DaImport = x.DaImport
                        }).ToList();
                    }
                }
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
                var model = _dinhMucRepository.GetSingleById(id);
                //var modelVm = Mapper.Map<Portal_DinhMuc, Portal_DinhMucViewModel>(model);
                //var congViecs = GetCongViec(model.IdLoaiDinhMuc, model.Id).ToList();
                var lstFileId = !string.IsNullOrEmpty(model.DuongDanFile) ? model.DuongDanFile.Split(';') : new string[] { };
                model.ListFile = _portal_FileDeXuatRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).ToList();
                response = request.CreateResponse(HttpStatusCode.OK, new { DinhMuc = model, CongViecs = new List<object>() });
                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage Update(HttpRequestMessage request, Portal_DinhMucViewModel model)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var dinhMuc = _dinhMucRepository.GetSingleById(model.Id);
                dinhMuc.UpdateDeXuatDinhMuc(model);
                dinhMuc.UpdatedDate = DateTime.Now;
                dinhMuc.UpdatedBy = User.Identity.GetUserId();
                _dinhMucRepository.Update(dinhMuc);
                //var typeCongViec = _dinhMucRepository.GetTypeDinhMuc(model.IdLoaiDinhMuc);
                // add,update cv

                try
                {

                    if (dinhMuc.IdTrangThaiDinhMuc != 2)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        string directory = string.Empty;
                        directory = patchUpload + "/DeXuatDinhMuc/";


                        int idFile = Convert.ToInt32(dinhMuc.DuongDanFile);
                        var fileDeXuat = _portal_FileDeXuatRepository.GetSingleByCondition(x => x.Id == idFile);
                        string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), fileDeXuat.TenFile);
                        
                        using (FileStream templateDocumentStream = File.OpenRead(path))
                        {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets.First();
                            if (sheet != null)
                            {
                                BulkInsert(dinhMuc.IdLoaiDinhMuc, sheet, dinhMuc.Id);
                                //Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(fileDeXuat.Portal_FileDeXuat.Id);
                                //if (portal_FileDeXuat != null)
                                //{
                                //    portal_FileDeXuat.DaImport = true;
                                //    _portal_FileDeXuatRepository.Update(portal_FileDeXuat);
                                //}
                                //dinhMuc.DaImportFile = true;
                                //_dinhMucRepository.Update(dinhMuc);
                                _unitOfWork.Commit();
                            }
                        }
                        }
                    }
                }
                catch(Exception ex)
                {
                    string aaaaaaaa = ex.ToString();
                }



                //if (model.CongViecDinhMucs != null && model.CongViecDinhMucs.Count > 0)
                //{
                //    var first = model.CongViecDinhMucs[0];
                //    var lstproperties = first.GetType().GetProperties().Where(x => !arrIgnore.Contains(x.Name)).ToList();
                //    var lstProp = typeCongViec.GetProperties().Where(x => !arrIgnore.Contains(x.Name) && x.Name != "Id").ToList();
                //    PropertyInfo propId = lstproperties.Find(x => x.Name == "Id");
                //    lstproperties.Remove(propId);
                //    foreach (var item in model.CongViecDinhMucs)
                //    {
                //        var idCV = propId.GetValue(item, null);
                //        if (int.TryParse(idCV.ToString(), out int id) && id != 0)
                //        {
                //            UpdateCVDinhMuc(item, model.IdLoaiDinhMuc, lstproperties, typeCongViec, id, lstProp);
                //        }
                //        else
                //        {
                //            AddCVDinhMuc(item, model.IdLoaiDinhMuc, lstproperties, typeCongViec, id, lstProp, model.Id);
                //        }
                //    }
                //}
                //// xóa cv
                //var lstIdCongViec = GetListIdCongViec(model.IdLoaiDinhMuc, model.Id);
                //var lstDelete = lstIdCongViec.Except(model.CongViecDinhMucs.Select(x => x.Id)).ToList();
                //if (lstDelete?.Count > 0)
                //{
                //    using (var conn = new SqlConnection(_connection))
                //    {
                //        if (conn.State == ConnectionState.Closed)
                //        {
                //            conn.Open();
                //        }
                //        foreach (var item in lstDelete)
                //        {
                //            var cmd = $"delete from {typeCongViec.Name} where Id = {item}";
                //            var comm = new SqlCommand(cmd, conn);
                //            comm.ExecuteNonQuery();
                //        }
                //        conn.Close();
                //    }
                //}
                _unitOfWork.Commit();
                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DXDM")]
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
                    _dinhMucRepository.Delete(id);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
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

        [Route("GetAllCoQuan")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetAllCoQuan(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                return request.CreateResponse(HttpStatusCode.OK, _coQuanBanHanhRepository.GetAll());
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

        [Route("ImportExcel")]
        [HttpPost]
        //[Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage ImportExcel(HttpRequestMessage request, FileFileDeXuat fileDeXuat)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var dinhMuc = _dinhMucRepository.GetSingleById(fileDeXuat.IdDinhMuc);
                    using (FileStream templateDocumentStream = File.OpenRead(fileDeXuat.Portal_FileDeXuat.DuongDanFile))
                    {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets.First();
                            if (sheet != null)
                            {
                                BulkInsert(dinhMuc.IdLoaiDinhMuc, sheet, fileDeXuat.IdDinhMuc);
                                Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(fileDeXuat.Portal_FileDeXuat.Id);
                                if(portal_FileDeXuat != null)
                                {
                                    portal_FileDeXuat.DaImport = true;
                                    _portal_FileDeXuatRepository.Update(portal_FileDeXuat);
                                }
                                dinhMuc.DaImportFile = true;
                                _dinhMucRepository.Update(dinhMuc);
                                _unitOfWork.Commit();
                            }
                        }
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

        private void BulkInsert(int idLoai, ExcelWorksheet sheet, int idDinhMuc)
        {
            var type = _dinhMucRepository.GetTypeDinhMuc(idLoai);
            DataTable table = new DataTable();
            table.Columns.Add("IdDinhMuc", typeof(int));
            var rowsCount = sheet.Dimension.End.Row;
            var dicHeaders = new Dictionary<string, int>();
            var lstproperties = type.GetProperties().ToList();
            var lstType = new List<Type>();
            var lstDisplayName = new List<string>();
            foreach (var item1 in lstproperties)
            {
                MemberInfo property = type.GetProperty(item1.Name);
                var dd = property.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute;
                var disPlayName = string.Empty;
                if (dd == null) continue;
                disPlayName = dd.Name;

                if (!string.IsNullOrEmpty(disPlayName) && !arrIgnore.Contains(disPlayName))
                {
                    table.Columns.Add(item1.Name, Nullable.GetUnderlyingType(item1.PropertyType) ?? item1.PropertyType);
                    lstType.Add(item1.PropertyType);
                    lstDisplayName.Add(disPlayName);
                }
            }
            var rowHeader = 13;
            var start = 14;
            var totalProp = lstDisplayName.Count;
            for (var p = 1; p <= totalProp; p++)
            {
                var value = sheet.Cells[rowHeader, p].Value;
                if (value != null) dicHeaders.Add(value.ToString().Trim(), p);
            }

            if (idLoai == (int)EDeXuatDinhMuc.DinhMucChiPhiQuanLy)
            {
                dicHeaders.Remove("Hệ số điều chỉnh");
                dicHeaders.Add("Hệ số điều chỉnh Hệ số thứ 1", totalProp);
                dicHeaders.Add("Hệ số điều chỉnh Hệ số thứ 2", totalProp + 1);
                dicHeaders.Add("Hệ số điều chỉnh Hệ số thứ n", totalProp + 2);
                start = 15;
            }

            for (var i = start; i <= rowsCount; i++)
            {
                DataRow row = table.NewRow();
                row["IdDinhMuc"] = idDinhMuc;
                for (var p = 0; p < totalProp; p++)
                {
                    var disPlayName = lstDisplayName[p];
                    var typepProp = lstType[p];
                    var name = table.Columns[p + 1].ColumnName;
                    if (dicHeaders.ContainsKey(disPlayName))
                    {
                        row[name] = sheet.Cells[i, dicHeaders[disPlayName]]?.Value ?? DBNull.Value;
                    }
                }
                table.Rows.Add(row);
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

        private IEnumerable<object> GetCongViec(int idLoaiDinhMuc, int idDinhMuc)
        {
            var typeCongViec = _dinhMucRepository.GetTypeDinhMuc(idLoaiDinhMuc);
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var result = conn.Query<object>($"select * from {typeCongViec.Name} where IdDinhMuc = {idDinhMuc} ORDER BY [Order] ASC",
                    CommandType.Text);
                conn.Close();
                return result;
            }
        }

        private IEnumerable<int> GetListIdCongViec(int idLoaiDinhMuc, int idDinhMuc)
        {
            return CongViecDinhMucHelper.GetListIdCongViec(idLoaiDinhMuc, idDinhMuc, _dinhMucRepository);
        }

        private void UpdateCVDinhMuc(Portal_CongViecDinhMucViewModel congViec, int idLoai, List<PropertyInfo> lstproperties, Type typeCongViec, int id, List<PropertyInfo> lstprop)
        {
            CongViecDinhMucHelper.UpdateCVDinhMuc(congViec, idLoai, lstproperties, typeCongViec, id, lstprop);
        }

        private void AddCVDinhMuc(Portal_CongViecDinhMucViewModel congViec, int idLoai, List<PropertyInfo> lstproperties, Type typeCongViec, int id, List<PropertyInfo> lstprop, int idDinhMuc)
        {
            CongViecDinhMucHelper.AddCVDinhMuc(congViec, idLoai, lstproperties, typeCongViec, id, lstprop,idDinhMuc);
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
                    var dinhMuc = _dinhMucRepository.GetSingleById(id);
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
                                if (!string.IsNullOrEmpty(dinhMuc.DuongDanFile))
                                {
                                    dinhMuc.DuongDanFile += $";{portal_FileDeXuat.Id}";                               
                                }
                                else
                                {
                                    dinhMuc.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                }
                                _dinhMucRepository.Update(dinhMuc);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                return request.CreateResponse(HttpStatusCode.BadRequest, "File đã tồn tại");
                            }
                        }
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, new { success=true, ListFile= listFile });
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
        public HttpResponseMessage DeleteFile(HttpRequestMessage request,int idDinhMuc,int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var dinhMuc = _dinhMucRepository.GetSingleById(idDinhMuc);
                    Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                    var filePath = portal_FileDeXuat.DuongDanFile;
                    if (File.Exists(filePath))
                    {
                        var arr = dinhMuc.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                        dinhMuc.DuongDanFile = string.Join(";", arr);
                        File.Delete(filePath);
                        _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                        _dinhMucRepository.Update(dinhMuc);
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
        public string ExportExcelDeXuatDinhMuc(List<Portal_DinhMucViewModel> listDeXuatDinhMuc)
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
                            sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh.ToString();
                            sheet.Cells[rowIndex, 4].Value = chiTiet.TenDinhMuc;
                            sheet.Cells[rowIndex, 5].Value = from tinh in dmTinhs
                                                             where tinh.IDTinh == chiTiet.IdCoQuanBanHanh
                                                             select tinh.Ten;
                            sheet.Cells[rowIndex, 6].Value = ""; // chưa có dữ liệu trong model
                            sheet.Cells[rowIndex, 7].Value = from item in danhmuc
                                                             where item.Id == chiTiet.IdTrangThaiDinhMuc
                                                             select item.TenTrangThai;

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:G" + rowIndex])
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
    }
}