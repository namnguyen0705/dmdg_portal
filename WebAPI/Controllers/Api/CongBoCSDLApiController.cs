using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using AutoMapper;
using Common;
using Dapper;
using Data;
using Data.Abstract;
using Data.Enum;
using Data.Infrastructure;
using Data.Models;
using Data.Models.BangGia;
using Data.Repositories;
using Data.Repositories.DeXuatDanhMucTrangThai;
using Data.Repositories.DeXuatDinhMuc;
using Microsoft.AspNet.Identity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using WebAPI.Common.DeXuatDinhMuc;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Api.DeXuatDinhMuc;
using WebAPI.Providers;
using WSClient;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/CongBoCSDLApi")]
    [Authorize]
    public class CongBoCSDLApiController : ApiControllerBase
    {
        private readonly IPortal_DinhMucRepository _dinhMucRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortal_LoaiDinhMucRepository _LoaiDinhMucRepository;
        private readonly IPortal_DanhMucTrangThaiRepository _DanhMucTrangThaiRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortal_DanhMucHieuLucRepository _portal_DanhMucHieuLucRepository;
        private readonly IPortal_FileDeXuatRepository _portal_FileDeXuatRepository;
        private readonly IVanBanThayTheDinhMucRepository _vanBanThayTheDinhMucRepository;
        private readonly IVanBanThayTheDonGiaRepository _vanBanThayTheDonGiaRepository;
        private readonly string[] arrIgnore;
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;
        public CongBoCSDLApiController(IUnitOfWork unitOfWork, IErrorRepository errorRepository,
            IPortal_DinhMucRepository dinhMucRepository, IPortal_LoaiDinhMucRepository LoaiDinhMucRepository, IPortal_DanhMucTrangThaiRepository DanhMucTrangThaiRepository, ICoQuanBanHanhRepository coQuanBanHanhRepository, IPortal_DanhMucHieuLucRepository portal_DanhMucHieuLucRepository, IPortal_FileDeXuatRepository portal_FileDeXuatRepository,
             IVanBanThayTheDinhMucRepository vanBanThayTheDinhMucRepository, IVanBanThayTheDonGiaRepository vanBanThayTheDonGiaRepository) : base(unitOfWork, errorRepository)
        {
            _dinhMucRepository = dinhMucRepository;
            _unitOfWork = unitOfWork;
            _LoaiDinhMucRepository = LoaiDinhMucRepository;
            _DanhMucTrangThaiRepository = DanhMucTrangThaiRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portal_DanhMucHieuLucRepository = portal_DanhMucHieuLucRepository;
            _portal_FileDeXuatRepository = portal_FileDeXuatRepository;
            _vanBanThayTheDinhMucRepository = vanBanThayTheDinhMucRepository;
            _vanBanThayTheDonGiaRepository = vanBanThayTheDonGiaRepository;
            arrIgnore = CongViecDinhMucHelper.arrIgnore;
        }


        [Route("UploadFile/{id}")]
        [HttpPost]
        public HttpResponseMessage UploadFile(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                //try
                //{
                string pathfile = "";
                var httpRequest = HttpContext.Current.Request;
                //List<Portal_FileDeXuat> pathfile = new List<Portal_FileDeXuat>();
                if (httpRequest.Files.Count > 0)
                {
                    var docfiles = new List<string>();
                    foreach (string file in httpRequest.Files)
                    {
                        var postedFile = httpRequest.Files[file];
                        var fname = postedFile.FileName.Replace('+', '-');
                        pathfile = "/UploadedFiles/Van-ban/" + $"{fname}";
                        var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/Van-ban/" + $"{fname}");
                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                        }
                        postedFile.SaveAs(filePath);
                    }
                }
                var data = new
                {
                    success = true,
                    filepath = pathfile
                };
                response = request.CreateResponse(HttpStatusCode.Created, data);
                //}
                //catch (Exception ex)
                //{
                //    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                //}

                return response;
            });
        }

        [Route("DeleteFile")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDMXD")]
        public HttpResponseMessage DeleteFile(HttpRequestMessage request, int iddelete, int tabletype)
        {
            Dictionary<int, string[]> tablenametype = new Dictionary<int, string[]>();
            tablenametype[1] = new string[] { "dbo.dm_DinhMuc", "IDDinhMuc" };
            tablenametype[2] = new string[] { "dbo.dg_DonGia", "IDDonGia" };
            tablenametype[3] = new string[] { "dbo.bg_BangGia", "IDBangGia" };
            tablenametype[4] = new string[] { "cpqlda_DinhMuc", "IDDinhMuc" };
            tablenametype[5] = new string[] { "dbo.hd_CongTrinh", "IDCongTrinh" };
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        string select = "SELECT TapTin FROM " + tablenametype[tabletype][0] + " WHERE " + tablenametype[tabletype][1] + " = " + iddelete;
                        string taptin = conn.Query<string>(select).FirstOrDefault();
                        string filename = taptin.Split('/').LastOrDefault().Trim();
                        string sql = "UPDATE " + tablenametype[tabletype][0] + " SET TapTin = '' WHERE " + tablenametype[tabletype][1] + " = " + iddelete;
                        result = conn.Execute(sql);
                        if (result == -1)
                        {
                            throw new Exception();
                        }
                        else
                        {
                            try
                            {
                                var filePath = HttpContext.Current.Server.MapPath("~/UploadedFiles/Van-ban/" + $"{filename}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                            }
                            catch (Exception ex)
                            {
                                string update = "UPDATE " + tablenametype[tabletype][0] + " SET TapTin = N'" + taptin + "' WHERE " + tablenametype[tabletype][1] + " = " + iddelete;
                                conn.Execute(update);
                                throw new Exception();
                            }
                        }
                        conn.Close();
                    }
                    return request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        // file tập tin định mức
        [Route("GetTapTinTheoDinhMuc")]
        [HttpGet]
        public HttpResponseMessage GetTapTinTheoDinhMuc(HttpRequestMessage request, int idDM)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Dm_DinhMucTapTin> lst = new List<Dm_DinhMucTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC [dm_DinhMucTapTins_GetByIdDM] @IDDinhMuc =" + idDM + "";
                    lst = conn.Query<Dm_DinhMucTapTin>(sql).ToList();
                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, lst);
                return response;
            });
        }
        [Route("DeleteTapTinDinhMuc")]
        [HttpDelete]
        public async Task<HttpResponseMessage> DeleteTapTinDinhMuc(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                Dm_DinhMucTapTin item = new Dm_DinhMucTapTin();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string getItem = "EXEC [dm_DinhMucTapTins_GetById] @Id =" + id + "";
                    item = conn.Query<Dm_DinhMucTapTin>(getItem).FirstOrDefault();

                    var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    string delItem = "EXEC [dm_DinhMucTapTins_Delete] @Id =" + id + "";
                    conn.Execute(delItem);

                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, id);
                return response;
            });

        }
        //----------------------------
        [Route("GetNhomDinhMuc")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBDMXD")]
        public HttpResponseMessage GetNhomDinhMuc(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Dm_dmNhomDinhMuc> dm_DmNhomDinhMucs = new List<Dm_dmNhomDinhMuc>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "SELECT IDNhomDinhMuc,Ma,Ten FROM dbo.dm_dmNhomDinhMuc ";
                    dm_DmNhomDinhMucs = conn.Query<Dm_dmNhomDinhMuc>(sql).ToList();
                    conn.Close();
                }
                var data = new
                {
                    Items = dm_DmNhomDinhMucs
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("getlistpagingdinhmuc")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBDMXD")]
        public HttpResponseMessage GetListPagingDinhMuc(HttpRequestMessage request, int page = 1, int pageSize = 10, string filter = ""
            , int idLoaiDinhMuc = 0, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            filter = filter == null ? "" : filter;
            return CreateHttpResponse(request, () =>
            {
                List<Dm_DinhMucCongBoCSDL> listDinhMucs = new List<Dm_DinhMucCongBoCSDL>();
                List<Dm_DinhMucCongBoCSDL> listDinhMucsFilter = new List<Dm_DinhMucCongBoCSDL>();
                List<Dm_DinhMucTapTin> lstTapTin = new List<Dm_DinhMucTapTin>();

                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    string sTrangThaiCongBo = trangthaicongbo == null ? "N''" : trangthaicongbo.ToString();

                    string sql = "EXEC [CongBo_DinhMuc_select] @currPage = " + page + ", @recodperpage = " + pageSize + ", @TenDinhMuc = N'" + filter + "',@LoaiDinhMuc = " + idLoaiDinhMuc
                    + ",@TrangThai=" + sTrangThaiCongBo
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucs = conn.Query<Dm_DinhMucCongBoCSDL>(sql).ToList();
                    string sqlFilter = "EXEC [CongBo_DinhMuc_Filter_NoPaging_select] @currPage = " + page + ", @TenDinhMuc = N'" + filter + "',@LoaiDinhMuc = " + idLoaiDinhMuc
                    + ",@TrangThai=" + sTrangThaiCongBo
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucsFilter = conn.Query<Dm_DinhMucCongBoCSDL>(sqlFilter).ToList();

                    string sIDs = String.Join(",", listDinhMucs.Select(x => x.IDDinhMuc).ToList());
                    string taptins = "EXEC [Dm_DinhMucTapTins_GetByListIdDM] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Dm_DinhMucTapTin>(taptins).ToList();


                    conn.Close();
                }
                var data = new
                {
                    Items = listDinhMucs,
                    TotalItems = listDinhMucs.Count > 0 ? listDinhMucs.First().Totalrow : 0,
                    ItemsFilter = listDinhMucsFilter,
                    TapTins = lstTapTin.GroupBy(x => x.IDDinhMuc).Select(x => new
                    {
                        IDDinhMuc = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IDDinhMuc, x => x.TapTins),
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;

            });
        }

        [HttpGet]
        [Route("getvbthaythe")]
        public async Task<HttpResponseMessage> GetVbThayThe(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var allListDinhMucs = await conn.QueryAsync<Dm_DinhMucCongBoCSDL>("CongBo_DinhMucThayThe_select", null, null, 1800, CommandType.StoredProcedure);

                var response = request.CreateResponse(HttpStatusCode.OK, allListDinhMucs);
                return response;
            }
        }

        [Route("exportexceldinhmuc")]
        [HttpPost]
        public string ExportExcelDinhMuc(List<Dm_DinhMucCongBoCSDL> listDinhMucCongBo)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/dinhmuccongbo.xlsx");
            var documentName = $"dinhmuccongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDinhMucCongBo)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoHieu;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.LoaiDinhMuc;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.TinhThanh;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 10].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 12].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 13].Value = chiTiet.IsPublic ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:M" + rowIndex])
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

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDMXD")]
        public HttpResponseMessage Delete(HttpRequestMessage request, int iddelete)
        {
            //dynamic data = JObject.Parse(model.ToString());
            //int iddelete = data.id;
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC CongBo_DinhMuc_delete @IDDinhMuc = " + iddelete + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                    result = conn.Execute(sql);
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                return response;
            });
        }

        [Route("deletes")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDMXD")]
        public HttpResponseMessage Deletes(HttpRequestMessage request, string ids)
        {
            //dynamic data = JObject.Parse(model.ToString());
            //int iddelete = data.id;
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        _vanBanThayTheDinhMucRepository.DeleteMulti(x => x.IdDinhMuc == id || x.IdThayThe == id);
                        _unitOfWork.Commit();

                        string sql = "EXEC CongBo_DinhMuc_delete @IDDinhMuc = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                    }
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ids);
                }
                return response;
            });
        }

        [Route("UpdateDinhMuc")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBDMXD")]
        public async Task<HttpResponseMessage> UpdateDinhMuc(HttpRequestMessage request)
        {
            //return CreateHttpResponse(request, () =>
            //{
            var httpRequest = HttpContext.Current.Request;
            Dm_DinhMucCongBoCSDL model = JsonConvert.DeserializeObject<Dm_DinhMucCongBoCSDL>(httpRequest["model"]);

            HttpResponseMessage response = null;
            try
            {
                string ngaybanhanh = "";
                DateTime ngaybanhanhdate = model.NgayBanHanh.GetValueOrDefault();
                if (ngaybanhanhdate != null)
                {
                    ngaybanhanh = ngaybanhanhdate.ToString("MM/dd/yyyy");
                }
                string ngayhieuluc = "";
                DateTime ngayhieulucdate = model.NgayHieuLuc.GetValueOrDefault();
                if (ngayhieulucdate != null)
                {
                    ngayhieuluc = ngayhieulucdate.ToString("MM/dd/yyyy");
                }
                int ispublic = model.IsPublic ? 1 : 0;
                string nhom = "";
                if (model.IDNhomDinhMuc != null)
                {
                    nhom = ",IDNhomDinhMuc =" + model.IDNhomDinhMuc;
                }
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IdDinhMuc", model.IDDinhMuc);
                    var dataEdit = (await conn.QueryAsync<Dm_DinhMucViewModel>("dm_DinhMuc_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    string publicUpdate = "";
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        publicUpdate = ",PublicBy = N'" + User.Identity.GetUserId() + "', PublicDate = '" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                    }
                    if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        publicUpdate = ",PublicBy = '', PublicDate = null";
                    }

                    string hieuLucNew = model.HieuLucNew != null ? model.HieuLucNew.ToString() : "NULL";
                    string update = @"UPDATE dbo.dm_DinhMuc SET SoHieu= N'" + model.SoHieu + "'" +
                                                               ",NgayBanHanh='" + ngaybanhanh + "'" +
                                                               nhom +
                                                               ",Ten = N'" + model.Ten + "'" +
                                                               ",NgayHieuLuc = '" + ngayhieuluc + "'" +
                                                               ",TapTin = '" + model.TapTin + "'" +
                                                               ",IDTinh = " + model.IDTinh +
                                                               ",IsPublic = " + ispublic +
                                                               ",MoTa = N'" + model.MoTa + "'" +
                                                               ",TrichYeu = N'" + model.TrichYeu + "'" +
                                                               ",NguoiKy = N'" + model.NguoiKy + "'" +
                                                               ",HieuLuc = N'" + model.HieuLuc + "'" +
                                                               ",TenTapTin = N'" + model.TenTapTin + "'" +
                                                               ",DungLuongTapTin = " + model.DungLuongTapTin +
                                                               ",IdDonViBanHanh = " + model.IdDonViBanHanh +
                                                               ",HieuLucNew = " + hieuLucNew +
                                                               (publicUpdate != "" ? publicUpdate : "") +
                                                               //",IdThayTheDinhMuc = " + model.IdThayTheDinhMuc +
                                                               " WHERE IDDinhMuc = " + model.IDDinhMuc + "";



                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.dm_DinhMucTapTins(IDDinhMuc,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     model.IDDinhMuc + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }

                    result = conn.Execute(update);


                    var parHis = new DynamicParameters();
                    parHis.Add("@IDDinhMuc", model.IDDinhMuc);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_DinhMuc", parHis, null, null, CommandType.StoredProcedure);
                    conn.Close();
                }
                if (result == -1)
                {
                    throw new Exception();
                }
                response = request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            //});
        }

        [Route("CongBoDinhMuc")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBDMXD")]
        public HttpResponseMessage CongBoDinhMuc(HttpRequestMessage request, object model)
        {
            dynamic data = JObject.Parse(model.ToString());
            int idpublic = data.id;
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        string sql = "EXEC CongBo_DinhMuc_public @IDDinhMuc = " + idpublic + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        [Route("CongBoDinhMucs")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBDMXD")]
        public HttpResponseMessage CongBoDinhMucs(HttpRequestMessage request, List<int> ids)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        foreach (int id in ids)
                        {
                            string sql = "EXEC CongBo_DinhMuc_public @IDDinhMuc = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                            result = conn.Execute(sql);
                        }
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }
        // Đơn giá
        // file tập tin định mức
        [Route("GetTapTinTheoDonGia")]
        [HttpGet]
        public HttpResponseMessage GetTapTinTheoDonGia(HttpRequestMessage request, int idDG)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Dg_DonGiaTapTin> lst = new List<Dg_DonGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC [dg_DonGiaTapTins_GetByIdDG] @IDDonGia =" + idDG + "";
                    lst = conn.Query<Dg_DonGiaTapTin>(sql).ToList();
                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, lst);
                return response;
            });
        }
        [Route("DeleteTapTinDonGia")]
        [HttpDelete]
        public async Task<HttpResponseMessage> DeleteTapTinDonGia(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                Dg_DonGiaTapTin item = new Dg_DonGiaTapTin();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string getItem = "EXEC [dg_DonGiaTapTins_GetById] @Id =" + id + "";
                    item = conn.Query<Dg_DonGiaTapTin>(getItem).FirstOrDefault();

                    var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    string delItem = "EXEC [dg_DonGiaTapTins_Delete] @Id =" + id + "";
                    conn.Execute(delItem);

                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, id);
                return response;
            });

        }
        [Route("GetCoquanbanhanh")]
        [HttpGet]
        public HttpResponseMessage GetCoquanbanhanh(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Dc_dmTinh> dmTinhs = new List<Dc_dmTinh>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "SELECT IDTinh,Ma,Ten FROM dbo.dc_dmTinh where IsVung IS NULL and IsActive = 1 order by Ten asc";
                    dmTinhs = conn.Query<Dc_dmTinh>(sql).ToList();
                    conn.Close();
                }
                var data = new
                {
                    Items = dmTinhs
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }
        [Route("GetDonvibanhanh")]
        [HttpGet]
        public HttpResponseMessage GetDonvibanhanh(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                List<DonViBanHanhViewModel> dmDonVi = new List<DonViBanHanhViewModel>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC DonViBanHanhApp_GetAll";
                    dmDonVi = conn.Query<DonViBanHanhViewModel>(sql).ToList();
                    conn.Close();
                }
                var data = new
                {
                    Items = dmDonVi
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [HttpGet]
        [Route("getvbthaythedongia")]
        public async Task<HttpResponseMessage> GetVbThayTheDonGia(HttpRequestMessage request)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var allListDinhMucs = await conn.QueryAsync<Dg_DonGiaCongBoCSDL>("CongBo_DonGiaThayThe_select", null, null, 1800, CommandType.StoredProcedure);

                var response = request.CreateResponse(HttpStatusCode.OK, allListDinhMucs);
                return response;
            }
        }

        [Route("getlistpagingdongia")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBDG")]
        public HttpResponseMessage GetListPagingDonGia(HttpRequestMessage request, int page = 1, int pageSize = 10, string filter = "", int idtinh = 0, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            filter = filter == null ? "" : filter;
            return CreateHttpResponse(request, () =>
            {
                List<Dg_DonGiaCongBoCSDL> listDinhMucs = new List<Dg_DonGiaCongBoCSDL>();
                List<Dg_DonGiaCongBoCSDL> listDinhMucsFilter = new List<Dg_DonGiaCongBoCSDL>();
                List<Dg_DonGiaTapTin> lstTapTin = new List<Dg_DonGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sTrangThai = trangthaicongbo == null ? "N''" : trangthaicongbo.ToString();
                    string sql = "EXEC CongBo_DonGia_select @currPage = " + page + ", @recodperpage = " + pageSize + ",@Ten=N'" + filter + "', @idtinh=" + idtinh + ",@TrangThai=" + sTrangThai
                     + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucs = conn.Query<Dg_DonGiaCongBoCSDL>(sql).ToList();
                    string sqlFilter = "EXEC CongBo_DonGia_Filter_NoPaging_select @currPage = " + page + ",@Ten=N'" + filter + "', @idtinh=" + idtinh + ",@TrangThai=" + sTrangThai
                     + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucsFilter = conn.Query<Dg_DonGiaCongBoCSDL>(sqlFilter).ToList();

                    string sIDs = String.Join(",", listDinhMucs.Select(x => x.IDDonGia).ToList());
                    string taptins = "EXEC [Dg_DonGiaTapTins_GetByListIdDG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Dg_DonGiaTapTin>(taptins).ToList();

                    conn.Close();
                }
                var data = new
                {
                    Items = listDinhMucs,
                    TotalItems = listDinhMucs.Count > 0 ? listDinhMucs.First().Totalrow : 0,
                    ItemsFilter = listDinhMucsFilter,
                    TapTins = lstTapTin.GroupBy(x => x.IDDonGia).Select(x => new
                    {
                        IDDonGia = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IDDonGia, x => x.TapTins)
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("exportexceldongia")]
        [HttpPost]
        public string ExportExcelDonGia(List<Dg_DonGiaCongBoCSDL> listDonGiaCongBo)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/dongiacongbo.xlsx");
            var documentName = $"dongiacongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDonGiaCongBo)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoQuyetDinh;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.Coquanbanhanh;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 8].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 9].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 10].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 11].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 12].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:L" + rowIndex])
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

        [Route("DeleteDonGia")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDG")]
        public HttpResponseMessage DeleteDonGia(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC CongBo_DonGia_delete @IDDonGia = " + iddelete + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                    result = conn.Execute(sql);
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                return response;
            });
        }

        [Route("DeleteDonGias")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBDG")]
        public HttpResponseMessage DeleteDonGias(HttpRequestMessage request, string ids)
        {
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        _vanBanThayTheDonGiaRepository.DeleteMulti(x => x.IdDonGia == id || x.IdThayThe == id);
                        _unitOfWork.Commit();

                        string sql = "EXEC CongBo_DonGia_delete @IDDonGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                    }
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ids);
                }
                return response;
            });
        }

        [Route("UpdateDonGia")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBDG")]
        public async Task<HttpResponseMessage> UpdateDonGia(HttpRequestMessage request)
        {
            //return CreateHttpResponse(request, () =>
            //{
            var httpRequest = HttpContext.Current.Request;
            Dg_DonGiaCongBoCSDL model = JsonConvert.DeserializeObject<Dg_DonGiaCongBoCSDL>(httpRequest["model"]);

            HttpResponseMessage response = null;
            try
            {
                string nbh = model.NgayBanHanh != null ? "CONVERT(DATE, '" + Convert.ToDateTime(model.NgayBanHanh).ToString("dd/MM/yyyy") + "', 103)" : "NULL";
                string nhl = model.NgayHieuLuc != null ? "CONVERT(DATE, '" + Convert.ToDateTime(model.NgayHieuLuc).ToString("dd/MM/yyyy") + "', 103)" : "NULL";
                int ispublic = model.IsPublic == true ? 1 : 0;
                int ishieuluc = model.HieuLuc == true ? 1 : 0;

                string hieuLucNew = model.HieuLucNew != null ? model.HieuLucNew.ToString() : "NULL";

                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }


                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IdDonGia", model.IDDonGia);
                    var dataEdit = (await conn.QueryAsync<Dg_DonGiaViewModel>("dg_DonGia_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    string publicUpdate = "";
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        publicUpdate = ",PublicBy = N'" + User.Identity.GetUserId() + "', PublicDate = '" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                    }
                    if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        publicUpdate = ",PublicBy = '', PublicDate = null";
                    }

                    string update = @"UPDATE dbo.dg_DonGia SET Ten = N'" + model.Ten + "'" +
                                                                ",IDTinh = " + model.IDTinh +
                                                                ",SoQuyetDinh = N'" + model.SoQuyetDinh + "'" +
                                                                ",TapTin = '" + model.TapTin + "'" +
                                                                ",NgayBanHanh = " + nbh +
                                                                ",NgayHieuLuc = " + nhl +
                                                                ",IsPublic = " + ispublic +
                                                                ",MoTa = N'" + model.MoTa + "'" +
                                                                ",TrichYeu = N'" + model.TrichYeu + "'" +
                                                                ",NguoiKy = N'" + model.NguoiKy + "'" +
                                                                ",HieuLuc = N'" + ishieuluc + "'" +
                                                                ",TenTapTin = N'" + model.TenTapTin + "'" +
                                                                ",DungLuongTapTin = '" + model.DungLuongTapTin + "'" +
                                                                ",IdDonViBanHanh = '" + model.IdDonViBanHanh + "'" +
                                                                ",HieuLucNew = " + hieuLucNew +
                                                                 (publicUpdate != "" ? publicUpdate : "") +
                                                                //",IdThayTheDonGia = " + model.IDThayTheDonGia +
                                                                " WHERE IDDonGia = " + model.IDDonGia + "";

                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.dg_DonGiaTapTins(IDDonGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     model.IDDonGia + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }
                    result = conn.Execute(update);

                    var parHis = new DynamicParameters();
                    parHis.Add("@IDDonGia", model.IDDonGia);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_DonGia", parHis, null, null, CommandType.StoredProcedure);

                    conn.Close();
                }
                if (result == -1)
                {
                    throw new Exception();
                }
                response = request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            //});
        }

        [Route("CongBoDonGia")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBDG")]
        public HttpResponseMessage CongBoDonGia(HttpRequestMessage request, Object model)
        {
            dynamic data = JObject.Parse(model.ToString());
            int idpublic = data.id;
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        string sql = "EXEC [CongBo_DonGia_public] @IDDonGia = " + idpublic + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        [Route("CongBoDonGias")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBDG")]
        public HttpResponseMessage CongBoDonGias(HttpRequestMessage request, List<int> ids)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        foreach (int id in ids)
                        {
                            string sql = "EXEC [CongBo_DonGia_public] @IDDonGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                            result = conn.Execute(sql);
                        }
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }
        // file tập tin bảng giá
        [Route("GetTapTinTheoBangGia")]
        [HttpGet]
        public HttpResponseMessage GetTapTinTheoBangGia(HttpRequestMessage request, int idBG)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Bg_BangGiaTapTin> lst = new List<Bg_BangGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC [bg_BangGiaTapTins_GetByIdBG] @IdBangGia =" + idBG + "";
                    lst = conn.Query<Bg_BangGiaTapTin>(sql).ToList();
                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, lst);
                return response;
            });
        }
        [Route("DeleteTapTinBangGia")]
        [HttpDelete]
        public async Task<HttpResponseMessage> DeleteTapTinBangGia(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                Bg_BangGiaTapTin item = new Bg_BangGiaTapTin();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string getItem = "EXEC [bg_BangGiaTapTins_GetById] @Id =" + id + "";
                    item = conn.Query<Bg_BangGiaTapTin>(getItem).FirstOrDefault();

                    var filePath = HttpContext.Current.Server.MapPath("~/" + item.TapTin);
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    string delItem = "EXEC [bg_BangGiaTapTins_Delete] @Id =" + id + "";
                    conn.Execute(delItem);

                    conn.Close();
                }
                var response = request.CreateResponse(HttpStatusCode.OK, id);
                return response;
            });

        }
        // giá vật liệu
        [Route("GetLoaiBangGia")]
        [HttpGet]
        //[Permission(Action = "Read", Function = "DXDM")]
        public HttpResponseMessage GetLoaiBangGia(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                List<Bg_DmLoaiBangGia> bg_DmLoaiBangGias = new List<Bg_DmLoaiBangGia>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "SELECT IDLoaiBangGia,Ma,Ten FROM dbo.bg_dmLoaiBangGia ";
                    bg_DmLoaiBangGias = conn.Query<Bg_DmLoaiBangGia>(sql).ToList();
                    conn.Close();
                }
                var data = new
                {
                    Items = bg_DmLoaiBangGias
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("getlistpaginggiavatlieu")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBGVL")]
        public HttpResponseMessage GetListPagingGiaVatLieu(HttpRequestMessage request, int page = 1, int pageSize = 10, string filter = "", int idloaibanggia = 0, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, int? tinh = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            filter = filter == null ? "" : filter;
            return CreateHttpResponse(request, () =>
            {
                List<CongBo_BangGiaVL> listDinhMucs = new List<CongBo_BangGiaVL>();
                List<CongBo_BangGiaVL> listDinhMucsFilter = new List<CongBo_BangGiaVL>();
                List<Bg_BangGiaTapTin> lstTapTin = new List<Bg_BangGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sTrangThai = trangthaicongbo == null ? "N''" : trangthaicongbo.ToString();
                    string sql = "EXEC [CongBo_GiaVatLieu_select] @currPage =" + page + ",@recodperpage = " + pageSize + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucs = conn.Query<CongBo_BangGiaVL>(sql).ToList();
                    string sqlFilter = "EXEC [CongBo_GiaVatLieu_Filter_NoPaging] @currPage =" + page + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucsFilter = conn.Query<CongBo_BangGiaVL>(sqlFilter).ToList();

                    string sIDs = String.Join(",", listDinhMucs.Select(x => x.IDBangGia).ToList());
                    string taptins = "EXEC [bg_BangGiaTapTins_GetByListIdBG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Bg_BangGiaTapTin>(taptins).ToList();

                    conn.Close();
                }
                var data = new
                {
                    Items = listDinhMucs,
                    TotalItems = listDinhMucs.Count > 0 ? listDinhMucs.First().Totalrow : 0,
                    ItemsFilter = listDinhMucsFilter,
                    TapTins = lstTapTin.GroupBy(x => x.IdBangGia).Select(x => new
                    {
                        IdBangGia = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IdBangGia, x => x.TapTins)
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("exportexcelgiavatlieu")]
        [HttpPost]
        public string ExportExcelGiaVatLieu(List<CongBo_BangGiaVL> listGiaVatLieu)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giavatlieucongbo.xlsx");
            var documentName = $"giavatlieucongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listGiaVatLieu)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoQD;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TinhThanh;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.LoaiBangGia;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 10].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 12].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 13].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:M" + rowIndex])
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

        [Route("DeleteGiaVatLieu")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGVL")]
        public HttpResponseMessage DeleteGiaVatLieu(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC dbo.CongBo_GiaVatLieu_delete @IDBangGia = " + iddelete + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                    result = conn.Execute(sql);
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                return response;
            });
        }

        [Route("UpdateGiaVatLieu")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBGVL")]
        public async Task<HttpResponseMessage> UpdateGiaVatLieu(HttpRequestMessage request)
        {
            //return CreateHttpResponse(request, () =>
            //{
            var httpRequest = HttpContext.Current.Request;
            CongBo_BangGiaVL model = JsonConvert.DeserializeObject<CongBo_BangGiaVL>(httpRequest["model"]);

            HttpResponseMessage response = null;
            try
            {
                string ngaybanhanh = "";
                DateTime ngaybanhanhdate = model.NgayBanHanh.GetValueOrDefault();
                if (ngaybanhanhdate != null)
                {
                    ngaybanhanh = ngaybanhanhdate.ToString("MM/dd/yyyy");
                }

                string ngayhieuluc = "";
                DateTime ngayhieulucdate = model.NgayHieuLuc.GetValueOrDefault();
                if (ngayhieulucdate != null)
                {
                    ngayhieuluc = ngayhieulucdate.ToString("MM/dd/yyyy");
                }

                int ispublic = model.IsPublic == true ? 1 : 0;
                string hieuLucNew = model.HieuLucNew != null ? model.HieuLucNew.ToString() : "NULL";


                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IdBangGia", model.IDBangGia);
                    var dataEdit = (await conn.QueryAsync<CongBo_BangGiaVL>("bg_BangGia_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    string publicUpdate = "";
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        publicUpdate = ",PublicBy = N'" + User.Identity.GetUserId() + "', PublicDate = '" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                    }
                    if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        publicUpdate = ",PublicBy = '', PublicDate = null";
                    }


                    string update = @"UPDATE dbo.bg_BangGia SET Ten = N'" + model.Ten + "'" +
                                                                ",SoQD = N'" + model.SoQD + "'" +
                                                                ",TapTin = '" + model.TapTin + "'" +
                                                                ",IDLoaiBangGia = " + model.IDLoaiBangGia +
                                                                ",IDTinh = " + model.IDTinh +
                                                                ",NgayBanHanh = '" + ngaybanhanh + "'" +
                                                                ",NgayHieuLuc = '" + ngayhieuluc + "'" +
                                                                ",IsPublic = " + ispublic +
                                                                ",MoTa = N'" + model.MoTa + "'" +
                                                                ",TrichYeu = N'" + model.TrichYeu + "'" +
                                                                ",NguoiKy = N'" + model.NguoiKy + "'" +
                                                                ",ConHieuLuc = N'" + model.ConHieuLuc + "'" +
                                                                ",TenTapTin = N'" + model.TenTapTin + "'" +
                                                                ",DungLuongTapTin = '" + model.DungLuongTapTin + "'" +
                                                                ",IdDonViBanHanh = '" + model.IdDonViBanHanh + "'" +
                                                                ",HieuLucNew = " + hieuLucNew +
                                                                 (publicUpdate != "" ? publicUpdate : "") +
                                                                " WHERE IDBangGia = " + model.IDBangGia + "";



                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.bg_BangGiaTapTins(IdBangGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     model.IDBangGia + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }

                    result = conn.Execute(update);


                    var parHis = new DynamicParameters();
                    parHis.Add("@IDBangGia", model.IDBangGia);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    parHis.Add("@TenLoai", "Giá vật liệu");
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_BangGia", parHis, null, null, CommandType.StoredProcedure);

                    conn.Close();
                }
                if (result == -1)
                {
                    throw new Exception();
                }
                response = request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            //});
        }

        [Route("CongBoGiaVatLieu")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBGVL")]
        public HttpResponseMessage CongBoGiaVatLieu(HttpRequestMessage request, Object model)
        {
            dynamic data = JObject.Parse(model.ToString());
            int idpublic = data.id;
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        string sql = "EXEC [CongBo_GiaVatLieu_public] @IDBangGia = " + idpublic + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        [Route("DeleteGiaVatLieus")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGVL")]
        public HttpResponseMessage DeleteGiaVatLieus(HttpRequestMessage request, string ids)
        {
            //dynamic data = JObject.Parse(model.ToString());
            //int iddelete = data.id;
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        string sql = "EXEC dbo.CongBo_GiaVatLieu_delete @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                    }
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ids);
                }
                return response;
            });
        }

        [Route("CongBoGiaVatLieus")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBGVL")]
        public HttpResponseMessage CongBoGiaVatLieus(HttpRequestMessage request, List<int> ids)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        foreach (int id in ids)
                        {
                            string sql = "EXEC [CongBo_GiaVatLieu_public] @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                            result = conn.Execute(sql);
                        }
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }
        // Giá nhân công

        [Route("getlistpaginggianhancong")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBGNC")]
        public HttpResponseMessage GetListPagingGiaNhanCong(HttpRequestMessage request, int page = 1, int pageSize = 10, string filter = "", int idloaibanggia = 0, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, int? tinh = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            filter = filter == null ? "" : filter;
            return CreateHttpResponse(request, () =>
            {
                List<CongBo_BangGiaVL> listDinhMucs = new List<CongBo_BangGiaVL>();
                List<CongBo_BangGiaVL> listDinhMucsFilter = new List<CongBo_BangGiaVL>();
                List<Bg_BangGiaTapTin> lstTapTin = new List<Bg_BangGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sTrangThai = trangthaicongbo == null ? "N''" : trangthaicongbo.ToString();
                    string sql = "EXEC [CongBo_GiaNhanCong_select] @currPage =" + page + ",@recodperpage = " + pageSize + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucs = conn.Query<CongBo_BangGiaVL>(sql).ToList();
                    string sqlFilter = "EXEC [CongBo_GiaNhanCong_Filter_NoPaging] @currPage =" + page + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucsFilter = conn.Query<CongBo_BangGiaVL>(sqlFilter).ToList();

                    string sIDs = String.Join(",", listDinhMucs.Select(x => x.IDBangGia).ToList());
                    string taptins = "EXEC [bg_BangGiaTapTins_GetByListIdBG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Bg_BangGiaTapTin>(taptins).ToList();

                    conn.Close();
                }
                var data = new
                {
                    Items = listDinhMucs,
                    TotalItems = listDinhMucs.Count > 0 ? listDinhMucs.First().Totalrow : 0,
                    ItemsFilter = listDinhMucsFilter,
                    TapTins = lstTapTin.GroupBy(x => x.IdBangGia).Select(x => new
                    {
                        IdBangGia = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IdBangGia, x => x.TapTins)
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("exportexcelgianhancong")]
        [HttpPost]
        public string ExportExcelGiaNhanCong(List<CongBo_BangGiaVL> listGiaNhanCong)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/gianhancongcongbo.xlsx");
            var documentName = $"gianhancongcongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listGiaNhanCong)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoQD;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TinhThanh;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.LoaiBangGia;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 10].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 12].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 13].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:M" + rowIndex])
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


        [Route("DeleteGiaNhanCong")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGNC")]
        public HttpResponseMessage DeleteGiaNhanCong(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC dbo.CongBo_GiaNhanCong_delete @IDBangGia = " + iddelete + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                    result = conn.Execute(sql);
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                return response;
            });
        }

        [Route("UpdateGiaNhanCong")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBGNC")]
        public async Task<HttpResponseMessage> UpdateGiaNhanCong(HttpRequestMessage request)
        {
            //return CreateHttpResponse(request, () =>
            //{
            var httpRequest = HttpContext.Current.Request;
            CongBo_BangGiaVL model = JsonConvert.DeserializeObject<CongBo_BangGiaVL>(httpRequest["model"]);

            HttpResponseMessage response = null;
            try
            {
                string ngaybanhanh = "";
                DateTime ngaybanhanhdate = model.NgayBanHanh.GetValueOrDefault();
                if (ngaybanhanhdate != null)
                {
                    ngaybanhanh = ngaybanhanhdate.ToString("MM/dd/yyyy");
                }
                string ngayhieuluc = "";
                DateTime ngayhieulucdate = model.NgayHieuLuc.GetValueOrDefault();
                if (ngayhieulucdate != null)
                {
                    ngayhieuluc = ngayhieulucdate.ToString("MM/dd/yyyy");
                }

                int ispublic = model.IsPublic == true ? 1 : 0;
                string hieuLucNew = model.HieuLucNew != null ? model.HieuLucNew.ToString() : "NULL";

                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IdBangGia", model.IDBangGia);
                    var dataEdit = (await conn.QueryAsync<CongBo_BangGiaVL>("bg_BangGia_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    string publicUpdate = "";
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        publicUpdate = ",PublicBy = N'" + User.Identity.GetUserId() + "', PublicDate = '" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                    }
                    if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        publicUpdate = ",PublicBy = '', PublicDate = null";
                    }

                    string update = @"UPDATE dbo.bg_BangGia SET Ten = N'" + model.Ten + "'" +
                                                            ",SoQD = N'" + model.SoQD + "'" +
                                                            ",TapTin = '" + model.TapTin + "'" +
                                                            ",IDLoaiBangGia = " + model.IDLoaiBangGia +
                                                            ",IDTinh = " + model.IDTinh +
                                                            ",NgayBanHanh = '" + ngaybanhanh + "'" +
                                                            ",NgayHieuLuc = '" + ngayhieuluc + "'" +
                                                            ",IsPublic = " + ispublic +
                                                            ",MoTa = N'" + model.MoTa + "'" +
                                                            ",TrichYeu = N'" + model.TrichYeu + "'" +
                                                            ",NguoiKy = N'" + model.NguoiKy + "'" +
                                                            ",ConHieuLuc = N'" + model.ConHieuLuc + "'" +
                                                            ",TenTapTin = N'" + model.TenTapTin + "'" +
                                                            ",DungLuongTapTin = " + model.DungLuongTapTin +
                                                            ",IdDonViBanHanh = '" + model.IdDonViBanHanh + "'" +
                                                            ",HieuLucNew = " + hieuLucNew +
                                                             (publicUpdate != "" ? publicUpdate : "") +
                                                            " WHERE IDBangGia = " + model.IDBangGia + "";

                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.bg_BangGiaTapTins(IdBangGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     model.IDBangGia + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }

                    result = conn.Execute(update);

                    var parHis = new DynamicParameters();
                    parHis.Add("@IDBangGia", model.IDBangGia);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    parHis.Add("@TenLoai", "Giá nhân công");
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_BangGia", parHis, null, null, CommandType.StoredProcedure);


                    conn.Close();
                }
                if (result == -1)
                {
                    throw new Exception();
                }
                response = request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            //});
        }

        [Route("DeleteGiaNhanCongs")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGNC")]
        public HttpResponseMessage DeleteGiaNhanCongs(HttpRequestMessage request, string ids)
        {
            //dynamic data = JObject.Parse(model.ToString());
            //int iddelete = data.id;
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        string sql = "EXEC dbo.CongBo_GiaNhanCong_delete @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                        result = conn.Execute(sql);
                    }
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ids);
                }
                return response;
            });
        }

        [Route("CongBoGiaNhanCongs")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBGNC")]
        public HttpResponseMessage CongBoGiaNhanCongs(HttpRequestMessage request, List<int> ids)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        foreach (int id in ids)
                        {
                            string sql = "EXEC [CongBo_GiaNhanCong_public] @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                            result = conn.Execute(sql);
                        }
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

        // Giá máy thi công

        [Route("getlistpaginggiamay")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CBGCMTBTC")]
        public HttpResponseMessage GetListPagingGiaMay(HttpRequestMessage request, int page = 1, int pageSize = 10, string filter = "", int idloaibanggia = 0, int? trangthaicongbo = null, int? donvibanhanh = null, int? hieuluc = null, int? tinh = null, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            filter = filter == null ? "" : filter;
            return CreateHttpResponse(request, () =>
            {
                List<CongBo_BangGiaVL> listDinhMucs = new List<CongBo_BangGiaVL>();
                List<CongBo_BangGiaVL> listDinhMucsFilter = new List<CongBo_BangGiaVL>();
                List<Bg_BangGiaTapTin> lstTapTin = new List<Bg_BangGiaTapTin>();
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sTrangThai = trangthaicongbo == null ? "N''" : trangthaicongbo.ToString();
                    string sql = "EXEC [CongBo_GiaMay_select] @currPage =" + page + ",@recodperpage = " + pageSize + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucs = conn.Query<CongBo_BangGiaVL>(sql).ToList();
                    string sqlFilter = "EXEC [CongBo_GiaMay_Filter_NoPaging] @currPage =" + page + ",@TuKhoa=N'" + filter + "',@LoaiBangGia=" + idloaibanggia + ",@TrangThai=" + sTrangThai
                    + ((donvibanhanh != null && donvibanhanh != 0) ? (",@DonViBanHanh=" + donvibanhanh) : "")
                    + ((hieuluc != null && hieuluc != 0) ? (",@HieuLuc=" + hieuluc) : "")
                    + ((tinh != null && tinh != 0) ? (",@Tinh=" + tinh) : "")
                    + ((tuNgay != null && tuNgay.Trim() != "null") ? (",@TuNgay=N'" + tuNgay.Trim() + "'") : "")
                    + ((denNgay != null && denNgay.Trim() != "null") ? (",@DenNgay=N'" + denNgay.Trim() + "'") : "")
                    + ((loaiThoiGian != null) ? (",@LoaiThoiGian=N'" + loaiThoiGian.Trim() + "'") : ",@LoaiThoiGian=N''")
                    + "";
                    listDinhMucsFilter = conn.Query<CongBo_BangGiaVL>(sqlFilter).ToList();

                    string sIDs = String.Join(",", listDinhMucs.Select(x => x.IDBangGia).ToList());
                    string taptins = "EXEC [bg_BangGiaTapTins_GetByListIdBG] @IDs ='" + sIDs + "'";
                    lstTapTin = conn.Query<Bg_BangGiaTapTin>(taptins).ToList();

                    conn.Close();
                }
                var data = new
                {
                    Items = listDinhMucs,
                    TotalItems = listDinhMucs.Count > 0 ? listDinhMucs.First().Totalrow : 0,
                    ItemsFilter = listDinhMucsFilter,
                    TapTins = lstTapTin.GroupBy(x => x.IdBangGia).Select(x => new
                    {
                        IdBangGia = x.Key,
                        TapTins = x.Select(y => new
                        {
                            y.TapTin,
                            y.TenTapTin,
                            y.DungLuongTapTin,
                            y.Id
                        })
                    }).ToDictionary(x => x.IdBangGia, x => x.TapTins)
                };
                var response = request.CreateResponse(HttpStatusCode.OK, data);
                return response;
            });
        }

        [Route("exportexcelgiamay")]
        [HttpPost]
        public string ExportExcelGiaMay(List<CongBo_BangGiaVL> listGiaMay)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/giamaycongbo.xlsx");
            var documentName = $"giamaycongbo-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listGiaMay)
                        {

                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.SoQD;
                            if (chiTiet.NgayBanHanh != null)
                                sheet.Cells[rowIndex, 3].Value = chiTiet.NgayBanHanh;
                            sheet.Cells[rowIndex, 4].Value = chiTiet.Ten;
                            sheet.Cells[rowIndex, 5].Value = chiTiet.TinhThanh;
                            sheet.Cells[rowIndex, 6].Value = chiTiet.LoaiBangGia;
                            sheet.Cells[rowIndex, 7].Value = chiTiet.CompletedName != null ? chiTiet.CompletedName.ToString() : "";
                            if (chiTiet.CompletedDate != null)
                                sheet.Cells[rowIndex, 8].Value = chiTiet.CompletedDate;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.NguoiTao != null ? chiTiet.NguoiTao.ToString() : "";
                            if (chiTiet.CreatedDate != null)
                                sheet.Cells[rowIndex, 10].Value = chiTiet.CreatedDate;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicName != null ? chiTiet.PublicName.ToString() : "";
                            if (chiTiet.PublicDate != null)
                                sheet.Cells[rowIndex, 12].Value = chiTiet.PublicDate;
                            sheet.Cells[rowIndex, 13].Value = chiTiet.IsPublic == true ? "Đã công bố" : "Chưa công bố";

                            rowIndex++;
                            indexBang++;
                        }

                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        using (ExcelRange rng = sheet.Cells["A4:M" + rowIndex])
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

        [Route("DeleteGiaMay")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGCMTBTC")]
        public HttpResponseMessage DeleteGiaMay(HttpRequestMessage request, int iddelete)
        {
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    string sql = "EXEC dbo.CongBo_GiaMay_delete @IDBangGia = " + iddelete + ", @ActionBy = '" + User.Identity.GetUserId() + "'"; ;
                    result = conn.Execute(sql);
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, iddelete);
                }
                return response;
            });
        }

        [Route("UpdateGiaMay")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CBGCMTBTC")]
        public async Task<HttpResponseMessage> UpdateGiaMay(HttpRequestMessage request)
        {
            //return CreateHttpResponse(request, () =>
            //{
            var httpRequest = HttpContext.Current.Request;
            CongBo_BangGiaVL model = JsonConvert.DeserializeObject<CongBo_BangGiaVL>(httpRequest["model"]);

            HttpResponseMessage response = null;
            try
            {
                string ngaybanhanh = "";
                DateTime ngaybanhanhdate = model.NgayBanHanh.GetValueOrDefault();
                if (ngaybanhanhdate != null)
                {
                    ngaybanhanh = ngaybanhanhdate.ToString("MM/dd/yyyy");
                }
                string ngayhieuluc = "";
                DateTime ngayhieulucdate = model.NgayHieuLuc.GetValueOrDefault();
                if (ngayhieulucdate != null)
                {
                    ngayhieuluc = ngayhieulucdate.ToString("MM/dd/yyyy");
                }
                int ispublic = model.IsPublic == true ? 1 : 0;
                string hieuLucNew = model.HieuLucNew != null ? model.HieuLucNew.ToString() : "NULL";


                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var parGetSingle = new DynamicParameters();
                    parGetSingle.Add("@IdBangGia", model.IDBangGia);
                    var dataEdit = (await conn.QueryAsync<CongBo_BangGiaVL>("bg_BangGia_GetById", parGetSingle, null, null,
                        CommandType.StoredProcedure)).FirstOrDefault();

                    string publicUpdate = "";
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        publicUpdate = ",PublicBy = N'" + User.Identity.GetUserId() + "', PublicDate = '" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                    }
                    if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        publicUpdate = ",PublicBy = '', PublicDate = null";
                    }
                    string update = @"UPDATE dbo.bg_BangGia SET Ten = N'" + model.Ten + "'" +
                                                            ",SoQD = N'" + model.SoQD + "'" +
                                                            ",TapTin = '" + model.TapTin + "'" +
                                                            ",IDLoaiBangGia = " + model.IDLoaiBangGia +
                                                            ",IDTinh = " + model.IDTinh +
                                                            ",NgayBanHanh = '" + ngaybanhanh + "'" +
                                                            ",NgayHieuLuc = '" + ngayhieuluc + "'" +
                                                            ",IsPublic = " + ispublic +
                                                            ",MoTa = N'" + model.MoTa + "'" +
                                                            ",TrichYeu = N'" + model.TrichYeu + "'" +
                                                            ",NguoiKy = N'" + model.NguoiKy + "'" +
                                                            ",ConHieuLuc = N'" + model.ConHieuLuc + "'" +
                                                            ",TenTapTin = N'" + model.TenTapTin + "'" +
                                                            ",DungLuongTapTin = N'" + model.DungLuongTapTin + "'" +
                                                            ",IdDonViBanHanh = '" + model.IdDonViBanHanh + "'" +
                                                            ",HieuLucNew = " + hieuLucNew +
                                                             (publicUpdate != "" ? publicUpdate : "") +
                                                            " WHERE IDBangGia = " + model.IDBangGia + "";

                    if (httpRequest.Files.Count > 0)
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/Van-ban/";
                        var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        for (int i = 0; i < httpRequest.Files.Count; i++)
                        {
                            var postedFile = httpRequest.Files[i];
                            var dotIndex = postedFile.FileName.LastIndexOf(".");
                            var exeCheck = postedFile.FileName.Substring(dotIndex + 1);
                            if (exeCheck.Contains("exe") || exeCheck.Contains("bat"))
                            {
                                var data = new
                                {
                                    success = false,
                                    filepath = pathfile
                                };
                            }
                            else
                            {
                                var fname = postedFile.FileName.Replace('+', '-');
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{ timeStamp }" + "_" + $"{fname}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                                string insert = @"INSERT INTO dbo.bg_BangGiaTapTins(IdBangGia,CreatedDate,CreatedBy,Status,[Delete],TapTin,TenTapTin,DungLuongTapTin" +
                                                    ")VALUES(" +
                                                     model.IDBangGia + "," +
                                                     "GETDATE()" + "," +
                                                     "'" + User.Identity.GetUserId() + "'" + "," +
                                                     "1" + "," +
                                                     "0" + "," +
                                                     "N'" + patchUpload + $"{ timeStamp }" + "_" + $"{fname}" + "'" + "," +
                                                     "N'" + fname + "'" + "," +
                                                     postedFile.ContentLength +
                                                    ")";
                                conn.Execute(insert);
                            }
                        }
                    }

                    result = conn.Execute(update);

                    var parHis = new DynamicParameters();
                    parHis.Add("@IDBangGia", model.IDBangGia);
                    parHis.Add("@ActionBy", User.Identity.GetUserId());
                    parHis.Add("@TenLoai", "Giá máy thi công");
                    if (dataEdit.IsPublic == false && ispublic == 1)
                    {
                        parHis.Add("@Loai", "4");
                    }
                    else if (dataEdit.IsPublic == true && ispublic == 0)
                    {
                        parHis.Add("@Loai", "6");
                    }
                    else
                    {
                        parHis.Add("@Loai", "1");
                    }
                    await conn.ExecuteAsync("GhiLog_HuyCongBo_BangGia", parHis, null, null, CommandType.StoredProcedure);


                    conn.Close();
                }
                if (result == -1)
                {
                    throw new Exception();
                }
                response = request.CreateResponse(HttpStatusCode.Created, result);
            }
            catch (Exception ex)
            {
                response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
            }

            return response;
            //});
        }


        [Route("DeleteGiaMays")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CBGCMTBTC")]
        public HttpResponseMessage DeleteGiaMays(HttpRequestMessage request, string ids)
        {
            //dynamic data = JObject.Parse(model.ToString());
            //int iddelete = data.id;
            return CreateHttpResponse(request, () =>
            {
                int result = -1;
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var idss = new JavaScriptSerializer().Deserialize<List<int>>(ids);
                    foreach (int id in idss)
                    {
                        string sql = "EXEC dbo.CongBo_GiaMay_delete @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'"; ;
                        result = conn.Execute(sql);
                    }
                    conn.Close();
                }
                HttpResponseMessage response = null;
                if (result == -1)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    response = request.CreateResponse(HttpStatusCode.Created, ids);
                }
                return response;
            });
        }

        [Route("CongBoGiaMays")]
        [HttpPost]
        [Permission(Action = "Push", Function = "CBGCMTBTC")]
        public HttpResponseMessage CongBoGiaMays(HttpRequestMessage request, List<int> ids)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                try
                {
                    int result = -1;
                    using (var conn = new SqlConnection(_connection))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }
                        foreach (int id in ids)
                        {
                            string sql = "EXEC [CongBo_GiaMay_public] @IDBangGia = " + id + ", @ActionBy = '" + User.Identity.GetUserId() + "'";
                            result = conn.Execute(sql);
                        }
                        conn.Close();
                    }
                    if (result == -1)
                    {
                        throw new Exception();
                    }
                    response = request.CreateResponse(HttpStatusCode.Created, result);
                }
                catch (Exception ex)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                return response;
            });
        }

    }
    public class SoHieuThayThe
    {
        public string SoHieu { get; set; }
    }
}