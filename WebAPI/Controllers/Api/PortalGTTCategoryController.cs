using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Script.Serialization;
using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Api
{
    [RoutePrefix("api/portalgiathitruongcategory")]
    [Authorize]
    public class PortalGTTCategoryController : ApiControllerBase
    {
        #region Initialize

        private readonly IGTTCategoryRepository _postCategoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PortalGTTCategoryController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IGTTCategoryRepository postCategoryRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _postCategoryRepository = postCategoryRepository;
        }

        #endregion Initialize

        [Route("getall")]
        [HttpGet]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postCategoryRepository.GetAll();

                var responseData = Mapper.Map<IEnumerable<PortalGTTCategory>, IEnumerable<PortalGTTCategoryViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);
                return response;
            });
        }
        [Route("getallhierachy")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage GetAllHierachy(HttpRequestMessage request)
        {
            return CreateHttpResponse(request, () =>
            {
                var response = request.CreateResponse(HttpStatusCode.OK, GetCategoryViewModel());
                return response;
            });
        }
        [Route("detail/{id:int}")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postCategoryRepository.GetSingleById(id);

                var responseData = Mapper.Map<PortalGTTCategory, PortalGTTCategoryViewModel>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);

                return response;
            });
        }

        [Route("getall")]
        [HttpGet]
        [Permission(Action = "Read", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string keyword, int page, int pageSize = 20)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var model = _postCategoryRepository.GetAll();

                totalRow = model.Count();
                var query = model.OrderByDescending(x => x.CreatedDate).Skip(page * pageSize).Take(pageSize);

                var responseData = Mapper.Map<IEnumerable<PortalGTTCategory>, IEnumerable<PortalGTTCategoryViewModel>>(query);

                var paginationSet = new PaginationSet<PortalGTTCategoryViewModel>()
                {
                    Items = responseData,
                    PageIndex = page,
                    TotalRows = totalRow,
                    PageSize = pageSize
                };
                var response = request.CreateResponse(HttpStatusCode.OK, paginationSet);
                return response;
            });
        }

        [Route("add")]
        [HttpPost]
        [Permission(Action = "Create", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalGTTCategoryViewModel postCategoryVm)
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
                    var newGTTCategory = new PortalGTTCategory();
                    newGTTCategory.UpdateGTTCategory(postCategoryVm);
                    newGTTCategory.CreatedDate = DateTime.Now;
                    newGTTCategory.CreatedBy = User.Identity.GetUserId();
                    newGTTCategory.Status = true;
                    _postCategoryRepository.Add(newGTTCategory);
                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel { 
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 0,
                        NoiDung = postCategoryVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var responseData = Mapper.Map<PortalGTTCategory, PortalGTTCategoryViewModel>(newGTTCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalGTTCategoryViewModel postCategoryVm)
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
                    if (postCategoryVm.Id == postCategoryVm.ParentId)
                    {
                        response = request.CreateResponse(HttpStatusCode.BadRequest, "Danh mục này không thể làm con chính nó.k");
                    }
                    else
                    {
                        var dbGTTCategory = _postCategoryRepository.GetSingleById(postCategoryVm.Id);

                        dbGTTCategory.UpdateGTTCategory(postCategoryVm);
                        dbGTTCategory.UpdatedDate = DateTime.Now;
                        dbGTTCategory.UpdatedBy = User.Identity.GetUserId();
                        _postCategoryRepository.Update(dbGTTCategory);
                        _unitOfWork.Commit();

                        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                            HanhDong = 1,
                            NoiDung = postCategoryVm.Name,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        var responseData = Mapper.Map<PortalGTTCategory, PortalGTTCategoryViewModel>(dbGTTCategory);
                        response = request.CreateResponse(HttpStatusCode.Created, responseData);
                    }

                }

                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "GIATHITRUONGCATEGORY")]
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
                        ChucNang = "Quản lý Giá thị trường >> Giá thị trường",
                        HanhDong = 2,
                        NoiDung = _postCategoryRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var oldGTTCategory = _postCategoryRepository.Delete(id);
                    _unitOfWork.Commit();

                    var responseData = Mapper.Map<PortalGTTCategory, PortalGTTCategoryViewModel>(oldGTTCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }



                return response;
            });
        }

        [Route("deletemulti")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "GIATHITRUONGCATEGORY")]
        public HttpResponseMessage DeleteMulti(HttpRequestMessage request, string checkedGTTCategories)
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
                    var listGTTCategory = new JavaScriptSerializer().Deserialize<List<int>>(checkedGTTCategories);
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    foreach (var item in listGTTCategory)
                    {
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý tin tức >> Danh mục tin tức",
                            HanhDong = 2,
                            NoiDung = _postCategoryRepository.GetSingleById(item).Name,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        _postCategoryRepository.Delete(item);
                    }

                    _unitOfWork.Commit();

                    response = request.CreateResponse(HttpStatusCode.OK, listGTTCategory.Count);
                }

                return response;
            });
        }

        private List<PortalGTTCategoryViewModel> GetCategoryViewModel(long? selectedParent = null)
        {
            var items = new List<PortalGTTCategoryViewModel>();

            //get all of them from DB
            var allCategorys = _postCategoryRepository.GetAll();
            //get parent categories
            var parentCategorys = allCategorys.Where(c => c.ParentId == null);

            foreach (var cat in parentCategorys)
            {
                //add the parent category to the item list
                items.Add(new PortalGTTCategoryViewModel
                {
                    Id = cat.Id,
                    Name = cat.Name,
                    DisplayOrder = cat.DisplayOrder,
                });
                //now get all its children (separate Category in case you need recursion)
                GetSubTree(allCategorys.ToList(), cat, items);
            }
            return items;
        }
        private void GetSubTree(IList<PortalGTTCategory> allCats, PortalGTTCategory parent, IList<PortalGTTCategoryViewModel> items)
        {
            var subCats = allCats.Where(c => c.ParentId == parent.Id);
            foreach (var cat in subCats)
            {
                //add this category
                items.Add(new PortalGTTCategoryViewModel
                {
                    Id = cat.Id,
                    Name = parent.Name + " >> " + cat.Name,
                    DisplayOrder = cat.DisplayOrder,
                });
                //recursive call in case your have a hierarchy more than 1 level deep
                GetSubTree(allCats, cat, items);
            }
        }

    }
}
