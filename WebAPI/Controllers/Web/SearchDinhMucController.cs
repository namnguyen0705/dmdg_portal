using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;
using Common;
using Dapper;
using Data.Models;
using Data.Models.BangGia;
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
    public class SearchDinhMucController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IVanBanThayTheDinhMucRepository _vanBanThayTheDinhMucRepository;

        public SearchDinhMucController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository, IVanBanThayTheDinhMucRepository vanBanThayTheDinhMucRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
            _vanBanThayTheDinhMucRepository = vanBanThayTheDinhMucRepository;
        }
        // GET: SearchDinhMuc
        [Route("tc/tra-cuu-dinh-muc.html")]
        public async Task<ActionResult> Index(int? idDinhMuc, int? idTinh, int? idNhomDinhMuc, int? nam, int? idQuyThang)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDinhMuc", idDinhMuc);
                var dinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetById",
                    paramaters, null, null, CommandType.StoredProcedure);
                var listNhomDinhMucs = await conn.QueryAsync<Dm_dmNhomDinhMucViewModel>("dm_dmNhomDinhMuc_GetAll", null, null, null, CommandType.StoredProcedure);
                var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    //DmDinhMucs = listDinhMucs.ToList(),
                    DmDmNhomDinhMucs = listNhomDinhMucs.ToList(),
                    DmDinhMuc = dinhMuc,
                    IdDinhMuc = idDinhMuc,
                    IdNhomDinhMuc = idNhomDinhMuc,
                    IdQuyThang = idQuyThang,
                    IdTinh = idTinh

                };
                //Session["traCuuDinhMuc"] = traCuuDinhMuc;
                //var checkTai = false;
                ViewBag.IsExcel = false;
                if (System.Web.HttpContext.Current != null)
                {
                    var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                    if (idUser != null)
                    {
                        var userExcel = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                        //checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                        ViewBag.IsExcel = userExcel == null ? false : userExcel.IsExcel;
                    }
                }
                return View(traCuuDinhMuc);
            }
        }

        [Route("tra-cuu-dinh-muc.html")]
        [Audit]
        public async Task<ActionResult> IndexDinhMuc()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_DinhMuc_GetFilter", null, null, null, CommandType.StoredProcedure);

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
                //await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);

                var listNhomDinhMucs = await conn.QueryAsync<Dm_dmNhomDinhMucViewModel>("dm_dmNhomDinhMuc_GetAll", null, null, null, CommandType.StoredProcedure);

                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);

                var nams = getFilter.Select(x => x.Nam).Distinct().OrderBy(x => x);
                    //await conn.QueryAsync<int>("dm_DinhMuc_GetNam", null, null, null, CommandType.StoredProcedure);
                var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DmDmNhomDinhMucs = listNhomDinhMucs.ToList(),
                    DonVis = donvis.ToList(),
                    Nams = nams.ToList()
                };
                return View(traCuuDinhMuc);
            }
        }

        public async Task<ActionResult> TimKiemDinhMuc(string soVanBan, string tenDinhMuc, int? idNhomDinhMuc, int? idTinh=null, 
            int? idDonVi = null, int? nam=null, int? idQuyThang=null, string tuNgay = null, string denNgay = null, int? hieuluc = null, int pageIndex = 1)
        {
            using(var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tuNgay = string.IsNullOrEmpty(tuNgay) ? null : tuNgay;
                denNgay = string.IsNullOrEmpty(denNgay) ? null : denNgay;
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenDinhMuc = string.IsNullOrEmpty(tenDinhMuc) ? null : tenDinhMuc;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@IdDonVi", idDonVi);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenDinhMuc", tenDinhMuc);
                paramaters.Add("@IdNhomDinhMuc", idNhomDinhMuc);
                paramaters.Add("@KieuDinhMuc", 1);
                paramaters.Add("@HieuLuc", hieuluc);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                var listDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetByFilter", paramaters, null, null, CommandType.StoredProcedure);
                listDinhMucs = listDinhMucs.ToList();
                int? totalRow = listDinhMucs.FirstOrDefault()?.TotalRow;
               
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listDinhMucs)
                    {
                        item.TapTin = "false";
                    }
                }
                var checkTai = false;
                if (System.Web.HttpContext.Current != null)
                {
                    var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                    if (idUser != null)
                    {
                        checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                    }
                }
                List<int> nams = listDinhMucs.Where(x => x.NgayBanHanh != null && x.NgayBanHanh != "").Select(x => Convert.ToDateTime(x.NgayBanHanh).Year).Distinct().OrderBy(x => x).ToList();
                return Json(new
                {
                    Items = listDinhMucs,
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai,
                    Nams = nams
                }, JsonRequestBehavior.AllowGet);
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
                paramaters.Add("@IdDinhMuc", id);
                var dinhmuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);
                //if(dinhmuc != null)
                //{
                //    if (dinhmuc.IdThayTheDinhMuc != null || dinhmuc.IdThayTheDinhMuc != 0)
                //    {
                //        var paramThayThe = new DynamicParameters();
                //        paramThayThe.Add("@IdThayThe", dinhmuc.IdThayTheDinhMuc);
                //        dinhmuc.ThayTheDinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("CongBo_DinhMucThayThe_selectbyid", paramThayThe, null, null, CommandType.StoredProcedure);

                //        var paramDuocThayThe = new DynamicParameters();
                //        paramDuocThayThe.Add("@IdDinhMuc", dinhmuc.IDDinhMuc);
                //        dinhmuc.DuocThayTheDinhMuc = await conn.QueryAsync<Dm_DinhMucViewModel>("CongBo_DinhMucDuocThayThe_selectbyid", paramDuocThayThe, null, null, CommandType.StoredProcedure);
                //    }
                //}

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IdDinhMuc", id);
                var taptins = await conn.QueryAsync<Dm_DinhMucTapTin>("dm_DinhMucTapTins_GetByIdDM", paramaterFiles,
                    null, null, CommandType.StoredProcedure);
                conn.Close();

                int Auth = 0;
                if (Request.IsAuthenticated)
                {
                    Auth = 1;
                }
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();

                var lstIdThayThe = _vanBanThayTheDinhMucRepository.GetMulti(x => x.IdDinhMuc == id).Select(y => y.IdThayThe).Distinct().ToList();
                var lstIdDuocThayThe = _vanBanThayTheDinhMucRepository.GetMulti(x => x.IdThayThe == id).Select(y => y.IdDinhMuc).Distinct().ToList();

                string stringidsthaythes = String.Join(",", lstIdThayThe);
                string stringidsduocthaythe = String.Join(",", lstIdDuocThayThe);

                var paramThayThe = new DynamicParameters();
                var paramDuocThayThe = new DynamicParameters();

                paramThayThe.Add("@ListIdThayThe", stringidsthaythes);
                paramDuocThayThe.Add("@ListIdThayThe", stringidsduocthaythe);

                var listThayThe = await conn.QueryAsync<ListThayThe>("dm_DinhMuc_GetThayThe", paramThayThe, null, null, CommandType.StoredProcedure);
                var listDuocThayThe = await conn.QueryAsync<ListThayThe>("dm_DinhMuc_GetThayThe", paramDuocThayThe, null, null, CommandType.StoredProcedure);

                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new { dinhmuc = dinhmuc, taptin = taptins, auth = Auth, isdownload = checkTai, thaythe = listThayThe, duocthaythe = listDuocThayThe }, JsonRequestBehavior.AllowGet);

            }
        }

        public async Task<ActionResult> SearchDinhMuc(string maCongViec = null, string tenCongViec = null, int? idDinhMuc = null, bool excel = false, int pageIndex = 1, bool isNext = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                maCongViec = string.IsNullOrEmpty(maCongViec) ? null : maCongViec;
                tenCongViec = string.IsNullOrEmpty(tenCongViec) ? null : tenCongViec;
                
                if (!excel)
                {
                    int pageSize = 1;
                    if (!isNext)
                    {
                        pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@MaCongViec", maCongViec);
                    paramaters.Add("@TenCongViec", tenCongViec);
                    paramaters.Add("@IdDinhMuc", idDinhMuc);
                    paramaters.Add("@pageIndex", pageIndex);
                    paramaters.Add("@pageSize", pageSize);
                    var listCongViecs = await conn.QueryAsync<Dm_dmCongViecViewModel>("dm_CongViecDinhMucGetFilter", paramaters, null, null, CommandType.StoredProcedure);
                    var dmDmCongViecViewModels = listCongViecs.ToList();
                    int? totalRow = dmDmCongViecViewModels.FirstOrDefault()?.TotalRow;
                    return Json(new
                    {
                        Items = dmDmCongViecViewModels,
                        TotalRow = totalRow ?? 0,
                        PageIndex = pageIndex,
                        pageSize = pageSize
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //var paramaters = new DynamicParameters();
                    //paramaters.Add("@IdDinhMuc", idDinhMuc);//dm_CongViecDinhMucGetById
                    //var listCongViecs = await conn.QueryAsync<Dm_dmCongViecViewModel>("dm_CongViecDinhMucGetById", paramaters, null, null, CommandType.StoredProcedure);
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@MaCongViec", maCongViec);
                    paramaters.Add("@TenCongViec", tenCongViec);
                    paramaters.Add("@IdDinhMuc", idDinhMuc);
                    paramaters.Add("@pageIndex", 1);
                    paramaters.Add("@pageSize", 1000000);
                    var listCongViecs = await conn.QueryAsync<Dm_dmCongViecViewModel>("dm_CongViecDinhMucGetFilter", paramaters, null, null, CommandType.StoredProcedure);
                    var dmDmCongViecViewModels = listCongViecs.ToList();
                    //paramaters.Add("@MaCongViec", maCongViec);
                    //paramaters.Add("@TenCongViec", tenCongViec);
                    //var orderDictionary = new Dictionary<int, Dm_dmCongViecViewModel>();
                    //var listCongViecs = await conn.QueryAsync<Dm_dmCongViecViewModel, HaoPhiDinhMucViewModel, Dm_dmCongViecViewModel>("dm_CongViecDinhMucExcel",
                    //    (congViec, haoPhi) =>
                    //    {
                    //        if (!orderDictionary.TryGetValue(congViec.IDCongViecDinhMuc, out var query))
                    //        {
                    //            congViec.HapPhiDinhMucs = new List<HaoPhiDinhMucViewModel>();
                    //            orderDictionary.Add(congViec.IDCongViecDinhMuc, query = congViec);
                    //        }
                    //        if (haoPhi != null)
                    //        {
                    //            query.HapPhiDinhMucs.Add(haoPhi);
                    //        }
                    //        return query;
                    //    }, paramaters, null, true, "IdCongViec", null, CommandType.StoredProcedure);
                    //listCongViecs = listCongViecs.Distinct();
                    //var par = new DynamicParameters();
                    //par.Add("@IdDinhMuc", idDinhMuc);
                    //var dinhmuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetThongTin", par,
                    //    null, null, CommandType.StoredProcedure);
                    //var path = ExportExcelCongViec(listCongViecs.ToList(), dinhmuc);
                    var path = ExportXlsxCongViec(dmDmCongViecViewModels);
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
            }
        }
        private string ExportXlsxCongViec(List<Dm_dmCongViecViewModel> listCongViecs)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            var templateDocument = HttpContext.Server.MapPath("~/Templates/danhsachcongviec.xlsx");
            var documentName = $"danhsachcongviec-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
            var fullPath = Path.Combine(filePath, documentName);
            //try
            //{
                using (FileStream templateDocumentStream = System.IO.File.OpenRead(templateDocument))
                {
                    using (ExcelPackage package = new ExcelPackage(templateDocumentStream))
                    {
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];
                        int rowIndex = 4;
                        int i = 1;
                        foreach (var chiTiet in listCongViecs)
                        {
                            sheet.Cells[rowIndex, 1].Value = i.ToString();
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonViTinh;
                            rowIndex++;
                            i++;
                        }
                        rowIndex = rowIndex - 1;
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
            //}
            //catch (Exception)
            //{
            //    return string.Empty;
            //}
        }
        private string ExportExcelCongViec(List<Dm_dmCongViecViewModel> listCongViecs, Dm_DinhMucViewModel dinhMuc)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            //var templateDocument = HttpContext.Server.MapPath("~/Templates/congviecdinhmuc.xlsx");
            var templateDocument = HttpContext.Server.MapPath("~/Templates/danhsachcongviec.xlsx");
            var documentName = $"danhsachcongviec-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
            var fullPath = Path.Combine(filePath, documentName);
            //try
            //{
                using (FileStream templateDocumentStream = System.IO.File.OpenRead(templateDocument))
                {
                    using (ExcelPackage package = new ExcelPackage(templateDocumentStream))
                    {
                        ExcelWorksheet sheet = package.Workbook.Worksheets["M4_DMDT"];
                        sheet.Cells["C4:G4"].Value = dinhMuc.TenTinh;
                        sheet.Cells["C5:G5"].Value = dinhMuc.NgayBanHanh;
                        sheet.Cells["C6:G6"].Value = dinhMuc.SoHieu;
                        sheet.Cells["C7:G7"].Value = dinhMuc.HieuLuc;
                        sheet.Cells["A8:G8"].Value = dinhMuc.Ten;
                        int rowIndex = 11;
                        foreach (var chiTiet in listCongViecs)
                        {
                            sheet.Cells[rowIndex, 1].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.DonViTinh;
                            rowIndex++;
                            if (chiTiet.HapPhiDinhMucs != null)
                            {
                                foreach (var item in chiTiet.HapPhiDinhMucs)
                                {
                                    sheet.Cells[rowIndex, 4].Value = item.TenHaoPhi;
                                    sheet.Cells[rowIndex, 5].Value = item.DonViTinhHaoPhi;
                                    sheet.Cells[rowIndex, 6].Value = item.KhoiLuong;
                                    sheet.Cells[rowIndex, 7].Value = item.MaHaoPhi;
                                    rowIndex++;
                                }
                            }
                        }
                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A11:G" + rowIndex])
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
            //}
            //catch (Exception)
            //{
            //    return string.Empty;
            //}
        }

        public async Task<ActionResult> GetDinhMuc(int? idTinh = null, int? nam = null, int? idQuyThang = null,
            int? idNhomDinhMuc = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                string tuNgay = null;
                string denNgay = null;
                if (idQuyThang < 20)
                {
                    string thang = "00" + idQuyThang;
                    thang = thang.Substring(thang.Length - 3, 2);
                    tuNgay = "01/" + thang + "/" + nam;
                    denNgay = DateTime.DaysInMonth(nam.GetValueOrDefault(), idQuyThang.GetValueOrDefault()) +
                              "/" + thang + "/" + nam;
                }
                else if (idQuyThang > 20)
                {
                    string thangDau = "00" + ((idQuyThang - 1) * 3 + 1);
                    thangDau = thangDau.Substring(thangDau.Length - 3, 2);
                    tuNgay = "01/" + thangDau + "/" + nam;
                    string thangCuoi = "00" + (idQuyThang.GetValueOrDefault() * 3);
                    thangCuoi = thangCuoi.Substring(thangCuoi.Length - 3, 2);
                    denNgay = DateTime.DaysInMonth(nam.GetValueOrDefault(), idQuyThang.GetValueOrDefault() * 3) + "/" +
                              thangCuoi + "/" + nam;
                }

                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@IdNhomDinhMuc", idNhomDinhMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetByTinhThanh", paramaters,
                    null, null, CommandType.StoredProcedure);
                return Json(listDinhMucs, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> GetChuongMucByCongViec(int idChuongMuc, int idCongViec, bool excel = false)
        {
            using(var conn = new SqlConnection(ConnectString))
            {
                if(conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDinhMuc", idChuongMuc);
                paramaters.Add("@IdCongViec", idCongViec);
                var listDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dm_ChuongMucDinhMucGetTreeFix", paramaters,
                    null, null, CommandType.StoredProcedure);
                var paramaterHaoPhis = new DynamicParameters();
                paramaterHaoPhis.Add("@IdCongViecDinhMuc", idCongViec);
                var listHaoPhis = await conn.QueryAsync<HaoPhiDinhMucViewModel>("HaoPhiCongViecDinhMucGetByCongViec", paramaterHaoPhis,
                    null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var paramaterCongViec = new DynamicParameters();
                    paramaterCongViec.Add("@IdCongViec", idCongViec);
                    var congViec = await conn.QuerySingleOrDefaultAsync<Dm_dmCongViecViewModel>("dm_CongViecDinhMucGetByIdExcel", paramaterCongViec,
                        null, null, CommandType.StoredProcedure);
                    var par = new DynamicParameters();
                    par.Add("@IdDinhMuc", listDinhMucs.FirstOrDefault(x => x.IDDinhMuc != null)?.IDDinhMuc);
                    var dinhmuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetThongTin", par,
                        null, null, CommandType.StoredProcedure);
                    var path = ExportExcelHaoPhi(dinhmuc, congViec, listHaoPhis.ToList());
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList(),
                        HaoPhis = listHaoPhis.ToList()
                    }, JsonRequestBehavior.AllowGet);
                }
                
            }
        }

        private string ExportExcelHaoPhi(Dm_DinhMucViewModel dinhMuc, Dm_dmCongViecViewModel congViec, List<HaoPhiDinhMucViewModel> listHaoPhis)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/congviecdinhmuc.xlsx");
            var documentName = $"congviecdinhmuc-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        ExcelWorksheet sheet = package.Workbook.Worksheets["M4_DMDT"];
                        // Data Acces, load order header data.
                        sheet.Cells["C4:G4"].Value = dinhMuc.TemDonViBanHanh;
                        sheet.Cells["C5:G5"].Value = dinhMuc.NgayBanHanh;
                        sheet.Cells["C6:G6"].Value = dinhMuc.SoHieu;
                        sheet.Cells["C7:G7"].Value = dinhMuc.HieuLuc;
                        sheet.Cells["A8:G8"].Value = dinhMuc.Ten;

                        sheet.Cells[11,1].Value = congViec.Ma;
                        sheet.Cells[11, 2].Value = congViec.Ten;
                        sheet.Cells[11, 3].Value = congViec.DonViTinh;

                        int rowIndex = 12;
                        foreach (var chiTiet in listHaoPhis)
                        {
                            sheet.Cells[rowIndex, 4].Value = chiTiet.TenHaoPhi;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DonViTinhHaoPhi;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.KhoiLuong;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.MaHaoPhi;
                            if (chiTiet.Nhom)
                            {
                                sheet.Cells["D" + rowIndex + ":G" + rowIndex].Style.Font.Bold = true;
                            }
                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A11:G" + rowIndex])
                        {
                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            rng.Style.WrapText = true;
                        }

                        package.SaveAs(new FileInfo(fullPath));
                    }
                    return folderReport +"/" + documentName;
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }

    public class ListThayThe
    {
        public int IDDinhMuc { get; set; }
        public string SoHieu { get; set; }
        public string Ten { get; set; }

    }
}