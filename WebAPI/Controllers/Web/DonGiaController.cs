using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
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
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class DonGiaController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IVanBanThayTheDonGiaRepository _vanBanThayTheDonGiaRepository;

        public DonGiaController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository, IVanBanThayTheDonGiaRepository vanBanThayTheDonGiaRepository)
        {
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
            _vanBanThayTheDonGiaRepository = vanBanThayTheDonGiaRepository;
        }

        // GET: DonGia
        [Route("tra-cuu-don-gia.html")]
        [Audit]
        public async Task<ActionResult> Index()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var getFilter = await conn.QueryAsync<TraCuuFilterViewModel>("dm_DonGia_GetFilter", null, null, null, CommandType.StoredProcedure);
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
                var listLoaiDonGiaViewModels = await conn.QueryAsync<Dg_dmLoaiDonGiaViewModel>("dg_dmLoaiDonGiaGetAll", null, null, null, CommandType.StoredProcedure);
                //var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                //var donvis = await conn.QueryAsync<DonViBanHanhViewModel>("DonViBanHanhApp_GetAll", null, null, null, CommandType.StoredProcedure);
                //var nams = await conn.QueryAsync<int>("dg_DonGia_GetNam", null, null, null, CommandType.StoredProcedure);
                var traCuuDonGia = new TraCuuDonGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    DmLoaiDonGias = listLoaiDonGiaViewModels.ToList(),
                    DonVis = donvis.ToList(),
                    Nams = nams.ToList()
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
                paramaters.Add("@IdDonGia", id);
                var donGia = await conn.QuerySingleOrDefaultAsync<Dg_DonGiaViewModel>("dg_DonGia_GetThongTin", paramaters,
                    null, null, CommandType.StoredProcedure);
                //if(donGia != null)
                //{
                //    if (donGia.IDThayTheDonGia != null || donGia.IDThayTheDonGia != 0)
                //    {
                //        var paramThayThe = new DynamicParameters();
                //        paramThayThe.Add("@IdThayThe", donGia.IDThayTheDonGia);
                //        donGia.ThayTheDonGia = await conn.QuerySingleOrDefaultAsync<Dg_DonGiaViewModel>("CongBo_DonGiaThayThe_selectbyid", paramThayThe, null, null, CommandType.StoredProcedure);

                //        var paramDuocThayThe = new DynamicParameters();
                //        paramDuocThayThe.Add("@IdDonGia", donGia.IDDonGia);
                //        donGia.DuocThayTheDonGia = await conn.QueryAsync<Dg_DonGiaViewModel>("CongBo_DonGiaDuocThayThe_selectbyid", paramDuocThayThe, null, null, CommandType.StoredProcedure);
                //    }
                //}

                var paramaterFiles = new DynamicParameters();
                paramaterFiles.Add("@IDDonGia", id);
                var taptins = await conn.QueryAsync<Dg_DonGiaTapTin>("dg_DonGiaTapTins_GetByIdDG", paramaterFiles,
                    null, null, CommandType.StoredProcedure);
                conn.Close();

                int Auth = 0;
                if (Request.IsAuthenticated)
                {
                    Auth = 1;
                }
                var checkTai = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();

                var lstIdThayThe = _vanBanThayTheDonGiaRepository.GetMulti(x => x.IdDonGia == id).Select(y => y.IdThayThe).Distinct().ToList();
                var lstIdDuocThayThe = _vanBanThayTheDonGiaRepository.GetMulti(x => x.IdThayThe == id).Select(y => y.IdDonGia).Distinct().ToList();

                string stringidsthaythes = String.Join(",", lstIdThayThe);
                string stringidsduocthaythe = String.Join(",", lstIdDuocThayThe);

                var paramThayThe = new DynamicParameters();
                var paramDuocThayThe = new DynamicParameters();

                paramThayThe.Add("@ListIdThayThe", stringidsthaythes);
                paramDuocThayThe.Add("@ListIdThayThe", stringidsduocthaythe);

                var listThayThe = await conn.QueryAsync<ListThayTheDG>("dm_DonGia_GetThayThe", paramThayThe, null, null, CommandType.StoredProcedure);
                var listDuocThayThe = await conn.QueryAsync<ListThayTheDG>("dm_DonGia_GetThayThe", paramDuocThayThe, null, null, CommandType.StoredProcedure);

                if (idUser != null)
                {
                    checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                }
                return Json(new { dongia = donGia, taptin = taptins, auth = Auth, isdownload = checkTai, thaythe = listThayThe, duocthaythe = listDuocThayThe }, JsonRequestBehavior.AllowGet);

            }
        }

        public async Task<ActionResult> TimKiemDonGia(string soVanBan, string tenDonGia, int? idLoaiDonGia, int? idTinh = null, int? idDonVi = null, int? nam = null, int? idQuyThang = null, string tuNgay = null, string denNgay = null, int pageIndex = 1, int? hieuluc = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                tuNgay = string.IsNullOrEmpty(tuNgay) ? null : tuNgay;
                denNgay = string.IsNullOrEmpty(denNgay) ? null : denNgay;
                soVanBan = string.IsNullOrEmpty(soVanBan) ? null : soVanBan;
                tenDonGia = string.IsNullOrEmpty(tenDonGia) ? null : tenDonGia;
                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdTinhThanh", idTinh);
                paramaters.Add("@IdDonVi", idDonVi);
                paramaters.Add("@NamBanHanh", nam);
                paramaters.Add("@TuNgay", tuNgay);
                paramaters.Add("@DenNgay", denNgay);
                paramaters.Add("@SoVanBan", soVanBan);
                paramaters.Add("@TenDonGia", tenDonGia);
                paramaters.Add("@IdLoaiDonGia", idLoaiDonGia);
                paramaters.Add("@KieuDonGia", 1);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                paramaters.Add("@HieuLuc", hieuluc);
                var listDonGias = await conn.QueryAsync<Dg_DonGiaViewModel>("dg_DonGia_GetFilter_NoPublic", paramaters, null, null, CommandType.StoredProcedure);
                int? totalRow = listDonGias.FirstOrDefault()?.TotalRow;
                if (!Request.IsAuthenticated)
                {
                    foreach (var item in listDonGias)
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
                    Items = listDonGias.ToList(),
                    TotalRow = totalRow ?? 0,
                    PageIndex = pageIndex,
                    pageSize = pageSize,
                    IsDownload = checkTai
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [Route("tc/tra-cuu-don-gia.html")]
        public async Task<ActionResult> TraCuuCongViec(int? idDonGia, int? idTinh, int? idLoaiDonGia, int? nam, int? idQuyThang)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", null, null, null, CommandType.StoredProcedure);
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdDonGia", idDonGia);
                var donGia = await conn.QuerySingleOrDefaultAsync<Dg_DonGiaViewModel>("dg_DonGia_GetById", paramaters,
                    null, null, CommandType.StoredProcedure);
                var listLoaiDonGiaViewModels = await conn.QueryAsync<Dg_dmLoaiDonGiaViewModel>("dg_dmLoaiDonGiaGetAll", null, null, null, CommandType.StoredProcedure);
               
                ViewBag.IsExcel = false;
                var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
                if (idUser != null)
                {
                    var userExcel = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                    ViewBag.IsExcel = userExcel == null ? false : userExcel.IsExcel;
                }

                var traCuuDonGia = new TraCuuDonGiaViewModel()
                {
                    DcDmTinhs = listTinhThanh.ToList(),
                    //DonGias = listDonGia.ToList(),
                    DmLoaiDonGias = listLoaiDonGiaViewModels.ToList(),
                    DonGia = donGia,
                    IdDonGia = idDonGia,
                    IdLoaiDonGia = idLoaiDonGia,
                    IdQuyThang = idQuyThang,
                    IdTinh = idTinh
                };
                return View(traCuuDonGia);
            }
        }

        public async Task<ActionResult> SearchDonGiaCongViec(string maCongViec = null, string tenCongViec = null, int? idDonGia = null, bool excel = false, int pageIndex = 1, bool isNext = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                
                maCongViec = string.IsNullOrEmpty(maCongViec) ? null : maCongViec;
                tenCongViec = string.IsNullOrEmpty(tenCongViec) ? null : tenCongViec;
                int pageSize = 1;
                if (!isNext)
                {
                    pageSize = excel ? 1000000 : int.Parse(ConfigHelper.GetByKey("PageSize"));
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@MaCongViec", maCongViec);
                paramaters.Add("@TenCongViec", tenCongViec);
                paramaters.Add("@IdDonGia", idDonGia);
                paramaters.Add("@pageIndex", pageIndex);
                paramaters.Add("@pageSize", pageSize);
                var listCongViecs = await conn.QueryAsync<DonGiaCongViecViewModel>("CongViecDonGiaGetFilter", paramaters, null, null, CommandType.StoredProcedure);
                if (excel)
                {
                    var para = new DynamicParameters();
                    para.Add("@IdDonGia", idDonGia);
                    var donGia = await conn.QuerySingleOrDefaultAsync<Dg_DonGiaViewModel>("dg_DonGia_GetThongTin", para,
                        null, null, CommandType.StoredProcedure);
                    var path = ExportExcelCongViec(listCongViecs.ToList(), donGia);
                    //var path = "";
                    return Json(path, JsonRequestBehavior.AllowGet);
                }
                else
                {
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

            }
        }

        public async Task<ActionResult> GetChuongMucDonGia(int idChuongMuc, int? idCongViec = null, bool excel = false)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IdChuongMucDonGia", idChuongMuc);
                var listDinhMucs = await conn.QueryAsync<Dm_ChuongMucDinhMucViewModel>("dg_dmChuongMucDonGia_GetTree", paramaters,
                    null, null, CommandType.StoredProcedure);

                if (excel)
                {
//                    var path = ExportExcelHaoPhi(listDinhMucs.ToList(), listHaoPhis.ToList());
                    return Json(null, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new
                    {
                        ChuongMucs = listDinhMucs.ToList(),
                    }, JsonRequestBehavior.AllowGet);
                }

            }
        }

        private string ExportExcelCongViec(List<DonGiaCongViecViewModel> listCongViecs, Dg_DonGiaViewModel donGia)
        {
            const string folderReport = "/ReportFolder";
            var filePath = HttpContext.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            var templateDocument =
                    HttpContext.Server.MapPath("~/Templates/congviecdongia.xlsx");
            var documentName = $"congviecdongia-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        ExcelWorksheet sheet = package.Workbook.Worksheets["M11_B22,23,24_DGXD"];
                        // Data Acces, load order header data.

                        string sHieuLuc = "";
                        switch (donGia.HieuLucNew)
                        {
                            case 0:
                                {
                                    sHieuLuc = "Hết hiệu lực";
                                    break;
                                }
                            case 1:
                                {
                                    sHieuLuc = "Còn hiệu lực";
                                    break;
                                }
                            case 2:
                                {
                                    sHieuLuc = "Hết hiệu lực 1 phần";
                                    break;
                                }
                            default:
                                {
                                    sHieuLuc = "";   
                                    break;
                                }
                        }

                        sheet.Cells["C4:G4"].Value = donGia.TenTinh;
                        sheet.Cells["C5:G5"].Value = donGia.NgayBanHanh;
                        sheet.Cells["C6:G6"].Value = donGia.SoQuyetDinh;
                        sheet.Cells["C7:G7"].Value = sHieuLuc;
                        sheet.Cells["A8:G8"].Value = donGia.Ten;
                        int rowIndex = 12;
                        foreach (var chiTiet in listCongViecs)
                        {
                            sheet.Cells[rowIndex, 1].Value = chiTiet.Ma;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.DonViTinh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DG_VatLieu;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DG_NhanCong;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.DG_MayThiCong;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.DG_VatLieu + chiTiet.DG_NhanCong + chiTiet.DG_MayThiCong;
                            rowIndex++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A12:G" + rowIndex])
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

    public class ListThayTheDG
    {
        public int IDDonGia { get; set; }
        public string Ten { get; set; }

    }
}