using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Api;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/comment")]
    [Authorize]
    public class PortalCommentController : ApiControllerBase
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private ITuNhayCamRepository _tuNhayCamRepository;
        public PortalCommentController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ICommentRepository commentRepository, ITuNhayCamRepository tuNhayCamRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _commentRepository = commentRepository;
            _tuNhayCamRepository = tuNhayCamRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "COMMENT")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int? status = null, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _commentRepository.GetFilter();
                if (status != null)
                {
                    query = query.Where(x => x.Status == Convert.ToBoolean(status));
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.FullName).Contains(filter) || (x.Content != null && StringHelper.ConvertToUnString(x.Content).Contains(filter)));
                }

                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

//                var modelVm = Mapper.Map<IEnumerable<PortalComment>, IEnumerable<PortalCommentViewModel>>(model);
                var modelVm = model.Select(item => new PortalCommentViewModel()
                {
                    Id = item.Id,
                    IdPost = item.IdPost,
                    Email = item.Email,
                    FullName = item.FullName,
                    Content = item.Content,
                    CreatedDate = item.CreatedDate,
                    NamePost = item.Post?.Name,
                    Status = item.Status,
                    isViPham = item.isViPham
                });
                var modelVmFilter = modelFilter.Select(item => new PortalCommentViewModel()
                {
                    Id = item.Id,
                    IdPost = item.IdPost,
                    Email = item.Email,
                    FullName = item.FullName,
                    Content = item.Content,
                    CreatedDate = item.CreatedDate,
                    NamePost = item.Post?.Name,
                    Status = item.Status,
                    isViPham = item.isViPham
                });
                PaginationSet<PortalCommentViewModel> pagedSet = new PaginationSet<PortalCommentViewModel>()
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

        [Route("exportexcelcomment")]
        [HttpPost]
        public string ExportExcelComment(IEnumerable<PortalCommentViewModel> modelComment)
        {          
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/quanlybinhluan.xlsx");
            var documentName = $"quanlybinhluan-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in modelComment)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.FullName;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.CreatedDate.ToString();
                            sheet.Cells[rowIndex, 5].Value = chiTiet.NamePost;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.Content;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.Status == true ? "Kích hoạt" : "Khóa"; 

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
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

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "COMMENT")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _commentRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalComment, PortalCommentViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "COMMENT")]
        public HttpResponseMessage Update(HttpRequestMessage request, List<PortalCommentStatusViewModel> listComments)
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
                    foreach (var item in listComments)
                    {
                        var comment = _commentRepository.GetSingleById(item.Id);
                        comment.Status = item.Status;

                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý bình luận >> Kích hoạt",
                            HanhDong = 1,
                            NoiDung = comment.FullName,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        comment.UpdatedBy = User.Identity.GetUserId();
                        comment.UpdatedDate = DateTime.Now;
                    }
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<LinkWeb, LinkWebViewModel>(dbLinkWeb);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("updatecomment")]
        [HttpPut]
        public HttpResponseMessage UpdateComment(HttpRequestMessage request, PortalCommentViewModel portalCommentViewModel)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }else
                {
                    var comment = _commentRepository.GetSingleById(portalCommentViewModel.Id);
                    comment.Content = portalCommentViewModel.Content;
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "Ok");
                }
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "COMMENT")]
        public HttpResponseMessage DeleteMulti(HttpRequestMessage request, string listId)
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
                    var listSystemLog = new JavaScriptSerializer().Deserialize<List<int>>(listId);
                    foreach (var item in listSystemLog)
                    {
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý bình luận >> Kích hoạt",
                            HanhDong = 2,
                            NoiDung = _commentRepository.GetSingleById(item).FullName,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });
                        _commentRepository.Delete(item);
                    }

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.OK, listSystemLog.Count);
                }

                return response;
            });
        }

        [Route("checktunhaycam")]
        [HttpGet]
        public HttpResponseMessage CheckTuNhayCam(HttpRequestMessage request, int? status = null, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var lstTu = _tuNhayCamRepository.GetAll().ToList();
                var result = new List<CheckWord>();
                var model = _commentRepository.GetFilter().ToList();
                if (status != null)
                {
                    model = model.Where(x => x.Status == Convert.ToBoolean(status)).ToList();
                }
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.FullName).Contains(filter) || (x.Content != null && StringHelper.ConvertToUnString(x.Content).Contains(filter))).ToList();
                }
                foreach (var item in model)
                {
                    var content = HttpUtility.HtmlDecode(item.Content).ToString().ToLower();
                    var contentWord = lstTu.Where(x => content.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinContent = string.Join("; ", contentWord.ToArray());

                    var checks = new CheckWord();
                    checks.TenTinTuc = item.Post?.Name;
                    checks.Content = joinContent;


                    if (joinContent.Length > 0)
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
        public class CheckWord
        {
            public string TenTinTuc { get; set; }
            public string Content { get; set; }
            public string Description { get; set; }
            public string Name { get; set; }
        }
    }
}
