using Common;
using Dapper;
using Data.Models;
using Data.Models.BangGia;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class DinhMucChiPhiController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IVanBanThayTheDinhMucChiPhiRepository _vanBanThayTheDinhMucChiPhiRepository;

        public DinhMucChiPhiController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository, IVanBanThayTheDinhMucChiPhiRepository vanBanThayTheDinhMucChiPhiRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
            _vanBanThayTheDinhMucChiPhiRepository = vanBanThayTheDinhMucChiPhiRepository;
        }
        // GET: DinhMucChiPhi
        [Route("tc/tra-cuu-dinh-muc-chi-phi.html")]
        public async Task<ActionResult> Index(int? idDinhMuc, int loai, string tendinhmuc)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDinhMuc", idDinhMuc);
                paramaters.Add("@Loai", loai);
                var dinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_GetById",
                    paramaters, null, null, CommandType.StoredProcedure);
                dinhMuc.Loai = loai;
                var para = new DynamicParameters();
                para.Add("@IdDinhMuc", idDinhMuc);
                para.Add("@Loai", loai);
                var list = await conn.QueryAsync<TreeViewModel>("DinhMucChiPhi_GetCongViec", para, null, null, CommandType.StoredProcedure);
                var chuongMucs = GetTree(list.ToList(), null);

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
                var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                {
                    DmDinhMuc = dinhMuc,
                    IdDinhMuc = idDinhMuc,
                    DmChuongMucDinhMucViewModels = chuongMucs.ToList(),
                    Loai = loai,
                    TenDinhMuc = tendinhmuc
                };
                return View(traCuuDinhMuc);
            }
        }

        [Route("tra-cuu-dinh-muc-chi-phi.html")]
        [Audit]
        public async Task<ActionResult> IndexDinhMuc()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                try
                {
                    var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_DinhMucChiPhi_GetFilter", null, null, null, CommandType.StoredProcedure);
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
                    var nams = getFilter.Select(x => x.Nam).Distinct().OrderBy(x => x);

                    var listNhomDinhMucs = await conn.QueryAsync<Dm_dmNhomDinhMucViewModel>("dm_dmNhomDinhMuc_GetAll", null, null, null, CommandType.StoredProcedure);

                    //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);
                    //var nams = await conn.QueryAsync<int>("dm_DinhMucChiPhi_GetNam", null, null, null, CommandType.StoredProcedure);
                    var traCuuDinhMuc = new TraCuuDinhMucViewModel()
                    {
                        DcDmTinhs = listTinhThanh.ToList(),
                        DmDmNhomDinhMucs = listNhomDinhMucs.ToList(),
                        DonVis = donvis.ToList(),
                        Nams = nams.ToList()
                    };
                    return View(traCuuDinhMuc);
                }catch(Exception ex)
                {
                    return View();
                }
            }
        }

        public async Task<ActionResult> TimKiemDinhMuc(string soVanBan, string tenDinhMuc, int? idTinh = null, int? idDonVi = null, int? nam = null, int? hieuluc = null, int pageIndex = 1)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenDinhMuc = string.IsNullOrEmpty(tenDinhMuc) ? null : tenDinhMuc;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@IdDonVi", idDonVi);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenDinhMuc", tenDinhMuc);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@ConHieuLuc", hieuluc);
                var listDinhMucs = await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_Chi_Phi_GetByFilter", paramaters, null, null, CommandType.StoredProcedure);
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
                return Json(new
                {
                    Items = listDinhMucs.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> GetDetail(int id, int loai)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDinhMuc", id);
                paramaters.Add("@Loai", loai);
                var dinhmuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);
                //if(dinhmuc != null)
                //{
                //    if (dinhmuc.IdThayTheDinhMuc != null || dinhmuc.IdThayTheDinhMuc != 0)
                //    {
                //        var paramThayThe = new DynamicParameters();
                //        paramThayThe.Add("@Loai", dinhmuc.IdLoaiThayThe);
                //        paramThayThe.Add("@IdThayThe", dinhmuc.IdThayTheDinhMuc);
                //        dinhmuc.ThayTheDinhMuc = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("DinhMucChiPhiThayThe_selectbyid", paramThayThe, null, null, CommandType.StoredProcedure);

                //        var paramDuocThayThe = new DynamicParameters();
                //        paramDuocThayThe.Add("@IdDinhMuc", dinhmuc.IDDinhMuc);
                //        dinhmuc.DuocThayTheDinhMuc = await conn.QueryAsync<Dm_DinhMucViewModel>("DinhMucChiPhiDuocThayThe_selectbyid", paramDuocThayThe, null, null, CommandType.StoredProcedure);
                //    }
                //}
                int Auth = 0;
                if (Request.IsAuthenticated)
                {
                    Auth = 1;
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
                if (loai == 1)
                {
                    var paramaterFiles = new DynamicParameters();
                    paramaterFiles.Add("@IdDinhMuc", id);
                    var taptins = await conn.QueryAsync<Cpqlda_DinhMucTapTin>("cpqlda_DinhMucTapTins_GetByIdDM", paramaterFiles,
                        null, null, CommandType.StoredProcedure);

                    var lstIdThayThe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdDinhMuc == id && x.LoaiDinhMuc == loai).Select(y => new { y.IdThayThe, y.LoaiThayThe }).Distinct().ToList();
                    var lstIdDuocThayThe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdThayThe == id && x.LoaiThayThe == loai).Select(y => new { y.IdDinhMuc, y.LoaiDinhMuc }).Distinct().ToList();

                    List<ListThayTheDmChiPhi> lstDmThayThe = new List<ListThayTheDmChiPhi>();
                    List<ListThayTheDmChiPhi> lstDmDuocThayThe = new List<ListThayTheDmChiPhi>();

                    foreach (var thaythe in lstIdThayThe)
                    {
                        var paramThayThe = new DynamicParameters();
                        paramThayThe.Add("@IdThayThe", thaythe.IdThayThe);
                        paramThayThe.Add("@Loai", thaythe.LoaiThayThe);

                        var listThayThe = await conn.QueryAsync<ListThayTheDmChiPhi>("dm_DinhMucChiPhi_GetThayThe", paramThayThe, null, null, CommandType.StoredProcedure);
                        lstDmThayThe.Add(listThayThe.FirstOrDefault());
                    }
                    foreach (var duocthaythe in lstIdDuocThayThe)
                    {
                        var paramDuocThayThe = new DynamicParameters();
                        paramDuocThayThe.Add("@IdThayThe", duocthaythe.IdDinhMuc);
                        paramDuocThayThe.Add("@Loai", duocthaythe.LoaiDinhMuc);

                        var listDuocThayThe = await conn.QueryAsync<ListThayTheDmChiPhi>("dm_DinhMucChiPhi_GetThayThe", paramDuocThayThe, null, null, CommandType.StoredProcedure);
                        lstDmDuocThayThe.Add(listDuocThayThe.FirstOrDefault());
                    }

                    conn.Close();
                    return Json(new { dinhmuc = dinhmuc, taptin = taptins, auth = Auth, isdownload = checkTai, thaythe = lstDmThayThe, duocthaythe = lstDmDuocThayThe }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    var paramaterFiles = new DynamicParameters();
                    paramaterFiles.Add("@IdDinhMuc", id);
                    var taptins = await conn.QueryAsync<Cpqh_DinhMucTapTin>("cpqh_DinhMucTapTins_GetByIdDM", paramaterFiles,
                        null, null, CommandType.StoredProcedure);

                    var lstIdThayThe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdDinhMuc == id && x.LoaiDinhMuc == loai).Select(y => new { y.IdThayThe, y.LoaiThayThe }).Distinct().ToList();
                    var lstIdDuocThayThe = _vanBanThayTheDinhMucChiPhiRepository.GetMulti(x => x.IdThayThe == id && x.LoaiThayThe == loai).Select(y => new { y.IdDinhMuc, y.LoaiDinhMuc }).Distinct().ToList();

                    List<ListThayTheDmChiPhi> lstDmThayThe = new List<ListThayTheDmChiPhi>();
                    List<ListThayTheDmChiPhi> lstDmDuocThayThe = new List<ListThayTheDmChiPhi>();

                    foreach (var thaythe in lstIdThayThe)
                    {
                        var paramThayThe = new DynamicParameters();
                        paramThayThe.Add("@IdThayThe", thaythe.IdThayThe);
                        paramThayThe.Add("@Loai", thaythe.LoaiThayThe);

                        var listThayThe = await conn.QueryAsync<ListThayTheDmChiPhi>("dm_DinhMucChiPhi_GetThayThe", paramThayThe, null, null, CommandType.StoredProcedure);
                        lstDmThayThe.Add(listThayThe.FirstOrDefault());
                    }
                    foreach (var duocthaythe in lstIdDuocThayThe)
                    {
                        var paramDuocThayThe = new DynamicParameters();
                        paramDuocThayThe.Add("@IdThayThe", duocthaythe.IdDinhMuc);
                        paramDuocThayThe.Add("@Loai", duocthaythe.LoaiDinhMuc);

                        var listDuocThayThe = await conn.QueryAsync<ListThayTheDmChiPhi>("dm_DinhMucChiPhi_GetThayThe", paramDuocThayThe, null, null, CommandType.StoredProcedure);
                        lstDmDuocThayThe.Add(listDuocThayThe.FirstOrDefault());
                    }

                    conn.Close();
                    return Json(new { dinhmuc = dinhmuc, taptin = taptins, auth = Auth, isdownload = checkTai, thaythe = lstDmThayThe, duocthaythe = lstDmDuocThayThe }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        public async Task<ActionResult> ChangeChiPhi(int idChiPhi, int idDinhMuc)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var par = new DynamicParameters();
                par.Add("@IdChiPhi", idChiPhi);
                par.Add("@IdDinhMuc", idDinhMuc);
                var listChiPhi = await conn.QueryAsync<ChiPhiChiTietViewModel>("DinhMucChiPhiChiTiet_GetoaiChiPhi", par, null, null, CommandType.StoredProcedure);
                return Json(new
                {
                    data = listChiPhi.Distinct().ToList()
                }, JsonRequestBehavior.AllowGet);
            }
        }
        
        public async Task<ActionResult> SearchChiPhi(int idChiPhi, string idDinhMuc, string tenDinhMuc, int loai, bool excel = false, int pageIndex = 1, int? idLoaiChiPhi = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChiPhi", idChiPhi);
                paramaters.Add("@IdDinhMuc", idDinhMuc);
                paramaters.Add("@Loai", loai);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                IEnumerable<ChiPhiChiTietViewModel> listCongViecs = null;
                List<ChiPhiChiTietViewModel> loaiChiPhi = new List<ChiPhiChiTietViewModel>();
                if(loai == 1)
                {
                    var par = new DynamicParameters();
                    par.Add("@IdChiPhi", idChiPhi);
                    par.Add("@IdDinhMuc", idDinhMuc);
                    var ieChiPhi = await conn.QueryAsync<ChiPhiChiTietViewModel>("DinhMucChiPhiChiTiet_GetoaiChiPhi", par, null, null, CommandType.StoredProcedure);
                    loaiChiPhi = ieChiPhi.Distinct().ToList();


                    if (idLoaiChiPhi == null)
                    {
                        paramaters.Add("@IdLoaiChiPhi", loaiChiPhi[0].IdChiPhiCha);
                        listCongViecs = await conn.QueryAsync<ChiPhiChiTietViewModel>("DinhMucChiPhiChiTiet_LoaiChiPhi_Paging", paramaters, null, null, CommandType.StoredProcedure);
                    }
                    else
                    {
                        paramaters.Add("@IdLoaiChiPhi", idLoaiChiPhi);
                        listCongViecs = await conn.QueryAsync<ChiPhiChiTietViewModel>("DinhMucChiPhiChiTiet_LoaiChiPhi_Paging", paramaters, null, null, CommandType.StoredProcedure);
                    }
                }
                else
                {
                    listCongViecs = await conn.QueryAsync<ChiPhiChiTietViewModel>("DinhMucChiPhiChiTiet_Paging", paramaters, null, null, CommandType.StoredProcedure);
                }
               
                
                var newParamaters = new DynamicParameters();
                newParamaters.Add("@IdDinhMuc", idDinhMuc);
                newParamaters.Add("@Loai", loai);
                var info = await conn.QuerySingleOrDefaultAsync<Dm_DinhMucViewModel>("DinhMucChiPhi_GetThongTin", newParamaters,
                    null, null, CommandType.StoredProcedure);

                if (excel)
                {
                    if(loai == 1)
                    {
                        var path = ExportExcelCongViec(listCongViecs.ToList(), tenDinhMuc, info);
                        return Json(path, JsonRequestBehavior.AllowGet);
                    } else
                    {
                        var path = ExportExcelCongViecQuyHoach(listCongViecs.ToList(), tenDinhMuc, info);
                        return Json(path, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    var dmDmCongViecViewModels = listCongViecs.ToList();
                    return Json(new
                    {
                        TotalRow = listCongViecs.FirstOrDefault()?.TotalRow,
                        pageSize = pageSize,
                        PageIndex = pageIndex,
                        Items = dmDmCongViecViewModels,
                        LoaiChiPhi = loaiChiPhi
                    }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        private string ExportExcelCongViec(List<ChiPhiChiTietViewModel> listCongViecs, string tenDinhMuc, Dm_DinhMucViewModel info)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/DinhMucChiPhiTraCuu.xlsx");
            var documentName = $"DinhMucChiPhiTraCuu-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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


                        int rowIndex = 15;
                        int count = 1;
                        foreach (var chiTiet in listCongViecs)
                        {

                            sheet.Cells[rowIndex, 1].Value = tenDinhMuc;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.TenLoaiCongTrinh;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.TenCapCongTrinh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.TenLoaiChiPhi;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.ChiPhiXayDung;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.ChiPhiThietBi;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.TyLe;
                            rowIndex++;
                            count++;
                        }

                        sheet.Cells["B6"].Value = info.NgayBanHanh;
                        sheet.Cells["B7"].Value = info.SoHieu;
                        sheet.Cells["A11"].Value = listCongViecs.FirstOrDefault().TenChiPhi.ToUpper();

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A15:K" + rowIndex])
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

        private string ExportExcelCongViecQuyHoach(List<ChiPhiChiTietViewModel> listCongViecs, string tenDinhMuc, Dm_DinhMucViewModel info)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/DinhMucChiPhiQuyHoach.xlsx");
            var documentName = $"DinhMucChiPhiQuyHoach-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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


                        int rowIndex = 15;
                        int count = 1;
                        foreach (var chiTiet in listCongViecs)
                        {

                            sheet.Cells[rowIndex, 1].Value = tenDinhMuc;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.TenLoaiChiPhi;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.TenQuyMo;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonViTinh == "1" ? "Triệu đồng" : "Tỷ lệ %";
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DinhMucChiPhi;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.GiaTri;
                            rowIndex++;
                            count++;
                        }

                        sheet.Cells["B6"].Value = info.NgayBanHanh;
                        sheet.Cells["B7"].Value = info.SoHieu;
                        sheet.Cells["A11"].Value = listCongViecs.FirstOrDefault().TenChiPhi.ToUpper();

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A15:I" + rowIndex])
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
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDinhMuc", idChuongMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dm_ChuongMucDinhMucGetTree", paramaters,
                    null, null, CommandType.StoredProcedure);

                var paramaterHaoPhis = new DynamicParameters();
                paramaterHaoPhis.Add("@IdCongViecDinhMuc", idCongViec);
                var listHaoPhis = await conn.QueryAsync<HaoPhiViewModel>("HaoPhiCongViecDinhMucGetByCongViec", paramaterHaoPhis,
                    null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var path = ExportExcelHaoPhi(listDinhMucs.ToList(), listHaoPhis.ToList());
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


        public async Task<ActionResult> GetChuongMucByChiPhi(int idChiPhi, int idDinhMuc, bool excel = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var pars = new DynamicParameters();
                pars.Add("@IdDinhMuc", idDinhMuc);
                pars.Add("@IdChiPhi", idChiPhi);
                var lst = await conn.QueryAsync<ViewChiPhi>("dmcp_ChuongMucCongViec", pars,
                    null, null, CommandType.StoredProcedure);
                var dm = lst.First();

                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDinhMuc", dm.IDChuongMucDinhMuc);
                paramaters.Add("@IdChiPhi", dm.IDChiPhi);
                List<Dm_ChuongMucDinhMucViewModel> listDinhMucs = new List<Dm_ChuongMucDinhMucViewModel>(); ;
                try
                {
                    var qListDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dmcp_ChuongMucChiPhiGetTree", paramaters,
                        null, null, CommandType.StoredProcedure);
                    listDinhMucs = qListDinhMucs.ToList();
                }
                catch (Exception ex)
                {
                    string aaaaa = ex.ToString();
                }
                return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList()
                    }, JsonRequestBehavior.AllowGet);
            }
        }

        private string ExportExcelHaoPhi(List<Dm_ChuongMucDinhMucViewModel> listChuongMucs, List<HaoPhiViewModel> listHaoPhis)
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
                        ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];
                        // Data Acces, load order header data.
                        sheet.Cells[4, 2].Value = listChuongMucs.FirstOrDefault()?.Ma;
                        sheet.Cells[4, 3].Value = listChuongMucs.FirstOrDefault()?.Ten;
                        int rowIndex = 5;
                        int count = 1;
                        foreach (var chiTiet in listHaoPhis)
                        {

                            sheet.Cells[rowIndex, 4].Value = chiTiet.MaHieu;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TenHaoPhi;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.KhoiLuong;
                            if (!chiTiet.Nhom)
                            {
                                sheet.Cells[rowIndex, 1].Value = count.ToString();
                                count++;
                            }
                            else
                            {
                                sheet.Row(rowIndex).Style.Font.Bold = true;
                            }
                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:G" + rowIndex])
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

        public List<TreeViewModel> GetTree(List<TreeViewModel> list, int? parent)
        {
            return list.Where(x => x.ParentId == parent).Select(x => new TreeViewModel()
            {
                id = x.id,
                text = x.text,
                children = GetTree(list, x.id).Count > 0? GetTree(list, x.id): null
            }).ToList();
        }
    }

    public class ListThayTheDmChiPhi
    {
        public int IDDinhMuc { get; set; }
        public string SoHieu { get; set; }
        public string Ten { get; set; }
        public int Loai { get; set; }

    }

    public class ViewChiPhi {
        public int IDDinhMuc { get; set; }
        public string TenCP { get; set; }
        public int IDChiPhi { get; set; }
        public string MoTaCP { get; set; }
        public int IDChuongMucDinhMuc { get; set; }
        public string TenCM { get; set; }
        public string MoTaCM { get; set; }
    }


}