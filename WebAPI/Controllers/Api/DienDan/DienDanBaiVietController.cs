using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models.DienDan;
using Data.Repositories;
using Data.Repositories.DienDan;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Models.DienDan;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api.DienDan
{
    [RoutePrefix("api/diendanbaiviet")]
    [Authorize]
    public class DienDanBaiVietController : ApiControllerBase
    {
        private readonly IDienDanBaiVietRepository _baiVietRepository;
        private readonly IDienDanChuDeRepository _dienDanChuDeRepository;
        private readonly IDienDanBinhLuanRepository _dienDanBinhLuanRepository;
        private readonly IDienDanTapTinDinhKemRepository _dienDanTapTinDinhKemRepository;
        private ITuNhayCamRepository _tuNhayCamRepository;

        private readonly IUnitOfWork _unitOfWork;

        public DienDanBaiVietController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDienDanBaiVietRepository baiVietRepositor, 
            IDienDanBinhLuanRepository dienDanBinhLuanRepository,
            IDienDanTapTinDinhKemRepository dienDanTapTinDinhKemRepository,
            IDienDanChuDeRepository dienDanChuDeRepository, ITuNhayCamRepository tuNhayCamRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _dienDanChuDeRepository = dienDanChuDeRepository;
            _baiVietRepository = baiVietRepositor;
            _dienDanBinhLuanRepository = dienDanBinhLuanRepository;
            _dienDanTapTinDinhKemRepository = dienDanTapTinDinhKemRepository;
            _tuNhayCamRepository = tuNhayCamRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _baiVietRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<DienDanBaiViet>, IEnumerable<DienDanBaiVietViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, string filter = null, string pheduyet = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _baiVietRepository.GetMulti(x => !x.Delete, new []{ "BinhLuans" });
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.Ten.ToLower()).Contains(filter.ToLower()) || StringHelper.ConvertToUnString(x.TenTaiKhoanTao.ToLower()).Contains(filter.ToLower()) || StringHelper.ConvertToUnString(x.CreatedDate.ToString().ToLower()).Contains(filter.ToLower()));
                }
                if(pheduyet != null)
                {
                    query = query.Where(x=> x.PheDuyet.ToString().Contains(pheduyet));
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<DienDanBaiViet>,IEnumerable<DienDanBaiVietViewModel>>(model);
                PaginationSet<DienDanBaiVietViewModel> pagedSet = new PaginationSet<DienDanBaiVietViewModel>()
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
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _baiVietRepository.GetSingleById(id);
                var modelVm = Mapper.Map<DienDanBaiViet, DienDanBaiVietViewModel>(model);
                response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("ghim/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage Ghim(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _baiVietRepository.GetSingleById(id);
                model.Ghim = !model.Ghim;
                _baiVietRepository.Update(model);
                _unitOfWork.Commit();

                response = request.CreateResponse(HttpStatusCode.OK, "OK");
                return response;
            });
        }

        [Route("baiviethome/{id}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage BaiVietHome(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _baiVietRepository.GetSingleById(id);
                model.FlagHome = !model.FlagHome;
                _baiVietRepository.Update(model);
                _unitOfWork.Commit();

                response = request.CreateResponse(HttpStatusCode.OK, "OK");
                return response;
            });
        }

        [Route("changeduyet/{id}/{trangthai}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage ChangeDuyet(HttpRequestMessage request, int id, int trangthai)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response;
                var model = _baiVietRepository.GetSingleById(id);

                var chuDe = _dienDanChuDeRepository.GetSingleById(_baiVietRepository.GetSingleById(id).IdChuDe);
                if (model.PheDuyet == 2 && trangthai < 2)
                    chuDe.SoChuDe = chuDe.SoChuDe - 1;
                else if (trangthai == 2)
                    chuDe.SoChuDe = chuDe.SoChuDe + 1;
                _dienDanChuDeRepository.Update(chuDe);

                model.PheDuyet = trangthai;
                _baiVietRepository.Update(model);

                string sTrangThai = "";
                if(trangthai == 0)
                {
                    sTrangThai = "Không duyệt";
                }
                else if (trangthai == 1)
                {
                    sTrangThai = "Chờ duyệt";
                }
                else
                {
                    sTrangThai = "Phê duyệt";
                }

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                {
                    ChucNang = "Diễn đàn >> Bài viết",
                    HanhDong = 1,
                    NoiDung = sTrangThai + " bài viết:'" + model.Ten + "'",
                    NgayThucHien = DateTime.Now,
                    NguoiThucHien = User.Identity.GetUserId()
                });

                _unitOfWork.Commit();
                response = request.CreateResponse(HttpStatusCode.OK, "OK");
                return response;
            });
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "DDCHUDE")]
        public HttpResponseMessage Create(HttpRequestMessage request, DienDanBaiVietViewModel dienDanBaiViet)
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
                    var newDocument = new DienDanBaiViet();
                    newDocument.UpdateDienDanBaiViet(dienDanBaiViet);
                    newDocument.CreatedDate = DateTime.Now;
                    newDocument.CreatedBy = User.Identity.GetUserId();

                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Bài viết",
                        HanhDong = 0,
                        NoiDung = dienDanBaiViet.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _baiVietRepository.Add(newDocument);
                    _unitOfWork.Commit();
                    //var responseData = Mapper.Map<Document, DocumentViewModel>(newDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "DDCHUDE")]
        public HttpResponseMessage Update(HttpRequestMessage request, DienDanBaiVietViewModel dienDanBaiViet)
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
                    var dbDocument = _baiVietRepository.GetSingleById(dienDanBaiViet.Id);
                    dbDocument.UpdateDienDanBaiViet(dienDanBaiViet);
                    dbDocument.UpdatedDate = DateTime.Now;
                    dbDocument.UpdatedBy = User.Identity.GetUserId();


                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Diễn đàn >> Bài viết",
                        HanhDong = 1,
                        NoiDung = dienDanBaiViet.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    _baiVietRepository.Update(dbDocument);
                    _unitOfWork.Commit();

                    //var responseData = Mapper.Map<Document, DocumentViewModel>(dbDocument);
                    response = request.CreateResponse(HttpStatusCode.Created, "OK");
                }
                return response;
            });
        }

        [Route("delete/")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "DDCHUDE")]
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
                        ChucNang = "Diễn đàn >> Bài viết",
                        HanhDong = 2,
                        NoiDung = _baiVietRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var chuDe = _dienDanChuDeRepository.GetSingleById(_baiVietRepository.GetSingleById(id).IdChuDe);
                    chuDe.SoChuDe = chuDe.SoChuDe - 1;

                    _dienDanChuDeRepository.Update(chuDe);
                    _dienDanTapTinDinhKemRepository.DeleteMulti(x => x.IdBaiViet == id);
                    var bls = _dienDanBinhLuanRepository.GetMulti(x => x.IdBaiViet == id);
                    foreach(var bl in bls) {
                        _dienDanTapTinDinhKemRepository.DeleteMulti(x => x.IdBinhLuan == bl.Id);
                    }
                    _dienDanBinhLuanRepository.DeleteMulti(x => x.IdBaiViet == id);
                    _baiVietRepository.Delete(id);

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("checktunhaycam")]
        [HttpGet]
        public HttpResponseMessage CheckTuNhayCam(HttpRequestMessage request, string pheduyet = null)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var lstTu = _tuNhayCamRepository.GetAll().ToList();
                var result = new List<CheckWord>();
                var model = _baiVietRepository.GetMulti(x => !x.Delete).ToList();
                if(pheduyet != null)
                {
                    model = model.Where(x => x.PheDuyet.ToString().Contains(pheduyet)).ToList();
                }
                foreach (var item in model)
                {
                    var content = HttpUtility.HtmlDecode(item.NoiDung).ToString().ToLower();
                    var contentWord = lstTu.Where(x => content.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinContent = string.Join("; ", contentWord.ToArray());

                    var checks = new CheckWord();
                    checks.TenTinTuc = item.Ten;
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
    }
    public class CheckWord
    {
        public string TenTinTuc { get; set; }
        public string Content { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
    }
}
