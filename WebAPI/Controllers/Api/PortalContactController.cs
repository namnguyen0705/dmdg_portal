using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Providers;
using System.Web;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Microsoft.AspNet.Identity;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/contact")]
    [Authorize]
    public class PortalContactController : ApiControllerBase
    {
        private readonly IContactRepository _ContactRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PortalContactController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IContactRepository ContactRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _ContactRepository = ContactRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = _ContactRepository.GetAll();

                var modelVm = Mapper.Map<IEnumerable<PortalContact>, IEnumerable<PortalContactViewModel>>(model);

                response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getbyview")]
        [HttpGet]
        public HttpResponseMessage GetByView(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;

                var model = _ContactRepository.GetAll().Where(x=>x.isView == false);

                var modelVm = Mapper.Map<IEnumerable<PortalContact>, IEnumerable<PortalContactViewModel>>(model);

                response = request.CreateResponse(HttpStatusCode.OK, modelVm);

                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CONTACT")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null, string idreply = "")
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _ContactRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                if (idreply != null && idreply != "")
                {
                    query = query.Where(x => x.UserId == idreply).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Name).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                var modelVm = Mapper.Map<IEnumerable<PortalContact>, IEnumerable<PortalContactViewModel>>(model);
                var modelVmFilter = Mapper.Map<IEnumerable<PortalContact>, IEnumerable<PortalContactViewModel>>(modelFilter);

                PaginationSet<PortalContactViewModel> pagedSet = new PaginationSet<PortalContactViewModel>()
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

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalContactViewModel vm)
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
                    var data = _ContactRepository.GetSingleById(vm.Id);
                    data.UserId = User.Identity.GetUserId();
                    data.UserName = User.Identity.GetUserName();
                    data.Content = vm.Content;
                    data.ReplyDate = DateTime.Now;
                    _ContactRepository.Update(data);
                    _unitOfWork.Commit();

                    SendMail.Sendmail(vm.Email, "Cổng thông tin Cục kinh tế - Bộ xây dựng", vm.Content);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }


        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CONTACT")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _ContactRepository.GetSingleById(id);
                model.isView = true;
                _ContactRepository.SaveChange();
                _unitOfWork.Commit();
                var modelVm = Mapper.Map<PortalContact, PortalContactViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }
        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CONTACT")]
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
                    _ContactRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcelCongViec(List<PortalContactViewModel> listContact)
        {            
            const string folderReport = "/ReportFolder";
            //var filePath = HttpContext.Server.MapPath(folderReport);
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/lienhe.xlsx");
            var documentName = $"lienhe-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listContact)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Phone;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.Message;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CreatedDate.ToString();
                            sheet.Cells[rowIndex, 7].Value = chiTiet.Status;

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
                    var data = _ContactRepository.GetSingleById(vm.Id);
                    data.UserId = vm.UserId;
                    data.UserName = vm.UserName;
                    _ContactRepository.Update(data);
                    _unitOfWork.Commit();
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }
    }
}
