using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using AutoMapper;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Infrastructure.Core;
using WebAPI.Models.Systems;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [Authorize]
    [RoutePrefix("api/activity")]
    public class SystemLogController : ApiControllerBase
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly ISystemLogRepository _systemLogRepository;
        private readonly IUnitOfWork _unitOfWork;
        public SystemLogController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ISystemLogRepository systemLogRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _systemLogRepository = systemLogRepository;
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ACTIVITY")]
        public async Task<HttpResponseMessage> GetAll(HttpRequestMessage request, int page, int pageSize, string filter = null, string tungay = null, string denngay = null)
        {
            //return CreateHttpResponse(request, () =>
            //{
                try
                {
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        var paramaters = new DynamicParameters();
                        paramaters.Add("@Filter", filter);
                        paramaters.Add("@pageIndex", page);
                        paramaters.Add("@pageSize", pageSize);
                        paramaters.Add($"@TuNgay", (tungay.Trim() != "null") ? tungay.Trim() : null);
                        paramaters.Add($"@DenNgay", (denngay.Trim() != "null") ? denngay.Trim() : null);

                        var result = await conn.QueryAsync<SystemLogViewModel>("SystemLogs_GetPaging", paramaters, null, 1800, CommandType.StoredProcedure);


                        //    if (tungay == "null")
                        //{
                        //    tungay = null;
                        //}
                        //if (denngay == "null")
                        //{
                        //    denngay = null;
                        //}
                        //int totalRow = 0;

                        //var model = _systemLogRepository.GetMulti(x => x.Url.Contains("cuckinhtexd.gov.vn"));

                        //if (!string.IsNullOrEmpty(filter))
                        //{
                        //    model = model.Where(x => x.Url.Contains(filter) || x.IdAddress.Contains(filter) || x.CreatedDate.ToString("HH:mm dd/MM/yyyy").Contains(filter));
                        //}
                        //if (tungay != null && denngay != null)
                        //{
                        //    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        //    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        //    if(tuNgay == denNgay)
                        //    {
                        //        model = model.Where(x => x.CreatedDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).Contains(tungay)).ToList();
                        //    } 
                        //    else
                        //    {
                        //        model = model.Where(x => x.CreatedDate >= tuNgay && x.CreatedDate <= denNgay).ToList();
                        //    }
                        //}
                        //if (tungay != null && denngay == null)
                        //{
                        //    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        //    model = model.Where(x => x.CreatedDate >= tuNgay).ToList();
                        //}
                        //if (tungay == null && denngay != null)
                        //{
                        //    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        //    model = model.Where(x => x.CreatedDate <= denNgay).ToList();
                        //}
                        //totalRow = model.Count();
                        //var query = model.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
                        //var responseData = Mapper.Map<IEnumerable<SystemLog>, IEnumerable<SystemLogViewModel>>(query);
                        var paginationSet = new
                        {
                            Items = result.ToList(),
                            PageIndex = page,
                            TotalRows = result.FirstOrDefault()?.TotalRow ?? 0,
                            PageSize = pageSize
                            //FilterItems = responseDataFilter
                        };
                        var response = request.CreateResponse(HttpStatusCode.OK, paginationSet);
                        return response;
                    }
                }
                catch (Exception e)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, e.Message);
                }
            //});
        }

        [Route("getlistpagingpdf")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ACTIVITY")]
        public HttpResponseMessage GetAllPdf(HttpRequestMessage request, int page, int pageSize, string filter = null, string tungay = null, string denngay = null)
        {
            return CreateHttpResponse(request, () =>
            {
                if (tungay == "null")
                {
                    tungay = null;
                }
                if (denngay == "null")
                {
                    denngay = null;
                }
                int totalRow = 0;

                var model = _systemLogRepository.GetAll();
                model = model.Where(x => x.Url.Contains("cuckinhtexd.gov.vn"));

                if (!string.IsNullOrEmpty(filter))
                {
                    model = model.Where(x => x.Url.Contains(filter) || x.IdAddress.Contains(filter) || x.CreatedDate.ToString("HH:mm dd/MM/yyyy").Contains(filter));
                }
                if (tungay != null && denngay != null)
                {
                    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    if (tuNgay == denNgay)
                    {
                        model = model.Where(x => x.CreatedDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).Contains(tungay)).ToList();
                    }
                    else
                    {
                        model = model.Where(x => x.CreatedDate >= tuNgay && x.CreatedDate <= denNgay).ToList();
                    }
                }
                if (tungay != null && denngay == null)
                {
                    DateTime tuNgay = DateTime.ParseExact(tungay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    model = model.Where(x => x.CreatedDate >= tuNgay).ToList();
                }
                if (tungay == null && denngay != null)
                {
                    DateTime denNgay = DateTime.ParseExact(denngay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    model = model.Where(x => x.CreatedDate <= denNgay).ToList();
                }
                totalRow = model.Count();
                var queryFilter = model.OrderByDescending(x => x.Id).Take(totalRow);
                var responseDataFilter = Mapper.Map<IEnumerable<SystemLog>, IEnumerable<SystemLogViewModel>>(queryFilter);
                var paginationSet = new PaginationSet<SystemLogViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    FilterItems = responseDataFilter
                };
                var response = request.CreateResponse(HttpStatusCode.OK, paginationSet);
                return response;
            });
        }

        [Route("getluottruycap")]
        [HttpGet]
        [Permission(Action = "Read", Function = "ACTIVITY")]
        public HttpResponseMessage GetAllLuotTruyCap(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var thangTruoc = DateTime.Now.AddMonths(-1);
                var obj = new
                {
                    ThangTruoc = _systemLogRepository.LuongTruyCap(new DateTime(thangTruoc.Year, thangTruoc.Month, 1),
                        new DateTime(thangTruoc.Year, thangTruoc.Month,
                            (new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1).Day))),
                    ThangHienTai =
                        _systemLogRepository.LuongTruyCap(new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                            DateTime.Today.AddDays(1)),
                    TuanHienTai = _systemLogRepository.LuongTruyCap(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek), DateTime.Today.AddDays(1)),
                    NgayHomNay = _systemLogRepository.LuongTruyCap(DateTime.Today, DateTime.Today.AddDays(1))
                };
                var response = request.CreateResponse(HttpStatusCode.OK, obj);
                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "ACTIVITY")]
        public HttpResponseMessage Delete(HttpRequestMessage request, int id)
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
                    var systemLog = _systemLogRepository.Delete(id);
                    _unitOfWork.Commit();

                    var responseData = Mapper.Map<SystemLog, SystemLogViewModel>(systemLog);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("deletemulti")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "ACTIVITY")]
        public HttpResponseMessage DeleteMulti(HttpRequestMessage request, string checkedCustomers)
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
                    var listSystemLog = new JavaScriptSerializer().Deserialize<List<int>>(checkedCustomers);
                    foreach (var item in listSystemLog)
                    {
                        _systemLogRepository.Delete(item);
                    }

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.OK, listSystemLog.Count);
                }

                return response;
            });
        }

        [Route("exportexcelactivity")]
        [HttpPost]
        public string ExportExcelActivity(IEnumerable<SystemLogViewModel> modelActivity)
        {

            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/nhatkytruycap.xlsx");
            var documentName = $"nhatkytruycap-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        var lstIp = modelActivity.Select(x => x.IdAddress).ToList().Distinct();
                        var actionData = lstIp.GroupJoin(modelActivity.ToList(),
                            a => a,
                            b => b.IdAddress, (a, b) => new
                            {
                                a,
                                data = b.Where(x=>x.IdAddress == a).Select(y=> new { 
                                    y.IdAddress,
                                    y.CreatedDate,
                                    y.Url
                                }).ToList()
                            }).ToList();
                        foreach (var chiTiet in actionData.OrderBy(x=>x.a))
                        {
                            int demso = 0;
                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.a;

                            foreach(var item in chiTiet.data)
                            {
                                sheet.Cells[rowIndex, 3].Value = item.CreatedDate.ToString();
                                sheet.Cells[rowIndex, 4].Value = item.Url;
                                demso++;
                                rowIndex++;
                            }

                            indexBang++;

                            if (demso > 0)
                            {
                                sheet.Cells[rowIndex - demso , 1, rowIndex - 1, 1].Merge = true;
                                sheet.Cells[rowIndex - demso , 2, rowIndex - 1, 2].Merge = true;
                            }
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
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

    }
}
