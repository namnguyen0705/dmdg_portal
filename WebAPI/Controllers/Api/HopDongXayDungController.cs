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
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/hopdongxaydung")]
    [Authorize]
    public class HopDongXayDungController : ApiController
    {
        public readonly string ConnectString = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public readonly string ConnectStringApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> GetListPaging(HttpRequestMessage request, string keyword, int pageIndex, int pageSize, int? trangthaicongbo = null, string tuNgay = null, string denNgay = null)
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
                paramaters.Add("@TrangThai", sTrangThai);
                paramaters.Add($"@TuNgay", (tuNgay.Trim() != "null") ? tuNgay.Trim() : null);
                paramaters.Add($"@DenNgay", (denNgay.Trim() != "null") ? denNgay.Trim() : null);
                var result = await conn.QueryAsync<CongTrinhDuAnViewModel>("hd_CongTrinh_Admin_GetPaging", paramaters, null, null,
                    CommandType.StoredProcedure);

                var paramatersFilter = new DynamicParameters();
                paramatersFilter.Add($"@keyword", keyword);
                paramatersFilter.Add($"@pageIndex", pageIndex);
                paramatersFilter.Add("@TrangThai", sTrangThai);
                paramatersFilter.Add($"@TuNgay", (tuNgay.Trim() != "null") ? tuNgay.Trim() : null);
                paramatersFilter.Add($"@DenNgay", (denNgay.Trim() != "null") ? denNgay.Trim() : null);
                var resultFilter = await conn.QueryAsync<CongTrinhDuAnViewModel>("hd_CongTrinh_Admin_Filter_NoPaging", paramatersFilter, null, null,
                    CommandType.StoredProcedure);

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
                
                List<HD_CongTrinhTapTin> lstTapTin = new List<HD_CongTrinhTapTin>();
                string sIDs = String.Join(",", result.Select(x => x.IDCongTrinh).ToList());
                string taptins = "EXEC [hd_CongTrinhTapTins_GetByListIdHD] @IDs ='" + sIDs + "'";
                lstTapTin = conn.Query<HD_CongTrinhTapTin>(taptins).ToList();

                var pageResult = new 
                {
                    Items = result.ToList(),
                    TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                    FilterItems = resultFilter.ToList(),
                    TapTins = lstTapTin.GroupBy(x => x.IDCongTrinh).Select(x => new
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
              
                return request.CreateResponse(HttpStatusCode.OK, pageResult);
            }
        }


        [HttpPost]
        [Route("update")]
        [Permission(Action = "Update", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> Update(HttpRequestMessage request)
        {
            if (ModelState.IsValid)
            {
                var httpRequest = HttpContext.Current.Request;
                CongTrinhDuAnViewModel congTrinhDuAn = JsonConvert.DeserializeObject<CongTrinhDuAnViewModel>(httpRequest["model"]);
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@Id", congTrinhDuAn.IdCapCongTrinh);
                    var dataEdit = (await conn.QueryAsync<CongTrinhDuAnViewModel>("hd_CongTrinh_Admin_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@IDCongTrinh", congTrinhDuAn.IDCongTrinh);
                    paramaters.Add("@TenCongTrinh", congTrinhDuAn.TenCongTrinh);
                    paramaters.Add("@DiaDiem", congTrinhDuAn.DiaDiem);
                    paramaters.Add("@ChuDauTu", congTrinhDuAn.ChuDauTu);
                    paramaters.Add("@TMDT", congTrinhDuAn.TMDT);
                    paramaters.Add("@IsPublic", congTrinhDuAn.IsPublic);
                    paramaters.Add("@MoTa", congTrinhDuAn.MoTa);
                    paramaters.Add("@TapTin", congTrinhDuAn.TapTin);
                    paramaters.Add("@ConHieuLuc", congTrinhDuAn.ConHieuLuc);
                    paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                    paramaters.Add("@TenTapTin", congTrinhDuAn.TenTapTin);
                    paramaters.Add("@DungLuongTapTin", congTrinhDuAn.DungLuongTapTin);
                    paramaters.Add("@DonViCungCapThongTin", congTrinhDuAn.DonViCungCapThongTin);
                    paramaters.Add("@SoDienThoai", congTrinhDuAn.SoDienThoai);
                    paramaters.Add("@DiaChiDonVi", congTrinhDuAn.DiaChiDonVi);
                    paramaters.Add("@NgayCungCapThongTin", congTrinhDuAn.NgayCungCapThongTin);
                    paramaters.Add("@DiaChiChuDauTu", congTrinhDuAn.DiaChiChuDauTu);
                    paramaters.Add("@DiaDiemXayDung", congTrinhDuAn.DiaDiemXayDung);
                    paramaters.Add("@HinhThucDauTu", congTrinhDuAn.HinhThucDauTu);
                    paramaters.Add("@IdNhomDuAn", congTrinhDuAn.IdNhomDuAn);
                    paramaters.Add("@IdCapCongTrinh", congTrinhDuAn.IdCapCongTrinh);
                    paramaters.Add("@IdNhomCongTrinh", congTrinhDuAn.IdNhomCongTrinh);
                    paramaters.Add("@CongSuat", congTrinhDuAn.CongSuat);
                    paramaters.Add("@NangLuc", congTrinhDuAn.NangLuc);
                    paramaters.Add("@SoQuyetDinh", congTrinhDuAn.SoQuyetDinh);
                    paramaters.Add("@NgayQuyetDinh", congTrinhDuAn.NgayQuyetDinh);
                    paramaters.Add("@TongMucDauTu_GhiChu", congTrinhDuAn.TongMucDauTu_GhiChu);
                    paramaters.Add("@CPBoiThuongHoTroTaiDinhCu", congTrinhDuAn.CPBoiThuongHoTroTaiDinhCu);
                    paramaters.Add("@CPBoiThuongHoTroTaiDinhCu_GhiChu", congTrinhDuAn.CPBoiThuongHoTroTaiDinhCu_GhiChu);
                    paramaters.Add("@CPXayDung", congTrinhDuAn.CPXayDung);
                    paramaters.Add("@CPXayDung_GhiChu", congTrinhDuAn.CPXayDung_GhiChu);
                    paramaters.Add("@CPThietBi", congTrinhDuAn.CPThietBi);
                    paramaters.Add("@CPThietBi_GhiChu", congTrinhDuAn.CPThietBi_GhiChu);
                    paramaters.Add("@CPQuanLyDuAn", congTrinhDuAn.CPQuanLyDuAn);
                    paramaters.Add("@CPQuanLyDuAn_GhiChu", congTrinhDuAn.CPQuanLyDuAn_GhiChu);
                    paramaters.Add("@CPTuVanDauTuXayDung", congTrinhDuAn.CPTuVanDauTuXayDung);
                    paramaters.Add("@CPTuVanDauTuXayDung_GhiChu", congTrinhDuAn.CPTuVanDauTuXayDung_GhiChu);
                    paramaters.Add("@CPKhac", congTrinhDuAn.CPKhac);
                    paramaters.Add("@CPKhac_GhiChu", congTrinhDuAn.CPKhac_GhiChu);
                    paramaters.Add("@CPDuPhong", congTrinhDuAn.CPDuPhong);
                    paramaters.Add("@CPDuPhong_GhiChu", congTrinhDuAn.CPDuPhong_GhiChu);
                    if (dataEdit.IsPublic == false && congTrinhDuAn.IsPublic == true)
                    {
                        paramaters.Add("@PublicBy", User.Identity.GetUserId());
                        paramaters.Add("@PublicDate", DateTime.Today.ToString("MM/dd/yyyy"));
                    }
                    else if (dataEdit.IsPublic == true && congTrinhDuAn.IsPublic == false)
                    {
                        paramaters.Add("@PublicBy", "");
                        paramaters.Add("@PublicDate", null);
                    }
                    else
                    {
                        paramaters.Add("@PublicBy", "");
                        paramaters.Add("@PublicDate", null);
                    }

                    await conn.ExecuteAsync("hd_CongTrinh_Admin_Update", paramaters, null, null,
                        CommandType.StoredProcedure);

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
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.hd_CongTrinhTapTins(IDCongTrinh,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     congTrinhDuAn.IDCongTrinh + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }
                    return request.CreateResponse(HttpStatusCode.OK, congTrinhDuAn.IDCongTrinh);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [HttpPost]
        [Route("updatecongbo")]
        [Permission(Action = "Update", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> UpdateCongBo(HttpRequestMessage request, CongTrinhDuAnViewModel congTrinhDuAn)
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
                    paramaters.Add("@IDCongTrinh", congTrinhDuAn.IDCongTrinh);
                    paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                    await conn.ExecuteAsync("hd_CongTrinh_Admin_CongBo", paramaters, null, null,
                        CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, congTrinhDuAn.IDCongTrinh);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }


        [Route("deletes")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> Deletes(HttpRequestMessage request, string ids)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@Id", id);
                        await conn.ExecuteAsync("hd_CongTrinh_Admin_Delete", paramaters, null, null,
                            CommandType.StoredProcedure);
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
        [Permission(Action = "Push", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> UpdateCongBos(HttpRequestMessage request, List<int> ids)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    foreach (int id in ids)
                    {
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@IDCongTrinh", id);
                        paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("hd_CongTrinh_Admin_CongBo", paramaters, null, null,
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
        [Route("updatelstcongbo")]
        [Permission(Action = "Update", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> UpdateCongBo(HttpRequestMessage request, string listId)
        {
            var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);
            if (ModelState.IsValid)
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var paramaters = new DynamicParameters();
                    foreach (var item in lst)
                    {
                        paramaters.Add("@IDCongTrinh", item);
                        paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                        await conn.ExecuteAsync("hd_CongTrinh_Admin_CongBo", paramaters, null, null,
                            CommandType.StoredProcedure);
                    }

                    return request.CreateResponse(HttpStatusCode.OK, lst);
                }
            }
            else
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, ModelState);
            }
        }

        [Route("detail/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> Details(HttpRequestMessage request, int id)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@Id", id);
                var result = await conn.QueryFirstOrDefaultAsync<CongTrinhDuAnViewModel>("hd_CongTrinh_Admin_GetById", paramaters, null, null,
                    CommandType.StoredProcedure);

                var paramFile = new DynamicParameters();
                paramFile.Add("@IDCongTrinh", id);
                var files = await conn.QueryAsync<HD_CongTrinhTapTin>("hd_CongTrinhTapTins_GetByIdCSG", paramFile, null, null,
                    CommandType.StoredProcedure);

                return request.CreateResponse(HttpStatusCode.OK, new { result = result, files = files });
            }
        }

        [HttpDelete]
        [Route("delete")]
        [Permission(Action = "Delete", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> Delete(HttpRequestMessage request, int iddelete)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var paramaters = new DynamicParameters();
                paramaters.Add("@Id", iddelete);
                await conn.ExecuteAsync("hd_CongTrinh_Admin_Delete", paramaters, null, null,
                    CommandType.StoredProcedure);
            }
            return request.CreateResponse(HttpStatusCode.OK, "OK");

        }

        [Route("deletemulti/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> DeleteMulti(HttpRequestMessage request, string listId)
        {
            var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);

            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                try
                {
                    foreach (var item in lst)
                    {
                        paramaters.Add("@Id", item);
                        await conn.ExecuteAsync("hd_CongTrinh_Admin_Delete", paramaters, null, null,
                        CommandType.StoredProcedure);
                        await conn.ExecuteAsync("hd_HopDong_Admin_Delete", paramaters, null, null,
                        CommandType.StoredProcedure);
                    }
                }
                catch (Exception ex)
                {
                    return request.CreateResponse(HttpStatusCode.BadRequest, ex);
                }


                return request.CreateResponse(HttpStatusCode.OK, lst);
            }


        }

        [Route("exportexcelhopdong")]
        [HttpPost]
        public string ExportExcelHopDong(List<CongTrinhDuAnViewModel> listHopDong)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/hopdongxaydung.xlsx");
            var documentName = $"hopdongxaydung-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listHopDong)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.TenCongTrinh;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.DiaDiem;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.ChuDauTu;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TMDT;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 8].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 9].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 10].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 11].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 12].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:L" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                        }
                        sheet.Column(5).Style.Numberformat.Format = "#,##0";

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
        [Permission(Action = "Delete", Function = "CBHDXD")]
        public async Task<HttpResponseMessage> DeleteFile(HttpRequestMessage request, int iddelete)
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
                            string getItem = "EXEC [hd_CongTrinhTapTins_GetById] @Id =" + iddelete + "";
                            HD_CongTrinhTapTin item = conn.Query<HD_CongTrinhTapTin>(getItem).FirstOrDefault();
                            var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            string delItem = "EXEC [hd_CongTrinhTapTins_Delete] @Id =" + iddelete + "";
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
        }


        [Route("getallnhomduan")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAllNhomDuAn(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(ConnectStringApp))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var result = await conn.QueryAsync<CongTrinhDungChung>("NhomDuAn_GetAll", null, null, null,
                    CommandType.StoredProcedure);
                return request.CreateResponse(HttpStatusCode.OK, result);
            }
        }

        [Route("getallnhomcongtrinh")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAllNhomCongTrinh(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(ConnectStringApp))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var result = await conn.QueryAsync<CongTrinhDungChung>("NhomCongTrinh_GetAll", null, null, null,
                    CommandType.StoredProcedure);
                return request.CreateResponse(HttpStatusCode.OK, result);
            }
        }

        [Route("getallcapcongtrinh")]
        [HttpGet]
        public async Task<HttpResponseMessage> GetAllCapCongTrinh(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(ConnectStringApp))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var result = await conn.QueryAsync<CongTrinhDungChung>("CapCongTrinh_GetAll", null, null, null,
                    CommandType.StoredProcedure);
                return request.CreateResponse(HttpStatusCode.OK, result);
            }
        }
    }

    public class CongTrinhDungChung
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }
}
