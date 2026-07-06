using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Common;
using Dapper;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.DeXuat;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class ThamKhaoChiSoGiaController : ControllerWeb
    {
        private readonly IAppUserRepository _appUserRepository;

        public ThamKhaoChiSoGiaController(IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
        }
        // GET: ThamKhaoChiSoGia
        [Route("chi-so-gia.html")]
        [Audit]
        public async Task<ActionResult> Index()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                var listLoaiDonGiaViewModels = await conn.QueryAsync<Dg_dmLoaiDonGiaViewModel>("dg_dmLoaiDonGiaGetAll", null, null, null, CommandType.StoredProcedure);
                using (var connWeb = new SqlConnection(ConnectStringWeb))
                {
                    if (connWeb.State == ConnectionState.Closed)
                    {
                        await connWeb.OpenAsync();
                    }
                    var donvis = await connWeb.QueryAsync<ListCoQuan>("dx_ChiSoGia_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                    var res = donvis.Select(c => c.TenCoQuanBanHanh).ToList();
                    var joinStr = string.Join(", ", res);
                    //var nams = await connWeb.QueryAsync<int>("dx_ChiSoGia_GetNam", null, null, null, CommandType.StoredProcedure);

                    var getFilter = await connWeb.QueryAsync<TraCuuFilterViewModel>("dxChiSoGia_GetFilter", null, null, null, CommandType.StoredProcedure);
                    var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                    {
                        IDTinh = x.Key.IDTinh,
                        Ten = x.Key.TenTinh
                    });
                    var nams = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);

                    var traCuuDonGia = new TraCuuDonGiaViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        DmLoaiDonGias = listLoaiDonGiaViewModels.ToList(),
                        Lst = Url.Encode(joinStr),
                        Nams = nams.ToList()
                    };
                    return View(traCuuDonGia);
                }
            }
        }

        public async Task<ActionResult> TimKiemChiSoGia(string soVanBan = null, string tenChiSoGia = null, string donViBanHanh = null, string donViDeXuat = null, int? nam = null, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenChiSoGia = string.IsNullOrEmpty(tenChiSoGia) ? null : tenChiSoGia;
                donViBanHanh = string.IsNullOrEmpty(donViBanHanh) ? null : donViBanHanh;
                donViDeXuat = string.IsNullOrEmpty(donViDeXuat) ? null : donViDeXuat;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@DonViBanHanh", donViBanHanh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenChiSoGia", tenChiSoGia);
                paramaters.Add("@KieuChiSoGia", 2);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@DonViDeXuat", donViDeXuat);
                var listChiSoGias = await conn.QueryAsync<Portal_DXChiSoGiaViewModel>("dx_ChiSoGia_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listChiSoGias.FirstOrDefault()?.TotalRow;
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listChiSoGias)
                    {
                        item.TapTin = "false";
                    }
                }
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new
                {
                    Items = listChiSoGias.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
            }
        }
        enum Quy
        {
            I = 1,
            II = 2,
            III = 3,
            IV = 4
        }
        [Route("tc/chi-so-gia.html")]
        public async Task<ActionResult> TraCuuChiSoGia(int? chiSoGia)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                 if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                Dictionary<int?, string> dicThang = new Dictionary<int?, string>();
                for (int i = 1; i < 13; i++)
                {
                    dicThang.Add(i, "Tháng " + i.ToString());
                }
                Dictionary<int?, string> dicQuy = new Dictionary<int?, string>();
                dicQuy.Add(1, "Quý I");
                dicQuy.Add(2, "Quý II");
                dicQuy.Add(3, "Quý III");
                dicQuy.Add(4, "Quý IV");
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiSoGia", chiSoGia);
                var chiSoGiaViewModel = await conn.QuerySingleOrDefaultAsync<Portal_DXChiSoGiaViewModel>("dx_ChiSoGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);
                var lstFilter = await conn.QueryAsync<csgf_FilterViewModel>("dx_ChiSoGia_Dropdown_GetById", paramaters,
                   null, null, CommandType.StoredProcedure);
                var lstThang = lstFilter.Where(x => x.Thang != null && x.Thang > 0).Select(x => x.Thang).Distinct().OrderBy(x => x).ToList();
                var lstQuy = lstFilter.Where(x => x.Quy != null && x.Quy > 0).Select(x => x.Quy).Distinct().OrderBy(x => x).ToList();
                var lstThangQuys = lstThang.Select(x => dicThang[x]).Union(lstQuy.Select(x => dicQuy[x])).ToList();
                if (lstThangQuys.Contains("Quý IV"))
                {
                    lstThangQuys.Add("Cả năm");
                }
                if (lstThangQuys.Count() == 0)
                {
                    lstThangQuys.Add("Cả năm");
                }
                var lstNamCongBo = lstFilter.Where(x => x.NamCongBo != null).Select(x => Convert.ToInt32(x.NamCongBo)).Distinct().OrderBy(x => x).ToList();

                var lstKhuVuc = lstFilter.Where(x => x.KhuVuc != null).Select(x => x.KhuVuc.Trim()).Distinct().ToList();
                var lstLoaiCongTrinh = lstFilter.Where(x => x.LoaiCongTrinh != null).Select(x => x.LoaiCongTrinh.Trim()).Distinct().ToList();
                return View(new dx_ChiSoGia_DataPageViewModel
                {
                    ChiSoGiaChiTiet = chiSoGiaViewModel,
                    ThangQuys = lstThangQuys,
                    KhuVucs = lstKhuVuc,
                    LoaiCongTrinhs = lstLoaiCongTrinh,
                    NamCongBos = lstNamCongBo
                });
            }
        }

        public async Task<ActionResult> SearchChiSoGiaChiTiet(int chiSoGia, int loaiChiSoGia, string loaiCongTrinh = null,
          string khuvuc = null, string namcongbo = null, string thangquy = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {

                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                int? thang = null, quy = null;

                if (thangquy != null)
                {
                    if (thangquy.Contains("Tháng "))
                        thang = Convert.ToInt32(thangquy.Replace("Tháng ", ""));
                    if (thangquy.Contains("Quý "))
                    {
                        quy = Convert.ToInt32(Enum.Parse(typeof(Quy), thangquy.Replace("Quý ", "")));
                    }
                }

                loaiCongTrinh = string.IsNullOrEmpty(loaiCongTrinh) ? null : loaiCongTrinh;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiSoGia", chiSoGia);
                paramaters.Add("@Thang", thang);
                paramaters.Add("@Quy", quy);
                if (namcongbo != "0")
                    paramaters.Add("@NamCongBo", namcongbo);
                else
                    paramaters.Add("@NamCongBo", null);
                paramaters.Add("@KhuVuc", khuvuc);
                paramaters.Add("@LoaiCongTrinh", loaiCongTrinh);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                if (excel)
                {
                    //var path = ExportExcelCongViec(listCongViecs.ToList());
                    var path = "";
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    try
                    {
                        switch (loaiChiSoGia)
                        {
                            case 1:
                                {
                                    IEnumerable<Portal_DXChiSoGia_XayDungCongTrinhViewModels> lstXayDungCT = null;
                                    if (thang == null && quy == null)
                                        lstXayDungCT = await conn.QueryAsync<Portal_DXChiSoGia_XayDungCongTrinhViewModels>("dx_ChiSoGia_XDCT_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstXayDungCT = await conn.QueryAsync<Portal_DXChiSoGia_XayDungCongTrinhViewModels>("dx_ChiSoGia_XDCT_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    return Json(new
                                    {
                                        Items = lstXayDungCT.ToList(),
                                        TotalRow = lstXayDungCT.FirstOrDefault()?.TotalRow ?? 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            case 2:
                                {
                                    IEnumerable<Portal_DXChiSoGia_XayDungViewModels> lstXayDung = null;
                                    if (thang == null && quy == null)
                                        lstXayDung = await conn.QueryAsync<Portal_DXChiSoGia_XayDungViewModels>("dx_ChiSoGia_XD_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstXayDung = await conn.QueryAsync<Portal_DXChiSoGia_XayDungViewModels>("dx_ChiSoGia_XD_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    return Json(new
                                    {
                                        Items = lstXayDung.ToList(),
                                        TotalRow = lstXayDung.FirstOrDefault()?.TotalRow ?? 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            case 3:
                                {
                                    IEnumerable<Portal_DXChiSoGia_VLNCMTCViewModels> lstVLNCMTC = null;
                                    if (thang == null && quy == null)
                                        lstVLNCMTC = await conn.QueryAsync<Portal_DXChiSoGia_VLNCMTCViewModels>("dx_ChiSoGia_VLNCMTC_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstVLNCMTC = await conn.QueryAsync<Portal_DXChiSoGia_VLNCMTCViewModels>("dx_ChiSoGia_VLNCMTC_GetPaging", paramaters, null, null, CommandType.StoredProcedure);

                                    return Json(new
                                    {
                                        Items = lstVLNCMTC.ToList(),
                                        TotalRow = lstVLNCMTC.FirstOrDefault()?.TotalRow ?? 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            case 4:
                                {
                                    IEnumerable<Portal_DXChiSoGia_VLYCViewModels> lstVLCY = null;
                                    if (thang == null && quy == null)
                                        lstVLCY = await conn.QueryAsync<Portal_DXChiSoGia_VLYCViewModels>("dx_ChiSoGia_VLCY_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstVLCY = await conn.QueryAsync<Portal_DXChiSoGia_VLYCViewModels>("dx_ChiSoGia_VLCY_GetPaging", paramaters, null, null, CommandType.StoredProcedure);

                                    return Json(new
                                    {
                                        Items = lstVLCY.ToList(),
                                        TotalRow = lstVLCY.FirstOrDefault()?.TotalRow ?? 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            case 5:
                                {
                                    return Json(new
                                    {
                                        Items = 0,
                                        TotalRow = 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            default:
                                {
                                    return null;
                                }
                        }
                    }
                    catch (Exception ex)
                    {
                        return null;
                    }
                }
            }
        }

        public async Task<ActionResult> GetDetail(int id)
        {
            using (var conn = new SqlConnection(ConnectStringWeb))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiSoGia", id);
                var dinhmuc = await conn.QuerySingleOrDefaultAsync<Portal_DXChiSoGiaViewModel>("dx_ChiSoGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);


                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IdChiSoGia", id);
                var taptins = await conn.QueryAsync<Portal_DXChiSoGiaTapTins>("dx_ChiSoGia_GetTapTin", paramaterFiles,
                    null, null, CommandType.StoredProcedure);
                conn.Close();

                int Auth = 0;
                if (Request.IsAuthenticated)
                {
                    Auth = 1;
                }
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new { dinhmuc = dinhmuc, taptin = taptins, auth = Auth, isdownload = checkTai }, JsonRequestBehavior.AllowGet);

            }
        }

        private string ExportExcelCongViec(List<DonGiaCongViecViewModel> listCongViecs)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/donggiacongviec.xlsx");
            var documentName = $"donggiacongviec-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        // Data Acces, load order header data.

                        int rowIndex = 4;
                        int count = 1;
                        foreach (var chiTiet in listCongViecs)
                        {

                            sheet.Cells[rowIndex, 1].Value = count.ToString();
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DG_VatLieu;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.DG_NhanCong;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.DG_MayThiCong;
                            rowIndex++;
                            count++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:D" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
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