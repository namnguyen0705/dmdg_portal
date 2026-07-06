using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Web.Script.Serialization;
using System.Web;
using System.IO;
using OfficeOpenXml;
using Microsoft.AspNet.Identity;


namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/pushdata")]
    [AllowAnonymous]
    public class PushDataController : ApiControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public PushDataController(IUnitOfWork unitOfWork, IErrorRepository errorRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
        }

        [Route("csg")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<HttpResponseMessage> CSG(HttpRequestMessage request, ChiSoGiaPushDto ChiSoGiaVm)
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var parTinh = new DynamicParameters();
                    parTinh.Add("@Ma", ChiSoGiaVm.MaTinh);
                    var tinh = await conn.QueryAsync<Tinh>("Dc_dmTinh_GetByMa", parTinh, null, 1800, CommandType.StoredProcedure);

                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                    string directory = string.Empty;
                    directory = patchUpload + "/TapTinDuLieu/ChiSoGia/";
                    string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), ChiSoGiaVm.TenTapTin);

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@TenChiSoGia", ChiSoGiaVm.Ten);
                    paramaters.Add("@IDTinh", tinh.FirstOrDefault().Id);
                    paramaters.Add("@SoHieu", ChiSoGiaVm.SoHieu);
                    paramaters.Add("@NgayThangVanBan", ChiSoGiaVm.NgayThangVanBan);
                    paramaters.Add("@HieuLuc", ChiSoGiaVm.HieuLuc);
                    paramaters.Add("@NamGoc", ChiSoGiaVm.NamGoc);
                    paramaters.Add("@NamApDung", ChiSoGiaVm.NamApDung);
                    paramaters.Add("@IsPublic", ChiSoGiaVm.IsPublic);
                    paramaters.Add("@IDChiSoGia", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    paramaters.Add("@ConHieuLuc", ChiSoGiaVm.ConHieuLuc);
                    paramaters.Add("@ActionBy", null);
                    paramaters.Add("@TenTapTin", ChiSoGiaVm.TenTapTin);
                    paramaters.Add("@DungLuongTapTin", 0);
                    paramaters.Add("@IdDonViBanHanh", ChiSoGiaVm.IdDonViBanHanh);
                    paramaters.Add("@TapTin", directory + "/" + ChiSoGiaVm.TenTapTin);
                    paramaters.Add("@HieuLucNew", ChiSoGiaVm.HieuLucNew);
                    paramaters.Add("@NoiDung", ChiSoGiaVm.NoiDung);
                    paramaters.Add("@TrichYeu", ChiSoGiaVm.TrichYeu);
                    paramaters.Add("@NguoiKy", ChiSoGiaVm.NguoiKy);

                    await conn.ExecuteAsync("CSGF_ChiSoGia_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idChiSoGia = paramaters.Get<int>("@IDChiSoGia");

                    if (idChiSoGia > 0)
                    {
                        if (ChiSoGiaVm.Files.Length > 0)
                        {
                            string patchUploadDinhKem = patchUpload + "/Van-ban/";
                            var filePathFolder = HttpContext.Current.Server.MapPath(patchUploadDinhKem);
                            foreach (string s in ChiSoGiaVm.Files.Split(','))
                            {
                                string fileTemp = Path.Combine(HttpContext.Current.Server.MapPath(patchUploadDinhKem), s);
                                FileInfo chkFile = new FileInfo(fileTemp);

                                string insert = @"INSERT INTO dbo.csgf_ChiSoGiaTapTins(IDChiSoGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                   ")VALUES(" +
                                                    idChiSoGia + "," +
                                                    "GETDATE()" + "," +
                                                    "'" + User.Identity.GetUserId() + "'" + "," +
                                                    "1" + "," +
                                                    "0" + "," +
                                                    "N'" + patchUploadDinhKem + s + "'" + "," +
                                                    "N'" + s + "'" + "," +
                                                    chkFile.Length +
                                                   ")";
                                conn.Execute(insert);
                            }
                        }


                        FileInfo existingFile = new FileInfo(path);
                        using (ExcelPackage package = new ExcelPackage(existingFile))
                        {
                            try
                            {
                                //get the first worksheet in the workbook
                                ExcelWorksheet worksheet1_TT = package.Workbook.Worksheets["Thông tin chung"];
                                ExcelWorksheet worksheet1_XDCT = package.Workbook.Worksheets["CSG"];
                                ExcelWorksheet worksheet2_XD = package.Workbook.Worksheets["XD"];
                                ExcelWorksheet worksheet4_VLNCMTC = package.Workbook.Worksheets["VLNCMTC"];
                                ExcelWorksheet worksheet5_VLYC = package.Workbook.Worksheets["VLXD"];

                                int namCongBo = 0;

                                foreach (var worksheetCell in worksheet1_TT.Cells)
                                {
                                    if (worksheetCell.Value != null)
                                    {
                                        if (worksheetCell.Value.ToString() == "Năm áp dụng/công bố: (*)")
                                        {
                                            namCongBo = Convert.ToInt32(worksheet1_TT.Cells[worksheetCell.Start.Row, 3].Value);
                                        }
                                    }

                                }

                                //-------------------------------------------------------
                                List<csgf_XayDungCongTrinhViewModel> xdct = new List<csgf_XayDungCongTrinhViewModel>();
                                for (int row = 8; row <= worksheet1_XDCT.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 10; i++)
                                    {
                                        if (worksheet1_XDCT.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;

                                    for (int j = 5; j < 10; j++)
                                    {
                                        int? thang = null;
                                        int? thangSS = null;
                                        int? quy = null;
                                        int? quySS = null;
                                        if (j < 8)
                                        {
                                            thang = Convert.ToInt32(worksheet1_XDCT.Cells[6, j].Value.ToString().Split('/')[0]);
                                            thangSS = worksheet1_XDCT.Cells[6, j + 5].Value != null ? Convert.ToInt32(worksheet1_XDCT.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                                        }
                                        else if (j == 8)
                                        {
                                            quy = GetQuyByText(worksheet1_XDCT.Cells[6, j].Value.ToString().Split('/')[0]);
                                            if (worksheet1_XDCT.Cells[6, j + 5].Value != null)
                                                quySS = this.GetQuyByText(worksheet1_XDCT.Cells[6, j + 5].Value.ToString().Split('/')[0]);
                                        }
                                        double? chiSoGia = null;
                                        if (worksheet1_XDCT.Cells[row, j].Value != null)
                                            chiSoGia = Math.Round(Convert.ToDouble(worksheet1_XDCT.Cells[row, j].Value.ToString()), 2);
                                        double? chiSoGiaSoSanh = null;
                                        if (worksheet1_XDCT.Cells[row, j + 5].Value != null)
                                            chiSoGiaSoSanh = Math.Round(Convert.ToDouble(worksheet1_XDCT.Cells[row, j + 5].Value.ToString()), 2);

                                        xdct.Add(new csgf_XayDungCongTrinhViewModel
                                        {
                                            IDChiSoGia = idChiSoGia,
                                            KhuVuc = worksheet1_XDCT.Cells[row, 2].Value?.ToString().Trim(),
                                            NamCongBo = namCongBo,
                                            TenCongTrinh = worksheet1_XDCT.Cells[row, 4].Value?.ToString().Trim(),
                                            LoaiCongTrinh = worksheet1_XDCT.Cells[row, 3].Value?.ToString().Trim(),
                                            ChiSoGia = chiSoGia,
                                            Thang = thang,
                                            Quy = quy,
                                            ThangSoSanh = thangSS,
                                            QuySoSanh = quySS,
                                            NamSoSanh = null,
                                            ChiSoGiaSoSanh = chiSoGiaSoSanh
                                        });
                                    }
                                }
                                await AddListChiSoXDCT(xdct);

                                //-------------------------------------------------------
                                List<csgf_XayDungViewModel> xd = new List<csgf_XayDungViewModel>();
                                for (int row = 8; row <= worksheet2_XD.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 10; i++)
                                    {
                                        if (worksheet2_XD.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;

                                    var wsRow = worksheet2_XD.Row(row);
                                    for (int j = 5; j < 10; j++)
                                    {
                                        int? thang = null;
                                        int? thangSS = null;
                                        int? quy = null;
                                        int? quySS = null;
                                        if (j < 8)
                                        {
                                            thang = Convert.ToInt32(worksheet2_XD.Cells[6, j].Value.ToString().Split('/')[0]);
                                            thangSS = worksheet2_XD.Cells[6, j + 5].Value != null ? Convert.ToInt32(worksheet2_XD.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                                        }
                                        else if (j == 8)
                                        {
                                            quy = GetQuyByText(worksheet2_XD.Cells[6, j].Value.ToString().Split('/')[0]);
                                            if (worksheet2_XD.Cells[6, j + 5].Value != null)
                                                quySS = this.GetQuyByText(worksheet2_XD.Cells[6, j + 5].Value.ToString().Split('/')[0]);
                                        }
                                        double? chiSoGia = null;
                                        if (worksheet2_XD.Cells[row, j].Value != null)
                                            chiSoGia = Math.Round(Convert.ToDouble(worksheet2_XD.Cells[row, j].Value.ToString()), 2);
                                        double? chiSoGiaSoSanh = null;
                                        if (worksheet2_XD.Cells[row, j + 5].Value != null)
                                            chiSoGiaSoSanh = Math.Round(Convert.ToDouble(worksheet2_XD.Cells[row, j + 5].Value.ToString()), 2);
                                        xd.Add(new csgf_XayDungViewModel
                                        {
                                            IDChiSoGia = idChiSoGia,
                                            KhuVuc = worksheet2_XD.Cells[row, 2].Value?.ToString().Trim(),
                                            NamCongBo = namCongBo,
                                            TenCongTrinh = worksheet2_XD.Cells[row, 4].Value?.ToString().Trim(),
                                            LoaiCongTrinh = worksheet2_XD.Cells[row, 3].Value?.ToString().Trim(),
                                            ChiSoGia = chiSoGia,
                                            Thang = thang,
                                            Quy = quy,
                                            ThangSoSanh = thangSS,
                                            QuySoSanh = quySS,
                                            NamSoSanh = null,
                                            ChiSoGiaSoSanh = chiSoGiaSoSanh
                                        });
                                    }
                                }
                                await AddListChiSoXD(xd);

                                //-------------------------------------------------------
                                List<csgf_VLNCMTCViewModel> vlncmtc = new List<csgf_VLNCMTCViewModel>();
                                for (int row = 9; row <= worksheet4_VLNCMTC.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 21; i++)
                                    {
                                        if (worksheet4_VLNCMTC.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;

                                    for (int j = 5; j < 20; j = j + 3)
                                    {
                                        var aaaa = worksheet4_VLNCMTC.Cells[6, j].Value.ToString();
                                        int? thang = null;
                                        int? thangSS = null;
                                        int? quy = null;
                                        int? quySS = null;
                                        if (j < 14)
                                        {
                                            thang = Convert.ToInt32(worksheet4_VLNCMTC.Cells[6, j].Value.ToString().Split('/')[0]);
                                            thangSS = worksheet4_VLNCMTC.Cells[6, j + 15].Value != null ? Convert.ToInt32(worksheet4_VLNCMTC.Cells[6, j + 15].Value.ToString().Split('/')[0]) : 0;
                                        }
                                        else if (j == 14)
                                        {
                                            quy = GetQuyByText(worksheet4_VLNCMTC.Cells[6, j].Value.ToString().Split('/')[0]);
                                            if (worksheet4_VLNCMTC.Cells[6, j + 15].Value != null)
                                                quySS = this.GetQuyByText(worksheet4_VLNCMTC.Cells[6, j + 15].Value.ToString().Split('/')[0]);
                                        }
                                        double? vl = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j].Value != null)
                                            vl = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j].Value.ToString()), 2);
                                        double? nc = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j + 5].Value != null)
                                            nc = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j + 5].Value.ToString()), 2);
                                        double? mtc = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j].Value != null)
                                            mtc = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j].Value.ToString()), 2);
                                        double? vlss = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j + 5].Value != null)
                                            vlss = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j + 5].Value.ToString()), 2);
                                        double? ncss = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j].Value != null)
                                            ncss = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j].Value.ToString()), 2);
                                        double? mtcss = null;
                                        if (worksheet4_VLNCMTC.Cells[row, j + 5].Value != null)
                                            mtcss = Math.Round(Convert.ToDouble(worksheet4_VLNCMTC.Cells[row, j + 5].Value.ToString()), 2);

                                        vlncmtc.Add(new csgf_VLNCMTCViewModel
                                        {
                                            IDChiSoGia = idChiSoGia,
                                            KhuVuc = worksheet4_VLNCMTC.Cells[row, 2].Value?.ToString().Trim(),
                                            NamCongBo = namCongBo,
                                            TenCongTrinh = worksheet4_VLNCMTC.Cells[row, 4].Value?.ToString().Trim(),
                                            LoaiCongTrinh = worksheet4_VLNCMTC.Cells[row, 3].Value?.ToString().Trim(),
                                            VL = vl,
                                            NC = nc,
                                            MTC = mtc,
                                            Thang = thang,
                                            Quy = quy,
                                            ThangSoSanh = thangSS,
                                            QuySoSanh = quySS,
                                            NamSoSanh = null,
                                            SoSanhVL = vlss,
                                            SoSanhNC = ncss,
                                            SoSanhMTC = mtcss
                                        });
                                    }
                                }
                                await AddListVLNCMTC(vlncmtc);
                                //-------------------------------------------------------
                                List<csgf_VLCYViewModel> vlyc = new List<csgf_VLCYViewModel>();
                                for (int row = 8; row <= worksheet5_VLYC.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 9; i++)
                                    {
                                        if (worksheet5_VLYC.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;

                                    for (int j = 4; j < 9; j++)
                                    {
                                        int? thang = null;
                                        int? thangSS = null;
                                        int? quy = null;
                                        int? quySS = null;
                                        if (j < 7)
                                        {
                                            thang = Convert.ToInt32(worksheet5_VLYC.Cells[6, j].Value.ToString().Split('/')[0]);
                                            thangSS = worksheet5_VLYC.Cells[6, j + 5].Value != null ? Convert.ToInt32(worksheet5_VLYC.Cells[6, j + 5].Value.ToString().Split('/')[0]) : 0;
                                        }
                                        else if (j == 7)
                                        {
                                            quy = GetQuyByText(worksheet5_VLYC.Cells[6, j].Value.ToString().Split('/')[0]);
                                            if (worksheet5_VLYC.Cells[6, j + 5].Value != null)
                                                quySS = this.GetQuyByText(worksheet5_VLYC.Cells[6, j + 5].Value.ToString().Split('/')[0]);
                                        }
                                        double? chiSoGia = null;
                                        if (worksheet5_VLYC.Cells[row, j].Value != null)
                                            chiSoGia = Math.Round(Convert.ToDouble(worksheet5_VLYC.Cells[row, j].Value.ToString()), 2);
                                        double? chiSoGiaSoSanh = null;
                                        if (worksheet5_VLYC.Cells[row, j + 5].Value != null)
                                            chiSoGiaSoSanh = Math.Round(Convert.ToDouble(worksheet5_VLYC.Cells[row, j + 5].Value.ToString()), 2);

                                        vlyc.Add(new csgf_VLCYViewModel
                                        {
                                            IDChiSoGia = idChiSoGia,
                                            KhuVuc = worksheet5_VLYC.Cells[row, 2].Value?.ToString().Trim(),
                                            NamCongBo = namCongBo,
                                            TenCongTrinh = worksheet5_VLYC.Cells[row, 3].Value?.ToString().Trim(),
                                            ChiSoGia = chiSoGia,
                                            Thang = thang,
                                            Quy = quy,
                                            ThangSoSanh = thangSS,
                                            QuySoSanh = quySS,
                                            NamSoSanh = null,
                                            ChiSoGiaSoSanh = chiSoGiaSoSanh
                                        });
                                    }
                                }
                                await AddListVLCY(vlyc);
                            }
                            catch (Exception ex)
                            {
                                return Request.CreateResponse(HttpStatusCode.BadRequest, new
                                {
                                    Loai = 1,
                                    Loi = ex.ToString()
                                });
                            }
                        }
                        return request.CreateResponse(HttpStatusCode.OK, new
                        {
                            Loai = 0,
                            Loi = ""
                        });
                    }
                    return request.CreateResponse(HttpStatusCode.BadRequest, "Lỗi khi đưa dữ liệu vào CSDL");
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        private async Task<bool> AddListChiSoXDCT(List<csgf_XayDungCongTrinhViewModel> vungs)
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
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task<bool> AddListChiSoXD(List<csgf_XayDungViewModel> vungs)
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
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task<bool> AddListVLNCMTC(List<csgf_VLNCMTCViewModel> vungs)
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
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }

        }

        private async Task<bool> AddListVLCY(List<csgf_VLCYViewModel> vungs)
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
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }

        }

        private int GetQuyByText(string sQuy)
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

        [Route("svdt")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<HttpResponseMessage> SVDT(HttpRequestMessage request, SuatvondautuPushDto SuatVonDauTuVm)
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var parTinh = new DynamicParameters();
                    parTinh.Add("@Ma", SuatVonDauTuVm.MaTinh);
                    var tinh = await conn.QueryAsync<Tinh>("Dc_dmTinh_GetByMa", parTinh, null, 1800, CommandType.StoredProcedure);

                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                    string directory = string.Empty;
                    directory = patchUpload + "/TapTinDuLieu/SuatVonDauTu/";
                    string path = Path.Combine(HttpContext.Current.Server.MapPath(directory), SuatVonDauTuVm.TenTapTin);

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@DonViBanHanh", SuatVonDauTuVm.DonViBanHanh);
                    paramaters.Add("@SoQuyetDinh", SuatVonDauTuVm.SoQuyetDinh);
                    paramaters.Add("@IDTinh", tinh.FirstOrDefault().Id);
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
                    paramaters.Add("@TenTapTin", SuatVonDauTuVm.TenTapTin);
                    paramaters.Add("@DungLuongTapTin", SuatVonDauTuVm.DungLuongTapTin);
                    paramaters.Add("@IdDonViBanHanh", SuatVonDauTuVm.IdDonViBanHanh);
                    paramaters.Add("@HieuLucNew", SuatVonDauTuVm.HieuLucNew);
                    paramaters.Add("@TapTin", path);

                    await conn.ExecuteAsync("SVDT_SuatVonDauTu_Insert", paramaters, null, 1800, CommandType.StoredProcedure);
                    var idSuatVonDauTu = paramaters.Get<int>("@IDSuatVonDauTu");

                    if (idSuatVonDauTu > 0)
                    {

                        if (SuatVonDauTuVm.Files.Length > 0)
                        {
                            string patchUploadDinhKem = patchUpload + "/Van-ban/";
                            var filePathFolder = HttpContext.Current.Server.MapPath(patchUploadDinhKem);
                            foreach (string s in SuatVonDauTuVm.Files.Split(','))
                            {
                                if (s != "")
                                {
                                    string fileTemp = Path.Combine(HttpContext.Current.Server.MapPath(patchUploadDinhKem), s);
                                    FileInfo chkFile = new FileInfo(fileTemp);

                                    string insert = @"INSERT INTO dbo.svdt_SuatVonDauTuTapTins(IDSuatVonDauTu,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                       ")VALUES(" +
                                                        idSuatVonDauTu + "," +
                                                        "GETDATE()" + "," +
                                                        "'" + User.Identity.GetUserId() + "'" + "," +
                                                        "1" + "," +
                                                        "0" + "," +
                                                        "N'" + patchUploadDinhKem + s + "'" + "," +
                                                        "N'" + s + "'" + "," +
                                                        chkFile.Length +
                                                       ")";
                                    conn.Execute(insert);
                                }
                            }
                        }


                        FileInfo existingFile = new FileInfo(path);
                        using (ExcelPackage package = new ExcelPackage(existingFile))
                        {
                            try
                            {
                                //get the first worksheet in the workbook
                                ExcelWorksheet worksheet1_GC = package.Workbook.Worksheets["GC"];
                                ExcelWorksheet worksheet2_SV = package.Workbook.Worksheets["SV"];
                                ExcelWorksheet worksheet3_BPKC = package.Workbook.Worksheets["BPKC"];

                                ImportSuatVonDauTuViewModel dataImportCongTrinh = new ImportSuatVonDauTuViewModel();

                                dataImportCongTrinh.IdSuatVonDauTu = idSuatVonDauTu;

                                List<WebAPI.Models.GC> dataSheet1 = new List<WebAPI.Models.GC>();
                                List<SV> dataSheet2 = new List<SV>();
                                List<BPKC> dataSheet3 = new List<BPKC>();

                                for (int row = 5; row <= worksheet1_GC.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 6; i++)
                                    {
                                        if (worksheet1_GC.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;

                                    dataSheet1.Add(new WebAPI.Models.GC
                                    {
                                        MaHieu = worksheet1_GC.Cells[row, 1].Value?.ToString().Trim(),
                                        LoaiCongTrinh = worksheet1_GC.Cells[row, 2].Value?.ToString().Trim(),
                                        NoiDung = worksheet1_GC.Cells[row, 3].Value?.ToString().Trim(),
                                        GhiChu = worksheet1_GC.Cells[row, 4].Value?.ToString().Trim(),
                                        MaCapTren = worksheet1_GC.Cells[row, 5].Value?.ToString().Trim()
                                    });
                                }


                                for (int row = 5; row <= worksheet2_SV.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 6; i++)
                                    {
                                        if (worksheet2_SV.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;
                                    double? svdt = null;
                                    if (worksheet2_SV.Cells[row, 5].Value != null)
                                        svdt = Math.Round(Convert.ToDouble(worksheet2_SV.Cells[row, 5].Value.ToString()), 2);
                                    double? cpxd = null;
                                    if (worksheet2_SV.Cells[row, 6].Value != null)
                                        cpxd = Math.Round(Convert.ToDouble(worksheet2_SV.Cells[row, 6].Value.ToString()), 2);
                                    double? cptb = null;
                                    if (worksheet2_SV.Cells[row, 7].Value != null)
                                        cptb = Math.Round(Convert.ToDouble(worksheet2_SV.Cells[row, 7].Value.ToString()), 2);
                                    dataSheet2.Add(new SV
                                    {
                                        MaCapTren = worksheet2_SV.Cells[row, 1].Value?.ToString().Trim(),
                                        MaHieu = worksheet2_SV.Cells[row, 2].Value?.ToString().Trim(),
                                        CongTrinh = worksheet2_SV.Cells[row, 3].Value?.ToString().Trim(),
                                        DonVi = worksheet2_SV.Cells[row, 4].Value?.ToString().Trim(),
                                        SuatVonDauTu = svdt,
                                        ChiPhiXayDung = cpxd,
                                        ChiPhiThietBi = cptb
                                    });
                                }

                                for (int row = 5; row <= worksheet3_BPKC.Dimension.End.Row; row++)
                                {
                                    int ckh = 0;
                                    for (int i = 1; i < 6; i++)
                                    {
                                        if (worksheet3_BPKC.Cells[row, i].Text.ToString().Length > 0)
                                            ckh++;
                                    }
                                    if (ckh == 0) continue;
                                    double? gbpkc = null;
                                    if (worksheet3_BPKC.Cells[row, 5].Value != null)
                                        gbpkc = Math.Round(Convert.ToDouble(worksheet3_BPKC.Cells[row, 5].Value.ToString()), 2);
                                   
                                    dataSheet3.Add(new BPKC
                                    {
                                        MaCapTren = worksheet3_BPKC.Cells[row, 1].Value?.ToString().Trim(),
                                        MaHieu = worksheet3_BPKC.Cells[row, 2].Value?.ToString().Trim(),
                                        BoPhanKetCau = worksheet3_BPKC.Cells[row, 3].Value?.ToString().Trim(),
                                        DonVi = worksheet3_BPKC.Cells[row, 4].Value?.ToString().Trim(),
                                        GiaBoPhanKetCau = gbpkc
                                    });
                                }
                                dataImportCongTrinh.GC = dataSheet1;
                                dataImportCongTrinh.SV = dataSheet2;
                                dataImportCongTrinh.BPKC = dataSheet3;

                                await ThemChiTiet(dataImportCongTrinh);
                            }
                            catch (Exception ex)
                            {
                                var msgReturn = new
                                {
                                    Loai = 1,
                                    Loi = ex.ToString()
                                };
                                return Request.CreateResponse(HttpStatusCode.BadRequest, msgReturn);
                            }
                        }
                        return request.CreateResponse(HttpStatusCode.OK, new
                        {
                            Loai = 0,
                            Loi = ""
                        });
                    }
                    return request.CreateResponse(HttpStatusCode.BadRequest, new
                    {
                        Loai = 1,
                        Loi = "Lỗi khi đưa dữ liệu vào CSDL"
                    });
                }
            }
            catch (Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }


        private async Task ThemChiTiet(ImportSuatVonDauTuViewModel data)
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
            }
        }

        private async Task InsertAsync(Models.GC cm, int IdSuatVonDauTu, SqlConnection conn, List<Models.GC> chuongMucs, int? idParent, string procName)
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


        public async Task<bool> SuatVonDauTuXD(List<Svdt_SuatVonDauTuCongTrinhViewModel> cts)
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
                        dt.Rows.Add(
                            item.SuatVonDauTu,
                            item.ChiPhiXayDung,
                            item.ChiPhiThietBi,
                            item.LoaiCongTrinh,
                            item.CongTrinh,
                            item.DonVi,
                            item.GhiChu,
                            item.MaHieu
                            );
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@data", dt.AsTableValuedParameter("dbo.dfSuatVonDauTuCongTrinh"));
                    await conn.ExecuteAsync("SVDT_SuatVonDauTuCongTrinh_Import", paramaters, null, 1800, CommandType.StoredProcedure);
                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        private async Task<bool> GXDTHBoPhanKetCau(List<Svdt_GXDTHBoPhanKetCauViewModel> gxdth)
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
                        dt.Rows.Add(
                            item.BoPhanKetCau,
                            item.GiaBoPhanKetCau,
                            item.DonVi
                            );
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@data", dt.AsTableValuedParameter("dbo.dfGXDTHBoPhanKetCau"));
                    await conn.ExecuteAsync("SVDT_GXDTHBoPhanKetCau_Import", paramaters, null, 1800, CommandType.StoredProcedure);

                    return true;
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
