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
    [RoutePrefix("api/diendanbinhluan")]
    [Authorize]
    public class DienDanBinhLuanController : ApiControllerBase
    {
        private readonly IDienDanBaiVietRepository _baiVietRepository;
        private readonly IDienDanBinhLuanRepository _dienDanBinhLuanRepository;
        private readonly IDienDanChuDeRepository _dienDanChuDeRepository;
        private readonly IDienDanTapTinDinhKemRepository _dienDanTapTinDinhKemRepository;
        private ITuNhayCamRepository _tuNhayCamRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DienDanBinhLuanController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IDienDanBinhLuanRepository dienDanBinhLuanRepository,
            IDienDanBaiVietRepository baiVietRepositor,
            IDienDanChuDeRepository dienDanChuDeRepository,
            IDienDanTapTinDinhKemRepository dienDanTapTinDinhKemRepository, ITuNhayCamRepository tuNhayCamRepository
            ) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _dienDanBinhLuanRepository = dienDanBinhLuanRepository;
            _baiVietRepository = baiVietRepositor;
            _dienDanChuDeRepository = dienDanChuDeRepository;
            _dienDanTapTinDinhKemRepository = dienDanTapTinDinhKemRepository;
            _tuNhayCamRepository = tuNhayCamRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _dienDanBinhLuanRepository.GetAll();
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    model = model.Where(x => StringHelper.ConvertToUnString(x.NoiDung).Contains(filter));
                }

                model = model.Take(20);
                var modelVm = Mapper.Map<IEnumerable<DienDanBinhLuan>, IEnumerable<DienDanBinhLuanViewModel>>(model);
                var response = request.CreateResponse(HttpStatusCode.OK, modelVm);
                return response;
            });
        }

        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "DDCHUDE")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, int page, int pageSize, int idbv, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var query = _dienDanBinhLuanRepository.GetMulti(x => !x.Delete && x.IdBaiViet == idbv, new string[] { "TapTinDinhKems" });
                if (filter != null)
                {
                    filter = StringHelper.ConvertToUnString(filter);
                    query = query.Where(x => StringHelper.ConvertToUnString(x.TenTaiKhoanTao).Contains(filter));
                }
                totalRow = query.Count();
                var model = query.OrderBy(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

                var modelVm = Mapper.Map<IEnumerable<DienDanBinhLuan>, IEnumerable<DienDanBinhLuanViewModel>>(model);
                PaginationSet<DienDanBinhLuanViewModel> pagedSet = new PaginationSet<DienDanBinhLuanViewModel>()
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

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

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
                        ChucNang = "Diễn đàn >> Bài viết >> Bình luận",
                        HanhDong = 2,
                        NoiDung = _dienDanBinhLuanRepository.GetSingleById(id).NoiDung,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var bv = _baiVietRepository.GetSingleById(id);
                    bv.SoBinhLuan = bv.SoBinhLuan - 1;
                    _baiVietRepository.Update(bv);
                    _dienDanTapTinDinhKemRepository.DeleteMulti(x => x.IdBinhLuan == id);
                    _dienDanBinhLuanRepository.Delete(id);

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.Created, id);
                }

                return response;
            });
        }

        [Route("checktunhaycam")]
        [HttpGet]
        public HttpResponseMessage CheckTuNhayCam(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                HttpResponseMessage response = null;
                var lstTu = _tuNhayCamRepository.GetAll().ToList();
                var result = new List<CheckWord>();
                var model = _dienDanBinhLuanRepository.GetAll().Where(x=>x.NoiDung != null && x.Delete == false).ToList();
                var lstBaiViet = _baiVietRepository.GetMulti(x => !x.Delete, new[] { "BinhLuans" }).ToList();
                foreach (var item in model)
                {
                    var content = HttpUtility.HtmlDecode(item.NoiDung).ToString().ToLower();
                    var contentWord = lstTu.Where(x => content.Contains(x.Ten.ToLower())).Select(y => y.Ten).ToList();
                    var joinContent = string.Join("; ", contentWord.ToArray());

                    var tentintuc = lstBaiViet.Where(x => x.Id == item.IdBaiViet).Select(y => y.Ten).ToList();

                    var checks = new CheckWord();
                    checks.TenTinTuc = string.Join("", tentintuc.ToArray());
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
        public class CheckWord
        {
            public string TenTinTuc { get; set; }
            public string Content { get; set; }
            public string Description { get; set; }
            public string Name { get; set; }
        }
    }
}
