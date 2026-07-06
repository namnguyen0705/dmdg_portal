using System.Linq;
using System.Web.Http;
using WebAPI.Infrastructure.Core;
using System.Configuration;
using Data.Infrastructure;
using Data.Repositories;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Net.Http;
using Dapper;
using System.Data;
using System.Net;
using WebAPI.Models.Api;
using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace WebAPI.Controllers
{
    [Authorize]
    [RoutePrefix("api/database")]
    public class DatabaseController : ApiControllerBase
    {
        private readonly IAppUserRepository _appUserRepository;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public DatabaseController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IAppUserRepository appUserRepository) : base(unitOfWork, errorRepository)
        {
            _appUserRepository = appUserRepository;
        }

        [Route("history/getpaging")]
        [HttpGet]
        public async Task<HttpResponseMessage> SystemHistory_Getpaging(HttpRequestMessage request, string keyword, string chucnang, int pageIndex, int pageSize, string tuNgay, string denNgay, int? hanhDong = null)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var dicUser = _appUserRepository.GetAll().Select(x => new
                {
                    ID = x.Id.ToUpper(),
                    UserName = x.UserName
                }).ToDictionary(x => x.ID, x => x.UserName);
                var paramaters = new DynamicParameters();
                if (chucnang != null)
                    paramaters.Add($"@chucnang", chucnang);
                if (keyword != null)
                    paramaters.Add($"@keyword", keyword);
                if (tuNgay != null)
                    paramaters.Add($"@tungay", tuNgay);
                if (denNgay != null)
                    paramaters.Add($"@denngay", denNgay);
                paramaters.Add($"@pageIndex", pageIndex);
                paramaters.Add($"@pageSize", pageSize);
                paramaters.Add($"@hanhdong", hanhDong);

                try
                {
                    var result = await conn.QueryAsync<SystemHistoryViewModel>("HeThong_SystemHistory_GetPagging", paramaters, null, null,
                    CommandType.StoredProcedure);
                    foreach (var item in result)
                    {
                        if(item.NguoiThucHien != "" && dicUser.ContainsKey(item.NguoiThucHien.ToUpper()))
                        {
                            item.UserName = dicUser[item.NguoiThucHien.ToUpper()];
                        }
                    }
                    var pageResult = new PaginationSet<SystemHistoryViewModel>()
                    {
                        Items = result.ToList(),
                        TotalRows = result.FirstOrDefault()?.TotalRow ?? 0
                    };
                    return request.CreateResponse(HttpStatusCode.OK, pageResult);
                }
                catch(Exception e)
                {
                    return request.CreateResponse(HttpStatusCode.OK, e,ToString());
                }
            }
        }

        [Route("exportexcel")]
        [HttpGet]
        public async Task<HttpResponseMessage> ExportExcel(HttpRequestMessage request, string keyword, string chucnang, int pageIndex, int pageSize, string tuNgay, string denNgay, int? hanhDong = null)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var dicUser = _appUserRepository.GetAll().Select(x => new
                {
                    ID = x.Id.ToUpper(),
                    UserName = x.UserName
                }).ToDictionary(x => x.ID, x => x.UserName);
                var paramaters = new DynamicParameters();
                if (chucnang != null)
                    paramaters.Add($"@chucnang", chucnang);
                if (keyword != null)
                    paramaters.Add($"@keyword", keyword);
                if (tuNgay != null)
                    paramaters.Add($"@tungay", tuNgay);
                if (denNgay != null)
                    paramaters.Add($"@denngay", denNgay);
                paramaters.Add($"@pageIndex", pageIndex);
                paramaters.Add($"@pageSize", pageSize);
                paramaters.Add($"@hanhdong", hanhDong);

                var result = await conn.QueryAsync<SystemHistoryViewModel>("HeThong_SystemHistory_NoPagging", paramaters, null, null,
                CommandType.StoredProcedure);
                foreach (var item in result)
                {
                    if (item.NguoiThucHien != "" && dicUser.ContainsKey(item.NguoiThucHien.ToUpper()))
                    {
                        item.UserName = dicUser[item.NguoiThucHien.ToUpper()];
                    }
                }

                result.ToList();
                const string folderReport = "/ReportFolder";
                var filePath = HttpContext.Current.Request.MapPath(folderReport);
                if(!Directory.Exists(filePath)) 
                {
                    Directory.CreateDirectory(filePath);
                }

                var templateDocument = HttpContext.Current.Server.MapPath("~/Templates/nhatkyhethong.xlsx");
                var documentName = $"nhatkyhethong-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
                var fullPath = Path.Combine(filePath, documentName);

                var hanhdongs = new Dictionary<int, string>();
                hanhdongs.Add(0, "Thêm");
                hanhdongs.Add(1, "Sửa");
                hanhdongs.Add(2, "Xóa");
                hanhdongs.Add(3, "Import");
                hanhdongs.Add(4, "Xuất bản");
                hanhdongs.Add(5, "Cập nhật HP");
                hanhdongs.Add(6, "Không xuất bản");

                try
                {
                    using(FileStream templateDocumentStream = File.OpenRead(templateDocument))
                    {
                        using(ExcelPackage package = new ExcelPackage(templateDocumentStream))
                        {
                            ExcelWorksheet sheet = package.Workbook.Worksheets["Sheet1"];

                            int rowIndex = 4;
                            int count = 1;

                            foreach (var item in result)
                            {
                                sheet.Cells[rowIndex, 1].Value = count;
                                sheet.Cells[rowIndex, 2].Value = item.ChucNang;
                                sheet.Cells[rowIndex, 3].Value = hanhdongs[item.HanhDong];
                                sheet.Cells[rowIndex, 4].Value = item.NoiDung;
                                sheet.Cells[rowIndex, 5].Value = Convert.ToDateTime(item.NgayThucHien).ToString("MM/dd/yyyy HH:mm:ss");
                                sheet.Cells[rowIndex, 6].Value = item.UserName;

                                rowIndex++;
                                count++;
                            }

                            rowIndex = rowIndex - 1;
                            using (ExcelRange rng = sheet.Cells["A4:F" + rowIndex])
                            {
                                rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                                rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                                rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                                rng.Style.WrapText = true;
                            }
                            package.SaveAs(new FileInfo(fullPath));
                        }
                        return Request.CreateResponse(HttpStatusCode.OK, folderReport + "/" + documentName);
                    }
                }
                catch(Exception e)
                {
                    return request.CreateErrorResponse(HttpStatusCode.BadRequest, "Lỗi xuất excel!");
                }
            }
        }

        [Route("history/gettaptin")]
        [HttpGet]
        public async Task<HttpResponseMessage> SystemHistory_GetTapTin(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var paramaters = new DynamicParameters();
                var result = await conn.QueryAsync<string>("HeThong_FileNhatKys", null, null, null, CommandType.StoredProcedure);
                var data = result.ToList().Where(x => x != null && x != "");
                return request.CreateResponse(HttpStatusCode.OK, data);
            }
        }
    }
}


