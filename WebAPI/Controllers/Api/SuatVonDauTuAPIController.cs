    using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Web;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Web.Script.Serialization;
using Newtonsoft.Json;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/suatvondautuapi")]
    [Authorize]
    public class SuatVonDauTuAPIController : ApiControllerBase
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        readonly string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;

        public SuatVonDauTuAPIController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDocumentRepository DocumentRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _DocumentRepository = DocumentRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _DocumentRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> GetListPaging(HttpRequestMessage request, int page, int pageSize, int? IdTinh = null, string filter = null, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, int? tinh = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var sTrangThai = trangthaicongbo == null ? "" : trangthaicongbo.ToString();
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDTinh", IdTinh);
                    paramaters.Add("@SoHieu", filter);
                    paramaters.Add("@pageIndex", page);
                    paramaters.Add("@pageSize", pageSize);
                    paramaters.Add("@TrangThai", sTrangThai);
                    paramaters.Add("@Tinh", tinh);
                    paramaters.Add($"@TuNgay", (tuNgay != null && tuNgay.Trim() != "null") ? tuNgay.Trim() : null);
                    paramaters.Add($"@DenNgay", (denNgay != null && denNgay.Trim() != "null") ? denNgay.Trim() : null);
                    paramaters.Add($"@LoaiThoiGian", loaiThoiGian != null ? loaiThoiGian.Trim() : "");
                    if (donvibanhanh != null && donvibanhanh != 0)
                    {
                        paramaters.Add("@DonViBanHanh", donvibanhanh);
                    }
                    if (hieuluc != null && hieuluc != 0)
                    {
                        paramaters.Add("@HieuLuc", hieuluc);
                    }
                    var result = await conn.QueryAsync<Svdt_SuatVonDauTuViewModel>("SVDT_SuatVonDauTu_GetPaging", paramaters, null, 1800, CommandType.StoredProcedure);

                    var parametersFilter = new DynamicParameters();
                    parametersFilter.Add("@IDTinh", IdTinh);
                    parametersFilter.Add("@SoHieu", filter);
                    parametersFilter.Add("@pageIndex", page);
                    parametersFilter.Add("@TrangThai", sTrangThai);
                    parametersFilter.Add("@Tinh", tinh);
                    parametersFilter.Add($"@TuNgay", (tuNgay != null && tuNgay.Trim() != "null") ? tuNgay.Trim() : null);
                    parametersFilter.Add($"@DenNgay", (denNgay != null && denNgay.Trim() != "null") ? denNgay.Trim() : null);
                    parametersFilter.Add($"@LoaiThoiGian", loaiThoiGian != null ? loaiThoiGian.Trim() : "");
                    if (donvibanhanh != null && donvibanhanh != 0)
                    {
                        parametersFilter.Add("@DonViBanHanh", donvibanhanh);
                    }
                    if (hieuluc != null && hieuluc != 0)
                    {
                        parametersFilter.Add("@HieuLuc", hieuluc);
                    }
                    var resultFilter = await conn.QueryAsync<Svdt_SuatVonDauTuViewModel>("SVDT_SuatVonDauTu_Filter_NoPaging", parametersFilter, null, 1800, CommandType.StoredProcedure);

                    if (trangthaicongbo == null)
                    {
                        result = result.ToList();
                        resultFilter = resultFilter.ToList();
                    }
                    if (trangthaicongbo != null)
                    {
                        result = result.Where(x => Convert.ToInt32(x.IsPublic) == trangthaicongbo).OrderByDescending(x => x.HieuLuc).ToList();
                        resultFilter = resultFilter.Where(x => Convert.ToInt32(x.IsPublic) == trangthaicongbo).OrderByDescending(x => x.HieuLuc).ToList();
                    }

                    List<Svdt_SuatVonDauTuTapTin> lstTapTin = new List<Svdt_SuatVonDauTuTapTin>();
                    string sIDs = String.Join(",", result.Select(x => x.IDSuatVonDauTu).ToList());
                    string taptins = "EXEC [svdt_SuatVonDauTuTapTins_GetByListIdCSG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Svdt_SuatVonDauTuTapTin>(taptins).ToList();


                    var pagedSet = new
                    {
                        PageIndex = page,
                        TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                        PageSize = pageSize,
                        Items = result.ToList(),
                        FilterItems = resultFilter.ToList(),
                        TapTins = lstTapTin.GroupBy(x => x.IDSuatVonDauTu).Select(x => new
                        {
                            IDSuatVonDauTu = x.Key,
                            TapTins = x.Select(y => new
                            {
                                y.TapTin,
                                y.TenTapTin,
                                y.DungLuongTapTin,
                                y.Id
                            })
                        }).ToDictionary(x => x.IDSuatVonDauTu, x => x.TapTins)
                    };
                    return request.CreateResponse(HttpStatusCode.OK, pagedSet);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IDSuatVonDauTu", id);
                var result = await conn.QueryFirstOrDefaultAsync<Svdt_SuatVonDauTuViewModel>("SVDT_SuatVonDauTu_GetById", paramaters, null, null, CommandType.StoredProcedure);


                var paramFile = new DynamicParameters();
                paramFile.Add("@IDSuatVonDauTu", id);
                var files = await conn.QueryAsync<Svdt_SuatVonDauTuTapTin>("svdt_SuatVonDauTuTapTins_GetByIdCSG", paramFile, null, null,
                    CommandType.StoredProcedure);

                return request.CreateResponse(HttpStatusCode.OK, new { result = result, files = files });
            }
        }


        [HttpPost]
        [Route("checkfile")]
        public HttpResponseMessage CheckFile(HttpRequestMessage request)
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;
                var file = httpRequest.Files.Get("FileImport");
                string sErr = "";
                using (ExcelPackage package = new ExcelPackage(file.InputStream))
                {
                    //thong tin chung

                    // loại công trình
                    ExcelWorksheet worksheet1 = package.Workbook.Worksheets[1];
                    int colCount1 = worksheet1.Dimension.End.Column;  //get Column Count
                    int rowCount1 = worksheet1.Dimension.End.Row;     //get row count

                    string sErrFisrt = "";
                    List<string> allMaHieu_Sheet1 = new List<string>();
                    List<string> allMaCha_Sheet1 = new List<string>();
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
                            string col1 = worksheet1.Cells[row, 1].Value?.ToString().Trim();// chương mục mã hiệu
                            string col2 = worksheet1.Cells[row, 2].Value?.ToString().Trim();// loại công trình
                            string col3 = worksheet1.Cells[row, 3].Value?.ToString().Trim();// nội dung
                            string col4 = worksheet1.Cells[row, 4].Value?.ToString().Trim();// ghi chú
                            string col5 = worksheet1.Cells[row, 5].Value?.ToString().Trim();// mã cấp trên

                            if (!allMaCha_Sheet1.Contains(col5))
                            {
                                allMaCha_Sheet1.Add(col5);
                            }

                            if (!allMaHieu_Sheet1.Contains(col1))
                            {
                                allMaHieu_Sheet1.Add(col1);
                            }
                            else
                            {
                                err += "Mã hiệu: " + col1 + " bị trùng, ";
                            }

                            if (col1 == null || col1 == "")
                            {
                                err += "Mã hiệu không được để trống, ";
                            }
                            if (col2 == null || col2 == "")
                            {
                                err += "Loại công trình không được để trống, ";
                            }
                            //if (col3 == null || col3 == "")
                            //{
                            //    err += "Nội dung không được để trống, ";
                            //}
                            if (err != "")
                            {
                                err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                            }
                            sErrFisrt += err;
                        }
                    }

                    var checkParentNotExisted = allMaCha_Sheet1.Where(x => x != null && allMaHieu_Sheet1.Contains(x) == false).ToList();
                    if (checkParentNotExisted.Count > 0)
                    {
                        foreach (var item in checkParentNotExisted)
                        {
                            sErrFisrt += "Mã cấp trên " + item + " không tồn tại";
                        }
                    }

                    if (sErrFisrt != "") sErrFisrt = "<b>Sheet 1</b><br />" + sErrFisrt;

                    string sErrSecond = "";
                    ExcelWorksheet worksheet2 = package.Workbook.Worksheets[2];
                    int colCount2 = worksheet2.Dimension.End.Column;  //get Column Count
                    int rowCount2 = worksheet2.Dimension.End.Row;     //get row count
                    for (int row = 5; row <= rowCount2; row++)
                    {
                        bool chk = false;
                        for (int col = worksheet2.Dimension.Start.Column; col <= colCount1; col++)
                        {
                            var cellValue = worksheet2.Cells[row, col].Value;
                            if (cellValue != null)
                            {
                                chk = true;
                                break;
                            }
                        }
                        if (chk)
                        {
                            string err = "";
                            string col1 = worksheet2.Cells[row, 1].Value?.ToString().Trim();
                            string col2 = worksheet2.Cells[row, 2].Value?.ToString().Trim();
                            string col3 = worksheet2.Cells[row, 3].Value?.ToString().Trim();
                            string col4 = worksheet2.Cells[row, 4].Value?.ToString().Trim();
                            string col5 = worksheet2.Cells[row, 5].Value?.ToString().Trim();
                            string col6 = worksheet2.Cells[row, 6].Value?.ToString().Trim();
                            string col7 = worksheet2.Cells[row, 7].Value?.ToString().Trim();

                            if (col1 == null || col1 == "")
                            {
                                err += "Mã cấp trên không được để trống, ";
                            }
                            else
                            {
                                if (!allMaHieu_Sheet1.Contains(col1))
                                {
                                    err += "Mã cấp trên không tồn tại, ";
                                }
                            }
                            if (col3 == null || col3 == "")
                            {
                                err += "Công trình không được để trống, ";
                            }
                            if (col4 == null || col4 == "")
                            {
                                err += "Đơn vị không được để trống, ";
                            }
                            if (col5 == null || col5 == "")
                            {
                                err += "Suất vốn đầu tư không được để trống, ";
                            }
                            if (col5 == null || col5 == "")
                            {
                                err += "Suất vốn đầu tư không được để trống, ";
                            }
                            else
                            {
                                float f = 0;
                                bool success = float.TryParse(col5, out f);
                                if (!success)
                                    err += "Suất vốn đầu tư không đúng định dạng số";
                            }
                            if (col6 == null || col6 == "")
                            {
                                err += "Chi phí xây dựng không được để trống, ";
                            }
                            else
                            {
                                float f = 0;
                                bool success = float.TryParse(col6, out f);
                                if (!success)
                                    err += "Chi phí xây dựng/Lắp đặt không đúng định dạng số";
                            }
                            if (col7 == null || col7 == "")
                            {
                                err += "Chi phí thiết bị không được để trống, ";
                            }
                            else
                            {
                                float f = 0;
                                bool success = float.TryParse(col7, out f);
                                if (!success)
                                    err += "Chi phí thiết bị không đúng định dạng số";
                            }

                            if (err != "")
                            {
                                err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                            }
                            sErrSecond += err;
                        }
                    }
                    if (sErrSecond != "") sErrSecond = "<b>Sheet 2</b><br />" + sErrSecond;

                    string sErrThird = "";
                    ExcelWorksheet worksheet3 = package.Workbook.Worksheets[3];
                    int colCount3 = worksheet3.Dimension.End.Column;  //get Column Count
                    int rowCount3 = worksheet3.Dimension.End.Row;     //get row count
                    for (int row = 5; row <= rowCount3; row++)
                    {
                        bool chk = false;
                        for (int col = worksheet3.Dimension.Start.Column; col <= colCount1; col++)
                        {
                            var cellValue = worksheet3.Cells[row, col].Value;
                            if (cellValue != null)
                            {
                                chk = true;
                                break;
                            }
                        }
                        if (chk)
                        {
                            string err = "";
                            string col1 = worksheet3.Cells[row, 1].Value?.ToString().Trim();
                            string col2 = worksheet3.Cells[row, 2].Value?.ToString().Trim();
                            string col3 = worksheet3.Cells[row, 3].Value?.ToString().Trim();
                            string col4 = worksheet3.Cells[row, 4].Value?.ToString().Trim();
                            string col5 = worksheet3.Cells[row, 5].Value?.ToString().Trim();

                            if (col1 == null || col1 == "")
                            {
                                err += "Mã cấp trên không được để trống, ";
                            }
                            else
                            {
                                if (!allMaHieu_Sheet1.Contains(col1))
                                {
                                    err += "Mã cấp trên không tồn tại, ";
                                }
                            }
                            if (col3 == null || col3 == "")
                            {
                                err += "Bộ phận kết cấu không được để trống, ";
                            }
                            if (col4 == null || col4 == "")
                            {
                                err += "Đơn vị không được để trống, ";
                            }

                            if (col5 == null || col5 == "")
                            {
                                err += "Giá bộ phận kết cấu không được để trống, ";
                            }
                            else
                            {
                                float f = 0;
                                bool success = float.TryParse(col5, out f);
                                if (!success)
                                    err += "Giá bộ phận kết cấu không đúng định dạng số";
                            }

                            if (err != "")
                            {
                                err = "Dòng: " + row.ToString() + ": " + err + "<br />";
                            }
                            sErrThird += err;
                        }
                    }
                    if (sErrThird != "") sErrThird = "<b>Sheet 3</b><br />" + sErrThird;

                    sErr = sErrFisrt + sErrSecond + sErrThird;

                    return request.CreateResponse(HttpStatusCode.OK, sErr);
                }
            }
            catch (Exception e)
            {
                return request.CreateResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }


        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> Create(HttpRequestMessage request)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    var httpRequest = HttpContext.Current.Request;
                    Svdt_SuatVonDauTuViewModel SuatVonDauTuVm = JsonConvert.DeserializeObject<Svdt_SuatVonDauTuViewModel>(httpRequest["model"]);
                    var tapTinDinhKems = httpRequest.Files.GetMultiple("TapTinDinhKem[]");
                    var fileImport = httpRequest.Files.Get("FileImport");
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");

                    string tapTin = SuatVonDauTuVm.TapTin;
                    string tenTapTin = SuatVonDauTuVm.TenTapTin;
                    if (fileImport != null)
                    {
                        string patchUploadFileData = patchUpload + "/TapTinDuLieu/SuatVonDauTu/";
                        var filePathFolderFileData = HttpContext.Current.Server.MapPath(patchUploadFileData);
                        if (!Directory.Exists(filePathFolderFileData))
                        {
                            Directory.CreateDirectory(filePathFolderFileData);
                        }
                        var dotIndex = fileImport.FileName.LastIndexOf(".");
                        var exeCheck = fileImport.FileName.Substring(dotIndex + 1);
                        if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                        {
                            var data = new
                            {
                                success = false,
                                filepath = ""
                            };
                        }
                        else
                        {

                            var fname = fileImport.FileName.Replace('+', '-');
                            var filePath = HttpContext.Current.Server.MapPath(patchUploadFileData + $"{fname}");
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            fileImport.SaveAs(filePath);

                            tapTin = patchUploadFileData + $"{fname}";
                            tenTapTin = fname;
                        }
                    }

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@DonViBanHanh", SuatVonDauTuVm.DonViBanHanh);
                    paramaters.Add("@SoQuyetDinh", SuatVonDauTuVm.SoQuyetDinh);
                    paramaters.Add("@IDTinh", SuatVonDauTuVm.IDTinh);
                    paramaters.Add("@Ten", SuatVonDauTuVm.Ten);
                    paramaters.Add("@NgayBanHanh", SuatVonDauTuVm.NgayBanHanh);
                    paramaters.Add("@HieuLuc", SuatVonDauTuVm.HieuLuc);
                    paramaters.Add("@MoTa", SuatVonDauTuVm.MoTa);
                    paramaters.Add("@TrichYeu", SuatVonDauTuVm.TrichYeu);
                    paramaters.Add("@NguoiKy", SuatVonDauTuVm.NguoiKy);
                    paramaters.Add("@IsPublic", SuatVonDauTuVm.IsPublic);
                    paramaters.Add("@IDSuatVonDauTu", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    paramaters.Add("@ConHieuLuc", SuatVonDauTuVm.ConHieuLuc);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    paramaters.Add("@TenTapTin", tenTapTin);
                    paramaters.Add("@DungLuongTapTin", SuatVonDauTuVm.DungLuongTapTin);
                    paramaters.Add("@IdDonViBanHanh", SuatVonDauTuVm.IdDonViBanHanh);
                    paramaters.Add("@HieuLucNew", SuatVonDauTuVm.HieuLucNew);
                    paramaters.Add("@TapTin", tapTin);

                    await conn.ExecuteAsync("SVDT_SuatVonDauTu_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idSuatVonDauTu = paramaters.Get<int>("@IDSuatVonDauTu");

                    if (tapTinDinhKems.Count > 0)
                    {
                        string patchUploadDinhKem = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUploadDinhKem);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < tapTinDinhKems.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUploadDinhKem + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.svdt_SuatVonDauTuTapTins(IDSuatVonDauTu,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     idSuatVonDauTu + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUploadDinhKem + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }

                    return request.CreateResponse(HttpStatusCode.OK, idSuatVonDauTu);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("update")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(_connection))
                {
                    var httpRequest = HttpContext.Current.Request;
                    Svdt_SuatVonDauTuViewModel SuatVonDauTuVm = JsonConvert.DeserializeObject<Svdt_SuatVonDauTuViewModel>(httpRequest["model"]);

                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IDSuatVonDauTu", SuatVonDauTuVm.IDSuatVonDauTu);
                    var dataEdit = (await conn.QueryAsync<Svdt_SuatVonDauTuViewModel>("SVDT_SuatVonDauTu_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();
                    int ispublic = SuatVonDauTuVm.IsPublic == true ? 1 : 0;
                    var tapTinDinhKems = httpRequest.Files.GetMultiple("TapTinDinhKem[]");
                    var fileImport = httpRequest.Files.Get("FileImport");
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");

                    string tapTin = SuatVonDauTuVm.TapTin;
                    string tenTapTin = SuatVonDauTuVm.TenTapTin;
                    if (fileImport != null)
                    {
                        string patchUploadFileData = patchUpload + "/TapTinDuLieu/SuatVonDauTu/";
                        var filePathFolderFileData = HttpContext.Current.Server.MapPath(patchUploadFileData);
                        if (!Directory.Exists(filePathFolderFileData))
                        {
                            Directory.CreateDirectory(filePathFolderFileData);
                        }
                        var dotIndex = fileImport.FileName.LastIndexOf(".");
                        var exeCheck = fileImport.FileName.Substring(dotIndex + 1);
                        if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                        {
                            var data = new
                            {
                                success = false,
                                filepath = ""
                            };
                        }
                        else
                        {
                            var fname = fileImport.FileName.Replace('+', '-');
                            var filePath = HttpContext.Current.Server.MapPath(patchUploadFileData + $"{fname}");
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            fileImport.SaveAs(filePath);

                            tapTin = patchUploadFileData + $"{fname}";
                            tenTapTin = fname;
                        }
                    }

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@DonViBanHanh", SuatVonDauTuVm.DonViBanHanh);
                    paramaters.Add("@SoQuyetDinh", SuatVonDauTuVm.SoQuyetDinh);
                    paramaters.Add("@IDTinh", SuatVonDauTuVm.IDTinh);
                    paramaters.Add("@Ten", SuatVonDauTuVm.Ten);
                    paramaters.Add("@NgayBanHanh", SuatVonDauTuVm.NgayBanHanh);
                    paramaters.Add("@HieuLuc", SuatVonDauTuVm.HieuLuc);
                    paramaters.Add("@MoTa", SuatVonDauTuVm.MoTa);
                    paramaters.Add("@TrichYeu", SuatVonDauTuVm.TrichYeu);
                    paramaters.Add("@NguoiKy", SuatVonDauTuVm.NguoiKy);
                    paramaters.Add("@TapTin", tapTin);
                    paramaters.Add("@IsPublic", SuatVonDauTuVm.IsPublic);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    paramaters.Add("@ConHieuLuc", SuatVonDauTuVm.ConHieuLuc);
                    paramaters.Add("@IDSuatVonDauTu", SuatVonDauTuVm.IDSuatVonDauTu);
                    paramaters.Add("@TenTapTin", tenTapTin);
                    paramaters.Add("@DungLuongTapTin", SuatVonDauTuVm.DungLuongTapTin);
                    paramaters.Add("@IdDonViBanHanh", SuatVonDauTuVm.IdDonViBanHanh);
                    paramaters.Add("@HieuLucNew", SuatVonDauTuVm.HieuLucNew);
                    if (dataEdit.IsPublic == false && SuatVonDauTuVm.IsPublic == true)
                    {
                        paramaters.Add("@PublicBy", User.Identity.GetUserId());
                        paramaters.Add("@PublicDate", DateTime.Today.ToString("MM/dd/yyyy"));
                    }
                    else if (dataEdit.IsPublic == true && SuatVonDauTuVm.IsPublic == false)
                    {
                        paramaters.Add("@PublicBy", "");
                        paramaters.Add("@PublicDate", null);
                    }
                    else
                    {
                        paramaters.Add("@PublicBy", "");
                        paramaters.Add("@PublicDate", null);
                    }
                    await conn.ExecuteAsync("SVDT_SuatVonDauTu_Update", paramaters, null, null,
                        CommandType.StoredProcedure);

                    var parHis = new DynamicParameters();
                    parHis.Add("@IDChiSoGia", SuatVonDauTuVm.IDSuatVonDauTu);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_SuatVonDauTu", parHis, null, null, CommandType.StoredProcedure);



                    if (httpRequest.Files.Count > 0)
                    {
                        // xóa hết các file đã đính kèm trước đó
                        string getItem = "EXEC [svdt_SuatVonDauTuTapTins_GetByIdCSG] @IDSuatVonDauTu =" + SuatVonDauTuVm.IDSuatVonDauTu + "";
                        List<Svdt_SuatVonDauTuTapTin> items = conn.Query<Svdt_SuatVonDauTuTapTin>(getItem).ToList();
                        foreach (var item in items)
                        {
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [svdt_SuatVonDauTuTapTins_Delete] @Id =" + item.Id + "";
                            conn.Execute(delItem);
                        }


                        string patchUploadDinhKem = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUploadDinhKem);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUploadDinhKem + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.svdt_SuatVonDauTuTapTins(IDSuatVonDauTu,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     SuatVonDauTuVm.IDSuatVonDauTu + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUploadDinhKem + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }
                    return request.CreateResponse(HttpStatusCode.OK, SuatVonDauTuVm.IDSuatVonDauTu);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [Route("updatecongbo")]
        [HttpPut]
        [Permission(Action = "Update", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> UpdateCongBo(HttpRequestMessage request, Svdt_SuatVonDauTuViewModel SuatVonDauTuVm)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDSuatVonDauTu", SuatVonDauTuVm.IDSuatVonDauTu);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("SVDT_SuatVonDauTu_UpdateCongBo", paramaters, null, null,
                        CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, SuatVonDauTuVm.IDSuatVonDauTu);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }




        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, int id)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDSuatVonDauTu", id);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("SVDT_SuatVonDauTu_delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, id);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("deletes")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> Deletes(HttpRequestMessage request, string ids)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDSuatVonDauTu", id);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("SVDT_SuatVonDauTu_delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    }
                    conn.Close();
                    return request.CreateResponse(HttpStatusCode.OK, ids);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("updatecongbos")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> UpdateCongBos(HttpRequestMessage request, List<int> ids)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    foreach (int id in ids)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDSuatVonDauTu", id);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("SVDT_SuatVonDauTu_UpdateCongBo", paramaters, null, null,
                            CommandType.StoredProcedure);
                    }
                    conn.Close();
                }
                return request.CreateResponse(HttpStatusCode.OK, ids);
            }
            catch (Exception ex)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [Route("suatvondautucongtrinh/addlist")]
        public async Task<HttpResponseMessage> AddListChiSoGiaVung(HttpRequestMessage request, List<Svdt_SuatVonDauTuCongTrinhViewModel> cts)
        {
            if (ModelState.IsValid)
            {
                //try
                //{
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var dt = new DataTable();
                    dt.Columns.Add("IDSuatVonDauTu", typeof(int));
                    dt.Columns.Add("SuatVonDauTu", typeof(decimal));
                    dt.Columns.Add("ChiPhiXayDung", typeof(decimal));
                    dt.Columns.Add("ChiPhiThietBi", typeof(decimal));
                    dt.Columns.Add("LoaiCongTrinh", typeof(string));
                    dt.Columns.Add("NhomCongTrinh", typeof(string));
                    dt.Columns.Add("CongTrinh", typeof(string));
                    dt.Columns.Add("DonVi", typeof(string));
                    dt.Columns.Add("PhamVi", typeof(string));
                    dt.Columns.Add("GhiChu", typeof(string));
                    dt.Columns.Add("MaHieu", typeof(string));
                    foreach (var item in cts)
                    {
                        //dt.Rows.Add(
                        //    item.IDSuatVonDauTu,
                        //    item.SuatVonDauTu,
                        //    item.ChiPhiXayDung,
                        //    item.ChiPhiThietBi,
                        //    item.LoaiCongTrinh,
                        //    item.NhomCongTrinh,
                        //    item.CongTrinh,
                        //    item.DonVi,
                        //    item.PhamVi,
                        //    item.GhiChu,
                        //    item.MaHieu
                        //    );
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@data", dt.AsTableValuedParameter("dbo.dfSuatVonDauTuCongTrinh"));
                    await conn.ExecuteAsync("SVDT_SuatVonDauTuCongTrinh_Import", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, "Ok");
                }
                //}
                //catch (Exception e)
                //{
                //    return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
                //}
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }
        [HttpPost]
        [Route("gxdthbophanketcau/addlist")]
        public async Task<HttpResponseMessage> GXDTHBoPhanKetCau(HttpRequestMessage request, List<Svdt_GXDTHBoPhanKetCauViewModel> gxdth)
        {
            if (ModelState.IsValid)
            {
                //try
                //{
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var dt = new DataTable();
                    dt.Columns.Add("IDSuatVonDauTu", typeof(int));
                    dt.Columns.Add("PhamVi", typeof(string));
                    dt.Columns.Add("LoaiCongTrinh", typeof(string));
                    dt.Columns.Add("NhomCongTrinh", typeof(string));
                    dt.Columns.Add("CongTrinh", typeof(string));
                    dt.Columns.Add("TenBoPhan", typeof(string));
                    dt.Columns.Add("DonVi", typeof(string));
                    dt.Columns.Add("Gia", typeof(decimal));
                    dt.Columns.Add("GhiChu", typeof(string));
                    dt.Columns.Add("MaHieu", typeof(string));
                    foreach (var item in gxdth)
                    {
                        //dt.Rows.Add(
                        //    item.PhamVi,
                        //    item.LoaiCongTrinh,
                        //    item.NhomCongTrinh,
                        //    item.CongTrinh,
                        //    item.TenBoPhan,
                        //    item.DonVi,
                        //    item.Gia,
                        //    item.GhiChu,
                        //    item.MaHieu
                        //    );
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@data", dt.AsTableValuedParameter("dbo.dfGXDTHBoPhanKetCau"));
                    await conn.ExecuteAsync("SVDT_GXDTHBoPhanKetCau_Import", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, "Ok");
                }
                //}
                //catch (Exception e)
                //{
                //    return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
                //}
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPost]
        [Route("suatvondautu/addChiTiet")]
        public async Task<HttpResponseMessage> ThemChiTiet(HttpRequestMessage request, ImportSuatVonDauTuViewModel data)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }

                        var lstRoot = data.GC.Where(x => x.MaCapTren == null).ToList();
                        foreach (var r in lstRoot)
                            await InsertAsync(r, data.IdSuatVonDauTu, conn, data.GC, null, "svdt_LoaiCongTrinh_Import");

                        var sql = "select Id,MaHieu from svdt_LoaiCongTrinh where IDSuatVonDauTu = " + data.IdSuatVonDauTu;
                        List<svdt_LoaiCongTrinh> svdt_CM = conn.QueryAsync<svdt_LoaiCongTrinh>(sql).Result.ToList();

                        var dtSV = new DataTable();
                        dtSV.Columns.Add("SuatVonDauTu", typeof(decimal));
                        dtSV.Columns.Add("ChiPhiXayDung", typeof(decimal));
                        dtSV.Columns.Add("ChiPhiThietBi", typeof(decimal));
                        dtSV.Columns.Add("CongTrinh", typeof(string));
                        dtSV.Columns.Add("DonVi", typeof(string));
                        dtSV.Columns.Add("GhiChu", typeof(string));
                        dtSV.Columns.Add("MaHieu", typeof(string));
                        dtSV.Columns.Add("IdLoaiCongTrinh", typeof(int));
                        foreach (var item in data.SV)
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
                        var paramater1s = new DynamicParameters();
                        paramater1s.Add("@data", dtSV.AsTableValuedParameter("dbo.dfSuatVonDauTuCongTrinhNEW"));
                        await conn.ExecuteAsync("SVDT_SuatVonDauTuCongTrinh_Import", paramater1s, null, 1800, CommandType.StoredProcedure);


                        var dtBPKC = new DataTable();
                        dtBPKC.Columns.Add("MaHieu", typeof(string));
                        dtBPKC.Columns.Add("BoPhanKetCau", typeof(string));
                        dtBPKC.Columns.Add("GiaBoPhanKetCau", typeof(decimal));
                        dtBPKC.Columns.Add("DonVi", typeof(string));
                        dtBPKC.Columns.Add("IdLoaiCongTrinh", typeof(string));
                        foreach (var item in data.BPKC)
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
                        paramater2s.Add("@data", dtBPKC.AsTableValuedParameter("dbo.dfSuatVonDauTuBPKCCongTrinhNEW"));
                        await conn.ExecuteAsync("SVDT_SuatVonDauTuBPKCCongTrinh_Import", paramater2s, null, 1800, CommandType.StoredProcedure);

                        return request.CreateResponse(HttpStatusCode.OK, "Ok");
                    }
                }
                catch (Exception e)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        public async Task InsertAsync(Models.GC cm, int IdSuatVonDauTu, SqlConnection conn, List<Models.GC> chuongMucs, int? idParent, string procName)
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
                    await InsertAsync(c, IdSuatVonDauTu, conn, chuongMucs, idCha, procName);
        }

        [Route("suatvondautuchitietdelete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBSVDT")]
        public async Task<HttpResponseMessage> SuatVonDauTuChiTiet_Delete(HttpRequestMessage request, int id)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDSuatVonDauTu", id);
                    await conn.ExecuteAsync("SVDT_SuatVonDauTuChiTiet_delete", paramaters, null, 1800, CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, id);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("UploadFile")]
        [HttpPost]
        //[Permission(Action = "Write", Function = "DXDM")]
        public HttpResponseMessage UploadFile(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                //try
                //{
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                //List<Portal_FileDeXuat> pathfile = new List<Portal_FileDeXuat>();
                if (httpRequest.Files.Count > 0)
                {
                    var docfiles = new List<string>();
                    foreach (string file in httpRequest.Files)
                    {
                        var postedFile = httpRequest.Files[file];
                        var fname = postedFile.FileName.Replace('+', '-');
                        pathfile = "/UploadedFiles/Van-ban/" + $"{postedFile.FileName}";
                        var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/Van-ban/" + $"{fname}");
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                        postedFile.SaveAs(filePath);
                    }
                }
                var data = new
                {
                    success = true,
                    filepath = pathfile
                };
                response = request.CreateResponse(HttpStatusCode.Created, data);
                //}
                //catch (Exception ex)
                //{
                //    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                //}

                return response;
            });
        }

        [Route("DeleteFile")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBSVDT")]
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    //int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        //string select = "SELECT TapTin FROM svdt_SuatVonDauTu WHERE IDSuatVonDauTu = " + iddelete;
                        //string taptin = conn.Query<string>(select).FirstOrDefault();
                        //string filename = taptin.Split('/').LastOrDefault().Trim();
                        //string sql = "UPDATE svdt_SuatVonDauTu SET TapTin = '' WHERE IDSuatVonDauTu = " + iddelete;
                        //result = conn.Execute(sql);
                        //if (result == -1)
                        //{
                        //    throw new Exception();
                        //}
                        //else
                        //{
                        try
                        {
                            //var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/Van-ban/" + $"{filename}");
                            //if (File.Exists(filePath))
                            //{
                            //    File.Delete(filePath);
                            //}
                            string getItem = "EXEC [svdt_SuatVonDauTuTapTins_GetById] @Id =" + iddelete + "";
                            Svdt_SuatVonDauTuTapTin item = conn.Query<Svdt_SuatVonDauTuTapTin>(getItem).FirstOrDefault();
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [svdt_SuatVonDauTuTapTins_Delete] @Id =" + iddelete + "";
                            conn.Execute(delItem);
                        }
                        catch (Exception ex)
                        {
                            //string update = "UPDATE svdt_SuatVonDauTu SET TapTin = N'" + taptin + "' WHERE IDSuatVonDauTu = " + iddelete;
                            //conn.Execute(update);
                            throw new Exception();
                        }
                        //}
                        conn.Close();
                    }
                    return request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        [Route("exportexcelchisogia")]
        [HttpPost]
        public string ExportExcelChiSoGia(List<Svdt_SuatVonDauTuViewModel> listSuatVonDauTu)
        {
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
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/suatvondautu.xlsx");
            var documentName = $"suatvondautu-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listSuatVonDauTu)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = from item in dmTinhs
                                                             where chiTiet.IDTinh == item.IDTinh
                                                             select item.Ten;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.SoQuyetDinh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 5].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.HieuLuc.ToString();
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 10].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 12].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 13].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:M" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        }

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
    }
}
