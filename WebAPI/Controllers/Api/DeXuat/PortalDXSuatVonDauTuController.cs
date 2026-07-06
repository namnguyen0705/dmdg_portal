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

        [RoutePrefix("api/portaldxsuatvondautu")]
        [Authorize]
        public class PortalDXSuatVonDauTuController : ApiControllerBase
        {
            readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
            string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
            private readonly string[] arrIgnore;
            private readonly IUnitOfWork _unitOfWork;
            private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
            private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
            private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
            private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
            private readonly IPortal_DXSuatVonDauTuRepository _portal_DXSuatVonDauTuRepository;
            private readonly IPortal_DXSuatVonDauTuTapTinRepository _portal_DXSuatVonDauTuTapTinRepository;

            public PortalDXSuatVonDauTuController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DXSuatVonDauTuRepository portal_DXSuatVonDauTuRepository,
             IPortal_FileDeXuatRepository portal_FileDeXuatRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, 
             IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository,
             IPortal_DXSuatVonDauTuTapTinRepository portal_DXSuatVonDauTuTapTinRepository,
            IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository) : base(unitOfWork, errorRepository)
            {
                _unitOfWork = unitOfWork;
                _portal_DXSuatVonDauTuRepository = portal_DXSuatVonDauTuRepository;
                _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
                _LoaiDinhMucRepository = LoaiDinhMucRepository;
                _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
                _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
                _portal_DXSuatVonDauTuTapTinRepository = portal_DXSuatVonDauTuTapTinRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;

            }
            [Route("getlistpaging")]
            [HttpGet]
            public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idTrangThai = 0, string tuNgay = null, string denNgay = null)
            {
                return CreateHttpResponse(request, () =>
                {
                    filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                    var query = _portal_DXSuatVonDauTuRepository.GetListPagging();
                    if (filter != null)
                    {
                        query = _portal_DXSuatVonDauTuRepository.GetListPagging().Where(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && (x.Ten + " " + x.SoBanHanh + " " + x.TenCoQuanBanHanh).ToLower().Contains(filter))) && (idTrangThai == 0 || x.IdTrangThai == idTrangThai)).ToList();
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
                    var model = _portal_DXSuatVonDauTuRepository.GetSingleById(id);
                    var taptins = _portal_DXSuatVonDauTuTapTinRepository.GetMulti(x => x.IDSuatVonDauTu == id).ToList();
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
                        _portal_DXSuatVonDauTuRepository.Delete(id);
                        _unitOfWork.Commit();
                        response = request.CreateResponse(HttpStatusCode.Created, id);
                    }

                    return response;
                });
            }

            [Route("update")]
            [HttpPut]
            //[Permission(Action = "Update", Function = "DXDM")]
            public HttpResponseMessage Update(HttpRequestMessage request, Portal_DXSuatVonDauTuViewModel model)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response;
                    var SuatVonDauTu = _portal_DXSuatVonDauTuRepository.GetSingleById(model.Id);
                    SuatVonDauTu.UpdateDeXuatSuatVonDauTu(model);
                    SuatVonDauTu.UpdatedDate = DateTime.Now;
                    SuatVonDauTu.UpdatedBy = User.Identity.GetUserId();
                    try
                    {
                        _portal_DXSuatVonDauTuRepository.Update(SuatVonDauTu);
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
            public async Task<HttpResponseMessage> ThamKhao(HttpRequestMessage request, Portal_DXSuatVonDauTuViewModel model)
            {
                //return CreateHttpResponse(request, () =>
                //{
                using (var conn = new SqlConnection(_connection))
                {
                    HttpResponseMessage response;
                    var SuatVonDauTu = _portal_DXSuatVonDauTuRepository.GetSingleById(model.Id);
                    SuatVonDauTu.IdCoQuanBanHanh = model.IdCoQuanBanHanh;
                    SuatVonDauTu.UpdatedDate = DateTime.Now;
                    SuatVonDauTu.UpdatedBy = User.Identity.GetUserId();
                    SuatVonDauTu.ThamKhaoDate = DateTime.Now;
                    SuatVonDauTu.ThamKhaoBy = User.Identity.GetUserId();
                    try
                    {
                        string directory = string.Empty;
                        directory = "/";
                        string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), SuatVonDauTu.DuongDanFile.Substring(1, SuatVonDauTu.DuongDanFile.Length - 1));

                        using (FileStream templateDocumentStream = File.OpenRead(path))
                        {
                            using (var package = new ExcelPackage(templateDocumentStream))
                            {
                                var paramaters = new DynamicParameters();
                                paramaters.Add("@IdDeXuat", model.Id);
                                await conn.ExecuteAsync("SVDT_XoaDuLieuImport", paramaters, null, 1800, CommandType.StoredProcedure);

                                ExcelWorksheet sheetGC = package.Workbook.Worksheets["GC"];
                                var rowsCountGC = sheetGC.Dimension.End.Row;
                                List<GC> gcs = new List<GC>();
                                for (var i = 5; i <= rowsCountGC; i++)
                                {
                                    string maHieu = sheetGC.Cells[i, 1].Value.ToString();
                                    string loaiCongTrinh = sheetGC.Cells[i, 2].Value.ToString();
                                    string noiDung = sheetGC.Cells[i, 3].Value != null ? sheetGC.Cells[i, 3].Value.ToString() : "";
                                    string ghiChu = sheetGC.Cells[i, 4].Value != null ? sheetGC.Cells[i, 4].Value.ToString() : "";
                                    string maCapTren = sheetGC.Cells[i, 5].Value != null ? sheetGC.Cells[i, 5].Value.ToString() : null;
                                    gcs.Add(new GC
                                    {
                                        MaHieu = maHieu,
                                        LoaiCongTrinh = loaiCongTrinh,
                                        NoiDung = noiDung,
                                        GhiChu = ghiChu,
                                        MaCapTren = maCapTren
                                    });
                                }
                                var lstRoot = gcs.Where(x => x.MaCapTren == null).ToList();
                                foreach (var r in lstRoot)
                                {
                                    if (r.LoaiCongTrinh != null)
                                        await InsertAsync(r, model.Id, conn, gcs, null, "svdt_LoaiCongTrinh_Import");
                                }

                                var parGetSingle = new DynamicParameters();
                                parGetSingle.Add("@IDSuatVonDauTu", model.Id);
                                var svdt_CM = (await conn.QueryAsync<Portal_DXSVDTLoaiCongTrinh>("SVDT_LoaiCongTrinh_GetByIdSuatVon", parGetSingle, null, null,
                            CommandType.StoredProcedure)).ToList();

                                var dtSV = new DataTable();
                                dtSV.Columns.Add("SuatVonDauTu", typeof(decimal));
                                dtSV.Columns.Add("ChiPhiXayDung", typeof(decimal));
                                dtSV.Columns.Add("ChiPhiThietBi", typeof(decimal));
                                dtSV.Columns.Add("CongTrinh", typeof(string));
                                dtSV.Columns.Add("DonVi", typeof(string));
                                dtSV.Columns.Add("GhiChu", typeof(string));
                                dtSV.Columns.Add("MaHieu", typeof(string));
                                dtSV.Columns.Add("IdLoaiCongTrinh", typeof(int));

                                ExcelWorksheet sheetSV = package.Workbook.Worksheets["SV"];
                                var rowsCountSV = sheetSV.Dimension.End.Row;
                                List<SV> svs = new List<SV>();
                                for (var i = 5; i <= rowsCountSV; i++)
                                {
                                    string maCapTren = sheetSV.Cells[i, 1].Value.ToString();
                                    string maHieu = sheetSV.Cells[i, 2].Value.ToString();
                                    string congTrinh = sheetSV.Cells[i, 3].Value.ToString();
                                    string donVi = sheetSV.Cells[i, 4].Value.ToString();
                                    string suatVonDauTu = sheetSV.Cells[i, 5].Value.ToString();
                                    string chiPhiXayDung = sheetSV.Cells[i, 6].Value.ToString();
                                    string chiPhiThietBi = sheetSV.Cells[i, 7].Value.ToString();

                                    svs.Add(new SV
                                    {
                                        MaCapTren = maCapTren,
                                        MaHieu = maHieu,
                                        CongTrinh = congTrinh,
                                        DonVi = donVi,
                                        SuatVonDauTu = Convert.ToDouble(suatVonDauTu),
                                        ChiPhiXayDung = Convert.ToDouble(chiPhiXayDung),
                                        ChiPhiThietBi = Convert.ToDouble(chiPhiThietBi)
                                    });
                                }

                                foreach (var item in svs)
                                {
                                    if (item.CongTrinh != null)
                                    {
                                        int idMaCM = svdt_CM.Where(x => x.MaHieu == item.MaCapTren).First().Id;

                                        dtSV.Rows.Add(
                                            item.SuatVonDauTu,
                                            item.ChiPhiXayDung,
                                            item.ChiPhiThietBi,
                                            item.CongTrinh,
                                            item.DonVi,
                                            "",
                                            item.MaHieu,
                                            idMaCM
                                        );
                                    }
                                }
                                var paramater1s = new DynamicParameters();
                                paramater1s.Add("@data", dtSV.AsTableValuedParameter("dbo.dfSuatVonDauTuCongTrinh"));
                                await conn.ExecuteAsync("SVDT_SuatVonDauTuCongTrinh_Import", paramater1s, null, 1800, CommandType.StoredProcedure);


                                var dtBPKC = new DataTable();
                                dtBPKC.Columns.Add("MaHieu", typeof(string));
                                dtBPKC.Columns.Add("BoPhanKetCau", typeof(string));
                                dtBPKC.Columns.Add("GiaBoPhanKetCau", typeof(decimal));
                                dtBPKC.Columns.Add("DonVi", typeof(string));
                                dtBPKC.Columns.Add("IdLoaiCongTrinh", typeof(string));
                                ExcelWorksheet sheetBPKC = package.Workbook.Worksheets["BPKC"];
                                var rowsCountBPKC = sheetBPKC.Dimension.End.Row;
                                List<BPKC> bpkcs = new List<BPKC>();
                                for (var i = 5; i <= rowsCountBPKC; i++)
                                {
                                    string maCapTren = sheetBPKC.Cells[i, 1].Value.ToString();
                                    string maHieu = sheetBPKC.Cells[i, 2].Value.ToString();
                                    string boPhanKetCau = sheetBPKC.Cells[i, 3].Value.ToString();
                                    string donVi = sheetBPKC.Cells[i, 4].Value.ToString();
                                    string giaBoPhanKetCau = sheetBPKC.Cells[i, 5].Value.ToString();

                                    bpkcs.Add(new BPKC
                                    {
                                        MaCapTren = maCapTren,
                                        MaHieu = maHieu,
                                        BoPhanKetCau = boPhanKetCau,
                                        DonVi = donVi,
                                        GiaBoPhanKetCau = Convert.ToDouble(giaBoPhanKetCau),
                                    });
                                }


                                foreach (var item in bpkcs)
                                {
                                    if (item.MaHieu == null && item.MaCapTren == null && item.DonVi == null && item.BoPhanKetCau == null && item.GiaBoPhanKetCau == null)
                                        continue;
                                    int idMaCM = svdt_CM.Where(x => x.MaHieu == item.MaCapTren).First().Id;
                                    dtBPKC.Rows.Add(
                                        item.MaHieu,
                                        item.BoPhanKetCau,
                                        item.GiaBoPhanKetCau,
                                        item.DonVi,
                                       idMaCM
                                        );
                                }
                                var paramater2s = new DynamicParameters();
                                paramater2s.Add("@data", dtBPKC.AsTableValuedParameter("dbo.dfSuatVonDauTuBPKCCongTrinh"));
                                await conn.ExecuteAsync("SVDT_SuatVonDauTuBPKCCongTrinh_Import", paramater2s, null, 1800, CommandType.StoredProcedure);


                                SuatVonDauTu.IdTrangThai = 1;
                                SuatVonDauTu.DaImportFile = true;
                                _unitOfWork.Commit();
                            }
                        }
                        _portal_DXSuatVonDauTuRepository.Update(SuatVonDauTu);
                        _unitOfWork.Commit();

                        response = request.CreateResponse(HttpStatusCode.Created, "OK");
                    }
                    catch (Exception ex)
                    {
                        response = request.CreateResponse(HttpStatusCode.Created, ex.ToString());
                    }

                    return response;
                }
                //});
            }

            public async Task InsertAsync(GC cm, int IdSuatVonDauTu, SqlConnection conn, List<GC> chuongMucs, int? idParent, string procName)
            {

                var parameters = new DynamicParameters();
                parameters.Add("@IDSuatVonDauTu", IdSuatVonDauTu);
                parameters.Add("@MaHieu", cm.MaHieu);
                parameters.Add("@LoaiCongTrinh", cm.LoaiCongTrinh);
                parameters.Add("@NoiDung", cm.NoiDung);
                parameters.Add("@GhiChu", cm.GhiChu);
                parameters.Add("@IdParent", idParent);

                parameters.Add("@Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
                await conn.ExecuteAsync(procName, parameters, null, null, CommandType.StoredProcedure);
                int idCha = parameters.Get<int>("@Id");
                var lstChilds = chuongMucs.Where(x => x.MaCapTren == cm.MaHieu).ToList();
                if (lstChilds.Count > 0)
                    foreach (var c in lstChilds)
                        if (c.LoaiCongTrinh != null)
                            await InsertAsync(c, IdSuatVonDauTu, conn, chuongMucs, idCha, procName);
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
                        var SuatVonDauTu = _portal_DXSuatVonDauTuRepository.GetSingleById(id);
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
                                    if (!string.IsNullOrEmpty(SuatVonDauTu.DuongDanFile))
                                    {
                                        SuatVonDauTu.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                    }
                                    else
                                    {
                                        SuatVonDauTu.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                    }
                                    _portal_DXSuatVonDauTuRepository.Update(SuatVonDauTu);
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
            public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idSuatVonDauTu, int id)
            {
                return CreateHttpResponse(request, () =>
                {
                    HttpResponseMessage response = null;
                    try
                    {
                        var SuatVonDauTu = _portal_DXSuatVonDauTuRepository.GetSingleById(idSuatVonDauTu);
                        Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                        var filePath = portal_FileDeXuat.DuongDanFile;
                        if (File.Exists(filePath))
                        {
                            var arr = SuatVonDauTu.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                            SuatVonDauTu.DuongDanFile = string.Join(";", arr);
                            File.Delete(filePath);
                            _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                            _portal_DXSuatVonDauTuRepository.Update(SuatVonDauTu);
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
            public string ExportExcelDeXuatDinhMuc(List<Portal_DXSuatVonDauTuCommon> listDeXuatSuatVonDauTu)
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
                var documentName = $"dexuatsuatvondautu-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                            foreach (var chiTiet in listDeXuatSuatVonDauTu)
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
                var type = typeof(Portal_DXSVDTXayDung);
                DataTable table = new DataTable();
                table.Columns.Add("IDDeXuat", typeof(int));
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
                var rowHeader = 3;
                var start = 4;
                var totalProp = lstDisplayName.Count;
                for (var p = 1; p <= totalProp; p++)
                {
                    var value = sheet.Cells[rowHeader, p].Value;
                    if (value != null) dicHeaders.Add(value.ToString().Trim(), p);
                }

                for (var i = start; i <= rowsCount; i++)
                {
                    var rng = sheet.Cells["A" + i + ":M" + i];
                    bool isMerge = rng.Merge;
                    if (!isMerge)
                    {
                        DataRow row = table.NewRow();
                        row["IDDeXuat"] = idDX;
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

            private void BulkInsert2(ExcelWorksheet sheet, int idDX)
            {
                var type = typeof(Portal_DXSVDTBoPhan);
                DataTable table = new DataTable();
                table.Columns.Add("IDDeXuat", typeof(int));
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
                var rowHeader = 3;
                var start = 4;
                var totalProp = lstDisplayName.Count;
                for (var p = 1; p <= totalProp; p++)
                {
                    var value = sheet.Cells[rowHeader, p].Value;
                    if (value != null) dicHeaders.Add(value.ToString().Trim(), p);
                }

                for (var i = start; i <= rowsCount; i++)
                {
                    var rng = sheet.Cells["A" + i + ":N" + i];
                    bool isMerge = rng.Merge;
                    if (!isMerge)
                    {
                        DataRow row = table.NewRow();
                        row["IDDeXuat"] = idDX;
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
    public class GC
    {
        public string MaHieu { get; set; }
        public string LoaiCongTrinh { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public string MaCapTren { get; set; }
    }

    public class SV
    {
        public string MaCapTren { get; set; }
        public string MaHieu { get; set; }
        public string CongTrinh { get; set; }
        public string DonVi { get; set; }
        public double? SuatVonDauTu { get; set; }
        public double? ChiPhiXayDung { get; set; }
        public double? ChiPhiThietBi { get; set; }
    }

    public class BPKC
    {
        public string MaCapTren { get; set; }
        public string MaHieu { get; set; }
        public string BoPhanKetCau { get; set; }
        public string DonVi { get; set; }
        public double? GiaBoPhanKetCau { get; set; }
    }
}