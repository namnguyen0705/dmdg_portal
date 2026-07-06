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
    [RoutePrefix("api/chisogiaapi")]
    [Authorize]
    public class ChiSoGiaAPIController : ApiControllerBase
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        readonly string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;

        public ChiSoGiaAPIController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDocumentRepository DocumentRepository) : base(unitOfWork, errorRepository)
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
        [Permission(Action = "Read", Function = "CBCSGXD")]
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
                    if (donvibanhanh != null && donvibanhanh != 0) { 
                         paramaters.Add("@DonViBanHanh", donvibanhanh);
                    }
                    if (hieuluc != null && hieuluc != 0) {
                        paramaters.Add("@HieuLuc", hieuluc);
                    }
                    var result = await conn.QueryAsync<Csgf_ChiSoGiaViewModel>("CSGF_ChiSoGia_GetPaging", paramaters, null, 1800, CommandType.StoredProcedure);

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
                    var resultFilter = await conn.QueryAsync<Csgf_ChiSoGiaViewModel>("CSGF_ChiSoGia_Filter_NoPaging", parametersFilter, null, 1800, CommandType.StoredProcedure);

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

                    List<csgf_ChiSoGiaTapTin> lstTapTin = new List<csgf_ChiSoGiaTapTin>();
                    string sIDs = String.Join(",", result.Select(x => x.IDChiSoGia).ToList());
                    string taptins = "EXEC [csgf_ChiSoGiaTapTins_GetByListIdCSG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<csgf_ChiSoGiaTapTin>(taptins).ToList();


                    var pagedSet = new 
                    {
                        PageIndex = page,
                        TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                        PageSize = pageSize,
                        Items = result.ToList(),
                        FilterItems = resultFilter.ToList(),
                        TapTins = lstTapTin.GroupBy(x => x.IDChiSoGia).Select(x => new
                        {
                            IDChiSoGia = x.Key,
                            TapTins = x.Select(y => new
                            {
                                y.TapTin,
                                y.TenTapTin,
                                y.DungLuongTapTin,
                                y.Id
                            })
                        }).ToDictionary(x => x.IDChiSoGia, x => x.TapTins)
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
        [Permission(Action = "Read", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> GetById(HttpRequestMessage request, int id)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IDChiSoGia", id);
                var result = await conn.QueryFirstOrDefaultAsync<Csgf_ChiSoGiaViewModel>("CSGF_ChiSoGia_GetById", paramaters, null, null, CommandType.StoredProcedure);

                var paramFile = new DynamicParameters();
                paramFile.Add("@IDChiSoGia", id);
                var files = await conn.QueryAsync<csgf_ChiSoGiaTapTin>("csgf_ChiSoGiaTapTins_GetByIdCSG", paramFile, null, null,
                    CommandType.StoredProcedure);

                return request.CreateResponse(HttpStatusCode.OK, new { result = result, files = files });
            }
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> Create(HttpRequestMessage request)
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;
                Csgf_ChiSoGiaViewModel ChiSoGiaVm = JsonConvert.DeserializeObject<Csgf_ChiSoGiaViewModel>(httpRequest["model"]);
                var tapTinDinhKems = httpRequest.Files.GetMultiple("TapTinDinhKem[]");
                var fileImport = httpRequest.Files.Get("FileImport");
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");

                    string tapTin = ChiSoGiaVm.TapTin;
                    string tenTapTin = ChiSoGiaVm.TenTapTin;
                    // đính kèm file dữ liệu
                    if (fileImport != null)
                    {
                        string patchUploadFileData = patchUpload + "/TapTinDuLieu/ChiSoGia/";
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
                            var filePath = HttpContext.Current.Server.MapPath(patchUploadFileData + $"{fileImport.FileName}");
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
                    paramaters.Add("@TenChiSoGia", ChiSoGiaVm.TenChiSoGia);
                    paramaters.Add("@IDTinh", ChiSoGiaVm.IDTinh);
                    paramaters.Add("@SoHieu", ChiSoGiaVm.SoHieu);
                    paramaters.Add("@NgayThangVanBan", ChiSoGiaVm.NgayThangVanBan);
                    paramaters.Add("@HieuLuc", ChiSoGiaVm.HieuLuc);
                    paramaters.Add("@NamGoc", ChiSoGiaVm.NamGoc);
                    paramaters.Add("@NamApDung", ChiSoGiaVm.NamApDung);
                    paramaters.Add("@IsPublic", ChiSoGiaVm.IsPublic);
                    paramaters.Add("@IDChiSoGia", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    paramaters.Add("@ConHieuLuc", ChiSoGiaVm.ConHieuLuc);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    paramaters.Add("@TenTapTin", tenTapTin);
                    paramaters.Add("@DungLuongTapTin", ChiSoGiaVm.DungLuongTapTin);
                    paramaters.Add("@IdDonViBanHanh", ChiSoGiaVm.IdDonViBanHanh);
                    paramaters.Add("@TapTin", tapTin);
                    paramaters.Add("@HieuLucNew", ChiSoGiaVm.HieuLucNew);
                    paramaters.Add("@NoiDung", ChiSoGiaVm.NoiDung);
                    paramaters.Add("@TrichYeu", ChiSoGiaVm.TrichYeu);
                    paramaters.Add("@NguoiKy", ChiSoGiaVm.NguoiKy);

                    await conn.ExecuteAsync("CSGF_ChiSoGia_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idChiSoGia = paramaters.Get<int>("@IDChiSoGia");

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
                            var postedFile = tapTinDinhKems[i];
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
                                var filePath = HttpContext.Current.Server.MapPath(patchUploadDinhKem + $"{ timeStamp }" + "_" + $"{postedFile.FileName}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.csgf_ChiSoGiaTapTins(IDChiSoGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     idChiSoGia + "," +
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

                    return request.CreateResponse(HttpStatusCode.OK, idChiSoGia);
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [Route("update")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request)
        {
            if (ModelState.IsValid)
            {
                var httpRequest = HttpContext.Current.Request;
                Csgf_ChiSoGiaViewModel ChiSoGiaVm = JsonConvert.DeserializeObject<Csgf_ChiSoGiaViewModel>(httpRequest["model"]);

                var tapTinDinhKems = httpRequest.Files.GetMultiple("TapTinDinhKem[]");
                var fileImport = httpRequest.Files.Get("FileImport");

                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    try
                    {
                        var parGetSingle = new DynamicParameters();
                        parGetSingle.Add("@IDChiSoGia", ChiSoGiaVm.IDChiSoGia);
                        var dataEdit = (await conn.QueryAsync<Csgf_ChiSoGiaViewModel>("CSGF_ChiSoGia_GetById", parGetSingle, null, null,
                            CommandType.StoredProcedure)).FirstOrDefault();

                        int ispublic = ChiSoGiaVm.IsPublic == true ? 1 : 0;

                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");

                        string tapTin = ChiSoGiaVm.TapTin;
                        string tenTapTin = ChiSoGiaVm.TenTapTin;
                        // đính kèm file dữ liệu
                        if (fileImport != null)
                        {
                            string patchUploadFileData = patchUpload + "/TapTinDuLieu/ChiSoGia/";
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
                        paramaters.Add("@TenChiSoGia", ChiSoGiaVm.TenChiSoGia);
                        paramaters.Add("@IDTinh", ChiSoGiaVm.IDTinh);
                        paramaters.Add("@SoHieu", ChiSoGiaVm.SoHieu);
                        paramaters.Add("@NgayThangVanBan", ChiSoGiaVm.NgayThangVanBan);
                        paramaters.Add("@HieuLuc", ChiSoGiaVm.HieuLuc);
                        paramaters.Add("@NamGoc", ChiSoGiaVm.NamGoc);
                        paramaters.Add("@NamApDung", ChiSoGiaVm.NamApDung);
                        paramaters.Add("@NoiDung", ChiSoGiaVm.NoiDung);
                        paramaters.Add("@TrichYeu", ChiSoGiaVm.TrichYeu);
                        paramaters.Add("@NguoiKy", ChiSoGiaVm.NguoiKy);
                        paramaters.Add("@TapTin", tapTin);
                        paramaters.Add("@IsPublic", ChiSoGiaVm.IsPublic);
                        paramaters.Add("@IDChiSoGia", ChiSoGiaVm.IDChiSoGia);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        paramaters.Add("@ConHieuLuc", ChiSoGiaVm.ConHieuLuc);
                        paramaters.Add("@TenTapTin", tenTapTin);
                        paramaters.Add("@DungLuongTapTin", ChiSoGiaVm.DungLuongTapTin);
                        paramaters.Add("@IdDonViBanHanh", ChiSoGiaVm.IdDonViBanHanh);
                        paramaters.Add("@HieuLucNew", ChiSoGiaVm.HieuLucNew);
                        if(dataEdit.IsPublic == false && ChiSoGiaVm.IsPublic == true)
                        {
                            paramaters.Add("@PublicBy", User.Identity.GetUserId());
                            paramaters.Add("@PublicDate", DateTime.Today.ToString("MM/dd/yyyy"));
                        }
                        else if (dataEdit.IsPublic == true && ChiSoGiaVm.IsPublic == false)
                        {
                            paramaters.Add("@PublicBy", "");
                            paramaters.Add("@PublicDate", null);
                        }
                        else
                        {
                            paramaters.Add("@PublicBy", "");
                            paramaters.Add("@PublicDate", null);
                        }
                        await conn.ExecuteAsync("CSGF_ChiSoGia_Update", paramaters, null, null, CommandType.StoredProcedure);

                        var parHis = new DynamicParameters();
                        parHis.Add("@IDChiSoGia", ChiSoGiaVm.IDChiSoGia);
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
                        await conn.ExecuteAsync("GhiLog_HuyCongBo_ChiSoGia", parHis, null, null, CommandType.StoredProcedure);


                        if (tapTinDinhKems.Count > 0)
                        {
                            // xóa hết các file đã đính kèm trước đó
                            string getItem = "EXEC [csgf_ChiSoGiaTapTins_GetByIdCSG] @IDChiSoGia =" + ChiSoGiaVm.IDChiSoGia + "";
                            List<csgf_ChiSoGiaTapTin> items = conn.Query<csgf_ChiSoGiaTapTin>(getItem).ToList();
                            foreach (var item in items)
                            {
                                var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                string delItem = "EXEC [csgf_ChiSoGiaTapTins_Delete] @Id =" + item.Id + "";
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
                                    string insert = @"INSERT INTO dbo.csgf_ChiSoGiaTapTins(IDChiSoGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                        ")VALUES(" +
                                                         ChiSoGiaVm.IDChiSoGia + "," +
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
                    }
                    catch(Exception ex)
                    {

                    }
                    return request.CreateResponse(HttpStatusCode.OK, ChiSoGiaVm.IDChiSoGia);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [Route("updatecongbo")]
        [HttpPut]
        [Permission(Action = "Update", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> UpdateCongBo(HttpRequestMessage request, Csgf_ChiSoGiaViewModel ChiSoGiaVm)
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
                    paramaters.Add("@IDChiSoGia", ChiSoGiaVm.IDChiSoGia);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("CSGF_ChiSoGia_UpdateCongBo", paramaters, null, null,
                        CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, ChiSoGiaVm.IDChiSoGia);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBCSGXD")]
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
                    paramaters.Add("@IDChiSoGia", id);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("CSGF_ChiSoGia_delete", paramaters, null, 1800, CommandType.StoredProcedure);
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
        [Permission(Action = "Delete", Function = "CBCSGXD")]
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
                        paramaters.Add("@IDChiSoGia", id);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("CSGF_ChiSoGia_delete", paramaters, null, 1800, CommandType.StoredProcedure);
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
        [Permission(Action = "Push", Function = "CBCSGXD")]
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
                        paramaters.Add("@IDChiSoGia", id);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("CSGF_ChiSoGia_UpdateCongBo", paramaters, null, null,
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
        [Route("checkfile")]
        public HttpResponseMessage CheckFile(HttpRequestMessage request, List<csgf_CheckFileViewModel> fileCheck)
        {
            return CreateHttpResponse(request, () =>
            {
                try
                {
                    string err = "";
                    string checkSoHieu = "";
                    foreach (var item in fileCheck)
                    {
                        int thang;
                        bool isThang = int.TryParse(item.Thang.ToString(), out thang);
                        if (!isThang)
                        {
                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng THÁNG;<br />";
                        }

                        int quy;
                        bool isQuy = int.TryParse(item.Quy.ToString(), out quy);
                        if (!isQuy)
                        {
                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng QUÝ;<br />";
                        }

                        int namcongbo;
                        if (item.NamCongBo != 0)
                        {
                            bool isNamCongBo = int.TryParse(item.NamCongBo.ToString(), out namcongbo);
                            if (!isNamCongBo)
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng NĂM CÔNG BỐ;<br />";
                            }
                        }
                        else
                        {
                            err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không có NĂM CÔNG BỐ;<br />";
                        }

                        if (checkSoHieu == "")
                            checkSoHieu = item.SoHieu.Trim();
                        else
                        {
                            if (item.SoHieu != null)
                            {
                                if (checkSoHieu != item.SoHieu.Trim())
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " SỐ HIỆU khác nhau;<br />";
                                    checkSoHieu = item.SoHieu.Trim();
                                }
                            }
                            else
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " SỐ HIỆU không có;<br />";
                            }
                        }

                        int thangss;
                        if (item.ThangSoSanh != null)
                        {
                            bool isThangSS = int.TryParse(item.ThangSoSanh.ToString(), out thangss);
                            if (!isThangSS)
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng THÁNG SO SÁNH;<br />";
                            }
                        }
                        int quyss;
                        if (item.QuySoSanh != null)
                        {
                            bool isQuySS = int.TryParse(item.QuySoSanh.ToString(), out quyss);
                            if (!isQuySS)
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng QUÝ SO SÁNH;<br />";
                            }
                        }
                        int namss;
                        if (item.NamSoSanh != null)
                        {
                            bool isNamSS = int.TryParse(item.NamSoSanh.ToString(), out namss);
                            if (!isNamSS)
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không đúng định dạng NĂM SO SÁNH;<br />";
                            }
                        }
                        if (item.Row == 567)
                        {
                            string aaa = "123";
                        }
                        double csg;
                        if (item.Sheet != 4)
                        {
                            if (item.ChiSoGia != null)
                            {
                                bool isCSG = Double.TryParse(item.ChiSoGia, out csg);
                                if (!isCSG)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Chỉ số giá;<br />";
                                }
                            }
                            else
                            {
                                err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " không có Chỉ số giá;<br />";
                            }
                        }
                        double csgss;
                        if (item.Sheet != 4)
                        {
                            if (item.ChiSoGiaSoSanh != null && item.Sheet != 4)
                            {
                                bool isCSGSS = Double.TryParse(item.ChiSoGiaSoSanh, out csgss);
                                if (!isCSGSS)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Chỉ số giá so sánh;<br />";
                                }
                            }
                        }
                        if (item.Sheet == 4)
                        {
                            double vl;
                            if (item.VL != null)
                            {
                                bool isVL = Double.TryParse(item.VL, out vl);
                                if (!isVL)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Vật liệu;<br />";
                                }
                            }
                            double nc;
                            if (item.NC != null)
                            {
                                bool isCN = Double.TryParse(item.NC, out nc);
                                if (!isCN)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Nhân công;<br />";
                                }
                            }
                            double mtc;
                            if (item.MTC != null)
                            {
                                bool isMTC = Double.TryParse(item.MTC, out mtc);
                                if (!isMTC)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Máy thi công;<br />";
                                }
                            }

                            double vlss;
                            if (item.SoSanhVL != null)
                            {
                                bool isVLSS = Double.TryParse(item.SoSanhVL, out vlss);
                                if (!isVLSS)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Vật liệu so sánh;<br />";
                                }
                            }
                            double ncss;
                            if (item.SoSanhNC != null )
                            {
                                bool isCN = Double.TryParse(item.SoSanhNC, out ncss);
                                if (!isCN)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Nhân công;<br />";
                                }
                            }
                            double mtcss;
                            if (item.SoSanhMTC != null )
                            {
                                bool isMTCSS = Double.TryParse(item.SoSanhMTC, out mtcss);
                                if (!isMTCSS)
                                {
                                    err += "Sheet: " + item.Sheet + " - dòng: " + item.Row + " sai định dạng Máy thi công so sánh;<br />";
                                }
                            }
                        }

                    }
                    return request.CreateResponse(HttpStatusCode.OK, err);
                }
                catch (Exception e)
                {
                    return request.CreateResponse(HttpStatusCode.BadRequest, e.Message);
                }
            });
        }

        [HttpGet]
        [Route("deletechitiet")]
        public async Task<HttpResponseMessage> AddListChiSoXDCT(HttpRequestMessage request, int id)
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

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IdChiSoGia", id);
                        await conn.ExecuteAsync("csgf_Xoa_Delete", paramaters, null, 1800, CommandType.StoredProcedure);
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


        [HttpPost]
        [Route("csg_xdct/addlist")]
        public async Task<HttpResponseMessage> AddListChiSoXDCT(HttpRequestMessage request, List<csgf_XayDungCongTrinhViewModel> vungs)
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
                        var dt = new DataTable();
                        dt.Columns.Add("IDChiSoGia", typeof(int));
                        dt.Columns.Add("KhuVuc", typeof(string));
                        dt.Columns.Add("NamCongBo", typeof(int));
                        dt.Columns.Add("TenCongTrinh", typeof(string));
                        dt.Columns.Add("LoaiCongTrinh", typeof(string));
                        dt.Columns.Add("ChiSoGia", typeof(decimal));
                        dt.Columns.Add("Thang", typeof(int));
                        dt.Columns.Add("Quy", typeof(int));
                        dt.Columns.Add("ThangSoSanh", typeof(int));
                        dt.Columns.Add("QuySoSanh", typeof(int));
                        dt.Columns.Add("NamSoSanh", typeof(int));
                        dt.Columns.Add("ChiSoGiaSoSanh", typeof(decimal));
                        foreach (var item in vungs)
                        {
                            dt.Rows.Add(
                                item.IDChiSoGia,
                                item.KhuVuc,
                                item.NamCongBo,
                                item.TenCongTrinh,
                                item.LoaiCongTrinh,
                                item.ChiSoGia,
                                item.Thang,
                                item.Quy,
                                item.ThangSoSanh,
                                item.QuySoSanh,
                                item.NamSoSanh,
                                item.ChiSoGiaSoSanh
                                );
                        }

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@data", dt.AsTableValuedParameter("dbo.df_csgf_XayDungCongTrinh"));
                        await conn.ExecuteAsync("CSGF_XayDungCongTrinh_Import", paramaters, null, 1800, CommandType.StoredProcedure);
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

        [HttpPost]
        [Route("csg_xd/addlist")]
        public async Task<HttpResponseMessage> AddListChiSoXD(HttpRequestMessage request, List<csgf_XayDungViewModel> vungs)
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
                        var dt = new DataTable();
                        dt.Columns.Add("IDChiSoGia", typeof(int));
                        dt.Columns.Add("KhuVuc", typeof(string));
                        dt.Columns.Add("NamCongBo", typeof(int));
                        dt.Columns.Add("TenCongTrinh", typeof(string));
                        dt.Columns.Add("LoaiCongTrinh", typeof(string));
                        dt.Columns.Add("ChiSoGia", typeof(decimal));
                        dt.Columns.Add("Thang", typeof(int));
                        dt.Columns.Add("Quy", typeof(int));
                        dt.Columns.Add("ThangSoSanh", typeof(int));
                        dt.Columns.Add("QuySoSanh", typeof(int));
                        dt.Columns.Add("NamSoSanh", typeof(int));
                        dt.Columns.Add("ChiSoGiaSoSanh", typeof(decimal));
                        foreach (var item in vungs)
                        {
                            dt.Rows.Add(
                                item.IDChiSoGia,
                                item.KhuVuc,
                                item.NamCongBo,
                                item.TenCongTrinh,
                                item.LoaiCongTrinh,
                                item.ChiSoGia,
                                item.Thang,
                                item.Quy,
                                item.ThangSoSanh,
                                item.QuySoSanh,
                                item.NamSoSanh,
                                item.ChiSoGiaSoSanh
                                );
                        }

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@data", dt.AsTableValuedParameter("dbo.df_csgf_XayDungCongTrinh"));
                        await conn.ExecuteAsync("CSGF_XayDung_Import", paramaters, null, 1800, CommandType.StoredProcedure);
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

        [HttpPost]
        [Route("csg_vlncmtc/addlist")]
        public async Task<HttpResponseMessage> AddListVLNCMTC(HttpRequestMessage request, List<csgf_VLNCMTCViewModel> vungs)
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
                        var dt = new DataTable();
                        dt.Columns.Add("IDChiSoGia", typeof(int));
                        dt.Columns.Add("KhuVuc", typeof(string));
                        dt.Columns.Add("NamCongBo", typeof(int));
                        dt.Columns.Add("TenCongTrinh", typeof(string));
                        dt.Columns.Add("LoaiCongTrinh", typeof(string));
                        dt.Columns.Add("Thang", typeof(int));
                        dt.Columns.Add("Quy", typeof(int));
                        dt.Columns.Add("VL", typeof(decimal));
                        dt.Columns.Add("NC", typeof(decimal));
                        dt.Columns.Add("MTC", typeof(decimal));
                        dt.Columns.Add("ThangSoSanh", typeof(int));
                        dt.Columns.Add("QuySoSanh", typeof(int));
                        dt.Columns.Add("NamSoSanh", typeof(int));
                        dt.Columns.Add("SoSanhVL", typeof(decimal));
                        dt.Columns.Add("SoSanhNC", typeof(decimal));
                        dt.Columns.Add("SoSanhMTC", typeof(decimal));
                        foreach (var item in vungs)
                        {
                            dt.Rows.Add(
                                item.IDChiSoGia,
                                item.KhuVuc,
                                item.NamCongBo,
                                item.TenCongTrinh,
                                item.LoaiCongTrinh,
                                item.Thang,
                                item.Quy,
                                item.VL,
                                item.NC,
                                item.MTC,
                                item.ThangSoSanh,
                                item.QuySoSanh,
                                item.NamSoSanh,
                                item.SoSanhVL,
                                item.SoSanhNC,
                                item.SoSanhMTC
                                );
                        }

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@data", dt.AsTableValuedParameter("dbo.df_csgf_VLNCMTC"));
                        await conn.ExecuteAsync("CSGF_VLNCMTC_Import", paramaters, null, 1800, CommandType.StoredProcedure);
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

        [HttpPost]
        [Route("csg_vlcy/addlist")]
        public async Task<HttpResponseMessage> AddListVLCY(HttpRequestMessage request, List<csgf_VLCYViewModel> vungs)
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
                        var dt = new DataTable();
                        dt.Columns.Add("IDChiSoGia", typeof(int));
                        dt.Columns.Add("KhuVuc", typeof(string));
                        dt.Columns.Add("NamCongBo", typeof(int));
                        dt.Columns.Add("TenCongTrinh", typeof(string));
                        dt.Columns.Add("LoaiCongTrinh", typeof(string));
                        dt.Columns.Add("Thang", typeof(int));
                        dt.Columns.Add("Quy", typeof(int));
                        dt.Columns.Add("ThangSoSanh", typeof(int));
                        dt.Columns.Add("QuySoSanh", typeof(int));
                        dt.Columns.Add("NamSoSanh", typeof(int));
                        dt.Columns.Add("ChiSoGiaSoSanh", typeof(decimal));
                        dt.Columns.Add("ChiSoGia", typeof(decimal));
                        foreach (var item in vungs)
                        {
                            dt.Rows.Add(
                                item.IDChiSoGia,
                                item.KhuVuc,
                                item.NamCongBo,
                                item.TenCongTrinh,
                                item.LoaiCongTrinh,
                                item.Thang,
                                item.Quy,
                                item.ThangSoSanh,
                                item.QuySoSanh,
                                item.NamSoSanh,
                                item.ChiSoGiaSoSanh,
                                item.ChiSoGia
                                );
                        }

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@data", dt.AsTableValuedParameter("dbo.df_csgf_VLCY"));
                        await conn.ExecuteAsync("CSGF_VLCY_Import", paramaters, null, 1800, CommandType.StoredProcedure);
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

        [Route("deletechitietall/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> DeleteChiTietAll(HttpRequestMessage request, int id)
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
                    paramaters.Add("@IDChiSoGia", id);
                    await conn.ExecuteAsync("CSGF_ChiSoGiaChiTiet_delete", paramaters, null, 1800, CommandType.StoredProcedure);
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
                        pathfile = "/UploadedFiles/Van-ban/" + $"{fname}";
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
        [Permission(Action = "Delete", Function = "CBCSGXD")]
        public async Task<HttpResponseMessage> DeleteFile(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }

                        try
                        {
                            string getItem = "EXEC [csgf_ChiSoGiaTapTins_GetById] @Id =" + iddelete + "";
                            csgf_ChiSoGiaTapTin item = conn.Query<csgf_ChiSoGiaTapTin>(getItem).FirstOrDefault();
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [csgf_ChiSoGiaTapTins_Delete] @Id =" + iddelete + "";
                            conn.Execute(delItem);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception();
                        }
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
        public string ExportExcelChiSoGia(List<Csgf_ChiSoGiaViewModel> listChiSoGia)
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
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/chisogiacongbo.xlsx");
            var documentName = $"chisogiacongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listChiSoGia)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = from item in dmTinhs
                                                             where chiTiet.IDTinh == item.IDTinh
                                                             select item.Ten;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.TenChiSoGia;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.SoHieu != null ? chiTiet.SoHieu : "";
                            sheet.Cells[rowIndex, 5].Value = chiTiet.NgayThangVanBan != null ? chiTiet.NgayThangVanBan.ToString() : "";
                            sheet.Cells[rowIndex, 6].Value = chiTiet.HieuLuc.ToString();
                            sheet.Cells[rowIndex, 7].Value = chiTiet.NamGoc.ToString();
                            sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 9].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 10].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 11].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 12].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 13].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 14].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:N" + rowIndex])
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
