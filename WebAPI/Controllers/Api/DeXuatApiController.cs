using AutoMapper;
using Dapper;
using Data.Abstract.DeXuat;
using Data.Enum;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Data.Repositories.DeXuat;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models.Api.DeXuatDinhMuc;
using WebAPI.Models.Web.DeXuat;
using WebAPI.Providers;
using WSClient;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/DeXuatApi")]
    [Authorize]
    public class DeXuatApiController : ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        public static readonly string[] arrIgnore = new string[] { "CreatedDate", "CreatedBy", "UpdatedDate", "UpdatedBy", "IdDeXuat", "ParentId", "Parent" };
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        string connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        private readonly IPortal_CongViecCaMayRepository _CongViecCaMayRepository;
        private readonly IPortal_CongViecChiSoGiaRepository _CongViecChiSoGiaRepository;
        private readonly IPortal_CongViecNhanCongRepository _CongViecNhanCongRepository;
        private readonly IPortal_CongViecQuanLyHopDongRepository _CongViecQuanLyHopDongRepository;
        private readonly IPortal_CongViecSuatVonDauTuRepository _CongViecSuatVonDauTuRepository;
        private readonly IPortal_CongViecVatLieuRepository _CongViecVatLieuRepository;
        private readonly IPortal_DeXuatChiSoGiaRepository _DeXuatChiSoGiaRepository;
        private readonly IPortal_DeXuatGiaCaMayRepository _DeXuatGiaCaMayRepository;
        private readonly IPortal_DeXuatGiaNhanCongRepository _DeXuatGiaNhanCongRepository;
        private readonly IPortal_DeXuatVatLieuRepository _DeXuatVatLieuRepository;
        private readonly IPortal_DeXuatXuatVonDauTuRepository _DeXuatXuatVonDauTuRepository;
        private readonly IPortal_DeXuatQuanLyHopDongRepository _DeXuatQuanLyHopDongRepository;
        private readonly IPortal_DeXuatDonGiaRepository _portal_DeXuatDonGiaRepository;
        private readonly IPortal_CongViecDonGiaRepository _portal_CongViecDonGiaRepository;
        public DeXuatApiController(
            IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DinhMucRepository dinhMucRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository, ICoQuanBanHanhRepository coQuanBanHanhRepository, IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository, IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
            IPortal_DeXuatDonGiaRepository portal_DeXuatDonGiaRepository,
            IPortal_CongViecDonGiaRepository portal_CongViecDonGiaRepository,
            IPortal_CongViecCaMayRepository CongViecCaMayRepository,
            IPortal_CongViecChiSoGiaRepository CongViecChiSoGiaRepository,
            IPortal_CongViecNhanCongRepository CongViecNhanCongRepository,
            IPortal_CongViecQuanLyHopDongRepository CongViecQuanLyHopDongRepository,
            IPortal_CongViecSuatVonDauTuRepository CongViecSuatVonDauTuRepository,
            IPortal_CongViecVatLieuRepository CongViecVatLieuRepository,
            IPortal_DeXuatChiSoGiaRepository DeXuatChiSoGiaRepository,
            IPortal_DeXuatGiaCaMayRepository DeXuatGiaCaMayRepository,
            IPortal_DeXuatGiaNhanCongRepository DeXuatGiaNhanCongRepository,
            IPortal_DeXuatVatLieuRepository DeXuatVatLieuRepository,
            IPortal_DeXuatXuatVonDauTuRepository DeXuatXuatVonDauTuRepository,
            IPortal_DeXuatQuanLyHopDongRepository DeXuatQuanLyHopDongRepository
            ) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _portal_DeXuatDonGiaRepository = portal_DeXuatDonGiaRepository;
            _portal_CongViecDonGiaRepository = portal_CongViecDonGiaRepository;
            _DeXuatChiSoGiaRepository = DeXuatChiSoGiaRepository;
            _DeXuatGiaCaMayRepository = DeXuatGiaCaMayRepository;
            _DeXuatGiaNhanCongRepository = DeXuatGiaNhanCongRepository;
            _DeXuatQuanLyHopDongRepository = DeXuatQuanLyHopDongRepository;
            _DeXuatVatLieuRepository = DeXuatVatLieuRepository;
            _DeXuatXuatVonDauTuRepository = DeXuatXuatVonDauTuRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _CongViecCaMayRepository = CongViecCaMayRepository;
            _CongViecChiSoGiaRepository = CongViecChiSoGiaRepository;
            _CongViecNhanCongRepository = CongViecNhanCongRepository;
            _CongViecQuanLyHopDongRepository = CongViecQuanLyHopDongRepository;
            _CongViecSuatVonDauTuRepository = CongViecSuatVonDauTuRepository;
            _CongViecVatLieuRepository = CongViecVatLieuRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        //[Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page = 0, int pageSize = 0, string filter = null, int idLoaiDeXuat = 0, int idTrangThaiDinhMuc = 0)
        {
            return CreateHttpResponse(request, () =>
            {
                string[] includes = new string[] { "Portal_DanhMucHieuLucDinhMuc", "Portal_DanhMucTrangThaiDinhMuc" };
                filter = !string.IsNullOrEmpty(filter) ? filter.Trim().ToLower() : string.Empty;
                IEnumerable<DeXuatBaseModel> query;
                switch (idLoaiDeXuat)
                {
                    case (int)ELoaiDeXuat.DonGia:
                        query = _portal_DeXuatDonGiaRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    case (int)ELoaiDeXuat.ChiSoGia:
                        query = _DeXuatChiSoGiaRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                        query = _DeXuatGiaCaMayRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    case (int)ELoaiDeXuat.GiaNhanCong:
                        query = _DeXuatGiaNhanCongRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    case (int)ELoaiDeXuat.GiaVatLieu:
                        query = _DeXuatVatLieuRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                        query = _DeXuatQuanLyHopDongRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                    default:
                        query = _DeXuatXuatVonDauTuRepository.GetMulti(x => (string.IsNullOrEmpty(filter) || (!string.IsNullOrEmpty(x.Ten) && x.Ten.ToLower().Contains(filter))) && (idTrangThaiDinhMuc == 0 || x.IdTrangThaiDinhMuc == idTrangThaiDinhMuc), includes).ToList();
                        break;
                }              

                int totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);
                foreach (var item in model)
                {
                    if (!string.IsNullOrEmpty(item.DuongDanFile))
                    {
                        var lstFileId = item.DuongDanFile.Split(';');
                        item.ListFile = _portal_FileDeXuatRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).ToList();
                    }
                }
                var data = new
                {
                    Items = model,
                    TotalItems = totalRow,
                    ItemsFilter = modelFilter
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("getallcoquanbanhanh")]
        [HttpGet]
        public HttpResponseMessage GetAllCoQuanBanHanh(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                List<Dc_dmTinh> dmTinhs = new List<Dc_dmTinh>();
                using (var conn = new SqlConnection(connection))
                {
                    if(conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "SELECT IDTinh,Ma,Ten FROM dbo.dc_dmTinh where IsActive = 1";
                    dmTinhs = conn.Query<Dc_dmTinh>(sql).ToList();
                    conn.Close();
                }
                response = request.CreateResponse(HttpStatusCode.OK, dmTinhs);

                return response;
            });
        }

        [Route("exportexceldexuat")]
        [HttpPost]
        public string ExportExcelDeXuat(IEnumerable<DeXuatViewModel> modelDeXuat, string title = null)
        {
            var danhmuc = _DanhMucTrangThaiRepository.GetAll();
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
            var titleVanBan = title;
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
              if (!Directory.Exists(filePath))
              {
                  Directory.CreateDirectory(filePath);
              }
              // Template File
              string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/thongtindexuat.xlsx");
              var documentName = $"{titleVanBan}-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                          foreach (var chiTiet in modelDeXuat)
                          {

                              sheet.Cells[rowIndex, 1].Value = indexBang;
                              sheet.Cells[rowIndex, 2].Value = chiTiet.SoHieuVanBan;
                              sheet.Cells[rowIndex, 3].Value = chiTiet.NgayThangVanBan.ToString();
                              sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                              sheet.Cells[rowIndex, 5].Value = from item in dmTinhs
                                                               where item.IDTinh == chiTiet.IdCoQuanBanHanh
                                                               select item.Ten;
                              sheet.Cells[rowIndex, 6].Value = chiTiet.HieuLuc.ToString();
                              sheet.Cells[rowIndex, 7].Value = from item in danhmuc
                                                               where item.Id == chiTiet.IdTrangThaiDinhMuc
                                                               select item.TenTrangThai;

                              rowIndex++;
                              indexBang++;
                          }

                          rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        sheet.Cells["A1"].Value = $" { titleVanBan } đề xuất";
                        using (ExcelRange rng = sheet.Cells["A4:G" + rowIndex])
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

        [Route("getbyid")]
        [HttpGet]
        //[Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id = 0,int idLoai=0)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var deXuat = GetDeXuatById(id, idLoai);
                response = request.CreateResponse(HttpStatusCode.OK, new { DeXuat = deXuat });
                return response;
            });
        }

        private DeXuatBaseModel GetDeXuatById(int id, int idLoai)
        {
            DeXuatBaseModel model;
            switch (idLoai)
            {
                case (int)ELoaiDeXuat.DonGia:
                    var donGia = _portal_DeXuatDonGiaRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecDonGias" });
                    donGia.CongViecDonGias = _portal_CongViecDonGiaRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(donGia);
                    return donGia;                   
                case (int)ELoaiDeXuat.ChiSoGia:
                    var chiSoGia = _DeXuatChiSoGiaRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecChiSoGias" });
                    chiSoGia.CongViecChiSoGias = _CongViecChiSoGiaRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(chiSoGia);
                    return chiSoGia;
                case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                    var may = _DeXuatGiaCaMayRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecCaMays" });
                    may.CongViecCaMays = _CongViecCaMayRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(may);
                    return may;
                case (int)ELoaiDeXuat.GiaNhanCong:
                    var nhanCong = _DeXuatGiaNhanCongRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecs" });
                    nhanCong.CongViecs = _CongViecNhanCongRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(nhanCong);
                    return nhanCong;
                case (int)ELoaiDeXuat.GiaVatLieu:
                    var vatLieu = _DeXuatVatLieuRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecVatLieus" });
                    vatLieu.CongViecVatLieus = _CongViecVatLieuRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(vatLieu);
                    return vatLieu;
                case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                    var hopDong = _DeXuatQuanLyHopDongRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecHopDongs" });
                    hopDong.CongViecHopDongs = _CongViecQuanLyHopDongRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(hopDong);
                    return hopDong;
                default:
                    var deXuat = _DeXuatXuatVonDauTuRepository.GetSingleByCondition(x => x.Id == id, new string[] { "CongViecSuatVons" });
                    deXuat.CongViecSuatVons = _CongViecSuatVonDauTuRepository.GetMulti(x => x.IdDeXuat == id).ToList();
                    SetFile(deXuat);
                    return deXuat;
            }
            //var modelVm = Mapper.Map<Portal_DinhMuc, Portal_DinhMucViewModel>(model);
            //var congViecs = GetCongViec(model.IdLoaiDinhMuc, model.Id);
        }

        private void SetFile(DeXuatBaseModel model)
        {
            var lstFileId = !string.IsNullOrEmpty(model.DuongDanFile) ? model.DuongDanFile.Split(';') : new string[] { };
            model.ListFile = _portal_FileDeXuatRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).ToList();
        }

        [Route("update")]
        [HttpPut]
        //[Permission(Action = "Update", Function = "DXDM")]
        public HttpResponseMessage Update(HttpRequestMessage request, DeXuatViewModel model,int idLoai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                //var deXuat = GetDeXuatById(model.Id,idLoai);
                //deXuat.UpdateDeXuatDinhMuc(model);
                var date = DateTime.Now;
                var user = User.Identity.GetUserId();
                switch (idLoai)
                {
                    case (int)ELoaiDeXuat.DonGia:
                        var donGia = Mapper.Map<DeXuatViewModel, Portal_DeXuatDonGia>(model);
                        donGia.UpdatedDate = date;
                        donGia.UpdatedBy = user;
                        _portal_DeXuatDonGiaRepository.Update(donGia);
                        if(donGia.CongViecDonGias != null && donGia.CongViecDonGias.Count > 0)
                        {
                            foreach (var item in donGia.CongViecDonGias)
                            {
                                if (item.Id == 0) _portal_CongViecDonGiaRepository.Add(item);
                                else _portal_CongViecDonGiaRepository.Update(item);
                            }
                            var lstIdCongViec = _portal_CongViecDonGiaRepository.GetMulti(x => x.IdDeXuat == donGia.Id).Select(x => x.Id).ToList();
                            var lstDelete = lstIdCongViec.Except(donGia.CongViecDonGias.Select(x => x.Id)).ToList();
                            _portal_CongViecDonGiaRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.GiaVatLieu:
                        var vatLieu = Mapper.Map<DeXuatViewModel, Portal_DeXuatGiaVatLieu>(model);
                        vatLieu.UpdatedDate = date;
                        vatLieu.UpdatedBy = user;
                        _DeXuatVatLieuRepository.Update(vatLieu);
                        if (vatLieu.CongViecVatLieus != null && vatLieu.CongViecVatLieus.Count > 0)
                        {
                            foreach (var item in vatLieu.CongViecVatLieus)
                            {
                                if (item.Id == 0) _CongViecVatLieuRepository.Add(item);
                                else _CongViecVatLieuRepository.Update(item);                             
                            }
                            var lstIdCongViec = _CongViecVatLieuRepository.GetMulti(x => x.IdDeXuat == vatLieu.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(vatLieu.CongViecVatLieus.Select(x => x.Id));
                            _CongViecVatLieuRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.GiaNhanCong:
                        var nhanCong = Mapper.Map<DeXuatViewModel, Portal_DeXuatGIaNhanCong>(model);
                        nhanCong.UpdatedDate = date;
                        nhanCong.UpdatedBy = user;
                        _DeXuatGiaNhanCongRepository.Update(nhanCong);
                        if (nhanCong.CongViecs != null && nhanCong.CongViecs.Count > 0)
                        {
                            foreach (var item in nhanCong.CongViecs)
                            {
                                if (item.Id == 0) _CongViecNhanCongRepository.Add(item);
                                else _CongViecNhanCongRepository.Update(item);                             
                            }
                            var lstIdCongViec = _CongViecNhanCongRepository.GetMulti(x => x.IdDeXuat == nhanCong.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(nhanCong.CongViecs.Select(x => x.Id));
                            _CongViecNhanCongRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                        var may = Mapper.Map<DeXuatViewModel, Portal_DeXuatCaMayVaTBTC>(model);
                        may.UpdatedDate = date;
                        may.UpdatedBy = user;
                        _DeXuatGiaCaMayRepository.Update(may);
                        if (may.CongViecCaMays != null && may.CongViecCaMays.Count > 0)
                        {
                            foreach (var item in may.CongViecCaMays)
                            {
                                if (item.Id == 0) _CongViecCaMayRepository.Add(item);
                                else _CongViecCaMayRepository.Update(item);                             
                            }
                            var lstIdCongViec = _CongViecCaMayRepository.GetMulti(x => x.IdDeXuat == may.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(may.CongViecCaMays.Select(x => x.Id));
                            _CongViecCaMayRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.ChiSoGia:
                        var chiSoGia = Mapper.Map<DeXuatViewModel, Portal_DeXuatChiSoGia>(model);
                        chiSoGia.UpdatedDate = date;
                        chiSoGia.UpdatedBy = user;
                        _DeXuatChiSoGiaRepository.Update(chiSoGia);
                        if (chiSoGia.CongViecChiSoGias != null && chiSoGia.CongViecChiSoGias.Count > 0)
                        {
                            foreach (var item in chiSoGia.CongViecChiSoGias)
                            {
                                if (item.Id == 0) _CongViecChiSoGiaRepository.Add(item);
                                else _CongViecChiSoGiaRepository.Update(item);                              
                            }
                            var lstIdCongViec = _CongViecChiSoGiaRepository.GetMulti(x => x.IdDeXuat == chiSoGia.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(chiSoGia.CongViecChiSoGias.Select(x => x.Id));
                            _CongViecChiSoGiaRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.SuatVonDauTu:
                        var suatVon = Mapper.Map<DeXuatViewModel, Portal_DeXuatSuatVonDauTu>(model);
                        suatVon.UpdatedDate = date;
                        suatVon.UpdatedBy = user;
                        _DeXuatXuatVonDauTuRepository.Update(suatVon);
                        if (suatVon.CongViecSuatVons != null && suatVon.CongViecSuatVons.Count > 0)
                        {
                            foreach (var item in suatVon.CongViecSuatVons)
                            {
                                if (item.Id == 0) _CongViecSuatVonDauTuRepository.Add(item);
                                else _CongViecSuatVonDauTuRepository.Update(item);                              
                            }
                            var lstIdCongViec = _CongViecSuatVonDauTuRepository.GetMulti(x => x.IdDeXuat == suatVon.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(suatVon.CongViecSuatVons.Select(x => x.Id));
                            _CongViecSuatVonDauTuRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                        var quanLyHopDong = Mapper.Map<DeXuatViewModel, Portal_DeXuatQuanLyHopDongXayDung>(model);
                        quanLyHopDong.UpdatedDate = date;
                        quanLyHopDong.UpdatedBy = user;
                        _DeXuatQuanLyHopDongRepository.Update(quanLyHopDong);
                        if (quanLyHopDong.CongViecHopDongs != null && quanLyHopDong.CongViecHopDongs.Count > 0)
                        {
                            foreach (var item in quanLyHopDong.CongViecHopDongs)
                            {
                                if (item.Id == 0) _CongViecQuanLyHopDongRepository.Add(item);
                                else _CongViecQuanLyHopDongRepository.Update(item);                             
                            }
                            var lstIdCongViec = _CongViecQuanLyHopDongRepository.GetMulti(x => x.IdDeXuat == quanLyHopDong.Id).Select(x => x.Id);
                            var lstDelete = lstIdCongViec.Except(quanLyHopDong.CongViecHopDongs.Select(x => x.Id));
                            _CongViecQuanLyHopDongRepository.DeleteMulti(x => lstDelete.Contains(x.Id));
                        }
                        break;
                    default:
                        break;
                }
                _unitOfWork.Commit();
                response = request.CreateResponse(HttpStatusCode.Created, "OK");
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        //[Permission(Action = "Delete", Function = "DXDM")]
        public HttpResponseMessage Delete(HttpRequestMessage request, int id,int idLoai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    switch (idLoai)
                    {
                        case (int)ELoaiDeXuat.DonGia:                            
                            _portal_DeXuatDonGiaRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.GiaVatLieu:
                            _DeXuatVatLieuRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.GiaNhanCong:
                            _DeXuatGiaNhanCongRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                            _DeXuatGiaCaMayRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.ChiSoGia:
                            _DeXuatChiSoGiaRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.SuatVonDauTu:
                            _DeXuatXuatVonDauTuRepository.Delete(id);
                            break;
                        case (int)ELoaiDeXuat.QuanLyHopDongXayDung:
                            _DeXuatQuanLyHopDongRepository.Delete(id);
                            break;
                        default:
                            break;
                    }
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("GetAllTrangThai")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetAllTrangThai(HttpRequestMessage request)
        {
            var lst = _DanhMucTrangThaiRepository.GetAll().ToList();
            return CreateHttpResponse(request, () =>
            {
                return request.CreateResponse(HttpStatusCode.OK, _DanhMucTrangThaiRepository.GetAll());
            });
        }

        [Route("GetAllCoQuan")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetAllCoQuan(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                return request.CreateResponse(HttpStatusCode.OK, _coQuanBanHanhRepository.GetAll());
            });
        }

        [Route("GetAllHieuLuc")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetAllHieuLuc(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                return request.CreateResponse(HttpStatusCode.OK, _portal_DanhMucHieuLucRepository.GetAll());
            });
        }

        [Route("ImportExcel")]
        [HttpPost]
        //[Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage ImportExcel(HttpRequestMessage request, FileDeXuat fileDeXuat,int idLoai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var deXuat = GetDeXuatById(fileDeXuat.IdDeXuat, idLoai);
                    using (FileStream templateDocumentStream = File.OpenRead(fileDeXuat.Portal_FileDeXuat.DuongDanFile))
                    {
                        using (var package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets.First();
                            if (sheet != null)
                            {
                                BulkInsert(idLoai, sheet, fileDeXuat.IdDeXuat);
                                Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(fileDeXuat.Portal_FileDeXuat.Id);
                                if (portal_FileDeXuat != null)
                                {
                                    portal_FileDeXuat.DaImport = true;
                                    _portal_FileDeXuatRepository.Update(portal_FileDeXuat);
                                }
                                //_dinhMucRepository.Update(dinhMuc);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, "Ok");
            }
                catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            });
        }

        private void BulkInsert(int idLoai, ExcelWorksheet sheet, int idDinhMuc)
        {
            var type = GetTypeCongViec(idLoai);
            DataTable table = new DataTable();
            table.Columns.Add("IdDeXuat", typeof(int));
            var rowsCount = sheet.Dimension.End.Row;
            var dicHeaders = new Dictionary<string, int>();
            var lstproperties = type.GetProperties().ToList();
            var lstType = new List<Type>();
            var lstDisplayName = new List<string>();
            foreach (var item1 in lstproperties)
            {
                MemberInfo property = type.GetProperty(item1.Name);
                var dd = property.GetCustomAttribute(typeof(DisplayAttribute)) as DisplayAttribute;
                var disPlayName = string.Empty;
                if (dd == null) continue;
                disPlayName = dd.Name;

                if (!string.IsNullOrEmpty(disPlayName) && !arrIgnore.Contains(disPlayName))
                {
                    table.Columns.Add(item1.Name, Nullable.GetUnderlyingType(item1.PropertyType) ?? item1.PropertyType);
                    lstType.Add(item1.PropertyType);
                    lstDisplayName.Add(disPlayName);
                }
            }
            var rowHeader = 13;
            var start = 14;
            var col = 1;
            var totalProp = lstDisplayName.Count;
            if (idLoai == (int)ELoaiDeXuat.DonGia)
            {
                rowHeader = 30;
                start = 31;
                col = 3;
            } 
            else if (idLoai == (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong)
            {
                rowHeader = 34;
                start = 36;
            }
            else if (idLoai == (int)ELoaiDeXuat.SuatVonDauTu)
            {
                rowHeader = 14;
                start = 15;
            }
            else if (idLoai == (int)ELoaiDeXuat.ChiSoGia)
            {
                rowHeader = 8;
                start = 9;
            }
            
            for (var p = col; p <= totalProp + (col-1); p++)
            {
                var value = sheet.Cells[rowHeader, p].Value;
                if (value != null) dicHeaders.Add(value.ToString().Trim(), p);
            }
            
            if (idLoai == (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong)
            {
                dicHeaders.Remove("Định mức chi phí gián tiếp (%)");
                dicHeaders.Add("Định mức chi phí gián tiếp (%) Khấu hao", totalProp);
                dicHeaders.Add("Định mức chi phí gián tiếp (%) Sửa chữa", totalProp + 1);
                dicHeaders.Add("Định mức chi phí gián tiếp (%) Chi phí khác", totalProp + 2);

                dicHeaders.Remove("Định mức chi phí trực tiếp");
                dicHeaders.Add("Định mức chi phí trực tiếp Tiêu hao nhiên liệu, năng lượng", totalProp);
                dicHeaders.Add("Định mức chi phí trực tiếp Nhân công điều khiển máy", totalProp + 1);

                dicHeaders.Remove("Giá ca máy (đồng)");
                dicHeaders.Add("Giá ca máy (đồng) Chi phí nhiên liệu, năng lượng", totalProp);
                dicHeaders.Add("Giá ca máy (đồng) Chi phí tiền lương", totalProp + 1);
                dicHeaders.Add("Giá ca máy (đồng) Tổng số", totalProp + 2);
                start = 16;
            } 
            else if(idLoai == (int)ELoaiDeXuat.ChiSoGia)
            {
                dicHeaders.Remove("Chỉ số giá vùng/quốc gia quý ... năm ….so với:");
                dicHeaders.Add("Chỉ số giá so với năm gốc", totalProp);
                dicHeaders.Add("Chỉ số giá so với cùng kỳ năm trước", totalProp + 1);
                dicHeaders.Add("Chỉ số giá so với quý trước", totalProp + 2);
            }

            for (var i = start; i <= rowsCount; i++)
            {
                DataRow row = table.NewRow();
                row["IdDeXuat"] = idDinhMuc;
                for (var p = 0; p < totalProp; p++)
                {
                    var disPlayName = lstDisplayName[p];
                    var typepProp = lstType[p];
                    var name = table.Columns[p + 1].ColumnName;
                    if (dicHeaders.ContainsKey(disPlayName))
                    {

                        //row[name] = Convert.ChangeType(sheet.Cells[i, dicHeaders[disPlayName]]?.Value, Nullable.GetUnderlyingType(typepProp) ?? typepProp);
                        row[name] = sheet.Cells[i, dicHeaders[disPlayName]]?.Value ?? DBNull.Value;

                    }
                }
                table.Rows.Add(row);
            }
            var dicMapping = new Dictionary<string, string>();
            for (int i = 0; i <= totalProp; i++)
            {
                var item = table.Columns[i].ColumnName;
                dicMapping.Add(item, item);
            }
            BulkUploaderToDb bulk = new BulkUploaderToDb().SetConnectionString(_connection).SetMapping(dicMapping);
            bulk.BulkInsert(type.Name, table);
        }

        private Type GetTypeCongViec(int idLoai)
        {
            Type result;
            switch (idLoai)
            {
                case (int)ELoaiDeXuat.DonGia:
                    result = typeof(Portal_CongViecDonGia);
                    break;
                case (int)ELoaiDeXuat.GiaVatLieu:
                    result = typeof(Portal_CongViecVatLieu);
                    break;
                case (int)ELoaiDeXuat.GiaNhanCong:
                    result = typeof(Portal_CongViecNhanCong);
                    break;
                case (int)ELoaiDeXuat.ChiSoGia:
                    result = typeof(Portal_CongViecChiSoGia);
                    break;
                case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                    result = typeof(Portal_CongViecGiaCaMayVaTBTC);
                    break;
                case (int)ELoaiDeXuat.SuatVonDauTu:
                    result = typeof(Portal_CongViecSuatVonDauTu);
                    break;
                default:
                    result = typeof(Portal_CongViecHopDongXayDung);
                    break;
            }
            return result;
        }

        [Route("UploadFile/{id}")]
        [HttpPost]
        //[Permission(Action = "Write", Function = "DXDM")]
        public HttpResponseMessage UploadFile(HttpRequestMessage request, int id,int idLoai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var deXuat = GetDeXuatById(id, idLoai);
                    var httpRequest = HttpContext.Current.Request;
                    List<Portal_FileDeXuat> listFile = new List<Portal_FileDeXuat>();
                    if (httpRequest.Files.Count > 0)
                    {
                        var docfiles = new List<string>();
                        foreach (string file in httpRequest.Files)
                        {
                            var postedFile = httpRequest.Files[file];
                            var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/DeXuatDinhMuc" + $"{DateTime.Now:yyyyMMddhhmmsss}_{postedFile.FileName}");
                            if (!File.Exists(filePath))
                            {
                                postedFile.SaveAs(filePath);
                                Portal_FileDeXuat portal_FileDeXuat = new Portal_FileDeXuat();
                                portal_FileDeXuat.DuongDanFile = filePath;
                                portal_FileDeXuat.TenFile = postedFile.FileName;
                                portal_FileDeXuat.IsExcel = StringUtil.IsExcelFile(filePath);
                                _portal_FileDeXuatRepository.Add(portal_FileDeXuat);
                                _portal_FileDeXuatRepository.SaveChange();
                                listFile.Add(portal_FileDeXuat);
                                if (!string.IsNullOrEmpty(deXuat.DuongDanFile))
                                {
                                    deXuat.DuongDanFile += $";{portal_FileDeXuat.Id}";
                                }
                                else
                                {
                                    deXuat.DuongDanFile = portal_FileDeXuat.Id.ToString();
                                }
                                UpdateDuongDanFile(id, idLoai, deXuat.DuongDanFile);
                            }
                            else
                            {
                                return request.CreateResponse(HttpStatusCode.BadRequest, "File đã tồn tại");
                            }
                        }
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, new { success = true, ListFile = listFile });
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }

                return response;
            });
        }

        [Route("DeleteFile")]
        [HttpDelete]
        //[Permission(Action = "Delete", Function = "DXDM")]
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idDeXuat, int id,int idLoai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var deXuat = GetDeXuatById(idDeXuat, idLoai);
                    Portal_FileDeXuat portal_FileDeXuat = _portal_FileDeXuatRepository.GetSingleById(id);
                    var filePath = portal_FileDeXuat.DuongDanFile;
                    if (File.Exists(filePath))
                    {
                        var arr = deXuat.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                        deXuat.DuongDanFile = string.Join(";", arr);
                        File.Delete(filePath);
                        _portal_FileDeXuatRepository.Delete(portal_FileDeXuat);
                        UpdateDuongDanFile(idDeXuat, idLoai, deXuat.DuongDanFile);               
                    }
                    else
                    {
                        return request.CreateResponse(HttpStatusCode.BadRequest, "File không tồn tại");
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, "Ok");
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }

                return response;
            });
        }

        [HttpPost]
        [Route("pushpublicvatlieu")]
        //[Permission(Action = "Create", Function = "DONGIA")]
        public async Task<HttpResponseMessage> PushPublicVatLieu(HttpRequestMessage request, DeXuatViewModel deXuat)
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
                    paramaters.Add("@IdDeXuat", deXuat.Id);
                    await conn.ExecuteAsync("BangGiaVatLieu_PushPublic", paramaters, null, 1800,
                        CommandType.StoredProcedure);
                    return request.CreateResponse(HttpStatusCode.OK, deXuat.Id);
                }
            }
            catch(Exception e)
            {
                return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        private void UpdateDuongDanFile(int id,int idLoai, string duongDanFile)
        {
            var tableName = GetTableName(idLoai);
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                string sCommand;
                if (!string.IsNullOrEmpty(duongDanFile)) sCommand = $"update {tableName} set DuongDanFile = ${duongDanFile} where id = ${id}";
                else sCommand = $"update {tableName} set DuongDanFile = '' where id = ${id}";

                var comm = new SqlCommand(sCommand, conn);
                comm.ExecuteNonQuery();
                conn.Close();
            }
        }

        private string GetTableName(int idLoai)
        {
            Type type;
            switch (idLoai)
            {
                case (int)ELoaiDeXuat.DonGia: type = typeof(Portal_DeXuatDonGia);
                    break;
                case (int)ELoaiDeXuat.GiaVatLieu:
                    type = typeof(Portal_DeXuatGiaVatLieu);
                    break;
                case (int)ELoaiDeXuat.ChiSoGia:
                    type = typeof(Portal_DeXuatChiSoGia);
                    break;
                case (int)ELoaiDeXuat.GiaCaMayVaThietBiThiCong:
                    type = typeof(Portal_DeXuatCaMayVaTBTC);
                    break;
                case (int)ELoaiDeXuat.GiaNhanCong:
                    type = typeof(Portal_DeXuatGIaNhanCong);
                    break;
                case (int)ELoaiDeXuat.SuatVonDauTu:
                    type = typeof(Portal_DeXuatSuatVonDauTu);
                    break;
                default:
                    type = typeof(Portal_DeXuatQuanLyHopDongXayDung);
                    break;
            }
            return type.Name;
        }
    }
}