using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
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
    [RoutePrefix("api/portalgtt")]
    [Authorize]
    public class PortalGTTController : ApiControllerBase
    {
        private readonly IGTTRepository _postRepository;
        private readonly IPortalGTTNhomRepository _portalGTTNhomRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGTTTiepNhanRepository _gTTTiepNhanRepository;


        public PortalGTTController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IGTTRepository postRepository,
            IPortalGTTNhomRepository portalGTTNhomRepository, IGTTTiepNhanRepository gTTTiepNhanRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _postRepository = postRepository;
            _portalGTTNhomRepository = portalGTTNhomRepository;
            _gTTTiepNhanRepository = gTTTiepNhanRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalGTT>, IEnumerable<PortalGTTViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGLIST")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int? idCategory, string filter = null, string tuNgay = null, string denNgay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _postRepository.GetListView(); //GetAll(new string[] { "PortalGTTNhoms" });

                if (idCategory != null)
                {
                    query = query.Where(x => x.PortalGTTNhoms.Where(y => y.CategoryId == idCategory).Count() > 0).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Description != null && StringHelper.ConvertToUnString(x.Description).Contains(filter))).ToList();
                }
                if (tuNgay != null && tuNgay.Trim() != "null")
                {
                    var dTuNgay = Convert.ToDateTime(tuNgay.Trim());
                    query = query.Where(x => dTuNgay <= x.CreatedDate).ToList();
                }
                if (denNgay != null && denNgay.Trim() != "null")
                {
                    var dDenNgay = Convert.ToDateTime(denNgay.Trim());
                    query = query.Where(x => dDenNgay >= x.CreatedDate).ToList();
                }
                totalRow = query.Count();
                var model = query.Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                var modelVm = model;
                var modelVmFilter = modelFilter;

                PaginationSet<GTTViewCommon> pagedSet = new PaginationSet<GTTViewCommon>()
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

        [Route("exportexcelgtt")]
        [HttpPost]
        public string ExportExcelGTT(IEnumerable<PortalGTTViewModel> modelGTT)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giathitruong.xlsx");
            var documentName = $"giathitruong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in modelGTT.OrderByDescending(x => x.Id))
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.DonViBaoGia;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.ThoiDiemBaoGia?.ToString().Split('T')[0];
                            sheet.Cells[rowIndex, 6].Value = chiTiet.ThoiHanBaoGia?.ToString().Split('T')[0];
                            sheet.Cells[rowIndex, 6].Value = chiTiet.Name.ToString();
                            sheet.Cells[rowIndex, 6].Value = chiTiet.ThoiHanBaoGia?.ToString();
                            sheet.Cells[rowIndex, 7].Value = chiTiet.Order;
                            sheet.Cells[rowIndex, 8].Value = chiTiet.Status == true ? "Kích hoạt" : "Khóa";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:H" + rowIndex])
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

        [Route("excelgtt")]
        [HttpGet]
        public string ExcelGTT(int? idCategory, string filter = null, string tuNgay = null, string denNgay = null)
        {
            var query = _postRepository.GetListView(); //GetAll(new string[] { "PortalGTTNhoms" });

            if (idCategory != null)
            {
                query = query.Where(x => x.PortalGTTNhoms.Where(y => y.CategoryId == idCategory).Count() > 0).ToList();
            }
            if (!string.IsNullOrEmpty(filter))
            {
                filter = StringHelper.ConvertToUnString(filter);
                query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Description != null && StringHelper.ConvertToUnString(x.Description).Contains(filter))).ToList();
            }
            if (tuNgay != null && tuNgay.Trim() != "null")
            {
                var dTuNgay = Convert.ToDateTime(tuNgay.Trim());
                query = query.Where(x => dTuNgay <= x.CreatedDate).ToList();
            }
            if (denNgay != null && denNgay.Trim() != "null")
            {
                var dDenNgay = Convert.ToDateTime(denNgay.Trim());
                query = query.Where(x => dDenNgay >= x.CreatedDate).ToList();
            }
            var model = query.OrderByDescending(x => x.Id);
            var modelVm = model;

            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giathitruong.xlsx");
            var documentName = $"giathitruong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                            sheet.Cells[rowIndex, 3].Value = chiTiet.TenDonViBaoGia;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.ThoiDiemBaoGia?.ToString().Split(' ')[0];
                            sheet.Cells[rowIndex, 5].Value = chiTiet.ThoiHanBaoGia?.ToString().Split(' ')[0];
                            sheet.Cells[rowIndex, 6].Value = chiTiet.NguoiGui;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CreatedDate?.ToString().Split(' ')[0];
                            sheet.Cells[rowIndex, 8].Value = chiTiet.Order;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.Status == true ? "Kích hoạt" : "Khóa";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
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


        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGLIST")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                //var gttNhom = _portalGTTNhomRepository.GetAll().Where(x => x.IDGTT == id).ToList();
                var model = _postRepository.GetByID(id);
                //model.PortalGTTNhoms = gttNhom;
                //var modelVm = Mapper.Map<PortalGTT, PortalGTTViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, model);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "GIATHITRUONGLIST")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalGTTViewModel postVm)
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
                    var allPortalGtt = _postRepository.GetAll().Select(x => x.Id).ToList();
                    //lưu Gtt
                    var newGTT = new PortalGTT();
                    if (!allPortalGtt.Contains(postVm.Id))
                    {
                        newGTT.UpdateGTT(postVm);
                        newGTT.ToChucBaoGia = postVm.ToChucBaoGia;
                        newGTT.CreatedBy = User.Identity.GetUserId();
                        newGTT.CreatedDate = DateTime.Now;
                        _postRepository.Add(newGTT);
                        _unitOfWork.Commit();
                    }

                    var allportalGttNhom = _portalGTTNhomRepository.GetAll().Select(x => x.IDGTTTiepNhan).ToList();
                    if (postVm.PortalGTTNhoms.Count() > 0)
                    {
                        foreach (var item in postVm.PortalGTTNhoms)
                        {
                            if (!allportalGttNhom.Contains(newGTT.Id))
                            {
                                _portalGTTNhomRepository.Add(new PortalGTTNhom()
                                {
                                    IDGTT = newGTT.Id,
                                    CategoryId = item.CategoryId,
                                    IDGTTTiepNhan = postVm.Id
                                });
                            }
                        }
                        _unitOfWork.Commit();
                    }

                    try
                    {
                        if (newGTT.Order < 10)
                        {
                            var lstUpdateOrder = _postRepository.GetMulti(x => x.Order >= newGTT.Order && x.Id != newGTT.Id).OrderBy(x => x.Order).Take(10 - newGTT.Order);
                            int add = 1;
                            foreach (var item in lstUpdateOrder)
                            {
                                item.Order = newGTT.Order + add;
                                _postRepository.Update(item);
                                add++;
                            }
                        }
                        _unitOfWork.Commit();
                    }
                    catch (Exception ex)
                    {
                        string aaaaaa = ex.ToString();
                    }


                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 0,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GTT, GTTViewModel>(newGTT);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("addtiepnhan")]
        [HttpPost]
        [Permission(Action = "Create", Function = "GIATHITRUONGLIST")]
        public HttpResponseMessage CreateFromTiepNhan(HttpRequestMessage request, PortalGTTViewModel postVm)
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
                    //lưu Gtt
                    var newGTT = new PortalGTT();
                    newGTT.UpdateGTT(postVm);
                    newGTT.ToChucBaoGia = postVm.ToChucBaoGia;
                    newGTT.CreatedBy = User.Identity.GetUserId();
                    newGTT.CreatedDate = DateTime.Now;
                    _postRepository.Add(newGTT);
                    _unitOfWork.Commit();

                    var allportalGttNhom = _portalGTTNhomRepository.GetAll().Select(x => x.IDGTTTiepNhan).ToList();
                    if (postVm.PortalGTTNhoms.Count() > 0)
                    {
                        foreach (var item in postVm.PortalGTTNhoms)
                        {
                            if (!allportalGttNhom.Contains(newGTT.Id))
                            {
                                _portalGTTNhomRepository.Add(new PortalGTTNhom()
                                {
                                    IDGTT = newGTT.Id,
                                    CategoryId = item.CategoryId,
                                    IDGTTTiepNhan = postVm.Id
                                });
                            }
                        }
                        _unitOfWork.Commit();
                    }

                    try
                    {
                        if (newGTT.Order < 10)
                        {
                            var lstUpdateOrder = _postRepository.GetMulti(x => x.Order >= newGTT.Order && x.Id != newGTT.Id).OrderBy(x => x.Order).Take(10 - newGTT.Order);
                            int add = 1;
                            foreach (var item in lstUpdateOrder)
                            {
                                item.Order = newGTT.Order + add;
                                _postRepository.Update(item);
                                add++;
                            }
                        }
                        _unitOfWork.Commit();
                    }
                    catch (Exception ex)
                    {
                        string aaaaaa = ex.ToString();
                    }


                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 0,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GTT, GTTViewModel>(newGTT);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }


        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "GIATHITRUONGLIST")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalGTTViewModel postVm)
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
                    var dbGTT = _postRepository.GetSingleById(postVm.Id);
                    dbGTT.UpdateGTT(postVm);
                    dbGTT.UpdatedDate = DateTime.Now;
                    dbGTT.UpdatedBy = User.Identity.GetUserId();
                    _postRepository.Update(dbGTT);
                    _portalGTTNhomRepository.DeleteMulti(x => x.IDGTT == dbGTT.Id);
                    if (postVm.PortalGTTNhoms.Count() > 0)
                    {
                        foreach (var item in postVm.PortalGTTNhoms)
                        {
                            _portalGTTNhomRepository.Add(new PortalGTTNhom()
                            {
                                IDGTT = dbGTT.Id,
                                CategoryId = item.CategoryId
                            });
                        }
                    }
                    if (dbGTT.Order <= 10)
                    {
                        var lstUpdateOrder = _postRepository.GetMulti(x => x.Id != dbGTT.Id).OrderBy(x => x.Order).Take(11);
                        int add = 1;
                        foreach (var item in lstUpdateOrder)
                        {
                            if (add < dbGTT.Order)
                                item.Order = add;
                            else
                                item.Order = add + 1;
                            _postRepository.Update(item);
                            add++;
                        }
                    }
                    _unitOfWork.Commit();
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 1,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<GTT, GTTViewModel>(dbGTT);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "GIATHITRUONGLIST")]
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
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 2,
                        NoiDung = _postRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _postRepository.Delete(id);
                    _portalGTTNhomRepository.DeleteMulti(x => x.IDGTT == id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
