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
using AutoMapper;
using Common;
using Dapper;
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
    [RoutePrefix("api/postgtttiepnhan")]
    [Authorize]
    public class PortalGTTTiepNhanController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        private readonly IGTTTiepNhanRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortalGTTNhomRepository _portalGTTNhomRepository;

        public PortalGTTTiepNhanController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IGTTTiepNhanRepository postRepository, IPortalGTTNhomRepository portalGTTNhomRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _postRepository = postRepository;
            _portalGTTNhomRepository = portalGTTNhomRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalGTTTiepNhan>, IEnumerable<PortalGTTTiepNhanViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGTIEPNHAN")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, string tuNgay = null, string denNgay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _postRepository.GetListView();

                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Content != null && StringHelper.ConvertToUnString(x.Content).Contains(filter))).ToList();
                }
                if (tuNgay != null && tuNgay.Trim() != "null")
                {
                    var dTuNgay = Convert.ToDateTime(tuNgay.Trim());
                    query = query.Where(x => dTuNgay <= x.CreatedDate || dTuNgay <= x.UpdatedDate).ToList();
                }
                if (denNgay != null && denNgay.Trim() != "null")
                {
                    var dDenNgay = Convert.ToDateTime(denNgay.Trim());
                    query = query.Where(x => dDenNgay >= x.CreatedDate || dDenNgay >= x.UpdatedDate).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.CreatedDate).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.OrderByDescending(x => x.CreatedDate).Take(totalRow);

                var modelVm = model;
                var modelVmFilter = modelFilter;

                PaginationSet<GTTTiepNhanViewCommon> pagedSet = new PaginationSet<GTTTiepNhanViewCommon>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm,
                    FilterItems = modelVmFilter
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGTIEPNHAN")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _postRepository.GetSingleByCondition(x => x.Id == id, new string[] { "PortalGTTNhoms.PostCategory" });
                var modelVm = Mapper.Map<PortalGTTTiepNhan, PortalGTTTiepNhanViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "GIATHITRUONGTIEPNHAN")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalGTTTiepNhanViewModel postVm)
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
                    var newGTTTiepNhan = new PortalGTTTiepNhan();
                    newGTTTiepNhan.UpdateGTTTiepNhan(postVm);
                    newGTTTiepNhan.CreatedDate = DateTime.Now;
                    newGTTTiepNhan.CreatedBy = User.Identity.GetUserId();
                    newGTTTiepNhan.ToChucBaoGia = User.Identity.GetUserId();
                    _postRepository.Add(newGTTTiepNhan);

                    if (postVm.PortalGTTNhoms.Count() > 0)
                    {
                        foreach (var item in postVm.PortalGTTNhoms)
                        {
                            _portalGTTNhomRepository.Add(new PortalGTTNhom()
                            {
                                IDGTTTiepNhan = newGTTTiepNhan.Id,
                                CategoryId = item.CategoryId
                            });
                        }
                    }

                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý gía thị trường >> Tiếp nhận",
                        HanhDong = 0,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GTTTiepNhan, GTTTiepNhanViewModel>(newGTTTiepNhan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "GIATHITRUONGTIEPNHAN")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalGTTTiepNhanViewModel postVm)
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
                    var dbGTTTiepNhan = _postRepository.GetSingleById(postVm.Id);
                    dbGTTTiepNhan.UpdateGTTTiepNhan(postVm);
                    dbGTTTiepNhan.UpdatedDate = DateTime.Now;
                    dbGTTTiepNhan.UpdatedBy = User.Identity.GetUserId();
                    _postRepository.Update(dbGTTTiepNhan);

                    _portalGTTNhomRepository.DeleteMulti(x => x.IDGTTTiepNhan == dbGTTTiepNhan.Id);
                    if (postVm.PortalGTTNhoms.Count() > 0)
                    {
                        foreach (var item in postVm.PortalGTTNhoms)
                        {
                            _portalGTTNhomRepository.Add(new PortalGTTNhom()
                            {
                                IDGTTTiepNhan = dbGTTTiepNhan.Id,
                                CategoryId = item.CategoryId
                            });
                        }
                    }

                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý gía thị trường >> Tiếp nhận",
                        HanhDong = 1,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GTTTiepNhan, GTTTiepNhanViewModel>(dbGTTTiepNhan);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("updatetrangthai")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGTIEPNHAN")]
        public HttpResponseMessage UpdateTrangThai(HttpRequestMessage request, int id)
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
                    var dbGTTTiepNhan = _postRepository.GetSingleById(id);
                    dbGTTTiepNhan.TrangThai = 1;
                    dbGTTTiepNhan.UpdatedDate = DateTime.Now;
                    dbGTTTiepNhan.UpdatedBy = User.Identity.GetUserId();
                    _postRepository.Update(dbGTTTiepNhan);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, dbGTTTiepNhan);
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "GIATHITRUONGTIEPNHAN")]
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
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý giá thị trường >> Tiếp nhận",
                        HanhDong = 2,
                        NoiDung = _postRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });
                    _portalGTTNhomRepository.DeleteMulti(x => x.IDGTTTiepNhan == id);
                    _postRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("exportexcelgtttiepnhan")]
        [HttpPost]
        public string ExportExcelGTTTiepNhan(List<PortalFeedbackViewModel> listFeedBack)
        {           

            const string folderReport = "/ReportFolder";
            //var filePath = HttpContext.Server.MapPath(folderReport);
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giathitruongtiepnhan.xlsx");
            var documentName = $"giathitruongtiepnhan-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listFeedBack)
                        {
                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Phone;

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        sheet.Cells[rowIndex, 1].AutoFitColumns();
                        using (ExcelRange rng = sheet.Cells["A4:D" + rowIndex])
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


        [Route("excelgtttiepnhan")]
        [HttpGet]
        public async Task<string> ExcelGTTTiepNhan(string filter = null, string tuNgay = null, string denNgay = null)
        {

            Dictionary<string, string> dmTinh = new Dictionary<string, string>();
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IsTinh", 1);
                var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, 1800, CommandType.StoredProcedure);
                dmTinh = result.ToDictionary(x => x.IDTinh.ToString(), x => x.Ten);
            }


            var query = _postRepository.GetListView();
            if (!string.IsNullOrEmpty(filter))
            {
                filter = StringHelper.ConvertToUnString(filter);
                query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Content != null && StringHelper.ConvertToUnString(x.Content).Contains(filter))).ToList();
            }
            if (tuNgay != null && tuNgay.Trim() != "null")
            {
                var dTuNgay = Convert.ToDateTime(tuNgay.Trim());
                query = query.Where(x => dTuNgay <= x.CreatedDate || dTuNgay <= x.UpdatedDate).ToList();
            }
            if (denNgay != null && denNgay.Trim() != "null")
            {
                var dDenNgay = Convert.ToDateTime(denNgay.Trim());
                query = query.Where(x => dDenNgay >= x.CreatedDate || dDenNgay >= x.UpdatedDate).ToList();
            }
            var model = query.OrderByDescending(x => x.CreatedDate);
            var modelVm = model;

            const string folderReport = "/ReportFolder";
            //var filePath = HttpContext.Server.MapPath(folderReport);
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giathitruongtiepnhan.xlsx");
            var documentName = $"giathitruongtiepnhan-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in modelVm)
                        {
                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.ToChucBaoGia;
                            sheet.Cells[rowIndex, 4].Value = (chiTiet.DiaDiemBaoGia != null && chiTiet.DiaDiemBaoGia != "") ? dmTinh[chiTiet.DiaDiemBaoGia] : "";
                            sheet.Cells[rowIndex, 5].Value = chiTiet.NguoiGui;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CreatedDate?.ToString().Split(' ')[0]; ;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.NguoiDuyet;
                            sheet.Cells[rowIndex, 8].Value = chiTiet.UpdatedDate?.ToString().Split(' ')[0]; ;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.TrangThai == 1 ? "Kích hoạt" : "Khóa";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        sheet.Cells[rowIndex, 1].AutoFitColumns();
                        using (ExcelRange rng = sheet.Cells["A4:I" + rowIndex])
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
