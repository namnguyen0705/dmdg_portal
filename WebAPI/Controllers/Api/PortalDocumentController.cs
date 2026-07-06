using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Web;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Text.RegularExpressions;
using System.Text;
using Aspose.Cells;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Spire.Doc.Documents;
using Spire.Doc;
using HtmlAgilityPack;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using WebAPI.Models.Systems;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/document")]
    [Authorize]
    public class PortalDocumentController : ApiControllerBase
    {
        private readonly IDocumentRepository _DocumentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPortalDocumentTapTinRepository _portalDocumentTapTinRepository;
        private readonly IPortalDocumentThayTheRepository _portalDocumentThayTheRepository;
        public ThongBaoController _thongBaoController;

        public PortalDocumentController(IUnitOfWork unitOfWork, ThongBaoController thongBaoController, IErrorRepository errorRepository, IDocumentRepository DocumentRepository, IPortalDocumentTapTinRepository portalDocumentTapTinRepository, IPortalDocumentThayTheRepository portalDocumentThayTheRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _thongBaoController = thongBaoController;
            _DocumentRepository = DocumentRepository;
            _portalDocumentTapTinRepository = portalDocumentTapTinRepository;
            _portalDocumentThayTheRepository = portalDocumentThayTheRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _DocumentRepository.GetAll().ToList();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).ToList();
                }

                model = model.Take(20).ToList();
                //var modelVm = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(model);
                var modelVm = model;
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getallnotdathaythe")]
        [HttpGet]
        public HttpResponseMessage GetAllNotDaThayThe(HttpRequestMessage request, string filter = null, string notin = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _DocumentRepository.GetAll();

                if (!string.IsNullOrEmpty(notin))
                {
                    var lst = notin.Split(',').Select(Int32.Parse).ToList();
                    model = model.Where(x => !lst.Contains(x.Id));
                }

                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DOCUMENTLIST")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int? idCategory = null, int? idCoQuanBanHanh = null, int? idHieuLuc = null, string filter = null, int? kichhoat = null, int sapxepngay = 1, string tuNgay = null, string denNgay = null, string loaiThoiGian = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                //var query = _DocumentRepository.GetMulti(x=>(idCategory == null || x.IdCategory == idCategory) && (idCoQuanBanHanh == null || x.IdCoQuanBanHanh == idCoQuanBanHanh) && (idHieuLuc == null || x.TinhTrang == idHieuLuc), 
                //    new string[] { "CoQuanBanHanh", "DocumentCategory" });
                var query = _DocumentRepository.GetAllList(idCategory, idCoQuanBanHanh, idHieuLuc).ToList();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).ToList();
                }
                if(kichhoat != null)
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
                IEnumerable<PortalDocumentCommon> model;
                if(sapxepngay == 0)
                    model = query.OrderBy(x => x.DateIssued).Skip((page - 1) * pageSize).Take(pageSize).ToList();
                else
                    model = query.OrderByDescending(x => x.DateIssued).Skip((page - 1) * pageSize).Take(pageSize).ToList();

                var modelFilter = query.Take(totalRow);

                //var modelVm = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(model);
                //var modelVmFilter = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(modelFilter);

                PaginationSet<PortalDocumentCommon> pagedSet = new PaginationSet<PortalDocumentCommon>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = model,
                    FilterItems = modelFilter
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getlistfile")]
        [HttpGet]
        public HttpResponseMessage GetListFile(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;

            var fileList = _portalDocumentTapTinRepository.GetAll().ToList();

            response = request.CreateResponse(HttpStatusCode.OK, fileList);

            return response;
        }

        [Route("getfilebyiddoc")]
        [HttpGet]
        public HttpResponseMessage GetFileByIdDoc(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;

            var fileList = _portalDocumentTapTinRepository.GetMulti(x => x.IdDocument == id).ToList();

            response = request.CreateResponse(HttpStatusCode.OK, fileList);

            return response;
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DOCUMENTLIST")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _DocumentRepository.GetById(id);
                //var modelVm = Mapper.Map<PortalDocument, PortalDocumentViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, model);
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DOCUMENTLIST")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalDocumentViewModel DocumentVm)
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
                    var newDocument = new PortalDocument();
                    if (DocumentVm.Status == true)
                    {
                        newDocument.PublicBy = User.Identity.GetUserId();
                        newDocument.PublicDate = DateTime.Now;
                    }
                    newDocument.UpdateDocument(DocumentVm);
                    newDocument.CreatedDate = DateTime.Now;
                    newDocument.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Danh sách văn bản",
                        HanhDong = 0,
                        NoiDung = DocumentVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _DocumentRepository.Add(newDocument);
                    _unitOfWork.Commit();

                    var newData = new ThongBaoViewModel();
                    newData.Title = "Tạo văn bản mới";
                    newData.Content = User.Identity.GetUserName();
                    newData.Link = "/main/congthongtin/document/documentlist";
                    newData.Status = 1;
                    newData.CreatedDate = DateTime.Now;
                    newData.CreatedBy = null;
                    _thongBaoController.ThemThongBao(newData);

                    response = request.CreateResponse(HttpStatusCode.Created, newDocument.Id);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DOCUMENTLIST")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalDocumentViewModel DocumentVm)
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
                    var dbDocument = _DocumentRepository.GetSingleById(DocumentVm.Id);
                    if (dbDocument.Status == false && DocumentVm.Status == true)
                    {
                        dbDocument.PublicBy = User.Identity.GetUserId();
                        dbDocument.PublicDate = DateTime.Now;
                        hanhDong = 7;
                    }
                    else if(dbDocument.Status == true && DocumentVm.Status == true)
                    {
                        dbDocument.PublicBy = DocumentVm.PublicBy;
                        dbDocument.PublicDate = DocumentVm.PublicDate;
                    }
                    else
                    {
                        dbDocument.PublicBy = null;
                        dbDocument.PublicDate = null;
                        hanhDong = 8;
                    }
                    dbDocument.UpdateDocument(DocumentVm);
                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý văn bản >> Danh sách văn bản",
                        HanhDong = hanhDong,
                        NoiDung = DocumentVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _DocumentRepository.Update(dbDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(dbDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DOCUMENTLIST")]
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
                        ChucNang = "Quản lý văn bản >> Danh sách văn bản",
                        HanhDong = 2,
                        NoiDung = _DocumentRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _DocumentRepository.Delete(id);
                    _portalDocumentTapTinRepository.DeleteMulti(x => x.IdDocument == id);
                    _portalDocumentThayTheRepository.DeleteMulti(x => x.IdVanBan == id);

                    //Kiểm tra vb có thay thế cho vb nào khác ko
                    _portalDocumentThayTheRepository.DeleteMulti(x => x.IdVanBanThayThe == id);

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("exportexcel")]
        [HttpPost]
        public string ExportExcelCongViec(List<PortalDocumentViewModel> listDocument)
        {
            const string folderReport = "/ReportFolder";
            string filePath = HttpContext.Current.Server.MapPath(folderReport);
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            // Template File
            string templateDocument = HttpContext.Current.Server.MapPath("~/Templates/vanban.xlsx");
            var documentName = $"vanban-{DateTime.Now:yyyyMMddhhmmsss}.xlsx";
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
                        foreach (var chiTiet in listDocument.OrderByDescending(x=>x.CreatedDate))
                        {
                            Document doc = new Document();
                            StringReader sr = new StringReader(chiTiet.Description);
                            sheet.Cells[rowIndex, 1].Value = indexBang;
                            sheet.Cells[rowIndex, 2].Value = chiTiet.Name != null? chiTiet.Name : "";
                            sheet.Cells[rowIndex, 3].Value = chiTiet.DateIssued != null? chiTiet.DateIssued.Split('T')[0].ToString() : "";
                            sheet.Cells[rowIndex, 4].Value = chiTiet.EffectiveDate != null? chiTiet.EffectiveDate.Split('T')[0].ToString() : "";
                            sheet.Cells[rowIndex, 5].Value = chiTiet.DocumentCategory != null? chiTiet.DocumentCategory.Name : "";
                            sheet.Cells[rowIndex, 6].Value = chiTiet.CoQuanBanHanh != null? chiTiet.CoQuanBanHanh.TenCoQuan : "";
                            sheet.Cells[rowIndex, 8].Value = chiTiet.NguoiTao;
                            sheet.Cells[rowIndex, 9].Value = chiTiet.CreatedDate?.ToString().Split(' ')[0].ToString();
                            sheet.Cells[rowIndex, 10].Value = chiTiet.NguoiDuyet;
                            sheet.Cells[rowIndex, 11].Value = chiTiet.PublicDate?.ToString().Split(' ')[0].ToString();
                            sheet.Cells[rowIndex, 12].Value = chiTiet.Status == true? "Kích hoạt" : "Khóa";
                            doc.LoadHTML(sr, XHTMLValidationType.None);

                            foreach (Section section in doc.Sections)
                            {
                                foreach (Paragraph paragraph in section.Paragraphs)
                                {
                                    if (paragraph.Items.Count > 0)
                                    {
                                        sheet.Cells[rowIndex, 7].RichText.Text += paragraph.Text;

                                    }
                                }
                            }


                            rowIndex++;
                            indexBang++;
                        }

                        
                        rowIndex = rowIndex - 1;
                        //sheet.Cells[rowIndex, 10].Formula = "H"+(rowIndex-1) + "-J" + (rowIndex - 1);
                        sheet.Cells[rowIndex, 4].IsRichText = true;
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

        [HttpPost]
        [Route("addfile")]
        public HttpResponseMessage AddFile(HttpRequestMessage request,int idDocument , List<PortalFileViewModel> listfile)
        {
            HttpResponseMessage response = null;

            foreach(var item in listfile)
            {
                var docFile = new Portal_DocumentTapTin();
                docFile.IdDocument = idDocument;
                docFile.IdTapTin = item.Id;
                docFile.IdFolder = item.IdFolder;
                docFile.Name = item.Name;
                docFile.FilePath = item.Path;
                //docFile.UpdateDocumentTapTin(item);
                _portalDocumentTapTinRepository.Add(docFile);
                _unitOfWork.Commit();
            };

            //var lst = new JavaScriptSerializer().Deserialize<PortalDocumentTapTinViewModel>(listfile);

            response = request.CreateResponse(HttpStatusCode.Created, "Ok");
            return response;
        }

        [HttpDelete]
        [Route("deletetaptin")]
        public HttpResponseMessage DeleteTapTin(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;

            _portalDocumentTapTinRepository.Delete(id);
            _unitOfWork.Commit();

            response = request.CreateResponse(HttpStatusCode.Created, id);

            return response;
        }
    }
}
