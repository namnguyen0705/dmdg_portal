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
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class ChiSoGiaController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;

        public ChiSoGiaController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
        }
        // GET: ChiSoGia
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
                var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_csgf_ChiSoGia_GetFilter", null, null, null, CommandType.StoredProcedure);
                var listTinhThanh = getFilter.Where(x => x.TenTinh != null).GroupBy(x => new { x.IDTinh, x.TenTinh }).Select(x => new Dc_dmTinhViewModel()
                {
                    IDTinh = x.Key.IDTinh,
                    Ten = x.Key.TenTinh
                });
                var donvis = getFilter.GroupBy(x => new { x.IdDonViBanHanh, x.TenDonViBanHanh }).Select(x => new DonViBanHanhViewModel()
                {
                    Id = x.Key.IdDonViBanHanh,
                    Ten = x.Key.TenDonViBanHanh
                });
                var nams = getFilter.Where(x => x.Nam > 0).Select(x => x.Nam).Distinct().OrderBy(x => x);
                var nambanhanhs = getFilter.Select(x => x.NamBanHanh).Distinct().OrderBy(x => x);
                var listLoaiDonGiaViewModels = await conn.QueryAsync<Dg_dmLoaiDonGiaViewModel>("dg_dmLoaiDonGiaGetAll", null, null, null, CommandType.StoredProcedure);


                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);
                //var nambanggias = await conn.QueryAsync<NamBangGia>("ChiSoGia_GetNam", null, null, null, CommandType.StoredProcedure);
                //var nams = nambanggias.Where(x => x.Nam != null).GroupBy(x => x.Nam).Select(x => x.Key.Value).OrderByDescending(x => x);
                //var nambanhanhs = nambanggias.Where(x => x.NamBanHanh != null).GroupBy(x => x.NamBanHanh).Select(x => x.Key.Value).OrderByDescending(x => x);
                var traCuuDonGia = new TraCuuDonGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DmLoaiDonGias = listLoaiDonGiaViewModels.ToList(),
                    DonVis = donvis.ToList(),
                    Nams = nams.ToList(),
                    NamBanHanhs = nambanhanhs.ToList()
                };
                return View(traCuuDonGia);
            }
        }

        public async Task<ActionResult> GetDetail(int id)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiSoGia", id);
                var dinhmuc = await conn.QuerySingleOrDefaultAsync<Csgf_ChiSoGiaViewModel>("ChiSoGia_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);


                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IDChiSoGia", id);
                var taptins = await conn.QueryAsync<csgf_ChiSoGiaTapTin>("csgf_ChiSoGiaTapTins_GetByIdCSG", paramaterFiles,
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

        public async Task<ActionResult> TimKiemChiSoGia(string soVanBan = null, string tenChiSoGia = null, string donViBanHanh = null, int? idDonVi = null, int? nam = null, int pageIndex = 1
            , int? hieuluc = null, int? nambanhanh = null)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        await conn.OpenAsync();
                    }

                    soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                    tenChiSoGia = string.IsNullOrEmpty(tenChiSoGia) ? null : tenChiSoGia;
                    donViBanHanh = string.IsNullOrEmpty(donViBanHanh) ? null : donViBanHanh;
                    int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@DonViBanHanh", donViBanHanh);
                    paramaters.Add("@IdDonVi", idDonVi);
                    paramaters.Add("@Nam", nam);
                    paramaters.Add("@NamBanHanh", nambanhanh);
                    paramaters.Add("@SoVanBan", soVanBan);
                    paramaters.Add("@TenChiSoGia", tenChiSoGia);
                    paramaters.Add("@KieuChiSoGia", 1);
                    paramaters.Add("@pageIndex", pageIndex);
                    paramaters.Add("@pageSize", pageSize);
                    paramaters.Add("@ConHieuLuc", hieuluc);
                    var listChiSoGias = await conn.QueryAsync<Csgf_ChiSoGiaViewModel>("ChiSoGia_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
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
            catch (Exception ex)
            {
                return null;
            }
        }
        
        [Route("tc/chi-so-gia.html")]
        public async Task<ActionResult> TraCuuChiSoGia(int? chiSoGia)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                Dictionary<int, string> dicThang = new Dictionary<int, string>();
                for(int i = 1; i<13; i++)
                {
                    dicThang.Add(i, "Tháng " + i.ToString());
                }
                Dictionary<int, string> dicQuy = new Dictionary<int, string>();
                dicQuy.Add(1, "Quý I");
                dicQuy.Add(2, "Quý II");
                dicQuy.Add(3, "Quý III");
                dicQuy.Add(4, "Quý IV");
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiSoGia", chiSoGia);
                var chiSoGiaViewModel = await conn.QuerySingleOrDefaultAsync<Csgf_ChiSoGiaViewModel>("ChiSoGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);
                var lstFilter = await conn.QueryAsync<csgf_FilterViewModel> ("csgf_ChiSoGia_Dropdown_GetById", paramaters,
                   null, null, CommandType.StoredProcedure);
                lstFilter = lstFilter.ToList();
                var lstThang = lstFilter.Where(x => x.Thang != null).GroupBy(x => x.Thang).Select(x => Convert.ToInt32(x.Key)).OrderBy(x => x).ToList();
                var lstQuy = lstFilter.Where(x => x.Quy != null).GroupBy(x => x.Quy).Select(x => Convert.ToInt32(x.Key)).OrderBy(x => x).ToList();
                var lstThangQuys = lstThang.Select(x => dicThang[x]).Union(lstQuy.Select(x => dicQuy[x])).ToList();
                if(lstThangQuys.Contains("Quý IV"))
                {
                    lstThangQuys.Add("Cả năm");
                }
                if(lstThangQuys.Count() == 0)
                {
                    lstThangQuys.Add("Cả năm");
                }
                //var lstNamCongBo = new List<int>();
                //if(chiSoGiaViewModel.NamApDung != null)
                //    lstNamCongBo.Add(Convert.ToInt32(chiSoGiaViewModel.NamApDung));// lstFilter.Where(x => x.NamCongBo != null).Select(x => Convert.ToInt32(x.NamCongBo)).Distinct().OrderBy(x => x).ToList();
                var lstNamCongBo = lstFilter.Where(x => x.NamCongBo != null).GroupBy(x => x.NamCongBo).Select(x => Convert.ToInt32(x.Key)).OrderBy(x => x).ToList();
                var lstKhuVuc = lstFilter.Where(x => x.KhuVuc != null).Select(x => x.KhuVuc.Trim()).Distinct().ToList();
                var lstLoaiCongTrinh = lstFilter.Where(x => x.LoaiCongTrinh != null).Select(x => x.LoaiCongTrinh.Trim()).Distinct().ToList();
                return View(new csgf_DataPageViewModel { 
                    ChiSoGiaChiTiet = chiSoGiaViewModel,
                    ThangQuys = lstThangQuys,
                    KhuVucs = lstKhuVuc,
                    LoaiCongTrinhs = lstLoaiCongTrinh,
                    NamCongBos = lstNamCongBo,
                    NamCongBo = chiSoGiaViewModel.NamApDung != null ? chiSoGiaViewModel.NamApDung.ToString() : ""
                });
            }
        }
        enum Quy
        {
            I = 1,
            II = 2,
            III = 3,
            IV = 4
        }
        public async Task<ActionResult> SearchChiSoGiaChiTiet(int chiSoGia, int loaiChiSoGia, string loaiCongTrinh = null, 
            string khuvuc = null, string namcongbo = null, string thangquy = null, bool excel = false, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectString))
            {

                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                int? thang = null, quy = null, namcb= null;

                if(thangquy != null)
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
                //if(namcongbo != "0")
                //    paramaters.Add("@NamCongBo", namcongbo);
                //else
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
                                    IEnumerable<csgf_XayDungCongTrinhViewModel> lstXayDungCT = null;
                                    if (thang == null && quy == null)
                                        lstXayDungCT = await conn.QueryAsync<csgf_XayDungCongTrinhViewModel>("csgf_XayDungCongTrinh_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstXayDungCT = await conn.QueryAsync<csgf_XayDungCongTrinhViewModel>("csgf_XayDungCongTrinh_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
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
                                    IEnumerable<csgf_XayDungCongTrinhViewModel> lstXayDung = null;
                                    if (thang == null && quy == null)
                                        lstXayDung = await conn.QueryAsync<csgf_XayDungCongTrinhViewModel>("csgf_XayDung_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstXayDung = await conn.QueryAsync<csgf_XayDungCongTrinhViewModel>("csgf_XayDung_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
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
                                    IEnumerable<csgf_VLNCMTCViewModel> lstVLNCMTC = null;
                                    if (thang == null && quy == null)
                                        lstVLNCMTC = await conn.QueryAsync<csgf_VLNCMTCViewModel>("csgf_VLNCMTC_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstVLNCMTC = await conn.QueryAsync<csgf_VLNCMTCViewModel>("csgf_VLNCMTC_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    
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
                                    IEnumerable<csgf_VLCYViewModel> lstVLCY = null;
                                    if (thang == null && quy == null)
                                        lstVLCY = await conn.QueryAsync<csgf_VLCYViewModel>("csgf_VLCY_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstVLCY = await conn.QueryAsync<csgf_VLCYViewModel>("csgf_VLCY_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    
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
                                    IEnumerable<csgf_CCCPViewModel> lstCCCP= null;
                                    if (thang == null && quy == null)
                                        lstCCCP = await conn.QueryAsync<csgf_CCCPViewModel>("csgf_CCCP_CN_GetPaging", paramaters, null, null, CommandType.StoredProcedure);
                                    else
                                        lstCCCP = await conn.QueryAsync<csgf_CCCPViewModel>("csgf_CCCP_GetPaging", paramaters, null, null, CommandType.StoredProcedure);

                                    return Json(new
                                    {
                                        Items = lstCCCP.ToList(),
                                        TotalRow = lstCCCP.FirstOrDefault()?.TotalRow ?? 0,
                                        PageIndex = pageIndex,
                                        pageSize = pageSize
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            case 6:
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
                    }catch(Exception ex)
                    {
                        return null;
                    }
                }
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