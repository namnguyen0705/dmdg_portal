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

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/receivenew")]
    [Authorize]
    public class PortalReceiveNewController : ApiControllerBase
    {
        private readonly IReceiveNewRepository _receiveNewRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PortalReceiveNewController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IReceiveNewRepository receiveNewRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _receiveNewRepository = receiveNewRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, int? type = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _receiveNewRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalReceiveNew>, IEnumerable<PortalReceiveNewViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "RECEIVENEW")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _receiveNewRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.FullName).Contains(filter));
                }
                if(kichhoat != null)
                {
                    query = query.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }
                totalRow = query.Count();
                var model = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                var modelFilter = query.Take(totalRow);

                var modelVm = Mapper.Map<IEnumerable<PortalReceiveNew>, IEnumerable<PortalReceiveNewViewModel>>(model);
                var modelVmFilter = Mapper.Map<IEnumerable<PortalReceiveNew>, IEnumerable<PortalReceiveNewViewModel>>(modelFilter);

                PaginationSet<PortalReceiveNewViewModel> pagedSet = new PaginationSet<PortalReceiveNewViewModel>()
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
        [Permission(Action = "Read", Function = "RECEIVENEW")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _receiveNewRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalReceiveNew, PortalReceiveNewViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "RECEIVENEW")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalReceiveNewViewModel receiveNewVm)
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
                    var result = _receiveNewRepository.GetMulti(x => x.Email == receiveNewVm.Email);
                    if (result.Any())
                    {
                        return request.CreateResponse(HttpStatusCode.Created, "OK");
                    }
                    var newReceiveNew = new PortalReceiveNew();
                    newReceiveNew.UpdateReceiveNew(receiveNewVm);
                    newReceiveNew.CreatedDate = DateTime.Now;
                    newReceiveNew.Status = true;
                    //                    newReceiveNew.CreatedBy = User.Identity.GetUserId();
                    _receiveNewRepository.Add(newReceiveNew);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<ReceiveNew, ReceiveNewViewModel>(newReceiveNew);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "RECEIVENEW")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalReceiveNewViewModel receiveNewVm)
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
                    var dbReceiveNew = _receiveNewRepository.GetSingleById(receiveNewVm.Id);
                    dbReceiveNew.UpdateReceiveNew(receiveNewVm);
                    dbReceiveNew.UpdatedDate = DateTime.Now;
                    dbReceiveNew.UpdatedBy = User.Identity.GetUserId();
                    _receiveNewRepository.Update(dbReceiveNew);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<ReceiveNew, ReceiveNewViewModel>(dbReceiveNew);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "RECEIVENEW")]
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
                        ChucNang = "Quản lý thông tin Web >> Đăng ký nhận tin",
                        HanhDong = 2,
                        NoiDung = _receiveNewRepository.GetSingleById(id).FullName,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _receiveNewRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }
               
        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcelCongViec(List<PortalReceiveNewViewModel> listReceiveNew)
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
                        foreach (var chiTiet in listReceiveNew)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.FullName;
                            sheet.Cells[rowIndex, 3].Value = chiTiet.Email;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.CreatedDate.ToString();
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





