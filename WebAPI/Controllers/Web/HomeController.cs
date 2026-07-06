using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common.Enums;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class HomeController : Controller
    {
        private readonly IAppUserRepository _appUserRepository;
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IGTTCategoryRepository _postGTTCategoryRepository;
        private readonly IPostCategoryRepository _postCategoryRepository;
        private readonly ISlideRepository _slideRepository;
        private readonly IPostRepository _postRepository;
        private readonly ILinkWebRepository _linkWebRepository;
        private readonly ILibraryRepository _libraryRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly ISystemLogRepository _systemLogRepository;
        private readonly IMenuRepository _menuRepository;
        private readonly IDanhMucHuongDanRepository _danhMucHuongDanRepository;
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IGTTRepository _GTTRepository;
        private readonly ICauHinhSiteRepository _CauHinhSiteRepository;
        private ApplicationUserManager _userManager;
        public HomeController(IAppUserRepository appUserRepository, IContactDetailRepository contactDetailRepository, IPostCategoryRepository postCategoryRepository, IPostRepository postRepository, ISlideRepository slideRepository, ILinkWebRepository linkWebRepository,
            ILibraryRepository libraryRepository, IGTTCategoryRepository GTTCategoryRepository, IGTTRepository GTTRepository, IDocumentRepository documentRepository, ISystemLogRepository systemLogRepository, IMenuRepository menuRepository, IDanhMucHuongDanRepository danhMucHuongDanRepository,
            IAppUserWebRepository appUserWebRepository, ICauHinhSiteRepository CauHinhSiteRepository, ApplicationUserManager userManager)
        {
            _appUserRepository = appUserRepository;
            _GTTRepository = GTTRepository;
            _contactDetailRepository = contactDetailRepository;
            _postCategoryRepository = postCategoryRepository;
            _postRepository = postRepository;
            _slideRepository = slideRepository;
            _linkWebRepository = linkWebRepository;
            _libraryRepository = libraryRepository;
            _documentRepository = documentRepository;
            _systemLogRepository = systemLogRepository;
            _menuRepository = menuRepository;
            _danhMucHuongDanRepository = danhMucHuongDanRepository;
            _postGTTCategoryRepository = GTTCategoryRepository;
            _appUserWebRepository = appUserWebRepository;
            _CauHinhSiteRepository = CauHinhSiteRepository;
            UserManager = userManager; 
        }

        [Audit]
        public ActionResult Index()
        {

            var contact = _contactDetailRepository.GetSingleByCondition(x => x.Name != "");
            ViewBag.Title = contact.Name.Trim();
            ViewBag.MetaKeywords = contact.Name.Trim();
            ViewBag.MetaDescription = "CỔNG THÔNG TIN CỤC KINH TẾ XÂY DỰNG - BỘ XÂY DỰNG";
            ViewBag.Favicon = contact.Favicon;
            var conf = _CauHinhSiteRepository.GetSingleByCondition(x => x.Id != 0);
            ViewBag.AnalyticCode = conf.AnalyticCode;
            var allCatGTT = _postGTTCategoryRepository.GetAll().ToList();
            var rootCatGTT = allCatGTT.Where(x => x.ParentId == null).OrderBy(x => x.DisplayOrder).Take(2);
            List<GiaThiTruongHome> gttHome = new List<GiaThiTruongHome>();
            foreach (var item in rootCatGTT)
            {
                GiaThiTruongHome gtt = new GiaThiTruongHome();
                gtt.Id = item.Id;
                gtt.Name = item.Name;
                gtt.Image = item.Image;
                gtt.IdUrl = allCatGTT.Where(x => x.ParentId == item.Id).OrderBy(x => x.DisplayOrder).FirstOrDefault().Id;
                gttHome.Add(gtt);
            }
            var home = new HomeViewModel
            {
                ListGiaThiTruongs = gttHome,
                PostCategories = Mapper.Map<IEnumerable<PortalPostCategory>, IEnumerable<PortalPostCategoryViewModel>>(
                    _postCategoryRepository.GetHome()).ToList(),
                LastPosts = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(_postRepository.GetMulti(x => x.Status && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong)).OrderByDescending(z => z.Id).Take(4)).ToList(),
                HotPosts = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(_postRepository.GetMulti(x => x.Status && x.HotFlag == true && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong)).OrderByDescending(z => z.Id).Take(4)).ToList(),
                HomePots = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(_postRepository.GetMulti(x => x.Status && x.HomeFlag == true && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong)).OrderByDescending(z=>z.Id).Take(10)).ToList(),
                ListLinkWebs = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(_linkWebRepository.GetMulti(x=>x.TypeLink == 1 && x.Status && !x.Delete).OrderBy(z => z.DisplayOrder).OrderBy(z=>z.DisplayOrder)).ToList(),
                ListLibraries = Mapper.Map<IEnumerable<PortalLibrary>, IEnumerable<PortalLibraryViewModel>>(_libraryRepository.GetMulti(x=>x.HomeFlag && x.Status && !x.Delete).OrderByDescending(z => z.Id).Take(6)).ToList(),
                ListDocuments = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(_documentRepository.GetMulti(x=>!x.Delete && x.Status && x.IdCategory != 11 && x.DateIssued != null).OrderByDescending(z => Convert.ToDateTime(z.DateIssued)).Take(5)).ToList()
            };
            return View(home);
        }
        public ActionResult ClickLink(string url)
        {
            return Redirect(url);
        }

        [ChildActionOnly]
        //[OutputCache(Duration = 300)]
        public ActionResult Header()
        {
            var contactDetail = _contactDetailRepository.GetAll().FirstOrDefault();
            var model = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(contactDetail);
            var listMenus =
            //_menuRepository.GetMenuMobile().Select(item => new PortalMenuViewModel()
            //{
            //    Id = item.Id,
            //    Name = item.Name,
            //    Url = item.Url,
            //    Action = item.Action,
            //    Controller = item.Controller,
            //    Childrens = item.Childrens.Where(x => x.IsMenuTraCuu == false && x.Status).Select(g => new PortalMenuViewModel()
            //    {
            //        Id = g.Id,
            //        Name = g.Name,
            //        Url = g.Url,
            //        Action = g.Action,
            //        Controller = g.Controller,
            //        DisplayOrder = g.DisplayOrder
            //    }).OrderBy(x => x.DisplayOrder).ToList()
            //}).ToList();
            Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMenuMobile()).ToList();
            //Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
            //        _menuRepository.GetMulti(x => x.Status).OrderBy(z => z.DisplayOrder)).ToList();
            var menu = listMenus.FirstOrDefault(x => x.Url == HttpContext?.Request?.Url?.AbsolutePath);
            var typeSlide = 1;
            ViewBag.TrangChu = true;
            if (menu != null)
            {
                var menus = FindAllParents(listMenus, menu).ToList();
                
                if (menus.Any(x => x.Url == "/tra-cuu-csdl.html"))
                {
                    typeSlide = 3;
                    ViewBag.TrangChu = false;
                }
            }

            
            var header = new HeaderViewModel()
            {
                Slide = Mapper.Map<PortalSlide, PortalSlideViewModel>(_slideRepository.GetMulti(x=>x.Type == typeSlide && x.Status).FirstOrDefault()),
                ContactDetail = model,
                Menus = listMenus
                //.Where(x=>x.IsMenuChinh).ToList()
            };
            
            return PartialView(header);
        }

        [ChildActionOnly]
        public ActionResult Right()
        {
            var links = _linkWebRepository.GetMulti(x => x.TypeLink == 0 && !x.Delete && x.Status).OrderBy(z => z.DisplayOrder);
            var models = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(links);
            var right = new RightViewModel()
            {
                LinkWebs = models.ToList(),
                //SoTruyCapHomNay = _systemLogRepository.LuongTruyCap(DateTime.Today, DateTime.Today.AddDays(1)),
                //TongSoTruyCap = _systemLogRepository.LuongTruyCap(new DateTime(2000, 1, 1), DateTime.Today.AddDays(1))
            };
            return PartialView(right);
        }

        [ChildActionOnly]
        [OutputCache(Duration = 30)]
        public ActionResult TinTucNew()
        {
            var lastPost = _postRepository.GetMulti(x=>x.Status && !x.Delete).OrderByDescending(z=>z.Id).Take(5);
            var model = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(lastPost);

            return PartialView(model);
        }

        [ChildActionOnly]
        //[OutputCache(Duration = 30)]
        public ActionResult Footer()
        {
            var bannerFooter = _slideRepository.GetSingleByCondition(x => x.Type == 6);
            string urlBGFooter = "";
            if (bannerFooter != null)
                urlBGFooter = "background: url('" + bannerFooter.Image + "')";
            var contactDetail = _contactDetailRepository.GetAll().FirstOrDefault();
            var model = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(contactDetail);
            var listMenus = Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMulti(x => x.IsMenuChinh && x.Status).OrderBy(z => z.DisplayOrder));
            var footer = new HeaderViewModel()
            {
                ContactDetail = model,
                Menus = listMenus.ToList(),
                BGFooter = urlBGFooter
            };
            return PartialView(footer);
        }

        [ChildActionOnly]
