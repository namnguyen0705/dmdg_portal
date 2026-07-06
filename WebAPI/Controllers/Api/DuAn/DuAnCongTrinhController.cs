using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Web.UI;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/duancongtrinh")]
    [Authorize]
    public class DuAnCongTrinhController : ApiControllerBase
    {
        private readonly IDuAnCongTrinhRepository _duAnCongTrinhRepository;
        private readonly IDuAnCongTrinhChiPhiRepository _duAnCongTrinhChiPhiRepository;
        private readonly IGiaiDoanDuAnRepository _giaiDoanDuAnRepository;
        private readonly ILoaiCongTrinhRepository _loaiCongTrinhRepository;
        private readonly ICapCongTrinhRepository _capCongTrinhRepository;
        private readonly INhomCongTrinhRepository _nhomCongTrinhRepository;
        private readonly IFileDuAnRepository _fileDuAnRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DuAnCongTrinhController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, 
            IDuAnCongTrinhRepository duAnCongTrinhRepository,
            IDuAnCongTrinhChiPhiRepository duAnCongTrinhChiPhiRepository,
            IGiaiDoanDuAnRepository giaiDoanDuAnRepository,
            ILoaiCongTrinhRepository loaiCongTrinhRepository,
            ICapCongTrinhRepository capCongTrinhRepository,
            INhomCongTrinhRepository nhomCongTrinhRepository,
            IFileDuAnRepository fileDuAnRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _duAnCongTrinhRepository = duAnCongTrinhRepository;
            _duAnCongTrinhChiPhiRepository = duAnCongTrinhChiPhiRepository;
            _giaiDoanDuAnRepository = giaiDoanDuAnRepository;
            _loaiCongTrinhRepository = loaiCongTrinhRepository;
            _capCongTrinhRepository = capCongTrinhRepository;
            _nhomCongTrinhRepository = nhomCongTrinhRepository;
            _fileDuAnRepository = fileDuAnRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _duAnCongTrinhRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<DuAnCongTrinh>, IEnumerable<DuAnCongTrinhViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getdungchung")]
        [HttpGet]
        public HttpResponseMessage GetDC(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var mGiaiDoanDuAns = _giaiDoanDuAnRepository.GetAll();
                var vmGiaiDoanDuAns = Mapper.Map<IEnumerable<GiaiDoanDuAn>, IEnumerable<GiaiDoanDuAnViewModel>>(mGiaiDoanDuAns);

                var mLoaiCongTrinhs = _loaiCongTrinhRepository.GetAll(new [] { "HangMucCongTrinh" });
                var vmLoaiCongTrinhs = Mapper.Map<IEnumerable<LoaiCongTrinh>, IEnumerable<LoaiCongTrinhViewModel>>(mLoaiCongTrinhs);

                var mCapCongTrinhs = _capCongTrinhRepository.GetAll();
                var vmCapCongTrinhs = Mapper.Map<IEnumerable<CapCongTrinh>, IEnumerable<CapCongTrinhViewModel>>(mCapCongTrinhs);

                var mNhomCongTrinhs = _nhomCongTrinhRepository.GetAll();
                var vmNhomCongTrinhs = Mapper.Map<IEnumerable<NhomCongTrinh>, IEnumerable<NhomCongTrinhViewModel>>(mNhomCongTrinhs);

                var response = request.CreateResponse(HttpStatusCode.OK, new
                {
                    giaiDoanDuAns = vmGiaiDoanDuAns,
                    loaiCongTrinhs = vmLoaiCongTrinhs,
                    capCongTrinhs = vmCapCongTrinhs,
                    nhomCongTrinhs = vmNhomCongTrinhs
                });
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DUANCONGTRINH")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string tungay = null, string denngay = null, int? trangthaicongbo = null, string filter = null, int? idtinh = null, int? idnhomduan = null
            , int? idloaicongtrinh = null, int? idcapcongtrinh = null, int? idCongTrinh = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _duAnCongTrinhRepository.GetAll().ToList();
                var queryTenDuAn = _duAnCongTrinhRepository.GetAll().ToList();
                var queryTenCongTrinh = _duAnCongTrinhRepository.GetAll().ToList();
                var queryDiaDiem = _duAnCongTrinhRepository.GetAll().ToList();
                var queryChuDauTu = _duAnCongTrinhRepository.GetAll().ToList();
                var file = _fileDuAnRepository.GetAll().ToList();

                var idTinh = idtinh == 0 ? "" : idtinh.ToString();
                var idNhomDuAn = idnhomduan == 0 ? "" : idnhomduan.ToString();
                var idLoaiCongTrinh = idloaicongtrinh == 0 ? "" : idloaicongtrinh.ToString();
                var idCapCongTrinh = idcapcongtrinh == 0 ? "" : idcapcongtrinh.ToString();   

                if(tungay == "null")
                {
                    tungay = null;
                }
                if(denngay == "null")
                {
                    denngay = null;
                }

                foreach (var item in query)
                {
                    item.ListFile = file.Where(x => x.Id.ToString() == item.DuongDanFile).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    queryTenDuAn = query.Where(x => x.TenDuAn.ToLower().Contains(filter.ToLower())).ToList();
                    queryTenCongTrinh = query.Where(x => x.TenCongTrinh != null && x.TenCongTrinh.ToLower().Contains(filter.ToLower())).ToList();
                    queryDiaDiem = query.Where(x => x.DiaDiem != null && x.DiaDiem.ToLower().Contains(filter.ToLower())).ToList();
                    queryChuDauTu = query.Where(x => x.ChuDauTu != null && x.ChuDauTu.ToLower().Contains(filter.ToLower())).ToList();
                    query = queryTenDuAn.Concat(queryTenCongTrinh).Concat(queryDiaDiem).Concat(queryChuDauTu).Distinct().ToList();
                }
                if (trangthaicongbo != null)
                {
                    query = query.Where(x => x.Status == Convert.ToBoolean(trangthaicongbo)).ToList();
                }
                if(idTinh != "")
                {
                    query = query.Where(x => Convert.ToInt32(x.IdTinh) == Convert.ToInt32(idTinh)).ToList();
                }
                if(idNhomDuAn != "")
                {
                    query = query.Where(x => Convert.ToInt32(x.IdNhomCongTrinh) == Convert.ToInt32(idNhomDuAn)).ToList();
                }
                if(idLoaiCongTrinh != "")
                {
                    query = query.Where(x => Convert.ToInt32( x.IdLoaiCongTrinh) == Convert.ToInt32(idLoaiCongTrinh)).ToList();
                }
                if(idCapCongTrinh != "")
                {
                    query = query.Where(x => Convert.ToInt32(x.IdCapCongTrinh) == Convert.ToInt32(idCapCongTrinh)).ToList();
                }
                if(tungay != null && denngay != null)
                {
                    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    query = query.Where(x => x.ThoiDiemXayDung > tuNgay && x.ThoiDiemXayDung < denNgay).ToList();
                }
                if(tungay != null && denngay == null)
                {
                    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    query = query.Where(x => x.ThoiDiemXayDung > tuNgay).ToList();
                }
                if(tungay == null && denngay != null)
                {
                    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    query = query.Where(x => x.ThoiDiemXayDung < denNgay).ToList();
                }
                if(idCongTrinh != null)
                {
                    query = query.Where(x => x.IdCongTrinh == idCongTrinh).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.TenDuAn).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<DuAnCongTrinh>, IEnumerable<DuAnCongTrinhViewModel>>(model);
                var allModel = Mapper.Map<IEnumerable<DuAnCongTrinh>, IEnumerable<DuAnCongTrinhViewModel>>(query);

                PaginationSet<DuAnCongTrinhViewModel> pagedSet = new PaginationSet<DuAnCongTrinhViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm,
                    FilterItems = allModel
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getlistfile")]
        [HttpGet]
        public HttpResponseMessage GetListFile(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;

            var model = _fileDuAnRepository.GetAll();

            var modelVm = Mapper.Map<IEnumerable<FileDuAn>, IEnumerable<FileDuAnViewModel>>(model);

            response = request.CreateResponse(HttpStatusCode.Created, modelVm);

            return response;
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DUANCONGTRINH")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _duAnCongTrinhRepository.GetSingleByCondition(x => x.IdDuAn == id, new [] { "DuAnCongTrinhChiPhis" });
                var modelVm = Mapper.Map<DuAnCongTrinh, DuAnCongTrinhViewModel>(model);
                var lstFileId = !string.IsNullOrEmpty(modelVm.DuongDanFile) ? modelVm.DuongDanFile.Split(';') : new string[] { };
                List<FileDuAn> lstFile = _fileDuAnRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).ToList();
                modelVm.ListFile = Mapper.Map<List<FileDuAn>, List<FileDuAnViewModel>>(lstFile);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        [Route("getgiaidoanduanbyid/{id}")]
        [HttpGet]
        public HttpResponseMessage GetIdGiaiDoan(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = _giaiDoanDuAnRepository.GetMulti(x => x.Id == id).ToList();

                response = request.CreateResponse(HttpStatusCode.OK, model);

                return response;
            });
        }
        [Route("updategiaidoanduan")]
        [HttpPut]
        public HttpResponseMessage UpdateGiaiDoanDuAn(HttpRequestMessage request, GiaiDoanDuAnViewModel giaiDoanDuAnVm)
        {
            HttpResponseMessage response = null;
            if (!ModelState.IsValid)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }
            else
            {
                var giaidoan = _giaiDoanDuAnRepository.GetMulti(x => x.Id == giaiDoanDuAnVm.Id).ToList();

                giaidoan.FirstOrDefault().Ten = giaiDoanDuAnVm.Ten;
                _giaiDoanDuAnRepository.SaveChange();
                _unitOfWork.Commit();

                response = request.CreateResponse(HttpStatusCode.OK, giaidoan);
            }
            return response;
        }
        [Route("addgiaidoan")]
        [HttpPost]
        public HttpResponseMessage AddGiaiDoan(HttpRequestMessage request , GiaiDoanDuAnViewModel vm)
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
                    var giaidoan = new GiaiDoanDuAn();
                    giaidoan.Ten = vm.Ten;
                    giaidoan.CreatedBy = User.Identity.GetUserId();
                    giaidoan.CreatedDate = DateTime.Now;
                    _giaiDoanDuAnRepository.Add(giaidoan);
                    _unitOfWork.Commit();
                    _giaiDoanDuAnRepository.SaveChange();
                    response = request.CreateResponse(HttpStatusCode.Created, giaidoan);
                }

                return response;
            });
        }
        [Route("deletegiaidoan/")]
        [HttpDelete]
        public HttpResponseMessage DeleteGiaiDoan(HttpRequestMessage request, string listId)
        {
            HttpResponseMessage response = null;

            var lst = new JavaScriptSerializer().Deserialize<List<int>>(listId);

            foreach(var item in lst)
            {
                _giaiDoanDuAnRepository.DeleteMulti(x => x.Id == item);
            }
            _giaiDoanDuAnRepository.SaveChange();
            _unitOfWork.Commit();
            response = request.CreateResponse(HttpStatusCode.OK, lst);

            return response;
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DUANCONGTRINH")]
        public HttpResponseMessage Create(HttpRequestMessage request, DuAnCongTrinhViewModel pageVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var newDuAnCongTrinh = new DuAnCongTrinh();
                    newDuAnCongTrinh.UpdateDuAnCongTrinh(pageVm);
                    newDuAnCongTrinh.CreatedDate = DateTime.Now;
                    newDuAnCongTrinh.CreatedBy = User.Identity.GetUserId();
                    _duAnCongTrinhRepository.Add(newDuAnCongTrinh);
                    
                    foreach(var iCP in pageVm.DuAnCongTrinhChiPhis)
                    {
                        DuAnCongTrinhChiPhi newData = new DuAnCongTrinhChiPhi();
                        newData.NoiDung = iCP.NoiDung;
                        newData.GiaTriTruocThue = iCP.GiaTriTruocThue;
                        newData.ThueGTGT = iCP.ThueGTGT;
                        newData.GiaTriSauThue = iCP.GiaTriSauThue;
                        newData.GiaTriLapDatTruocThue = iCP.GiaTriLapDatTruocThue;
                        newData.ThueLapDatGTGT = iCP.ThueLapDatGTGT;
                        newData.GiaTriLapDatSauThue = iCP.GiaTriLapDatSauThue;
                        newData.LoaiChiPhi = iCP.LoaiChiPhi;
                        newData.IdDuAn = newDuAnCongTrinh.IdDuAn;

                        _duAnCongTrinhChiPhiRepository.Add(newData);
                    }
                    _unitOfWork.Commit();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Dự án công trình",
                        HanhDong = 0,
                        NoiDung = pageVm.TenDuAn,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<DuAnCongTrinh, DuAnCongTrinhViewModel>(newDuAnCongTrinh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DUANCONGTRINH")]
        public HttpResponseMessage Update(HttpRequestMessage request, DuAnCongTrinhViewModel pageVm)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var dbDuAnCongTrinh = _duAnCongTrinhRepository.GetSingleById(pageVm.IdDuAn);
                    dbDuAnCongTrinh.UpdateDuAnCongTrinh(pageVm);
                    dbDuAnCongTrinh.UpdatedDate = DateTime.Now;
                    dbDuAnCongTrinh.UpdatedBy = User.Identity.GetUserId();
                    _duAnCongTrinhRepository.Update(dbDuAnCongTrinh);
                    

                    _duAnCongTrinhChiPhiRepository.DeleteMulti(x => x.IdDuAn == pageVm.IdDuAn);
                    foreach (var iCP in pageVm.DuAnCongTrinhChiPhis)
                    {
                        DuAnCongTrinhChiPhi newData = new DuAnCongTrinhChiPhi();
                        newData.IdDuAn = dbDuAnCongTrinh.IdDuAn;
                        newData.NoiDung = iCP.NoiDung;
                        newData.GiaTriTruocThue = iCP.GiaTriTruocThue;
                        newData.ThueGTGT = iCP.ThueGTGT;
                        newData.GiaTriSauThue = iCP.GiaTriSauThue;
                        newData.GiaTriLapDatTruocThue = iCP.GiaTriLapDatTruocThue;
                        newData.ThueLapDatGTGT = iCP.ThueLapDatGTGT;
                        newData.GiaTriLapDatSauThue = iCP.GiaTriLapDatSauThue;

                        newData.LoaiChiPhi = iCP.LoaiChiPhi;

                        _duAnCongTrinhChiPhiRepository.Add(newData);
                    }

                    _unitOfWork.Commit();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Dự án công trình",
                        HanhDong = 1,
                        NoiDung = dbDuAnCongTrinh.TenDuAn,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<DuAnCongTrinh, DuAnCongTrinhViewModel>(dbDuAnCongTrinh);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DUANCONGTRINH")]
        public HttpResponseMessage Delete(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Dự án công trình",
                        HanhDong = 2,
                        NoiDung = _duAnCongTrinhRepository.GetSingleById(id).TenDuAn,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _duAnCongTrinhRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
        [Route("UploadFile/{id}")]
        [HttpPost]
        public HttpResponseMessage UploadFile(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    DuAnCongTrinh da = new DuAnCongTrinh();
                    if (id != 0)
                    {
                        da = _duAnCongTrinhRepository.GetSingleById(id);
                    }
                    var httpRequest = HttpContext.Current.Request;
                    List<FileDuAn> listFile = new List<FileDuAn>();
                    string sFile = "";
                    if (httpRequest.Files.Count > 0)
                    {
                        var docfiles = new List<string>();
                        foreach (string file in httpRequest.Files)
                        {
                            var postedFile = httpRequest.Files[file];
                            var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/DuAnCongTrinh" + $"{DateTime.Now:yyyyMMddhhmmsss}_{postedFile.FileName}");
                            if (!File.Exists(filePath))
                            {
                                postedFile.SaveAs(filePath);
                                FileDuAn fileDa = new FileDuAn();
                                fileDa.DuongDanFile = filePath;
                                fileDa.TenFile = postedFile.FileName;
                                _fileDuAnRepository.Add(fileDa);
                                _fileDuAnRepository.SaveChange();
                                listFile.Add(fileDa);
                                if (sFile != "")
                                {
                                    sFile += $";{fileDa.Id}";
                                }
                                else
                                {
                                    sFile = fileDa.Id.ToString();
                                }
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                return request.CreateResponse(HttpStatusCode.BadRequest, "File đã tồn tại");
                            }
                        }
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, new { success = true, ListFile = listFile, sFile = sFile });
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
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int idDA, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    var da = _duAnCongTrinhRepository.GetSingleById(idDA);
                    FileDuAn fileDA = _fileDuAnRepository.GetSingleById(id);
                    var filePath = fileDA.DuongDanFile;
                    if (File.Exists(filePath))
                    {
                        var arr = da.DuongDanFile.Split(';').ToList().Where(x => x != id.ToString());
                        da.DuongDanFile = string.Join(";", arr);
                        File.Delete(filePath);
                        _fileDuAnRepository.Delete(fileDA);
                        _duAnCongTrinhRepository.Update(da);
                        _unitOfWork.Commit();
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

        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcel(List<DuAnCongTrinh> listDuAnCongTrinh)
        {
            var lstNhomCongTrinh = _nhomCongTrinhRepository.GetAll().ToList();
            var lstLoaiCongTrinh = _loaiCongTrinhRepository.GetAll().ToList();
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/DanhSachDuAn.xlsx");
            var documentName = $"DanhSachDuAn-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var item in listDuAnCongTrinh)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = item.TenDuAn;
                            sheet.Cells[rowIndex, 3].Value = item.TenCongTrinh;
                            sheet.Cells[rowIndex, 4].Value = item.DiaDiem;
                            sheet.Cells[rowIndex, 5].Value = item.ChuDauTu;
                            sheet.Cells[rowIndex, 6].Value = lstNhomCongTrinh.Where(x=>x.Id == item.IdNhomCongTrinh).Select(y=>y.Ten);
                            sheet.Cells[rowIndex, 7].Value = lstLoaiCongTrinh.Where(x => x.Id == item.IdLoaiCongTrinh).Select(y => y.Ten);
                            sheet.Cells[rowIndex, 8].Value = item.TMDT;
                            sheet.Cells[rowIndex, 9].Value = item.SuatDauTuGiaTri;
                            sheet.Cells[rowIndex, 10].Value = item.Status == true ? "Công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:J" + rowIndex])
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
