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
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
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

        [RoutePrefix("api/portaldxchisogia")]
        [Authorize]
        public class PortalDXChiSoGiaController : ApiControllerBase
        {
            readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
            string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
            private readonly string[] arrIgnore;
            private readonly IUnitOfWork _unitOfWork;
            private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
            private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
            private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
            private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
            private readonly IPortal_DXChiSoGiaRepository _portal_DXChiSoGiaRepository;
            private readonly IPortal_DXChiSoGiaTapTinRepository _portal_DXChiSoGiaTapTinRepository;


            public PortalDXChiSoGiaController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DXChiSoGiaRepository portal_DXChiSoGiaRepository,
             IPortal_FileDeXuatRepository portal_FileDeXuatRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository,
             IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
             IPortal_DXChiSoGiaTapTinRepository portal_DXChiSoGiaTapTinRepository,
            IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository) : base(unitOfWork, errorRepository)
            {
                _unitOfWork = unitOfWork;
                _portal_DXChiSoGiaRepository = portal_DXChiSoGiaRepository;
                _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
                _LoaiDinhMucRepository = LoaiDinhMucRepository;
                _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
                _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
                _portal_DXChiSoGiaTapTinRepository = portal_DXChiSoGiaTapTinRepository;
                arrIgnore = CongViecDinhMucHelper.arrIgnore;

            }
            [Route("getlistpaging")]
            [HttpGet]
            public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
            {
                return CreateHttpResponse(request, () =>
                {
                    filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                    var query = _portal_DXChiSoGiaRepository.GetListPagging();
                    if (filter != null)
                    {
                        query = _portal_DXChiSoGiaRepository.GetListPagging().Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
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
                    var model = _portal_DXChiSoGiaRepository.GetSingleById(id);
                    var taptins = _portal_DXChiSoGiaTapTinRepository.GetMulti(x => x.IDChiSoGia == id).ToList();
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
                        _portal_DXChiSoGiaRepository.Delete(id);
                        _unitOfWork.Commit();
                        response = request.CreateResponse(HttpStatusCode.Created, id);
                    }

                    return response;
                });
            }

            [Route("update")]
            [HttpPut]
            //[Permission(Action = "Update", Function = "DXDM")]
            public HttpResponseMessage Update(HttpRequestMessage request, Portal_DXChiSoGiaViewModel model)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response;
                    var ChiSoGia = _portal_DXChiSoGiaRepository.GetSingleById(model.Id);
                    ChiSoGia.UpdateDeXuatChiSoGia(model);
                    ChiSoGia.UpdatedDate = DateTime.Now;
                    ChiSoGia.UpdatedBy = User.Identity.GetUserId();
                    //try
                    //{
                    _portal_DXChiSoGiaRepository.Update(ChiSoGia);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                    //}
                    //catch (Exception ex)
                    //{
                    //    response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                    //}
                    return response;
                });
            }

            [Route("thamkhao")]
            [HttpPut]
            //[Permission(Action = "Update", Function = "DXDM")]
            public async Task<HttpResponseMessage> ThamKhao(HttpRequestMessage request, Portal_DXChiSoGiaViewModel model)
            {
                //return CreateHttpResponse(request, () =>
                //{
                    HttpResponseMessage response;
                    var ChiSoGia = _portal_DXChiSoGiaRepository.GetSingleById(model.Id);
                    ChiSoGia.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
                    ChiSoGia.UpdatedDate = DateTime.Now;
                    ChiSoGia.UpdatedBy = User.Identity.GetUserId();
                    ChiSoGia.ThamKhaoDate = DateTime.Now;
                    ChiSoGia.ThamKhaoBy = User.Identity.GetUserId();
                    try
                    {
                        string directory = string.Empty;
                        directory = "/";
                        string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), ChiSoGia.DuongDanFile.Substring(1, ChiSoGia.DuongDanFile.Length - 1));

                        using (FileStream templateDocumentStream = File.OpenRead(path))
                        {
                            using (var package = new ExcelPackage(templateDocumentStream))
                            {
                                ExcelWorksheet sheetTT = package.Workbook.Worksheets["Thông tin chung"];
                                var szCoQuan = sheetTT.Cells[6, 3].Value != null ? sheetTT.Cells[6, 3].Value.ToString() : "";
                                int szNamApDung = 0;
                                try
                                {
                                    szNamApDung = sheetTT.Cells[11, 3].Value != null ? Convert.ToInt32(sheetTT.Cells[11, 3].Value.ToString()) : 0;
                                }
                                catch(Exception ex)
                                {
                                    response = request.CreateResponse(HttpStatusCode.BadRequest, "Kiểm tra lại dữ liệu Năm áp dụng 'C11'");
                                }
                                int szNamGoc = 0;
                                try
                                {
                                    szNamGoc = sheetTT.Cells[12, 3].Value != null ? Convert.ToInt32(sheetTT.Cells[12, 3].Value) : 0;
                                }
                                catch (Exception ex)
                                {
                                    response = request.CreateResponse(HttpStatusCode.BadRequest, "Kiểm tra lại dữ liệu Năm gốc 'C12'");
                                }

                                try
                                {
                                    using (var conn = new SqlConnection(_connection))
                                    {
                                        if (conn.State == ConnectionState.Closed)
                                        {
                                            conn.Open();
                                        }
                                        var paramaters = new DynamicParameters();
                                        paramaters.Add("@IdChiSoGia", ChiSoGia.Id);
                                        await conn.ExecuteAsync("Portal_DXChiSoGia_DeleteForChange", paramaters, null, 1800, CommandType.StoredProcedure);

                                    }
                                    ExcelWorksheet sheetXD = package.Workbook.Worksheets["XD"];
                                    if (sheetXD != null)
                                    {
                                        BulkInsertXD(sheetXD, ChiSoGia.Id, szNamApDung);
                                    }

                                    ExcelWorksheet sheetXDCT = package.Workbook.Worksheets["CSG"];
                                    if (sheetXDCT != null)
                                    {
                                        BulkInsertXDCT(sheetXDCT, ChiSoGia.Id, szNamApDung);
                                    }

                                    ExcelWorksheet sheetVLNCMTC = package.Workbook.Worksheets["VLNCMTC"];
                                    if (sheetVLNCMTC != null)
                                    {
                                        BulkInsertVLNCMTC(sheetVLNCMTC, ChiSoGia.Id, szNamApDung);
                                    }

                                    ExcelWorksheet sheetVLCY = package.Workbook.Worksheets["VLXD"];
                                    if (sheetVLCY != null)
                                    {
                                        BulkInsertVLCY(sheetVLCY, ChiSoGia.Id, szNamApDung);
                                    }
                                }
                                catch(Exception ex)
                                {
                                    string aaa = ex.ToString();
                                }
                                ChiSoGia.CoQuanCongBo = szCoQuan;
                                ChiSoGia.NamGoc = Convert.ToInt32(szNamGoc);
                                ChiSoGia.DaImportFile = true;
                                ChiSoGia.IdTrangThai = 1;
                                _unitOfWork.Commit();
                            }
                        }
                        _portal_DXChiSoGiaRepository.Update(ChiSoGia);
                        _unitOfWork.Commit();
                        response = request.CreateResponse(HttpStatusCode.Created, "OK");
                    }
                    catch (Exception ex)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, ex.ToString());
                    }
                    return response;
                //});
            }

            private void BulkInsertXD(ExcelWorksheet sheet, int id, int szNamApDung)
            {
                try
                {
                    var type = typeof(Portal_DXCongViecVatLieu);
                    DataTable table = new DataTable();
                    table.Columns.Add("IDChiSoGia", typeof(int));
                    table.Columns.Add("KhuVuc", typeof(string));
                    table.Columns.Add("NamCongBo", typeof(int));
                    table.Columns.Add("TenCongTrinh", typeof(string));
                    table.Columns.Add("LoaiCongTrinh", typeof(string));
                    table.Columns.Add("ChiSoGia", typeof(double));
                    table.Columns.Add("Thang", typeof(int));
                    table.Columns.Add("Quy", typeof(int));
                    table.Columns.Add("ThangSoSanh", typeof(int));
                    table.Columns.Add("QuySoSanh", typeof(int));
                    table.Columns.Add("NamSoSanh", typeof(int));
                    table.Columns.Add("ChiSoGiaSoSanh", typeof(double));

                    var rowsCount = sheet.Dimension.End.Row;
                    var start = 8;
                    for (var i = start; i <= rowsCount; i++)
                    {
                        for (int j = 5; j < 10; j++)
                        {
                            int thang = 0;
                            int thangSS = 0;
                            int quy = 0;
                            int quySS = 0;
                            if (j < 8)
                            {
                                thang = sheet.Cells[6, j].Value != null ? Convert.ToInt32(sheet.Cells[6, j].Value.ToString().Split('/')[0]) : 0;
                                thangSS = sheet.Cells[6, j + 5].Value != null ? Convert.ToInt32(sheet.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                            }
                            else if (j == 8)
                            {
                                quy = this.getQuyByText(sheet.Cells[6, j].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                                if (sheet.Cells[6, j + 5].Value != null)
                                    quySS = this.getQuyByText(sheet.Cells[6, j + 5].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                            }

                            DataRow row = table.NewRow();
                            var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                            var szTenCongTrinh = sheet.Cells[i, 4].Value != null ? sheet.Cells[i, 4].Value.ToString() : "";
                            var szLoaiCongTrinh = sheet.Cells[i, 3].Value != null ? sheet.Cells[i, 3].Value.ToString() : "";

                            var szChiSoGia = sheet.Cells[i, j].Value != null ? sheet.Cells[i, j].Value : null;
                            var szChiSoGiaSoSanh = sheet.Cells[i, j + 5].Value != null ? sheet.Cells[i, j + 5].Value : null;

                            row["IDChiSoGia"] = id;
                            row["KhuVuc"] = szKhuVuc;
                            row["NamCongBo"] = szNamApDung;
                            row["TenCongTrinh"] = szTenCongTrinh;
                            row["LoaiCongTrinh"] = szLoaiCongTrinh;
                            row["ChiSoGia"] = szChiSoGia != null ? szChiSoGia : (object)DBNull.Value;
                            row["Thang"] = thang;
                            row["Quy"] = quy;
                            row["ThangSoSanh"] = thangSS;
                            row["QuySoSanh"] = quySS;
                            row["NamSoSanh"] = (object)DBNull.Value;
                            row["ChiSoGiaSoSanh"] = szChiSoGiaSoSanh != null ? szChiSoGiaSoSanh : (object)DBNull.Value;

                            table.Rows.Add(row);
                        }
                    }
                    var dicMapping = new Dictionary<string, string>();
                    for (int i = 0; i <= 11; i++)
                    {
                        var item = table.Columns[i].ColumnName;
                        dicMapping.Add(item, item);
                    }

                    BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                    bulk.BulkInsert("Portal_DXChiSoGia_XayDungs", table);
                }
                catch (Exception ex)
                {
                    string aaaa = ex.ToString();
                }
            }

            private int getQuyByText(string sQuy)
            {
                int quySS = 0;
                switch (sQuy)
                {
                    case "I":
                        {
                            quySS = 1;
                            break;
                        }
                    case "II":
                        {
                            quySS = 2;
                            break;
                        }
                    case "III":
                        {
                            quySS = 3;
                            break;
                        }
                    case "IV":
                        {
                            quySS = 4;
                            break;
                        }
                }
                return quySS;
            }

            private void BulkInsertXDCT(ExcelWorksheet sheet, int id, int szNamApDung)
            {
                try
                {
                    var type = typeof(Portal_DXCongViecVatLieu);
                    DataTable table = new DataTable();
                    table.Columns.Add("IDChiSoGia", typeof(int));
                    table.Columns.Add("KhuVuc", typeof(string));
                    table.Columns.Add("NamCongBo", typeof(int));
                    table.Columns.Add("TenCongTrinh", typeof(string));
                    table.Columns.Add("LoaiCongTrinh", typeof(string));
                    table.Columns.Add("ChiSoGia", typeof(double));
                    table.Columns.Add("Thang", typeof(int));
                    table.Columns.Add("Quy", typeof(int));
                    table.Columns.Add("ThangSoSanh", typeof(int));
                    table.Columns.Add("QuySoSanh", typeof(int));
                    table.Columns.Add("NamSoSanh", typeof(int));
                    table.Columns.Add("ChiSoGiaSoSanh", typeof(double));



                    var rowsCount = sheet.Dimension.End.Row;
                    var start = 8;
                    for (var i = start; i <= rowsCount; i++)
                    {
                        //DataRow row = table.NewRow();
                        //var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                        //var szNamCongBo = sheet.Cells[i, 11].Value != null ? sheet.Cells[i, 11].Value : null;
                        //var szTenCongTrinh = sheet.Cells[i, 8].Value != null ? sheet.Cells[i, 8].Value.ToString() : "";
                        //var szLoaiCongTrinh = sheet.Cells[i, 7].Value != null ? sheet.Cells[i, 7].Value.ToString() : "";
                        //var szChiSoGia = sheet.Cells[i, 12].Value != null ? sheet.Cells[i, 12].Value : null;
                        //var szThang = sheet.Cells[i, 9].Value != null ? sheet.Cells[i, 9].Value : null;
                        //var szQuy = sheet.Cells[i, 10].Value != null ? sheet.Cells[i, 10].Value : null;
                        //var szThangSoSanh = sheet.Cells[i, 13].Value != null ? sheet.Cells[i, 13].Value : null;
                        //var szQuySoSanh = sheet.Cells[i, 14].Value != null ? sheet.Cells[i, 14].Value : null;
                        //var szNamSoSanh = sheet.Cells[i, 15].Value != null ? sheet.Cells[i, 15].Value : null;
                        //var szChiSoGiaSoSanh = sheet.Cells[i, 16].Value != null ? sheet.Cells[i, 16].Value : null;
                        //row["IDChiSoGia"] = id;
                        //row["KhuVuc"] = szKhuVuc;
                        //row["NamCongBo"] = szNamCongBo != null ? szNamCongBo : (object)DBNull.Value;
                        //row["TenCongTrinh"] = szTenCongTrinh;
                        //row["LoaiCongTrinh"] = szLoaiCongTrinh;
                        //row["ChiSoGia"] = szChiSoGia != null ? szChiSoGia : (object)DBNull.Value;
                        //row["Thang"] = szThang != null ? szThang : (object)DBNull.Value;
                        //row["Quy"] = szQuy != null ? szQuy : (object)DBNull.Value;
                        //row["ThangSoSanh"] = szThangSoSanh != null ? szThangSoSanh : (object)DBNull.Value;
                        //row["QuySoSanh"] = szQuySoSanh != null ? szQuySoSanh : (object)DBNull.Value;
                        //row["NamSoSanh"] = szNamSoSanh != null ? szNamSoSanh : (object)DBNull.Value;
                        //row["ChiSoGiaSoSanh"] = szChiSoGiaSoSanh != null ? szChiSoGiaSoSanh : (object)DBNull.Value;

                        for (int j = 5; j < 10; j++)
                        {
                            int thang = 0;
                            int thangSS = 0;
                            int quy = 0;
                            int quySS = 0;
                            if (j < 8)
                            {
                                thang = sheet.Cells[6, j].Value != null ? Convert.ToInt32(sheet.Cells[6, j].Value.ToString().Split('/')[0]) : 0;
                                thangSS = sheet.Cells[6, j + 5].Value != null ? Convert.ToInt32(sheet.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                            }
                            else if (j == 8)
                            {
                                quy = this.getQuyByText(sheet.Cells[6, j].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                                if (sheet.Cells[6, j + 5].Value != null)
                                    quySS = this.getQuyByText(sheet.Cells[6, j + 5].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                            }

                            DataRow row = table.NewRow();
                            var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                            var szTenCongTrinh = sheet.Cells[i, 4].Value != null ? sheet.Cells[i, 4].Value.ToString() : "";
                            var szLoaiCongTrinh = sheet.Cells[i, 3].Value != null ? sheet.Cells[i, 3].Value.ToString() : "";

                            var szChiSoGia = sheet.Cells[i, j].Value != null ? sheet.Cells[i, j].Value : null;
                            var szChiSoGiaSoSanh = sheet.Cells[i, j + 5].Value != null ? sheet.Cells[i, j + 5].Value : null;

                            row["IDChiSoGia"] = id;
                            row["KhuVuc"] = szKhuVuc;
                            row["NamCongBo"] = szNamApDung;
                            row["TenCongTrinh"] = szTenCongTrinh;
                            row["LoaiCongTrinh"] = szLoaiCongTrinh;
                            row["ChiSoGia"] = szChiSoGia != null ? szChiSoGia : (object)DBNull.Value;
                            row["Thang"] = thang;
                            row["Quy"] = quy;
                            row["ThangSoSanh"] = thangSS;
                            row["QuySoSanh"] = quySS;
                            row["NamSoSanh"] = (object)DBNull.Value;
                            row["ChiSoGiaSoSanh"] = szChiSoGiaSoSanh != null ? szChiSoGiaSoSanh : (object)DBNull.Value;

                            table.Rows.Add(row);
                        }

                        //table.Rows.Add(row);
                    }
                    var dicMapping = new Dictionary<string, string>();
                    for (int i = 0; i <= 11; i++)
                    {
                        var item = table.Columns[i].ColumnName;
                        dicMapping.Add(item, item);
                    }

                    BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                    bulk.BulkInsert("Portal_DXChiSoGia_XayDungCongTrinhs", table);
                }
                catch (Exception ex)
                {
                    string aaaa = ex.ToString();
                }
            }

            private void BulkInsertVLNCMTC(ExcelWorksheet sheet, int id, int szNamApDung)
            {
                try
                {
                    var type = typeof(Portal_DXCongViecVatLieu);
                    DataTable table = new DataTable();
                    table.Columns.Add("IDChiSoGia", typeof(int));
                    table.Columns.Add("KhuVuc", typeof(string));
                    table.Columns.Add("NamCongBo", typeof(int));
                    table.Columns.Add("TenCongTrinh", typeof(string));
                    table.Columns.Add("LoaiCongTrinh", typeof(string));
                    table.Columns.Add("Thang", typeof(int));
                    table.Columns.Add("Quy", typeof(int));
                    table.Columns.Add("VL", typeof(double));
                    table.Columns.Add("NC", typeof(double));
                    table.Columns.Add("MTC", typeof(double));
                    table.Columns.Add("ThangSoSanh", typeof(int));
                    table.Columns.Add("QuySoSanh", typeof(int));
                    table.Columns.Add("NamSoSanh", typeof(int));
                    table.Columns.Add("SoSanhVL", typeof(double));
                    table.Columns.Add("SoSanhNC", typeof(double));
                    table.Columns.Add("SoSanhMTC", typeof(double));

                    var rowsCount = sheet.Dimension.End.Row;
                    var start = 9;
                    for (var i = start; i <= rowsCount; i++)
                    {
                        for (int j = 5; j < 20; j++)
                        {
                            int thang = 0;
                            int thangSS = 0;
                            int quy = 0;
                            int quySS = 0;
                            if (j < 14)
                            {
                                thang = sheet.Cells[6, j].Value != null ? Convert.ToInt32(sheet.Cells[6, j].Value.ToString().Split('/')[0]) : 0;
                                thangSS = sheet.Cells[6, j + 15].Value != null ? Convert.ToInt32(sheet.Cells[6, j + 15].Value.ToString().Split('/')[0]) : 0;
                            }
                            else if (j == 14)
                            {
                                quy = this.getQuyByText(sheet.Cells[6, j].Value != null ? sheet.Cells[6, j + 15].Value.ToString().Split('/')[0] : "");
                                if (sheet.Cells[6, j + 15].Value != null)
                                    quySS = this.getQuyByText(sheet.Cells[6, j + 5].Value != null ? sheet.Cells[6, j + 15].Value.ToString().Split('/')[0] : "");
                            }

                            var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                            var szTenCongTrinh = sheet.Cells[i, 4].Value != null ? sheet.Cells[i, 4].Value.ToString() : "";
                            var szLoaiCongTrinh = sheet.Cells[i, 5].Value != null ? sheet.Cells[i, 5].Value.ToString() : "";

                            var vl = sheet.Cells[i, j].Value != null ? sheet.Cells[i, j].Value : (object)DBNull.Value; ;
                            var nc = sheet.Cells[i, j + 1].Value != null ? sheet.Cells[i, j + 1].Value : (object)DBNull.Value; ;
                            var mtc = sheet.Cells[i, j + 2].Value != null ? sheet.Cells[i, j + 2].Value : (object)DBNull.Value; ;

                            var vlss = sheet.Cells[i, j + 15].Value != null ? sheet.Cells[i, j + 15].Value : (object)DBNull.Value; ;
                            var ncss = sheet.Cells[i, j + 16].Value != null ? sheet.Cells[i, j + 16].Value : (object)DBNull.Value; ;
                            var mtcss = sheet.Cells[i, j + 17].Value != null ? sheet.Cells[i, j + 17].Value : (object)DBNull.Value; ;

                            DataRow row = table.NewRow();
                            row["IDChiSoGia"] = id;
                            row["KhuVuc"] = szKhuVuc;
                            row["NamCongBo"] = szNamApDung;
                            row["TenCongTrinh"] = szTenCongTrinh;
                            row["LoaiCongTrinh"] = szLoaiCongTrinh;
                            row["Thang"] = thang;
                            row["Quy"] = quy;
                            row["ThangSoSanh"] = thangSS;
                            row["QuySoSanh"] = quySS;
                            row["NamSoSanh"] = (object)DBNull.Value;
                            row["VL"] = vl;
                            row["NC"] = nc;
                            row["MTC"] = mtc;
                            row["SoSanhVL"] = vlss;
                            row["SoSanhNC"] = ncss;
                            row["SoSanhMTC"] = mtcss;

                            table.Rows.Add(row);
                        }
                        //DataRow row = table.NewRow();
                        //var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                        //var szNamCongBo = sheet.Cells[i, 11].Value != null ? sheet.Cells[i, 11].Value : null;
                        //var szTenCongTrinh = sheet.Cells[i, 8].Value != null ? sheet.Cells[i, 8].Value.ToString() : "";
                        //var szLoaiCongTrinh = sheet.Cells[i, 7].Value != null ? sheet.Cells[i, 7].Value.ToString() : "";

                        //var szThang = sheet.Cells[i, 9].Value != null ? sheet.Cells[i, 9].Value : null;
                        //var szQuy = sheet.Cells[i, 10].Value != null ? sheet.Cells[i, 10].Value : null;
                        //var szVL = sheet.Cells[i, 12].Value != null ? sheet.Cells[i, 12].Value : null;
                        //var szNC = sheet.Cells[i, 13].Value != null ? sheet.Cells[i, 13].Value : null;
                        //var szMTC = sheet.Cells[i, 14].Value != null ? sheet.Cells[i, 14].Value : null;
                        //var szThangSoSanh = sheet.Cells[i, 15].Value != null ? sheet.Cells[i, 15].Value : null;
                        //var szQuySoSanh = sheet.Cells[i, 16].Value != null ? sheet.Cells[i, 16].Value : null;
                        //var szNamSoSanh = sheet.Cells[i, 17].Value != null ? sheet.Cells[i, 17].Value : null;
                        //var szSoSanhVL = sheet.Cells[i, 18].Value != null ? sheet.Cells[i, 18].Value : null;
                        //var szSoSanhNC = sheet.Cells[i, 19].Value != null ? sheet.Cells[i, 19].Value : null;
                        //var szSoSanhMTC = sheet.Cells[i, 20].Value != null ? sheet.Cells[i, 20].Value : null;


                        //row["IDChiSoGia"] = id;
                        //row["KhuVuc"] = szKhuVuc;
                        //row["NamCongBo"] = szNamCongBo != null ? szNamCongBo : (object)DBNull.Value;
                        //row["TenCongTrinh"] = szTenCongTrinh;
                        //row["LoaiCongTrinh"] = szLoaiCongTrinh;
                        //row["Thang"] = szThang != null ? szThang : (object)DBNull.Value;
                        //row["Quy"] = szQuy != null ? szQuy : (object)DBNull.Value;
                        //row["ThangSoSanh"] = szThangSoSanh != null ? szThangSoSanh : (object)DBNull.Value;
                        //row["QuySoSanh"] = szQuySoSanh != null ? szQuySoSanh : (object)DBNull.Value;
                        //row["NamSoSanh"] = szNamSoSanh != null ? szNamSoSanh : (object)DBNull.Value;
                        //row["VL"] = szVL != null ? szVL : (object)DBNull.Value;
                        //row["NC"] = szNC != null ? szNC : (object)DBNull.Value;
                        //row["MTC"] = szMTC != null ? szMTC : (object)DBNull.Value;
                        //row["SoSanhVL"] = szSoSanhVL != null ? szSoSanhVL : (object)DBNull.Value;
                        //row["SoSanhNC"] = szSoSanhNC != null ? szSoSanhNC : (object)DBNull.Value;
                        //row["SoSanhMTC"] = szSoSanhMTC != null ? szSoSanhMTC : (object)DBNull.Value;

                        //table.Rows.Add(row);
                    }
                    var dicMapping = new Dictionary<string, string>();
                    for (int i = 0; i <= 15; i++)
                    {
                        var item = table.Columns[i].ColumnName;
                        dicMapping.Add(item, item);
                    }

                    BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                    bulk.BulkInsert("Portal_DXChiSoGia_VLNCMTCs", table);
                }
                catch (Exception ex)
                {
                    string aaaa = ex.ToString();
                }
            }

            private void BulkInsertVLCY(ExcelWorksheet sheet, int id, int szNamApDung)
            {
                try
                {
                    var type = typeof(Portal_DXCongViecVatLieu);
                    DataTable table = new DataTable();
                    table.Columns.Add("IDChiSoGia", typeof(int));
                    table.Columns.Add("KhuVuc", typeof(string));
                    table.Columns.Add("NamCongBo", typeof(int));
                    table.Columns.Add("TenCongTrinh", typeof(string));
                    table.Columns.Add("LoaiCongTrinh", typeof(string));
                    table.Columns.Add("Thang", typeof(int));
                    table.Columns.Add("Quy", typeof(int));
                    table.Columns.Add("ThangSoSanh", typeof(int));
                    table.Columns.Add("QuySoSanh", typeof(int));
                    table.Columns.Add("NamSoSanh", typeof(int));
                    table.Columns.Add("ChiSoGia", typeof(double));
                    table.Columns.Add("ChiSoGiaSoSanh", typeof(double));

                    var rowsCount = sheet.Dimension.End.Row;
                    var start = 8;
                    for (var i = start; i <= rowsCount; i++)
                    {
                        //DataRow row = table.NewRow();
                        //var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                        //var szNamCongBo = sheet.Cells[i, 10].Value != null ? sheet.Cells[i, 10].Value : null;
                        //var szTenCongTrinh = sheet.Cells[i, 7].Value != null ? sheet.Cells[i, 7].Value.ToString() : "";
                        //var szLoaiCongTrinh = "";
                        //var szChiSoGia = sheet.Cells[i, 11].Value != null ? sheet.Cells[i, 11].Value : null;
                        //var szThang = sheet.Cells[i, 8].Value != null ? sheet.Cells[i, 8].Value : null;
                        //var szQuy = sheet.Cells[i, 9].Value != null ? sheet.Cells[i, 9].Value : null;
                        //var szThangSoSanh = sheet.Cells[i, 12].Value != null ? sheet.Cells[i, 12].Value : null;
                        //var szQuySoSanh = sheet.Cells[i, 13].Value != null ? sheet.Cells[i, 13].Value : null;
                        //var szNamSoSanh = sheet.Cells[i, 14].Value != null ? sheet.Cells[i, 14].Value : null;
                        //var szChiSoGiaSoSanh = sheet.Cells[i, 15].Value != null ? sheet.Cells[i, 15].Value : null;

                        //row["IDChiSoGia"] = id;
                        //row["KhuVuc"] = szKhuVuc;
                        //row["NamCongBo"] = szNamCongBo != null ? szNamCongBo : (object)DBNull.Value;
                        //row["TenCongTrinh"] = szTenCongTrinh;
                        //row["LoaiCongTrinh"] = szLoaiCongTrinh;
                        //row["ChiSoGia"] = szChiSoGia != null ? szChiSoGia : (object)DBNull.Value;
                        //row["Thang"] = szThang != null ? szThang : (object)DBNull.Value;
                        //row["Quy"] = szQuy != null ? szQuy : (object)DBNull.Value;
                        //row["ThangSoSanh"] = szThangSoSanh != null ? szThangSoSanh : (object)DBNull.Value;
                        //row["QuySoSanh"] = szQuySoSanh != null ? szQuySoSanh : (object)DBNull.Value;
                        //row["NamSoSanh"] = szNamSoSanh != null ? szNamSoSanh : (object)DBNull.Value;
                        //row["ChiSoGiaSoSanh"] = szChiSoGiaSoSanh != null ? szChiSoGiaSoSanh : (object)DBNull.Value;

                        //table.Rows.Add(row);
                        for (int j = 4; j < 9; j++)
                        {
                            int thang = 0;
                            int thangSS = 0;
                            int quy = 0;
                            int quySS = 0;
                            if (j < 7)
                            {
                                thang = sheet.Cells[6, j].Value != null ? Convert.ToInt32(sheet.Cells[6, j].Value.ToString().Split('/')[0]) : 0;
                                thangSS = sheet.Cells[6, j + 5].Value != null ? Convert.ToInt32(sheet.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                            }
                            else if (j == 7)
                            {
                                quy = this.getQuyByText(sheet.Cells[6, j].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                                if (sheet.Cells[6, j + 5].Value != null)
                                    quySS = this.getQuyByText(sheet.Cells[6, j + 5].Value != null ? sheet.Cells[6, j + 5].Value.ToString().Split('/')[0] : "");
                            }

                            DataRow row = table.NewRow();
                            var szKhuVuc = sheet.Cells[i, 2].Value != null ? sheet.Cells[i, 2].Value.ToString() : "";
                            var szTenCongTrinh = sheet.Cells[i, 3].Value != null ? sheet.Cells[i, 3].Value.ToString() : "";

                            var szChiSoGia = sheet.Cells[i, j].Value != null ? sheet.Cells[i, j].Value : (object)DBNull.Value; ;
                            var szChiSoGiaSoSanh = sheet.Cells[i, j + 5].Value != null ? sheet.Cells[i, j + 5].Value : (object)DBNull.Value; ;

                            row["IDChiSoGia"] = id;
                            row["KhuVuc"] = szKhuVuc;
                            row["NamCongBo"] = szNamApDung;
                            row["TenCongTrinh"] = szTenCongTrinh;
                            row["LoaiCongTrinh"] = "";
                            row["ChiSoGia"] = szChiSoGia != null ? szChiSoGia : (object)DBNull.Value;
                            row["Thang"] = thang;
                            row["Quy"] = quy;
                            row["ThangSoSanh"] = thangSS;
                            row["QuySoSanh"] = quySS;
                            row["NamSoSanh"] = (object)DBNull.Value;
                            row["ChiSoGiaSoSanh"] = szChiSoGiaSoSanh != null ? szChiSoGiaSoSanh : (object)DBNull.Value;

                            table.Rows.Add(row);
                        }
                    }
                    var dicMapping = new Dictionary<string, string>();
                    for (int i = 0; i <= 11; i++)
                    {
                        var item = table.Columns[i].ColumnName;
                        dicMapping.Add(item, item);
                    }

                    BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
                    bulk.BulkInsert("Portal_DXChiSoGia_VLYCs", table);
                }
                catch (Exception ex)
                {
                    string aaaa = ex.ToString();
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
                        var ChiSoGia = _portal_DXChiSoGiaRepository.GetSingleById(id);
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
                                    if (!string.IsNullOrEmpty(ChiSoGia.DuongDanFile))
                                    {
                                        ChiSoGia.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                    }
                                    else
                                    {
                                        ChiSoGia.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                    }
                                    _portal_DXChiSoGiaRepository.Update(ChiSoGia);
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
            public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idChiSoGia, int id)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;
                    try
                    {
                        var ChiSoGia = _portal_DXChiSoGiaRepository.GetSingleById(idChiSoGia);
                        Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                        var filePath = portal_FileDeXuat.DuongDanFile;
                        if (File.Exists(filePath))
                        {
                            var arr = ChiSoGia.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                            ChiSoGia.DuongDanFile = string.Join(";", arr);
                            File.Delete(filePath);
                            _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                            _portal_DXChiSoGiaRepository.Update(ChiSoGia);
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
            public string ExportExcelDeXuatDinhMuc(List<Portal_DXChiSoGiaCommon> listDeXuatChiSoGia)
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
                var documentName = $"dexuatchisogia-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                            foreach (var chiTiet in listDeXuatChiSoGia)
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

        }
    }
}