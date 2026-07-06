using AutoMapper;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;


namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class GiaThiTruongController : ControllerWeb
    {
        private readonly IGTTCategoryRepository _GTTCategoryRepository;
        private readonly IGTTRepository _GTTRepository;
        private readonly IGTTTiepNhanRepository _GTTTiepNhanRepository;
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GiaThiTruongController(IGTTCategoryRepository GTTCategoryRepository, IGTTRepository GTTRepository, IGTTTiepNhanRepository GTTTiepNhanRepository,
            IContactDetailRepository contactDetailRepository, IUnitOfWork unitOfWork)
        {
             _GTTCategoryRepository = GTTCategoryRepository;
            _GTTRepository = GTTRepository;
            _GTTTiepNhanRepository = GTTTiepNhanRepository;
            _contactDetailRepository = contactDetailRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: Document
        [Route("gia-thi-truong.html")]
        [Audit]
        public async Task<ActionResult> Index(int?[] checkCate, int? danhmuc = null, string filter = null, string tinh = null, int page = 1, string tuNgay = null, string denNgay = null)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                int totalRow = 0;
                int? categoryParent = 0;
                PaginationSet<GTTPortalCommon> data = new PaginationSet<GTTPortalCommon>();

                List<int> dicTreeID = new List<int>();
                var categorieAlls = _GTTCategoryRepository.GetMulti(x => x.Status && !x.Delete).ToList();
                List<PortalGTTCategoryNewViewModel> mapcategorieAlls = new List<PortalGTTCategoryNewViewModel>();
                foreach (var item in categorieAlls)
                {
                    PortalGTTCategoryNewViewModel newItem = new PortalGTTCategoryNewViewModel();
                    newItem.Id = item.Id;
                    newItem.Name = item.Name;
                    newItem.Alias = item.Alias;
                    newItem.Description = item.Description;
                    newItem.IsSelected = false;
                    newItem.ParentId = item.ParentId;
                    newItem.DisplayOrder = item.DisplayOrder;
                    newItem.Image = item.Image;
                    newItem.IconCss = item.IconCss;
                    newItem.HomeFlag = item.HomeFlag;
                    newItem.MetaKeyword = item.MetaKeyword;
                    newItem.MetaDescription = item.MetaDescription;
                    newItem.Status = item.Status;
                    mapcategorieAlls.Add(newItem);
                }

                var treePostCategory = new List<TreePortalGTTCategoryNewViewModel>();
                foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null))
                {
                    TreePortalGTTCategoryNewViewModel newData = new TreePortalGTTCategoryNewViewModel();
                    newData.PostCategory = item;
                    newData.Childrens = mapcategorieAlls.Where(x => x.ParentId == item.Id).ToList();
                    treePostCategory.Add(newData);
                }


                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IsTinh", 1);
                IEnumerable<Dc_dmTinhViewModel> listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, null, CommandType.StoredProcedure);

                List<int> lstTinh = new List<int>();
                if(!string.IsNullOrEmpty(tinh))
                {
                    int idTinh = Convert.ToInt32(tinh);
                    var t = listTinhThanh.Where(x => x.IDTinh == idTinh).FirstOrDefault();
                    if (t.IsVung == 1)
                    {
                        lstTinh = listTinhThanh.Where(x => x.IdDanhMucKhuVuc == Convert.ToInt32(t.IdDanhMucKhuVuc)).Select(x => x.IDTinh).ToList();
                    }
                    else
                    {
                        lstTinh.Add(idTinh);
                    }
                }
                

                int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                var result = _GTTRepository.GetListForPortal();
                string breadCurrent = "";
                string breadParent = "";
                if (danhmuc != null && danhmuc != 0)
                {
                    int iDM = Convert.ToInt32(danhmuc);
                    result = result.Where(x => x.PortalGTTNhoms.Contains(iDM)).OrderBy(x => x.Order).ToList();
                    if (tuNgay != null && tuNgay != "")
                    {
                        DateTime dateTuNgay = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        result = result.Where(x => x.ThoiDiemBaoGia != null && x.ThoiDiemBaoGia >= dateTuNgay).OrderBy(x => x.Order).ToList();
                    }
                    if (denNgay != null && denNgay != "")
                    {
                        DateTime dateDenNgay = DateTime.ParseExact(denNgay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        result = result.Where(x => x.ThoiDiemBaoGia != null && x.ThoiDiemBaoGia <= dateDenNgay).OrderBy(x => x.Order).ToList();
                    }
                    if (!string.IsNullOrEmpty(filter))
                    {
                        filter = StringHelper.ConvertToUnString(filter);
                        result = result.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).OrderBy(x => x.Order).ToList();
                    }
                    if (!string.IsNullOrEmpty(tinh))
                    {
                        tinh = StringHelper.ConvertToUnString(tinh);
                        result = result.Where(x => x.IdCoQuanBanHanh != null && lstTinh.Contains(Convert.ToInt32(x.IdCoQuanBanHanh))).OrderBy(x => x.Order).ToList();
                    }
                    totalRow = result.Count();
                    var model = result.OrderBy(x => x.Order).Skip((page - 1) * pageSize).Take(pageSize);

                    data = new PaginationSet<GTTPortalCommon>()
                    {
                        Items = model,
                        MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                        Page = page,
                        TotalCount = totalRow,
                        TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
                    };
                }
                else
                {
                    if (tuNgay != null && tuNgay != "")
                    {
                        DateTime dateTuNgay = DateTime.ParseExact(tuNgay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        result = result.Where(x => x.ThoiDiemBaoGia != null && x.ThoiDiemBaoGia >= dateTuNgay).OrderBy(x => x.Order).ToList();
                    }
                    if (denNgay != null && denNgay != "")
                    {
                        DateTime dateDenNgay = DateTime.ParseExact(denNgay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        result = result.Where(x => x.ThoiHanBaoGia != null && x.ThoiHanBaoGia <= dateDenNgay).OrderBy(x => x.Order).ToList();
                    }
                    if (!string.IsNullOrEmpty(filter))
                    {
                        filter = StringHelper.ConvertToUnString(filter);
                        result = result.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).OrderBy(x => x.Order).ToList();
                    }
                    if (!string.IsNullOrEmpty(tinh))
                    {
                        tinh = StringHelper.ConvertToUnString(tinh);
                        result = result.Where(x => x.IdCoQuanBanHanh != null && lstTinh.Contains(Convert.ToInt32(x.IdCoQuanBanHanh))).OrderBy(x => x.Order).ToList();
                    }
                    if (checkCate != null)
                    {
                        dicTreeID = mapcategorieAlls.Where(x => checkCate.Contains(x.Id)).OrderBy(x => x.Id).Select(x => x.Id).ToList();
                    }
                    else
                    {
                        dicTreeID = mapcategorieAlls.OrderBy(x => x.Id).Select(x => x.Id).ToList();
                    }

                    var model1 = result.Where(x => dicTreeID.Intersect(x.PortalGTTNhoms).Count() > 0).OrderBy(x => x.Order).Take(10);
                    data = new PaginationSet<GTTPortalCommon>()
                    {
                        Items = model1,
                        MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                        Page = page,
                        TotalCount = 0,
                        TotalPages = 0
                    };
                }
                var documentPage = new PostPageGTTViewModel()
                {
                    Posts = data,
                    TreePostCategory = treePostCategory,
                    CategoryId = danhmuc,
                    CategoryParentId = categoryParent,
                    Ten = filter,
                    BreCurrent = breadCurrent,
                    BreParent = breadParent,
                    TinhThanhs = listTinhThanh
                };
                return View(documentPage);
            }
            return View();
        }

        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;

        #region CODE OLD
        //public async Task<ActionResult> Index(int?[] checkCate, int? danhmuc = null, string filter = null, string tinh = null, int page = 1, string tuNgay = null, string denNgay = null)
        //{
        //    using (var conn = new SqlConnection(ConnectString))
        //    {
        //        int totalRow = 0;
        //        int? categoryParent = 0;
        //        PaginationSet<GTTPortalCommon> data1 = new PaginationSet<GTTPortalCommon>();
        //        PaginationSet<GTTPortalCommon> data2 = new PaginationSet<GTTPortalCommon>();

        //        List<List<int>> dicTreeID = new List<List<int>>();
        //        var categorieAlls = _GTTCategoryRepository.GetMulti(x => x.Status && !x.Delete).ToList();
        //        List<PortalGTTCategoryNewViewModel> mapcategorieAlls = new List<PortalGTTCategoryNewViewModel>();
        //        foreach (var item in categorieAlls)
        //        {
        //            PortalGTTCategoryNewViewModel newItem = new PortalGTTCategoryNewViewModel();
        //            newItem.Id = item.Id;
        //            newItem.Name = item.Name;
        //            newItem.Alias = item.Alias;
        //            newItem.Description = item.Description;
        //            newItem.IsSelected = false;
        //            newItem.ParentId = item.ParentId;
        //            newItem.DisplayOrder = item.DisplayOrder;
        //            newItem.Image = item.Image;
        //            newItem.IconCss = item.IconCss;
        //            newItem.HomeFlag = item.HomeFlag;
        //            newItem.MetaKeyword = item.MetaKeyword;
        //            newItem.MetaDescription = item.MetaDescription;
        //            newItem.Status = item.Status;
        //            mapcategorieAlls.Add(newItem);
        //        }

        //        var treePostCategory = new List<TreePortalGTTCategoryNewViewModel>();
        //        foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null))
        //        {
        //            TreePortalGTTCategoryNewViewModel newData = new TreePortalGTTCategoryNewViewModel();
        //            newData.PostCategory = item;
        //            newData.Childrens = mapcategorieAlls.Where(x => x.ParentId == item.Id).ToList();
        //            treePostCategory.Add(newData);
        //        }


        //        if (conn.State == ConnectionState.Closed)
        //        {
        //            await conn.OpenAsync();
        //        }
        //        var paramaters = new DynamicParameters();
        //        paramaters.Add("@IsTinh", 1);
        //        IEnumerable<Dc_dmTinhViewModel> listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, null, CommandType.StoredProcedure);


        //        int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
        //        var result = _GTTRepository.GetListForPortal();
        //        string breadCurrent = "";
        //        string breadParent = "";
        //        if (danhmuc != null)
        //        {
        //            result = result.Where(x => x.PortalGTTNhoms.Contains(danhmuc)).OrderBy(x => x.Order).ToList();
        //            if (tuNgay != null && tuNgay != "")
        //            {
        //                DateTime dateTuNgay = DateTime.ParseExact(tuNgay, "dd/MM/yyyy",System.Globalization.CultureInfo.InvariantCulture);
        //                result = result.Where(x => x.ThoiDiemBaoGia != null && x.ThoiDiemBaoGia >= dateTuNgay).OrderBy(x => x.Order).ToList();
        //            }
        //            if (denNgay != null && denNgay != "")
        //            {
        //                DateTime dateDenNgay = DateTime.ParseExact(denNgay, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        //                result = result.Where(x => x.ThoiDiemBaoGia != null && x.ThoiDiemBaoGia <= dateDenNgay).OrderBy(x => x.Order).ToList();
        //            }
        //            if (!string.IsNullOrEmpty(filter))
        //            {
        //                filter = StringHelper.ConvertToUnString(filter);
        //                result = result.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(filter)).OrderBy(x => x.Order).ToList();
        //            }
        //            if (!string.IsNullOrEmpty(tinh))
        //            {
        //                tinh = StringHelper.ConvertToUnString(tinh);
        //                result = result.Where(x => x.IdCoQuanBanHanh== Convert.ToInt32(tinh)).OrderBy(x => x.Order).ToList();
        //            }
        //            totalRow = result.Count();
        //            var model = result.OrderBy(x => x.Order).Skip((page - 1) * pageSize).Take(pageSize);

        //            data1 = new PaginationSet<GTTPortalCommon>()
        //            {
        //                Items = model,
        //                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
        //                Page = page,
        //                TotalCount = totalRow,
        //                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
        //            };
        //        }
        //        else
        //        {
        //            if(checkCate != null)
        //            {
        //                foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null).OrderBy(x => x.Id))
        //                {
        //                    dicTreeID.Add(mapcategorieAlls.Where(x => x.ParentId == item.Id && checkCate.Contains(x.Id)).Select(x => x.Id).ToList());
        //                }
        //            }
        //            else
        //            {
        //                foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null).OrderBy(x => x.Id))
        //                {
        //                    dicTreeID.Add(mapcategorieAlls.Where(x => x.ParentId == item.Id).Select(x => x.Id).ToList());
        //                }
        //            }

        //            int?[] lst0 = dicTreeID[0].Select(x => (int?)Convert.ToInt32(x)).ToArray();
        //            var model1 = result.Where(x => lst0.Count() > 0 && lst0.Contains(x.Id)).OrderBy(x => x.Order).Take(10);
        //            data1 = new PaginationSet<GTTPortalCommon>()
        //            {
        //                Items = model1,
        //                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
        //                Page = page,
        //                TotalCount = 0,
        //                TotalPages = 0
        //            };
        //            int?[] lst1 = dicTreeID[1].Select(x => (int?)Convert.ToInt32(x)).ToArray();
        //            var model2 = result.Where(x => lst1.Count() > 0 &&  lst1.Contains(x.Id)).OrderBy(x => x.Order).Take(10);
        //            data2 = new PaginationSet<GTTPortalCommon>()
        //            {
        //                Items = model2,
        //                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
        //                Page = page,
        //                TotalCount = 0,
        //                TotalPages = 0
        //            };



        //        }
        //        var documentPage = new PostPageGTTViewModel()
        //        {
        //            Posts = data1,
        //            Post1s = data2,
        //            TreePostCategory = treePostCategory,
        //            CategoryId = danhmuc,
        //            CategoryParentId = categoryParent,
        //            Ten = filter,
        //            BreCurrent = breadCurrent,
        //            BreParent = breadParent,
        //            TinhThanhs = listTinhThanh
        //        };
        //        return View(documentPage);
        //    }
        //    return View();
        //}
        #endregion
        [Route("gia-thi-truong/{alias}.gtt-{id}.html")]
        public async Task<ActionResult> DetailAsync(int id)
        {
            var post = _GTTRepository.GetByID(id);
            post.ViewCount = (post.ViewCount ?? 0) + 1;
            _unitOfWork.Commit();

            var categorieAlls = _GTTCategoryRepository.GetMulti(x => x.Status && !x.Delete).ToList();

            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IsTinh", 1);
                var result = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, 1800, CommandType.StoredProcedure);
                result = result.ToList();
                var mapcategorieAlls = Mapper.Map<IEnumerable<PortalGTTCategory>, IEnumerable<PortalGTTCategoryViewModel>>(categorieAlls);
                var treePostCategory = new List<TreePortalGTTCategoryViewModel>();
                foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null))
                {
                    TreePortalGTTCategoryViewModel newData = new TreePortalGTTCategoryViewModel();
                    newData.PostCategory = item;
                    newData.Childrens = mapcategorieAlls.Where(x => x.ParentId == item.Id).ToList();
                    treePostCategory.Add(newData);
                }

                var postGtt = post;
                postGtt.BaoGiaTai = result.Where(x => x.IDTinh == postGtt.IdCoQuanBanHanh).FirstOrDefault().Ten;
                if(postGtt.FilePath != "")
                {
                    var arrFilePath = postGtt.FilePath.Split('/');
                    postGtt.TenFile = arrFilePath[arrFilePath.Count() - 1].ToString();
                }
                
                var relates = _GTTRepository.GetRelatedPosts(id);
                var documentDetail = new PostDetailGTTViewModel()
                {
                    TreePostCategory = treePostCategory,
                    Post = postGtt,
                    RelatedPosts = relates
                };
                return View(documentDetail);
            }
        }

        [Route("gia-thi-truong/print-{id}.html")]
        public ActionResult PrintPost(int id)
        {
            var post = _GTTRepository.GetByID(id);
            var contactDetail = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(_contactDetailRepository.GetAll().FirstOrDefault());
            var print = new PrintViewGTTModel()
            {
                PostViewModel = post,
                ContactDetailViewModel = contactDetail
            };
            return View(print);
        }
    }
}