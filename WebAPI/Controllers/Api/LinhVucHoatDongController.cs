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
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/linhvuchoatdong")]
    [Authorize]
    public class LinhVucHoatDongController: ApiControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILinhVucHoatDongRepository _linhVucHoatDongRepository;
        public LinhVucHoatDongController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, ILinhVucHoatDongRepository linhVucHoatDongRepository): base(unitOfWork, errorRepository)
        {
             _unitOfWork = unitOfWork;
             _linhVucHoatDongRepository = linhVucHoatDongRepository;
        }

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request)
        {
            HttpResponseMessage response = null;

            var model = _linhVucHoatDongRepository.GetAll();

            var modelVm = Mapper.Map<IEnumerable<LinhVucHoatDong>, IEnumerable<LinhVucHoatDongViewModel>>(model);

            response = request.CreateResponse(HttpStatusCode.OK, modelVm);

            return response;
        }

        [Route("detail/{id:int}")]
        [HttpGet]
        public HttpResponseMessage Detail(HttpRequestMessage request, int id)
        {
            HttpResponseMessage response = null;

            var model = _linhVucHoatDongRepository.GetSingleById(id);

            var responseData = Mapper.Map<LinhVucHoatDong, LinhVucHoatDongViewModel>(model);

            response = request.CreateResponse(HttpStatusCode.OK, responseData);

            return response;
        }

        [Route("add")]
        [HttpPost]
        public HttpResponseMessage Add(HttpRequestMessage request, LinhVucHoatDongViewModel linhVucHoatDongViewModel)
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
                    var newLinhVucHoatDong = new LinhVucHoatDong();
                    newLinhVucHoatDong.UpdateLinhVucHoatDong(linhVucHoatDongViewModel);
                    newLinhVucHoatDong.CreatedDate = DateTime.Now;
                    newLinhVucHoatDong.CreatedBy = User.Identity.GetUserId();
                    newLinhVucHoatDong.Status = true;
                    _linhVucHoatDongRepository.Add(newLinhVucHoatDong);
                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Lĩnh vực hoạt động >> Lĩnh vực hoạt động",
                        HanhDong = 0,
                        NoiDung = linhVucHoatDongViewModel.Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var responseData = Mapper.Map<LinhVucHoatDong, LinhVucHoatDongViewModel>(newLinhVucHoatDong);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        public HttpResponseMessage Update(HttpRequestMessage request, LinhVucHoatDongViewModel linhVucHoatDongViewModel)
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
                    if (linhVucHoatDongViewModel.Id == linhVucHoatDongViewModel.ParentId)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, "Danh mục này không thể làm con chính nó.");
                    }
                    else
                    {
                        var linhvuc = _linhVucHoatDongRepository.GetSingleById(linhVucHoatDongViewModel.Id);

                        linhvuc.UpdateLinhVucHoatDong(linhVucHoatDongViewModel);
                        linhvuc.UpdatedDate = DateTime.Now;
                        linhvuc.UpdatedBy = User.Identity.GetUserId();
                        _linhVucHoatDongRepository.Update(linhvuc);
                        _unitOfWork.Commit();

                        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Lĩnh vực hoạt động >> Lĩnh vực hoạt động",
                            HanhDong = 1,
                            NoiDung = linhVucHoatDongViewModel.Ten,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        var responseData = Mapper.Map<LinhVucHoatDong, LinhVucHoatDongViewModel>(linhvuc);
                        response = request.CreateResponse(HttpStatusCode.Created, responseData);
                    }

                }

                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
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
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel
                    {
                        ChucNang = "Lĩnh vực hoạt động >> Lĩnh vực hoạt động",
                        HanhDong = 2,
                        NoiDung = _linhVucHoatDongRepository.GetSingleById(id).Ten,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    //var lstId = _linhVucHoatDongRepository.GetMulti(x => x.ParentId == id).Select(y=>y.Id).ToList();
                    //if(lstId.Count() > 0)
                    //{
                    //    lstId.Add(id);
                    //    _linhVucHoatDongRepository.DeleteMulti(x => lstId.Contains(x.Id));
                    //    _unitOfWork.Commit();
                    //}
                    //else
                    //{
                    //    _linhVucHoatDongRepository.Delete(id);
                    //    _unitOfWork.Commit();
                    //}

                    //var responseData = request.CreateResponse(HttpStatusCode.OK, id);
                    //response = request.CreateResponse(HttpStatusCode.Created, responseData);

                    var oldGTTCategory = _linhVucHoatDongRepository.Delete(id);
                    _linhVucHoatDongRepository.DeleteMulti(x => x.ParentId == id);
                    _unitOfWork.Commit();

                    var responseData = Mapper.Map<LinhVucHoatDong, LinhVucHoatDongViewModel>(oldGTTCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("deletemulti")]
        [HttpDelete]
        public HttpResponseMessage DeleteMulti(HttpRequestMessage request, string checkedLinhVucHoatDong)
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
                    var listLinhVucHoatDong = new JavaScriptSerializer().Deserialize<List<int>>(checkedLinhVucHoatDong);
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    foreach (var item in listLinhVucHoatDong)
                    {
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Lĩnh vực hoạt động >> Lĩnh vực hoạt động",
                            HanhDong = 2,
                            NoiDung = _linhVucHoatDongRepository.GetSingleById(item).Ten,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        _linhVucHoatDongRepository.Delete(item);
                    }

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.OK, listLinhVucHoatDong.Count);
                }

                return response;
            });
        }

    }
}