//        [OutputCache(Duration = 300)]
        public ActionResult BannerTraCuu()
        {
            var slide = Mapper.Map<PortalSlide, PortalSlideViewModel>(_slideRepository.GetMulti(x => x.Type == 2 && x.Status).FirstOrDefault());
            return PartialView(slide);
        }

        [ChildActionOnly]
        //[OutputCache(Duration = 30)]
        public ActionResult MenuLeft(string url, bool isMenuTraCuu = true, string cssClass = "")
        {

            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            bool tochuc = false;
            bool isThongTinDuAn = false;
            bool isHopDong = false;
            bool isDoanhNghiepBG = false;
            if(idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                tochuc = userLogged.IsToChucCaNhan;
                isThongTinDuAn = userLogged.IsThongTinDuAn;
                isHopDong = userLogged.IsHopDong;
                isDoanhNghiepBG = userLogged.IsDoanhNghiepBG;
            }
               

            var categorieAlls = _postGTTCategoryRepository.GetMulti(x => x.Status && !x.Delete).ToList();
            var mapcategorieAlls = Mapper.Map<IEnumerable<PortalGTTCategory>, IEnumerable<PortalGTTCategoryViewModel>>(categorieAlls);
            var treePostCategory = new List<TreePortalGTTCategoryViewModel>();
            if (!url.Contains("de-xuat"))
            {
                foreach (var item in mapcategorieAlls.Where(x => x.ParentId == null).OrderBy(x => x.Id))
                {
                    TreePortalGTTCategoryViewModel newData = new TreePortalGTTCategoryViewModel();
                    newData.PostCategory = item;
                    newData.Childrens = mapcategorieAlls.Where(x => x.ParentId == item.Id).OrderBy(x => x.DisplayOrder).ToList();
                    treePostCategory.Add(newData);
                }
            }
            ViewBag.Class = cssClass;
            var listMenus =
                Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMenuTraCuuByUrl(url, isMenuTraCuu).OrderBy(z => z.DisplayOrder));
            return PartialView(new PortalMenuLeftViewModel
            {
                MenuTraCuu = listMenus,
                MenuGiaThiTruong = treePostCategory,
                IsToChuc = tochuc,
                IsThongTinDuAn = isThongTinDuAn,
                IsHopDong = isHopDong,
                IsDoanhNghiepBG = isDoanhNghiepBG
            });
        }

        [ChildActionOnly]
        public ActionResult MenuPage(string url, bool isMenuTraCuu = true)
        {
            var listMenus =
                Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMenuTraCuuByUrl(url, isMenuTraCuu).OrderBy(z => z.DisplayOrder));
            return PartialView(listMenus);
        }

        [ChildActionOnly]
        public ActionResult MenuTrangChu()
        {
            var listMenus =
                _menuRepository.GetMenuTrangChuUrl().Select(item => new PortalMenuViewModel()
                {
                    Id = item.Id,
                    Name = item.Name,
                    Url = item.Url,
                    Action = item.Action,
                    Controller = item.Controller,
                    Childrens = item.Childrens.Where(x=>x.IsMenuTraCuu == false && x.Status).Select(g=> new PortalMenuViewModel()
                    {
                        Id = g.Id,
                        Name = g.Name,
                        Url = g.Url,
                        Action = g.Action,
                        Controller = g.Controller,
                        DisplayOrder = g.DisplayOrder
                    }).OrderBy(x=>x.DisplayOrder).ToList()
                }).ToList();
            return PartialView(listMenus);
        }
        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [ChildActionOnly]
        public ActionResult MenuTraCuu()
        {
            var listMenus =
                Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMulti(x => x.Status).OrderBy(z => z.DisplayOrder));
            var user = System.Web.HttpContext.Current.User;
            var idUser = user.Identity.GetUserId();
            var checkAll = _appUserWebRepository.GetMulti(x => x.IdUser == idUser).ToList();
            var checkDeXuat = checkAll.Where(x => x.IdChucNangWeb == 1).Count();
            var checkLapDuToan = checkAll.Where(x => x.IdChucNangWeb == 2).Count();
            var userName = _userManager.FindByName(user.Identity.Name);
            return PartialView( new PortalMenuPhanQuyenViewModel()
            {
                IsDeXuat= checkDeXuat > 0 ? true:false,
                IsLapDuToan = true,
                PortalMenu = listMenus.Where(x=>x.IsMenuTraCuu).ToList(),
                FullName = userName?.FullName
            });
        }

        [ChildActionOnly]
        public ActionResult QuangBa()
        {
            DateTime dNow = DateTime.Now;
            var links = _linkWebRepository.GetMulti(x => x.TypeLink == 1 && !x.Delete && x.Status && x.ThoiGianDang <= dNow && x.ThoiGianHetHan >= dNow).OrderBy(z => z.DisplayOrder);
            var models = Mapper.Map<IEnumerable<PortalLinkWeb>, IEnumerable<PortalLinkWebViewModel>>(links);
            return PartialView(models);
        }

        [ChildActionOnly]
        public ActionResult BannerLeftRight()
        {
            var listSlides = _slideRepository.GetMulti(x => x.Status && !x.Delete && (x.Type == 4 || x.Type == 5));
            var list = Mapper.Map<IEnumerable<PortalSlide>, IEnumerable<PortalSlideViewModel>>(listSlides).ToList();
            return PartialView(list);
        }

        [ChildActionOnly]
        public ActionResult MenuHuongDan()
        {
            var listMenus = _danhMucHuongDanRepository.GetMenu();
            var model = listMenus.Select(item => new PortalDanhMucHuongDanViewModel()
            {
                Id = item.Id,
                Ten = item.Ten,
                HuongDans = item.HuongDans.Select(g => new PortalHuongDanViewModel()
                {
                    Id = g.Id,
                    DisplayOrder = g.DisplayOrder,
                    TenHuongDan = g.TenHuongDan
                }).OrderBy(x=>x.DisplayOrder).ToList()
            });
            return PartialView(model);
        }

        [ChildActionOnly]
        public ActionResult DuongDanMenu(string url, bool isMenuTraCuu = true)
        {
            var arr = url.Split('?');
            var array = arr[0].Split('/');
            var urlNew = arr[0];
            switch (array[1])
            {
                case "tin-tuc":
                    urlNew = "/tin-tuc/tin-tuc.html";
                    break;
                case "tc":
                    urlNew = "/" + array[2];
                    break;
                case "tham-khao":
                    if (array[2] == "tc")
                    {
                        urlNew = "/" + array[1] + "/" + array[3];
                    }
                    break;
            }
          
            var listMenus =
                Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetMulti(x => x.Status)).ToList();
            var menu = listMenus.FirstOrDefault(x => x.Url == urlNew);
            if (array[1] == "diendan")
            {
                string actionCurent = HttpContext.Request.RequestContext.RouteData.Values["action"].ToString();
                menu = listMenus.FirstOrDefault(x => x.Action == actionCurent && x.Controller =="DienDan");
            }
            if (urlNew == "/tra-cuu-dinh-muc.html")
            {
                menu = listMenus.FirstOrDefault(x => x.Url == urlNew && !x.IsMenuChinh && !x.IsMenuTraCuu);
            }
           

            var menus = new List<PortalMenuViewModel>();
            if (menu != null)
            {
                
                menus = FindAllParents(listMenus, menu).ToList();
                menus.Insert(0, menu);
                var m = menu.Childrens.FirstOrDefault(x => x.Url == arr[0]);
                if (m != null)
                {
                    menus.Insert(0, m);
                }
            }
            if(!isMenuTraCuu)
            {
                menus.Add(listMenus.Where(x => x.Url == "/index.html").SingleOrDefault());
            }
            if (urlNew == "/tham-khao/gia-thi-truong.html")
            {
                var query = System.Web.HttpContext.Current.Request.Url.AbsoluteUri;
                string danhmuc = HttpUtility.ParseQueryString(new Uri(query).Query).Get("danhmuc");
                if (danhmuc != null && danhmuc != "")
                {
                    string nameCategory = _postGTTCategoryRepository.GetSingleById(Convert.ToInt32(danhmuc)).Name;
                    menus.Insert(0, new PortalMenuViewModel()
                    {
                        Name = nameCategory,
                        Url = "#"
                    });
                    menus.Insert(1, new PortalMenuViewModel()
                    {
                        Name = "THÔNG TIN THỊ TRƯỜNG",
                        Url = "/tham-khao/gia-thi-truong.html"
                    });
                    menus.Insert(2, new PortalMenuViewModel()
                    {
                        Name = "TRA CỨU CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                    menus.Insert(3, new PortalMenuViewModel()
                    {
                        Name = "HỆ THỐNG CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                }
                else
                {
                    menus.Insert(0, new PortalMenuViewModel()
                    {
                        Name = "THÔNG TIN THỊ TRƯỜNG",
                        Url = "/tham-khao/gia-thi-truong.html"
                    });
                    menus.Insert(1, new PortalMenuViewModel()
                    {
                        Name = "TRA CỨU CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                    menus.Insert(2, new PortalMenuViewModel()
                    {
                        Name = "HỆ THỐNG CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                }
                
            }
            if (urlNew.Contains("/tham-khao/gia-thi-truong/"))
            {
                var pUrl = System.Web.HttpContext.Current.Request.UrlReferrer;

                var iUrl = System.Web.HttpContext.Current.Request.Url;
                var query = iUrl.AbsoluteUri;
                var idGTT = iUrl.Segments.LastOrDefault().Split('-').LastOrDefault().Split('.').FirstOrDefault();
                var gtt = _GTTRepository.GetByID(Convert.ToInt32(idGTT));
                string danhmuc = HttpUtility.ParseQueryString(new Uri(query).Query).Get("danhmuc");
                if (danhmuc != null && danhmuc != "")
                {
                    string nameCategory = _postGTTCategoryRepository.GetSingleById(Convert.ToInt32(danhmuc)).Name;
                    menus.Insert(0, new PortalMenuViewModel()
                    {
                        Name = nameCategory,
                        Url = "#"
                    });
                    menus.Insert(1, new PortalMenuViewModel()
                    {
                        Name = "THÔNG TIN THỊ TRƯỜNG",
                        Url = "/tham-khao/gia-thi-truong.html"
                    });
                    menus.Insert(2, new PortalMenuViewModel()
                    {
                        Name = "TRA CỨU CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                    menus.Insert(3, new PortalMenuViewModel()
                    {
                        Name = "HỆ THỐNG CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                }
                else
                {
                    PortalGTTCategory preNameCategory = null;
                    if (pUrl != null)
                    {
                        string preDanhMuc = HttpUtility.ParseQueryString(new Uri(pUrl.AbsoluteUri).Query).Get("danhmuc");
                        preNameCategory = _postGTTCategoryRepository.GetSingleById(Convert.ToInt32(preDanhMuc));
                    }
                    
                    menus.Insert(0, new PortalMenuViewModel()
                    {
                        Name = gtt.Name,
                        Url = "#"
                    });
                    int i = 1;
                    if (preNameCategory != null)
                    {
                        menus.Insert(i, new PortalMenuViewModel()
                        {
                            Name = preNameCategory.Name,
                            Url = "/tham-khao/gia-thi-truong.html?danhmuc=" + preNameCategory.Id
                        });
                        i++;
                    }
                    menus.Insert(i, new PortalMenuViewModel()
                    {
                        Name = "THÔNG TIN THỊ TRƯỜNG",
                        Url = "/tham-khao/gia-thi-truong.html"
                    });
                    i++;
                    menus.Insert(i, new PortalMenuViewModel()
                    {
                        Name = "TRA CỨU CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                    i++;
                    menus.Insert(i, new PortalMenuViewModel()
                    {
                        Name = "HỆ THỐNG CSDL",
                        Url = "/tra-cuu-csdl.html"
                    });
                }

            }
            if (urlNew == "/tham-khao/tiep-nhan-gia-thi-truong.html")
            {
                menus.Insert(0, new PortalMenuViewModel()
                {
                    Name = "Doanh nghiệp gửi báo giá",
                    Url = "/tham-khao/tiep-nhan-gia-thi-truong.html"
                });
                menus.Insert(1, new PortalMenuViewModel()
                {
                    Name = "THÔNG TIN THỊ TRƯỜNG",
                    Url = "/tham-khao/gia-thi-truong.html"
                });
                menus.Insert(2, new PortalMenuViewModel()
                {
                    Name = "TRA CỨU CSDL",
                    Url = "/tra-cuu-csdl.html"
                });
                menus.Insert(3, new PortalMenuViewModel()
                {
                    Name = "HỆ THỐNG CSDL",
                    Url = "/tra-cuu-csdl.html"
                });
            }
            return PartialView(menus);
        }

        private IEnumerable<PortalMenuViewModel> FindAllParents(List<PortalMenuViewModel> all_data, PortalMenuViewModel child)
        {
            var parent = all_data.FirstOrDefault(x => x.Id == child.ParentId);

            if (parent == null)
                return Enumerable.Empty<PortalMenuViewModel>();

            return new[] { parent }.Concat(FindAllParents(all_data, parent));
        }
    }
}
