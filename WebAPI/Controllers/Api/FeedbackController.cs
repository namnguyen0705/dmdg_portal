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
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/feedback")]
    [Authorize]
    public class FeedbackController : ApiControllerBase
    {
        private readonly IFeedbackRepository _feedbackRepository;
        private readonly IUnitOfWork _unitOfWork;
        public FeedbackController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IFeedbackRepository feedbackRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _feedbackRepository = feedbackRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = _feedbackRepository.GetAll();

                var modelVm = Mapper.Map<IEnumerable<PortalFeedback>, IEnumerable<PortalFeedbackViewModel>>(model);

                response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "FEEDBACK")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null, string idreply = "")
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _feedbackRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                if(idreply != null && idreply != "")
                {
                    query = query.Where(x => x.UserId == idreply).ToList();
                }

                totalRow = query.Count();
                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                var modelVm = Mapper.Map<IEnumerable<PortalFeedback>, IEnumerable<PortalFeedbackViewModel>>(model);
                var modelVmFilter = Mapper.Map<IEnumerable<PortalFeedback>, IEnumerable<PortalFeedbackViewModel>>(modelFilter);

                PaginationSet<PortalFeedbackViewModel> pagedSet = new PaginationSet<PortalFeedbackViewModel>()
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
        [Permission(Action = "Read", Function = "FEEDBACK")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _feedbackRepository.GetSingleById(id);
                model.isView = true;
                _feedbackRepository.SaveChange();
                _unitOfWork.Commit();
                var modelVm = Mapper.Map<PortalFeedback, PortalFeedbackViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "FEEDBACK")]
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
                        ChucNang = "Quản lý thông tin Web >> Ý kiến đóng góp",
                        HanhDong = 2,
                        NoiDung = _feedbackRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });
                    _feedbackRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcelCongViec(List<PortalFeedbackViewModel> listFeedBack)
        {
            var nameDongGop = new Dictionary<int, string>();
            nameDongGop.Add(0, "Định mức");
            nameDongGop.Add(1, "Đơn giá");
            nameDongGop.Add(2, "Giá vật liệu");
            nameDongGop.Add(3, "Giá nhân công");
            nameDongGop.Add(4, "Giá ca máy và thiết bị thi công");
            nameDongGop.Add(5, "Chỉ số giá");
            nameDongGop.Add(6, "Suất vốn đầu tư");            

            const string folderReport = "/ReportFolder";
            //var filePath = HttpContext.Server.MapPath(folderReport);
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/ykiendonggop.xlsx");
            var documentName = $"ykiendonggop-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                            Dictionary<int, string>.KeyCollection keyColl = nameDongGop.Keys;
                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Subject;
                            sheet.Cells[rowIndex, 5].Value = nameDongGop.FirstOrDefault(x => x.Key == chiTiet.MucDongGop).Value;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CreatedDate.ToString();
                            sheet.Cells[rowIndex, 7].Value = chiTiet.Status == true? "Kích hoạt" : "Khóa";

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

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalFeedbackViewModel vm)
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
                    var data = _feedbackRepository.GetSingleById(vm.Id);
                    data.UserId = User.Identity.GetUserId();
                    data.UserName = User.Identity.GetUserName();
                    data.Content = vm.Content;
                    data.ReplyDate = DateTime.Now;
                    _feedbackRepository.Update(data);
                    _unitOfWork.Commit();

                    SendMail.Sendmail(vm.Email, "Cổng thông tin Cục kinh tế - Bộ xây dựng", vm.Content);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }
        
        [Route("updatereply")]
        [HttpPut]
        public HttpResponseMessage UpdateReply(HttpRequestMessage request, PortalFeedbackViewModel vm)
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
                    var data = _feedbackRepository.GetSingleById(vm.Id);
                    data.UserId = vm.UserId;
                    data.UserName = vm.UserName;
                    _feedbackRepository.Update(data);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

    }
   
}
