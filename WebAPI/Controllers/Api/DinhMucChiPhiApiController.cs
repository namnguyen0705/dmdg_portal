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
using System.Web.Http;
using System.Web.Script.Serialization;
using Common;
using Dapper;
using Data.Models;
using Data.Models.BangGia;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/dinhmucchiphi")]
    [Authorize]
    public class DinhMucChiPhiApiController : ApiController
    {
        public readonly string ConnectString = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> GetListPaging(HttpRequestMessage request, string keyword, int pageIndex, int pageSize, int? idLoai = null, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var sTrangThai = trangthaicongbo == null ? "" : trangthaicongbo.ToString();
                var paramaters = new DynamicParameters();
                paramaters.Add($"@keyword", keyword);
                paramaters.Add($"@pageIndex", pageIndex);
                paramaters.Add($"@pageSize", pageSize);
                paramaters.Add($"@IdLoai", idLoai);
                paramaters.Add($"@TrangThai", sTrangThai);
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
                var result = await conn.QueryAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_Admin_GetPaging", paramaters, null, null,
                    CommandType.StoredProcedure);
                var parametersFilter = new DynamicParameters();
                parametersFilter.Add($"@keyword", keyword);
                parametersFilter.Add($"@pageIndex", pageIndex);
                parametersFilter.Add($"@IdLoai", idLoai);
                parametersFilter.Add($"@TrangThai", sTrangThai);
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
                var resultFilter = await conn.QueryAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_Admin_NoPaging", parametersFilter, null, null,
                    CommandType.StoredProcedure);


                string sIDQLDAs = String.Join(",", result.Where(x => x.Loai == 1).Select(x => x.IDDinhMuc).ToList());
                string taptinQLDAs = "EXEC [cpqlda_DinhMucTapTins_GetByListIdDM] @IDs ='" + sIDQLDAs + "'";
                var lstTapTinQLDA = conn.Query<Cpqlda_DinhMucTapTin>(taptinQLDAs).Select(x => new{ 
                    Id = x.Id,
                    IDDinhMuc = "1-" + x.IDDinhMuc,
                    TenTapTin = x.TenTapTin ,
                    TapTin = x.TapTin,
                    DungLuongTapTin = x.DungLuongTapTin
                }).ToList();
                
                string sIDQHs = String.Join(",", result.Where(x => x.Loai == 2).Select(x => x.IDDinhMuc).ToList());
                string taptinQHs = "EXEC [cpqh_DinhMucTapTins_GetByListIdDM] @IDs ='" + sIDQHs + "'";
                var lstTapTinQH = conn.Query<Cpqlda_DinhMucTapTin>(taptinQHs).Select(x => new {
                    Id = x.Id,
                    IDDinhMuc = "2-" + x.IDDinhMuc,
                    TenTapTin = x.TenTapTin,
                    TapTin = x.TapTin,
                    DungLuongTapTin = x.DungLuongTapTin
                }).ToList();

                var lstTapTin = lstTapTinQLDA.Union(lstTapTinQH);

                var pageResult = new 
                {
                    Items = result.ToList(),
                    TotalRows = resultFilter.Count(),
                    FilterItems = resultFilter.ToList(),
                    TapTins = lstTapTin.GroupBy(x => x.IDDinhMuc).Select(x => new
                    {
                        IDDinhMuc = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IDDinhMuc, x => x.TapTins)
                };
                return request.CreateResponse(HttpStatusCode.OK, pageResult);
            }
        }

        [HttpGet]
        [Route("getvbthaythe")]
        public async Task<HttpResponseMessage> GetVbThayThe(HttpRequestMessage request, int loai)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@Loai", loai);
                var allListDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_GetAllVbThayThe", paramaters, null, 1800, CommandType.StoredProcedure);
                allListDinhMucs = allListDinhMucs.Take(20);

                var response = request.CreateResponse(HttpStatusCode.OK, allListDinhMucs);
                return response;
            }
        }

        [HttpPost]
        [Route("update")]
        [Permission(Action = "Update", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    var httpRequest = HttpContext.Current.Request;
                    Dm_DinhMucChiPhiViewModel dinhMuc = JsonConvert.DeserializeObject<Dm_DinhMucChiPhiViewModel>(httpRequest["model"]);

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDDinhMuc", dinhMuc.IDDinhMuc);
                    paramaters.Add("@Ten", dinhMuc.Ten);
                    paramaters.Add("@SoHieu", dinhMuc.SoHieu);
                    paramaters.Add("@Ma", dinhMuc.Ma);
                    paramaters.Add("@MoTa", dinhMuc.MoTa);
                    paramaters.Add("@IDTinh", dinhMuc.IDTinh == 0 ? null : dinhMuc.IDTinh);
                    paramaters.Add("@IsPublic", dinhMuc.IsPublic);
                    paramaters.Add("@NgayBanHanh", dinhMuc.NgayBanHanh);
                    paramaters.Add("@NgayHieuLuc", dinhMuc.NgayHieuLuc);
                    paramaters.Add("@TapTin", dinhMuc.TapTin);
                    paramaters.Add("@Loai", dinhMuc.Loai);
                    paramaters.Add("@NguoiKy", dinhMuc.NguoiKy);
                    paramaters.Add("@TrichYeu", dinhMuc.TrichYeu);
                    paramaters.Add("@HieuLuc", dinhMuc.HieuLuc);
                    paramaters.Add("@ConHieuLuc", dinhMuc.ConHieuLuc);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    paramaters.Add("@TenTapTin", dinhMuc.TenTapTin);
                    paramaters.Add("@DungLuongTapTin", dinhMuc.DungLuongTapTin);
                    paramaters.Add("@IdDonViBanHanh", dinhMuc.IdDonViBanHanh);
                    paramaters.Add("@HieuLucNew", dinhMuc.HieuLucNew);
                    paramaters.Add("@IdThayTheDinhMuc", dinhMuc.IdThayTheDinhMuc);
                    paramaters.Add("@IdLoaiThayThe", dinhMuc.IdLoaiThayThe);

                    int ispublic = dinhMuc.IsPublic == true ? 1 : 0;

                    try
                    {
                        var parGetSingle = new DynamicParameters();
                        parGetSingle.Add("@IDDinhMuc", dinhMuc.IDDinhMuc);
                        parGetSingle.Add("@Loai", dinhMuc.Loai);
                        var dataEdit = (await conn.QueryAsync<Dm_DinhMucChiPhiViewModel>("DinhMucChiPhi_Admin_GetById", parGetSingle, null, null, CommandType.StoredProcedure)).FirstOrDefault();


                        await conn.ExecuteAsync("DinhMucChiPhi_Admin_Update", paramaters, null, null, CommandType.StoredProcedure);

                        var parHis = new DynamicParameters();
                        parHis.Add("@IDDinhMuc", dinhMuc.IDDinhMuc);
                        parHis.Add("@LoaiCP", dinhMuc.Loai);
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
                        await conn.ExecuteAsync("GhiLog_HuyCongBo_DinhMucChiPhi", parHis, null, null, CommandType.StoredProcedure);


                    }
                    catch (Exception ex)
                    {
                        string aa = ex.ToString();
                    }

                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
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
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{postedFile.FileName}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);

                                //QLDA
                                if (dinhMuc.Loai == 1)
                                {
                                    string insert = @"INSERT INTO dbo.cpqlda_DinhMucTapTins(IDDinhMuc,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     dinhMuc.IDDinhMuc + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{postedFile.FileName}" + "'" + "," +
                                                     "N'" + postedFile.FileName + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                    conn.Execute(insert);
                                }
                                else
                                {
                                    string insert = @"INSERT INTO dbo.cpqh_DinhMucTapTins(IDDinhMuc,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     dinhMuc.IDDinhMuc + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{postedFile.FileName}" + "'" + "," +
                                                     "N'" + postedFile.FileName + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                    conn.Execute(insert);
                                }
                                
                            }
                        }
                    }
                    
                    return request.CreateResponse(HttpStatusCode.OK, dinhMuc.IDDinhMuc);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPut]
        [Route("updatecongbo")]
        [Permission(Action = "Update", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> UpdateCongBo(HttpRequestMessage request, Dm_DinhMucViewModel dinhMuc)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDDinhMuc", dinhMuc.IDDinhMuc);
                    paramaters.Add("@Loai", dinhMuc.Loai);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("DinhMucChiPhiAdmin_CongBo", paramaters, null, null,
                        CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, dinhMuc.IDTinh);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [HttpPut]
        [Route("updatecongbos")]
        [Permission(Action = "Update", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> UpdateCongBos(HttpRequestMessage request, List<Dm_DinhMucViewModel> dinhMucs)
        {
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    foreach (var dinhMuc in dinhMucs)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDDinhMuc", dinhMuc.IDDinhMuc);
                        paramaters.Add("@Loai", dinhMuc.Loai);
                        paramaters.Add("@ActionBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("DinhMucChiPhiAdmin_CongBo", paramaters, null, null,
                            CommandType.StoredProcedure);
                    }
                    return request.CreateResponse(HttpStatusCode.OK, dinhMucs);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [Route("detail")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> Details(HttpRequestMessage request, int id, int loai)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IDDinhMuc", id);
                paramaters.Add("@Loai", loai);
                var result = await conn.QueryFirstOrDefaultAsync<Dm_DinhMucChiPhiViewModel>("DinhMucChiPhi_Admin_GetById", paramaters, null, null,
                    CommandType.StoredProcedure);
                //if(result.IdThayTheDinhMuc != null || result.IdThayTheDinhMuc != 0)
                //{
                //    var paramThayThe = new DynamicParameters();
                //    paramThayThe.Add("@Loai", result.IdLoaiThayThe);
                //    paramThayThe.Add("@IdThayTheDinhMuc", result.IdThayTheDinhMuc);

                //    try
                //    {
                //        result.ThayTheDinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("DinhMucChiPhiThayThe_Admin_GetById", paramThayThe, null, null, CommandType.StoredProcedure);
                //    }
                //    catch(Exception e)
                //    {

                //    }
                //}

                if(loai == 1)
                {
                    var paramFile = new DynamicParameters();
                    paramFile.Add("@IDDinhMuc", id);
                    var files = await conn.QueryAsync<Cpqlda_DinhMucTapTin>("cpqlda_DinhMucTapTins_GetByIdDM", paramFile, null, null,
                        CommandType.StoredProcedure);

                    return request.CreateResponse(HttpStatusCode.OK, new { result = result, files = files });
                }
                else
                {
                    var paramFile = new DynamicParameters();
                    paramFile.Add("@IDDinhMuc", id);
                    var files = await conn.QueryAsync<Cpqh_DinhMucTapTin>("cpqh_DinhMucTapTins_GetByIdDM", paramFile, null, null,
                        CommandType.StoredProcedure);

                    return request.CreateResponse(HttpStatusCode.OK, new { result = result, files = files });
                }
            }
        }

        [HttpDelete]
        [Route("delete")]
        [Permission(Action = "Delete", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, int id, int loai)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var paramaters = new DynamicParameters();
                paramaters.Add("@IDDinhMuc", id);
                paramaters.Add("@Loai", loai);
                paramaters.Add("@ActionBy", User.Identity.GetUserId());
                await conn.ExecuteAsync("DinhMucChiPhi_Admin_Delete", paramaters, null, null,
                    CommandType.StoredProcedure);
            }
            return request.CreateResponse(HttpStatusCode.OK, "OK");

        }

        [HttpDelete]
        [Route("deletes")]
        [Permission(Action = "Delete", Function = "CBDINHMUCCHIPHI")]
        public async Task<HttpResponseMessage> Deletes(HttpRequestMessage request, string ids)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var idss = new JavaScriptSerializer().Deserialize<List<string>>(ids);
                foreach (string arrs in idss)
                {
                    var arr = arrs.Split('-');
                    int id = Convert.ToInt32(arr[0]);
                    int loai = Convert.ToInt32(arr[1]);
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDDinhMuc", id);
                    paramaters.Add("@Loai", loai);
                    paramaters.Add("@ActionBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("DinhMucChiPhi_Admin_Delete", paramaters, null, null,
                        CommandType.StoredProcedure);
                }
            }
            return request.CreateResponse(HttpStatusCode.OK, "OK");

        }

        [Route("exportexceldinhmucchiphi")]
        [HttpPost]
        public string ExportExcelDonGia(List<Dm_DinhMucViewModel> listDMChiPhi)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/dinhmucchiphi.xlsx");
            var documentName = $"dinhmucchiphi-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDMChiPhi)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoHieu;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh.ToString();
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TenLoaiDinhMuc;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.TenTinh;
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


        [Route("DeleteFile")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDINHMUCCHIPHI")]
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int id, int loai)
        {
            HttpResponseMessage response = null;
            try
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    try
                    {
                        if(loai == 1)
                        {
                            string getItem = "EXEC [cpqlda_DinhMucTapTins_GetById] @Id =" + id + "";
                            Cpqlda_DinhMucTapTin item = conn.Query<Cpqlda_DinhMucTapTin>(getItem).FirstOrDefault();
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [cpqlda_DinhMucTapTins_Delete] @Id =" + id + "";
                            conn.Execute(delItem);
                        }
                        else
                        {
                            string getItem = "EXEC [cpqh_DinhMucTapTins_GetById] @Id =" + id + "";
                            Cpqh_DinhMucTapTin item = conn.Query<Cpqh_DinhMucTapTin>(getItem).FirstOrDefault();
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [cpqh_DinhMucTapTins_Delete] @Id =" + id + "";
                            conn.Execute(delItem);
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        throw new Exception();
                    }
                    conn.Close();
                }
                return request.CreateResponse(HttpStatusCode.Created, id);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }
            return response;
        }
    }
}
