using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Web;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;
using System.Globalization;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/receiveemail")]
    [Authorize]
    public class PortalReceiveEmailController : ApiControllerBase
    {
        private readonly IReceiveEmailRepository _receiveEmailRepository;
        private readonly IReceiveNewRepository _receiveNewRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalReceiveEmailController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IReceiveEmailRepository receiveEmailRepository,
            IReceiveNewRepository receiveNewRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _receiveEmailRepository = receiveEmailRepository;
            _receiveNewRepository = receiveNewRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _receiveEmailRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalReceiveEmail>, IEnumerable<PortalReceiveEmailViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _receiveEmailRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Subject).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                var modelVm = Mapper.Map<IEnumerable<PortalReceiveEmail>, IEnumerable<PortalReceiveEmailListViewModel>>(model);
                var modelVmFilter = Mapper.Map<IEnumerable<PortalReceiveEmail>, IEnumerable<PortalReceiveEmailListViewModel>>(modelFilter);

                PaginationSet<PortalReceiveEmailListViewModel> pagedSet = new PaginationSet<PortalReceiveEmailListViewModel>()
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
        [Permission(Action = "Read", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _receiveEmailRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalReceiveEmail, PortalReceiveEmailViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalReceiveEmailViewModel receiveEmailVm)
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
                    var newReceiveEmail = new PortalReceiveEmail();
                    newReceiveEmail.Subject = receiveEmailVm.Subject;
                    newReceiveEmail.Body = receiveEmailVm.Body;
                    if (receiveEmailVm.SentDate != null)
                    {
                        newReceiveEmail.SentDate = DateTime.ParseExact(receiveEmailVm.SentDate, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    newReceiveEmail.CreatedDate = DateTime.Now;
                    newReceiveEmail.Status = true;
                    //                    newReceiveEmail.CreatedBy = User.Identity.GetUserId();
                    _receiveEmailRepository.Add(newReceiveEmail);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<ReceiveEmail, ReceiveEmailViewModel>(newReceiveEmail);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalReceiveEmailViewModel receiveEmailVm)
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
                    var dbReceiveEmail = _receiveEmailRepository.GetSingleById(receiveEmailVm.Id);
                    dbReceiveEmail.Subject = receiveEmailVm.Subject;
                    dbReceiveEmail.Body = receiveEmailVm.Body;
                    if (receiveEmailVm.SentDate != null)
                    {
                        dbReceiveEmail.SentDate = DateTime.ParseExact(receiveEmailVm.SentDate, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    dbReceiveEmail.UpdatedDate = DateTime.Now;
                    dbReceiveEmail.UpdatedBy = User.Identity.GetUserId();
                    _receiveEmailRepository.Update(dbReceiveEmail);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<ReceiveEmail, ReceiveEmailViewModel>(dbReceiveEmail);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }


        [Route("sentmail")]
        [HttpGet]
        [Permission(Action = "Update", Function = "RECEIVEEMAIL")]
        public HttpResponseMessage SentMail(HttpRequestMessage request, int id)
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
                    var lstReceives = _receiveNewRepository.GetMulti(x => x.Status);

                    var dbReceiveEmail = _receiveEmailRepository.GetSingleById(id);
                    dbReceiveEmail.SentDate = DateTime.Now;
                    foreach (var item in lstReceives)
                    {
                        SendMail.Sendmail(item.Email, dbReceiveEmail.Subject, dbReceiveEmail.Body);
                    }
                    _receiveEmailRepository.Update(dbReceiveEmail);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }


        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "RECEIVEEMAIL")]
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
                        ChucNang = "Quản lý thông tin Web >> Email Đăng ký nhận tin",
                        HanhDong = 2,
                        NoiDung = _receiveEmailRepository.GetSingleById(id).Subject,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _receiveEmailRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
               
        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcelCongViec(List<PortalReceiveEmailViewModel> listReceiveEmail)
        {
            var folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/dangkynhantin.xlsx");
            var documentName = $"dangkynhantin-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listReceiveEmail)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Subject;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Body;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.SentDate.ToString();
                            sheet.Cells[rowIndex, 5].Value = chiTiet.Status == true ? "Kích hoạt" : "Khóa";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:E" + rowIndex])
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





