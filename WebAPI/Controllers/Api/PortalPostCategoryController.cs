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
    [RoutePrefix("api/postcategory")]
    [Authorize]
    public class PortalPostCategoryController : ApiControllerBase
    {
        #region Initialize

        private readonly IPostCategoryRepository _postCategoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PortalPostCategoryController(IUnitOfWork unitOfWork, IErrorRepository errorRepository, IPostCategoryRepository postCategoryRepository) : base(unitOfWork, errorRepository)
        {
            _unitOfWork = unitOfWork;
            _postCategoryRepository = postCategoryRepository;
        }

        #endregion Initialize

        [Route("getall")]
        [HttpGet]
        [Permission(Action = "Read", Function = "POSTCATEGORY")]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string filter = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postCategoryRepository.GetAll();

                var responseData = Mapper.Map<IEnumerable<PortalPostCategory>, IEnumerable<PortalPostCategoryViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);
                return response;
            });
        }
        [Route("getlistpaging")]
        [HttpGet]
        [Permission(Action = "Read", Function = "POSTCATEGORY")]
        public HttpResponseMessage GetListPaging(HttpRequestMessage request, string filter = null, int? kichhoat = null)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postCategoryRepository.GetAll().ToList();
                if(filter != null)
                {
                    model = model.Where(x => x.Name.Contains(filter)).ToList();
                }
                if(kichhoat == null)
                {
                    model = model.ToList();
                } else
                {
                    model = model.Where(x => Convert.ToInt32(x.Status) == kichhoat).ToList();
                }

                var responseData = Mapper.Map<IEnumerable<PortalPostCategory>, IEnumerable<PortalPostCategoryViewModel>>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);
                return response;
            });
        }
        [Route("getallhierachy")]
        [HttpGet]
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
        [Permission(Action = "Read", Function = "POSTCATEGORY")]
        public HttpResponseMessage GetById(HttpRequestMessage request, int id)
        {
            return CreateHttpResponse(request, () =>
            {
                var model = _postCategoryRepository.GetSingleById(id);

                var responseData = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(model);

                var response = request.CreateResponse(HttpStatusCode.OK, responseData);

                return response;
            });
        }

        [Route("getall")]
        [HttpGet]
        [Permission(Action = "Read", Function = "POSTCATEGORY")]
        public HttpResponseMessage GetAll(HttpRequestMessage request, string keyword, int page, int pageSize = 20)
        {
            return CreateHttpResponse(request, () =>
            {
                int totalRow = 0;
                var model = _postCategoryRepository.GetAll();

                totalRow = model.Count();
                var query = model.OrderByDescending(x => x.CreatedDate).Skip(page * pageSize).Take(pageSize);

                var responseData = Mapper.Map<IEnumerable<PortalPostCategory>, IEnumerable<PortalPostCategoryViewModel>>(query);

                var paginationSet = new PaginationSet<PortalPostCategoryViewModel>()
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
        [Permission(Action = "Create", Function = "POSTCATEGORY")]
        public HttpResponseMessage Create(HttpRequestMessage request, PortalPostCategoryViewModel postCategoryVm)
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
                    var newPostCategory = new PortalPostCategory();
                    newPostCategory.UpdatePostCategory(postCategoryVm);
                    newPostCategory.CreatedDate = DateTime.Now;
                    newPostCategory.CreatedBy = User.Identity.GetUserId();
                    newPostCategory.Status = true;
                    _postCategoryRepository.Add(newPostCategory);
                    _unitOfWork.Commit();

                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    _systemHistorysAPIController.Create(new SystemHistorysViewModel { 
                        ChucNang = "Quản lý tin tức >> Danh mục tin tức",
                        HanhDong = 0,
                        NoiDung = postCategoryVm.Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var responseData = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(newPostCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }

                return response;
            });
        }

        [Route("update")]
        [HttpPut]
        [Permission(Action = "Update", Function = "POSTCATEGORY")]
        public HttpResponseMessage Update(HttpRequestMessage request, PortalPostCategoryViewModel postCategoryVm)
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
                        var dbPostCategory = _postCategoryRepository.GetSingleById(postCategoryVm.Id);

                        dbPostCategory.UpdatePostCategory(postCategoryVm);
                        dbPostCategory.UpdatedDate = DateTime.Now;
                        dbPostCategory.UpdatedBy = User.Identity.GetUserId();
                        _postCategoryRepository.Update(dbPostCategory);
                        _unitOfWork.Commit();

                        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                        _systemHistorysAPIController.Create(new SystemHistorysViewModel
                        {
                            ChucNang = "Quản lý tin tức >> Danh mục tin tức",
                            HanhDong = 1,
                            NoiDung = postCategoryVm.Name,
                            NgayThucHien = DateTime.Now,
                            NguoiThucHien = User.Identity.GetUserId()
                        });

                        var responseData = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(dbPostCategory);
                        response = request.CreateResponse(HttpStatusCode.Created, responseData);
                    }

                }

                return response;
            });
        }

        [Route("delete")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "POSTCATEGORY")]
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
                        ChucNang = "Quản lý tin tức >> Danh mục tin tức",
                        HanhDong = 2,
                        NoiDung = _postCategoryRepository.GetSingleById(id).Name,
                        NgayThucHien = DateTime.Now,
                        NguoiThucHien = User.Identity.GetUserId()
                    });

                    var oldPostCategory = _postCategoryRepository.Delete(id);
                    _unitOfWork.Commit();

                    var responseData = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(oldPostCategory);
                    response = request.CreateResponse(HttpStatusCode.Created, responseData);
                }



                return response;
            });
        }

        [Route("deletemulti")]
        [HttpDelete]
        [Permission(Action = "Delete", Function = "POSTCATEGORY")]
        public HttpResponseMessage DeleteMulti(HttpRequestMessage request, string checkedPostCategories)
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
                    var listPostCategory = new JavaScriptSerializer().Deserialize<List<int>>(checkedPostCategories);
                    SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
                    foreach (var item in listPostCategory)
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

                    response = request.CreateResponse(HttpStatusCode.OK, listPostCategory.Count);
                }

                return response;
            });
        }

        private List<PortalPostCategoryViewModel> GetCategoryViewModel(long? selectedParent = null)
        {
            var items = new List<PortalPostCategoryViewModel>();

            //get all of them from DB
            var allCategorys = _postCategoryRepository.GetAll();
            //get parent categories
            var parentCategorys = allCategorys.Where(c => c.ParentId == null);

            foreach (var cat in parentCategorys)
            {
                //add the parent category to the item list
                items.Add(new PortalPostCategoryViewModel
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
        private void GetSubTree(IList<PortalPostCategory> allCats, PortalPostCategory parent, IList<PortalPostCategoryViewModel> items)
        {
            var subCats = allCats.Where(c => c.ParentId == parent.Id);
            foreach (var cat in subCats)
            {
                //add this category
                items.Add(new PortalPostCategoryViewModel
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
