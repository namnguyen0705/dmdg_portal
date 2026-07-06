using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
using Newtonsoft.Json;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.Common;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/contactdetail")]
    [Authorize]
    public class ContactDetailController : ApiControllerBase
    {
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly ISlideRepository _slideRepository;
        private readonly IUnitOfWork _unitOfWork;
        public readonly string newConnectString = ConfigurationManager.ConnectionStrings["DataConnection_191109"].ConnectionString;

        public ContactDetailController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IContactDetailRepository contactDetailRepository, ISlideRepository slideRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _contactDetailRepository = contactDetailRepository;
            _slideRepository = slideRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _contactDetailRepository.GetAll();
                var modelVm = Mapper.Map<IEnumerable<PortalContactDetail>, IEnumerable<PortalContactDetailViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpagingloginfooter")]
        [HttpGet]
        [AllowAnonymous]
        public HttpResponseMessage GetListPagingFooter(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                using(var conn = new SqlConnection(newConnectString))
                {
                    if(conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var bannerFooter = _slideRepository.GetSingleByCondition(x => x.Type == 6);
                    var typeSlide = 1;
                    string headerImg = (_slideRepository.GetMulti(x => x.Type == typeSlide && x.Status).FirstOrDefault().Image);
                    string urlBGFooter = "";
                    if (bannerFooter != null)
                        urlBGFooter = bannerFooter.Image;
                    int totalRow = 0;
                    var query = _contactDetailRepository.GetAll();
                    if (filter != null)
                    {
                        filter = StringHelper.ConvertToUnString(filter);
                        query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                    }
                    totalRow = query.Count();
                    query = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                    var modelVm = Mapper.Map<IEnumerable<PortalContactDetail>, IEnumerable<PortalContactDetailViewModel>>(query);

                    PaginationSet<PortalContactDetailViewModel> pagedSet = new PaginationSet<PortalContactDetailViewModel>()
                    {
                        PageIndex = page,
                        TotalRows = totalRow,
                        PageSize = pageSize,
                        Items = modelVm,
                        BGFooter = urlBGFooter,
                        Slide = headerImg
                    };

                    var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);
                    return response;
                }
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CONTACTDETAIL")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _contactDetailRepository.GetAll();
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter));
                }
                totalRow = query.Count();
                query = query.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<PortalContactDetail>, IEnumerable<PortalContactDetailViewModel>>(query);

                PaginationSet<PortalContactDetailViewModel> pagedSet = new PaginationSet<PortalContactDetailViewModel>()
                {
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize,
                    Items = modelVm
                };

                var response = request.CreateResponse(HttpStatusCode.OK, pagedSet);

                return response;
            });
        }

        [Route("getbyid/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "CONTACTDETAIL")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _contactDetailRepository.GetSingleById(id);
                var modelVm = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "CONTACTDETAIL")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalContactDetailViewModel contactDetailVm)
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
                    var newContactDetail = new PortalContactDetail();
                    newContactDetail.UpdateContactDetail(contactDetailVm);
                    _contactDetailRepository.Add(newContactDetail);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<ContactDetail, ContactDetailViewModel>(newContactDetail);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPost]
        [Permission(Action = "Update", Function = "CONTACTDETAIL")]
        public HttpResponseMessage Update(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                
                HttpResponseMessage response;

                var httpRequest = HttpContext.Current.Request;
                
                PortalContactDetailViewModel contactDetailVm = JsonConvert.DeserializeObject<PortalContactDetailViewModel>(httpRequest["model"]);
                var fileToChuc = httpRequest.Files.Get("filetochuc");
                var fileCaNhan = httpRequest.Files.Get("filecanhan");
                var fileThayDoi = httpRequest.Files.Get("filethaydoi");
                if (!ModelState.IsValid)
                {
                    response = request.CreateResponse(HttpStatusCode.BadRequest, ModelState);
                }
                else
                {
                    var dbContactDetail = _contactDetailRepository.GetSingleById(contactDetailVm.Id);
                    dbContactDetail.UpdateContactDetail(contactDetailVm);

                    string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                    patchUpload = patchUpload + "/FileMauDeXuat/";
                    var filePathFolder = HttpContext.Current.Server.MapPath(patchUpload);
                    if (fileToChuc != null)
                    {
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }
                       
                            var postedFile = fileToChuc;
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
                                var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{postedFile.FileName}");
                                if (File.Exists(filePath))
                                {
                                    File.Delete(filePath);
                                }
                                postedFile.SaveAs(filePath);
                               
                                dbContactDetail.FileMauDangKyUrl = patchUpload + $"{postedFile.FileName}";
                                dbContactDetail.TenFileMau = postedFile.FileName;
                        }
                    }
                    
                    if (fileCaNhan != null)
                    {
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }

                        var postedFile = fileCaNhan;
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
                            var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{postedFile.FileName}");
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            postedFile.SaveAs(filePath);

                            dbContactDetail.FileMauDangKyCaNhanUrl = patchUpload + $"{postedFile.FileName}";
                            dbContactDetail.TenFileMauCaNhan = postedFile.FileName;
                        }
                    }

                    if (fileThayDoi != null)
                    {
                        string pathfile = "";
                        if (!Directory.Exists(filePathFolder))
                        {
                            Directory.CreateDirectory(filePathFolder);
                        }

                        var postedFile = fileThayDoi;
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
                            var filePath = HttpContext.Current.Server.MapPath(patchUpload + $"{postedFile.FileName}");
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            postedFile.SaveAs(filePath);

                            dbContactDetail.FileMauThayDoiUrl = patchUpload + $"{postedFile.FileName}";
                            dbContactDetail.TenFileMauThayDoi = postedFile.FileName;
                        }
                    }

                    _contactDetailRepository.Update(dbContactDetail);
                    _unitOfWork.Commit();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Quản lý thông tin Web >> Thông tin liên hệ",
                        HanhDong = 1,
                        NoiDung = dbContactDetail.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var responseData = Mapper.Map<ContactDetail, ContactDetailViewModel>(dbContactDetail);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "CONTACTDETAIL")]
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
                        ChucNang = "Quản lý thông tin Web >> NSD liên hệ",
                        HanhDong = 2,
                        NoiDung = _contactDetailRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _contactDetailRepository.Delete(id);
                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

    }
}
