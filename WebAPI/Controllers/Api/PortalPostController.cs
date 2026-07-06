using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Models.DienDan;
using Data.Repositories;
using Data.Repositories.DienDan;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DienDan;
using WebAPI.Providers;
using System.Windows.Data;
using iTextSharp.text.html;
using HtmlAgilityPack;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/post")]
    [Authorize]
    public class PortalPostController : ApiControllerBase
    {
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;
        private IPostCategoryRepository _postCategoryRepository;
        private ITuNhayCamRepository _tuNhayCamRepository;
        public ThongBaoController _thongBaoController;

        public PortalPostController(IUnitOfWork unitOfWork, ThongBaoController thongBaoController, IErrorRepository errorRepository, IPostRepository postRepository, IPostCategoryRepository postCategoryRepository, ITuNhayCamRepository tuNhayCamRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _thongBaoController = thongBaoController;
            _postRepository = postRepository;
            _postCategoryRepository = postCategoryRepository;
            _tuNhayCamRepository = tuNhayCamRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "POSTLIST")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int? idCategory, string filter = null, int? kichhoat = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _postRepository.GetAllList().ToList();
                if (idCategory != null)
                {
                    query = query.Where(x => x.CategoryId == idCategory).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Description != null && StringHelper.ConvertToUnString(x.Description).Contains(filter))).ToList();
                }
                if (kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                
                if (loaiThoiGian == null)
                {
                    if (tuNgay.Trim() != "null" && denNgay.Trim() == "null")
                    {
                        query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.CreatedDate).ToList();
                    }
                    else if (denNgay.Trim() != "null" && tuNgay.Trim() == "null")
                    {
                        query = query.Where(x => Convert.ToDateTime(denNgay) >= x.PublicDate).ToList();
                    }
                    else if (denNgay.Trim() != "null" && tuNgay.Trim() != "null")
                    {
                        query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.CreatedDate && Convert.ToDateTime(denNgay) >= x.PublicDate).ToList();
                    }
                }
                else
                {
                    if (loaiThoiGian == "1")
                    {
                        if (tuNgay.Trim() != "null" && denNgay.Trim() == "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.CreatedDate).ToList();
                        }
                        else if (denNgay.Trim() != "null" && tuNgay.Trim() == "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(denNgay) >= x.CreatedDate).ToList();
                        }
                        else if (denNgay.Trim() != "null" && tuNgay.Trim() != "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.CreatedDate && Convert.ToDateTime(denNgay) >= x.CreatedDate).ToList();
                        }
                    }
                    if (loaiThoiGian == "2")
                    {
                        if (tuNgay.Trim() != "null" && denNgay.Trim() == "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.PublicDate).ToList();
                        }
                        else if (denNgay.Trim() != "null" && tuNgay.Trim() == "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(denNgay) >= x.PublicDate).ToList();
                        }
                        else if (denNgay.Trim() != "null" && tuNgay.Trim() != "null")
                        {
                            query = query.Where(x => Convert.ToDateTime(tuNgay) <= x.PublicDate && Convert.ToDateTime(denNgay) >= x.PublicDate).ToList();
                        }
                    }
                }

                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                //var modelVm = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(model);
                //var newModelVm = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(modelFilter);
                var modelVm =model;
                var newModelVm = modelFilter;

                PaginationSet<PortalPostCommon> pagedSet = new PaginationSet<PortalPostCommon>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm,
                    FilterItems = newModelVm
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "POSTLIST")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _postRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalPost, PortalPostViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("checktunhaycam")]
        [HttpGet]
        public HttpResponseMessage CheckTuNhayCam(HttpRequestMessage request, int? idCategory = null, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var lstTu = _tuNhayCamRepository.GetAll().ToList();
                var result = new List<CheckWord>();
                var model = _postRepository.GetAll().ToList();
                if(idCategory != null)
                {
                    model = model.Where(x => x.CategoryId == idCategory).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter) || (x.Description != null && StringHelper.ConvertToUnString(x.Description).Contains(filter))).ToList();
                }
                if (kichhoat != null)
                {
                    model = model.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                foreach (var item in model)
                {
                    var content = HttpUtility.HtmlDecode(item.Content).ToString().ToLower();
                    var contentWord = lstTu.Where(x => content.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinContent = string.Join("; ", contentWord.ToArray());

                    var description = HttpUtility.HtmlDecode(item.Description).ToString().ToLower();
                    var descriptionWord = lstTu.Where(x => description.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinDescription = string.Join("; ", descriptionWord.ToArray());

                    var name = HttpUtility.HtmlDecode(item.Name).ToString().ToLower();
                    var nameWord = lstTu.Where(x => name.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinName = string.Join("; ", nameWord.ToArray());

                    var checks = new CheckWord();
                    checks.TenTinTuc = item.Name;
                    checks.Content = joinContent;
                    checks.Description = joinDescription;
                    checks.Name = joinName;

                    var lst = contentWord.Concat(descriptionWord).Concat(nameWord).Distinct().ToList();
                    var lstWordViPham = string.Join(",", lst.ToArray());

                    if (lstWordViPham.Length > 0)
                    {
                        item.isViPham = true;
                        _unitOfWork.Commit();
                        result.Add(checks);
                    }
                    else
                    {
                        item.isViPham = false;
                        _unitOfWork.Commit();
                    }

                }
                response = request.CreateResponse(HttpStatusCode.Created, result);

                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "POSTLIST")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalPostViewModel postVm)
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
                    var newPost = new PortalPost();
                    newPost.UpdatePost(postVm);
                    newPost.CreatedDate = DateTime.Now;
                    newPost.CreatedBy = User.Identity.GetUserId();
                    if (postVm.Status == true)
                    {
                        newPost.PublicBy = User.Identity.GetUserId();
                        newPost.PublicDate = DateTime.Now;
                    }
                   
                    _postRepository.Add(newPost);
                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý tin tức >> Tin tức",
                        HanhDong = 0,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var newData = new ThongBaoViewModel();
                    newData.Title = "Tạo tin tức mới";
                    newData.Content = User.Identity.GetUserName();
                    newData.Link = "/main/congthongtin/post/postlist";
                    newData.Status = 1;
                    newData.CreatedDate = DateTime.Now;
                    newData.CreatedBy = null;
                    _thongBaoController.ThemThongBao(newData);

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "POSTLIST")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalPostViewModel postVm)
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
                    int hanhDong = 1;
                    var dbPost = _postRepository.GetSingleById(postVm.Id);
                    if (dbPost.Status == false && postVm.Status == true)// kích hoạt
                    {
                        dbPost.PublicBy = User.Identity.GetUserId();
                        dbPost.PublicDate = DateTime.Now;
                        hanhDong = 7;
                    }
                    else if (dbPost.Status == true && postVm.Status == true)// không thay đổi kích hoạt
                    {
                        dbPost.PublicBy = postVm.PublicBy;
                        dbPost.PublicDate = postVm.PublicDate;
                    }
                    else// hủy kích hoạt
                    {
                        dbPost.PublicBy = null;
                        dbPost.PublicDate = null;
                        hanhDong = 8;
                    }
                    dbPost.UpdatePost(postVm);
                    dbPost.UpdatedDate = DateTime.Now;
                    dbPost.UpdatedBy = User.Identity.GetUserId();
                 

                    //_postService.Update(dbPost);
                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý tin tức >> Tin tức",
                        HanhDong = hanhDong,
                        NoiDung = postVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "POSTLIST")]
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
                        ChucNang = "Quản lý tin tức >> Tin tức",
                        HanhDong = 2,
                        NoiDung = _postRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _postRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("exportexcel")]
        [HttpPost]
        [Permission(Action = "Create", Function = "POSTLIST")]
        public HttpResponseMessage ExportExcelCongViec(HttpRequestMessage request, List<PortalPostViewModel> listPortalPost)
        {
            return CreateHttpResponse(request, () =>
            {
                const string folderReport = "/ReportFolder";
                var filePath = HttpContext.Current.Server.MapPath(folderReport);
                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }
                // Template File
                var templateDocument = HttpContext.Current.Server.MapPath("~/Templates/tintuc.xlsx");
                var documentName = $"tintuc-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                            foreach (var chiTiet in listPortalPost)
                            {

                                sheet.Cells[rowIndex, 1].Value = indexBang;
                                sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                                sheet.Cells[rowIndex, 3].Value = chiTiet.ViewCount;
                                sheet.Cells[rowIndex, 4].Value = chiTiet.CreatedDate.ToString();
                                sheet.Cells[rowIndex, 5].Value = _postCategoryRepository.GetSingleById(chiTiet.CategoryId).Name;
                                sheet.Cells[rowIndex, 6].Value = chiTiet.Status == true? "Kích hoạt" : "Chưa kích hoạt";

                                rowIndex++;
                                indexBang++;
                            }

                            rowIndex = rowIndex - 1;
                            //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                            using (ExcelRange rng = sheet.Cells["A4:F" + rowIndex])
                            {
                                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                rng.Style.WrapText = true;
                                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;

                            }

                            package.SaveAs(new FileInfo(fullPath));
                        }
                        return request.CreateResponse(HttpStatusCode.OK, folderReport + "/" + documentName);
                    }
                }
                catch (Exception ex)
                { 
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, ex.ToString());
                }
            });
            
        }

    }
    public class CheckWord
    {
        public string TenTinTuc { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
