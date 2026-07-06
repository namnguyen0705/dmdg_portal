using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using AutoMapper;
using BotDetect;
using BotDetect.Web.Mvc;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Newtonsoft.Json;
using RestSharp;
using WebAPI.Controllers.Api;
using WebAPI.Models;
using WebAPI.Models.Systems;
using WebAPI.Models.Web;
using Path = System.IO.Path;

namespace WebAPI.Controllers.Web
{
    public static class UserExtended
    {
        public static string GetFullName(this IPrincipal user)
        {
            var claim = ((ClaimsIdentity)user.Identity).FindFirst("FullName");
            return claim == null ? null : claim.Value;
        }
    }
    public class AccountController : Controller
    {
        private ApplicationUserManager _userManager;
        private ApplicationSignInManager _signInManager;
        private readonly IPhanMemRepository _phanMemRepository;
        private readonly IAppUserPhanMemRepository _appUserPhanMemRepository;
        private readonly IYeuCauThayDoiRepository _yeuCauThayDoiRepository;
        private readonly ICauHinhSiteRepository _cauHinhSiteRepository;
        private IContactDetailRepository _contactDetailRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IUnitOfWork _unitOfWork;
        readonly string connectionApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
        readonly string connectionAppNew = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        readonly string ConnectString = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public AccountController(ApplicationUserManager userManager, IAppUserRepository appUserRepository,  ICauHinhSiteRepository cauHinhSiteRepository, ApplicationSignInManager signInManager, IPhanMemRepository phanMemRepository, IAppUserPhanMemRepository appUserPhanMemRepository, IYeuCauThayDoiRepository yeuCauThayDoiRepository, IContactDetailRepository contactDetailRepository, IUnitOfWork unitOfWork)
        {
            UserManager = userManager;
            SignInManager = signInManager;
            _phanMemRepository = phanMemRepository;
            _appUserPhanMemRepository = appUserPhanMemRepository;
            _yeuCauThayDoiRepository = yeuCauThayDoiRepository;
            _cauHinhSiteRepository = cauHinhSiteRepository;
            _contactDetailRepository = contactDetailRepository;
            _appUserRepository = appUserRepository;
            _unitOfWork = unitOfWork;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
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
        // GET: Account
        [Route("dang-nhap.html")]
        public ActionResult Login()
        {
            //ViewBag.ReturnUrl = returnUrl;
            var prevPage = System.Web.HttpContext.Current.Request.UrlReferrer;
            var login = new LoginViewModel();
            login.PreviousPage = "/tra-cuu-csdl.html";
            if (prevPage != null)
                login.PreviousPage = prevPage.AbsolutePath;
            return View(login);
        }

        //[Route("dang-nhap.html")]
        //[HttpPost]
        //public async Task<ActionResult> Login(LoginViewModel model, string returnUrl, string chuoi)
        //{

        //    using(var conn = new SqlConnection(connectionApp))
        //    {
        //        if(conn.State == ConnectionState.Closed)
        //        {
        //            conn.Open();
        //        }
        //        var parameters = new DynamicParameters();
        //        parameters.Add("@UserName", model.UserName);

        //        var result =  await conn.QueryFirstOrDefaultAsync<AppUserAsync>("Account_GetByUserName", parameters, null, null, CommandType.StoredProcedure);
        //        DateTime today = DateTime.Now;
        //        if (ModelState.IsValid)
        //        {
        //            var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
        //            var request = new RestRequest(Method.POST);
        //            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
        //            request.AddParameter("userName", model.UserName);
        //            request.AddParameter("password", model.Password);
        //            request.AddParameter("grant_type", "password");
        //            request.AddParameter("CODE", "PORTAL");
        //            IRestResponse response = client.Execute(request);
        //            AppUser user = null;
        //            if (response.StatusCode == HttpStatusCode.OK)
        //            {
        //                user = await _userManager.FindByNameAsync(model.UserName);
        //            }
        //            else
        //            {
        //                ModelState.AddModelError("", response.ErrorMessage);
        //            }
        //            //var user = await _userManager.FindAsync(model.UserName, model.Password);
        //            if (user != null && !user.Delete && user.Status)
        //            {
        //                if (user.Status)
        //                {
        //                    if(result.NgayHetHan > today || user.UserName == "Admin")
        //                    {
        //                        IAuthenticationManager authenticationManager = HttpContext.GetOwinContext().Authentication;
        //                        authenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
        //                        ClaimsIdentity identity = _userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
        //                        identity.AddClaim(new Claim("FullName", user.FullName));
        //                        AuthenticationProperties props = new AuthenticationProperties { IsPersistent = model.RememberMe };
        //                        authenticationManager.SignIn(props, identity);
        //                        if (Url.IsLocalUrl(returnUrl))
        //                        {
        //                            return Redirect(returnUrl);
        //                        }
        //                        else
        //                        {
        //                            if (chuoi != null && chuoi.Equals("?ReturnUrl=%2Fde-xuat%2Fdinh-muc.html"))
        //                                return RedirectToAction("Index", "DeXuatDinhMuc");
        //                            else
        //                                return RedirectToAction("IndexDinhMuc", "SearchDinhMuc");
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ModelState.AddModelError("", @"Tài khoản đã hết hạn.");
        //                    }
        //                }
        //                else
        //                {
        //                    ModelState.AddModelError("", @"Tài khoản chưa được kích hoạt.");
        //                }
        //            }
        //            else
        //            {
        //                ModelState.AddModelError("", @"Tên đăng nhập hoặc mật khẩu không đúng.");
        //            }
        //        }
        //    }

        //    return View("Login", model);
        //}

        [Route("dang-nhap.html")]
        [HttpPost]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl, string chuoi)
        {

            using (var conn = new SqlConnection(connectionApp))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var parameters = new DynamicParameters();
                parameters.Add("@UserName", model.UserName);

                _userManager.MaxFailedAccessAttemptsBeforeLockout = 5;
                _userManager.UserLockoutEnabledByDefault = true;
                _userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);

                var result = await conn.QueryFirstOrDefaultAsync<AppUserAsync>("Account_GetByUserName", parameters, null, null, CommandType.StoredProcedure);
                DateTime today = DateTime.Now;
                if (ModelState.IsValid)
                {
                    var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request.AddParameter("userName", model.UserName);
                    request.AddParameter("password", model.Password);
                    request.AddParameter("grant_type", "password");
                    request.AddParameter("CODE", "PORTAL");
                    IRestResponse response = client.Execute(request);
                    var lockOutUser = _userManager.FindByName(model.UserName);
                    AppUser user = null;
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        user = await _userManager.FindByNameAsync(model.UserName);
                    }
                    else
                    {
                        ModelState.AddModelError("", response.ErrorMessage);
                    }
                    //var user = await _userManager.FindAsync(model.UserName, model.Password);
                    if(lockOutUser != null || user?.UserName == "Admin")
                    {
                        if (lockOutUser.Status || user?.UserName == "Admin")
                        {
                            if (user != null && !user.Delete && user.Status && user.isBlocked != true || user?.UserName == "Admin")
                            {
                                if (result.NgayHetHan > today || user.UserName == "Admin")
                                {
                                    IAuthenticationManager authenticationManager = HttpContext.GetOwinContext().Authentication;
                                    authenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                                    ClaimsIdentity identity = _userManager.CreateIdentity(user, DefaultAuthenticationTypes.ApplicationCookie);
                                    AuthenticationProperties props = new AuthenticationProperties { IsPersistent = model.RememberMe };
                                    authenticationManager.SignIn(props, identity);

                                    user.AccessFailedCount = 0;
                                    UserManager.Update(user);
                                    //Code cập nhật sang db app
                                    //Khi đăng nhập vào sẽ reset lại số lần đăng nhập fail trước đó
                                    var paramNew = new DynamicParameters();
                                    paramNew.Add("@UserName", user.UserName);
                                    paramNew.Add("@AccessFailedCount", 0);
                                    conn.Execute("Account_Update_AccessFailedCount", paramNew, null, null, CommandType.StoredProcedure);

                                    //if (Url.IsLocalUrl(returnUrl))
                                    //{
                                        return Redirect(model.PreviousPage);
                                    //}
                                    //else
                                    //{
                                    //    if (chuoi != null && chuoi.Equals("?ReturnUrl=%2Fde-xuat%2Fdinh-muc.html"))
                                    //        return RedirectToAction("Index", "DeXuatDinhMuc");
                                    //    else
                                    //        return RedirectToAction("IndexDinhMuc", "SearchDinhMuc");
                                    //}
                                }
                                else
                                {
                                    ModelState.AddModelError("", @"Tài khoản đã hết hạn.");
                                }
                            }
                            else
                            {
                                if (lockOutUser?.isBlocked == true)
                                {
                                    ModelState.AddModelError("", @"Tài khoản đã bị khóa. Vui lòng dùng chính địa chỉ email đăng ký tài khoản để liên hệ đến email csdl.cuckinhtexaydung@moc.gov.vn. Quản trị viên sẽ xác minh thông tin và hỗ trợ.");
                                }
                                else
                                {
                                    if (lockOutUser?.AccessFailedCount == 4)
                                    {
                                        lockOutUser.LockoutEnabled = true;
                                        lockOutUser.isBlocked = true;
                                        ModelState.AddModelError("", @"Tài khoản đã bị khóa do đăng nhập sai " + _userManager.MaxFailedAccessAttemptsBeforeLockout + " lần liên tiếp. Vui lòng dùng chính địa chỉ email đăng ký tài khoản để liên hệ đến email csdl.cuckinhtexaydung@moc.gov.vn. Quản trị viên sẽ xác minh thông tin và hỗ trợ.");
                                    }
                                    else
                                    {
                                        ModelState.AddModelError("", @"Tài khoản hoặc mật khẩu không đúng.");
                                    }
                                    if(lockOutUser.UserName != "Admin")
                                    {
                                        await _userManager.AccessFailedAsync(lockOutUser?.Id);
                                    }
                                }

                                //Code cập nhật sang db app
                                //using (var connNew = new SqlConnection(connectionApp))
                                //{
                                //    if (connNew.State == ConnectionState.Closed)
                                //    {
                                //        connNew.Open();
                                //    }
                                    var paramNew = new DynamicParameters();
                                    paramNew.Add("@UserName", lockOutUser.UserName);
                                    paramNew.Add("@AccessFailedCount", lockOutUser.AccessFailedCount);
                                    paramNew.Add("@IsBlocked", lockOutUser.isBlocked);

                                    conn.Execute("Account_Update_TrangThaiUser", paramNew, null, null, CommandType.StoredProcedure);
                                //}
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("", @"Tài khoản chưa được kích hoạt.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", @"Tài khoản không tồn tại");
                    }
                }
            }

            return View("Login", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangXuat()
        {
            IAuthenticationManager authenticationManager = HttpContext.GetOwinContext().Authentication;
            authenticationManager.SignOut();
            return RedirectToAction("IndexDinhMuc", "SearchDinhMuc");
        }

        //[Route("dang-ky.html")]
        //public ActionResult Register()
        //{

        //    ViewBag.ReturnUrl = "/dang-ky.html";            
        //    var listPhanMems = _phanMemRepository.GetMulti(x => x.Status && !x.Delete).ToList();
        //    var dieukhoan = _contactDetailRepository.GetAll().ToList();
        //    var model = new RegisterViewModel()
        //    {
        //        IsToChucCaNhan = false,
        //        PhanMems = Mapper.Map<List<PhanMem>, List<PhanMemViewModel>>(listPhanMems),
        //        DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan)
        //    };
        //    ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
        //    return View(model);
        //}

        [Route("dang-ky-ca-nhan.html")]
        public async Task<ActionResult> RegisterCaNhan()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ViewBag.ReturnUrl = "/dang-ky-ca-nhan.html";
                var listPhanMems = _phanMemRepository.GetMulti(x => x.Status && !x.Delete).ToList();
                var dieukhoan = _contactDetailRepository.GetAll().ToList();
                IEnumerable<TinhAppViewModel> listTinhThanh = await conn.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);

                IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);

                var model = new RegisterViewModel()
                {
                    IsToChucCaNhan = false,
                    PhanMems = Mapper.Map<List<PhanMem>, List<PhanMemViewModel>>(listPhanMems),
                    DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan),
                    PhamVi = listTinhThanh,
                    LinhVucHoatDong = listLinhVuc
                };
                ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
                ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyCaNhanUrl;
                return View(model);
            }
        }

        [Route("dang-ky-to-chuc.html")]
        public async Task<ActionResult> RegisterToChuc()
        {
            using (var conn = new SqlConnection(ConnectString))
            {

                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                IEnumerable<TinhAppViewModel> listTinhThanh = await conn.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);
                IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);

                ViewBag.ReturnUrl = "/dang-ky-to-chuc.html";
                var listPhanMems = _phanMemRepository.GetMulti(x => x.Status && !x.Delete).ToList();
                var dieukhoan = _contactDetailRepository.GetAll().ToList();
                var model = new RegisterViewModel()
                {
                    IsToChucCaNhan = true,
                    PhanMems = Mapper.Map<List<PhanMem>, List<PhanMemViewModel>>(listPhanMems),
                    DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan),
                    PhamVi = listTinhThanh,
                    LinhVucHoatDong = listLinhVuc
                };
                ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
                ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                ViewData["filethaydoiurl"] = dieukhoan.FirstOrDefault().FileMauThayDoiUrl;
                return View(model);
            }
        }

        //code đăng ký cũ
        #region
        //[Route("dang-ky.html")]
        //[HttpPost]
        //[CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã kiểm tra không đúng!")]
        //public async Task<ActionResult> Register(RegisterViewModel model, string returnUrl)
        //{
        //    if (model.IsToChucCaNhan == true)
        //    {
        //        ModelState.Remove("AnhCmndMatTruoc");
        //        ModelState.Remove("AnhCmndMatSau");
        //        ModelState.Remove("NgayCap");
        //        ModelState.Remove("NoiCap");
        //        ModelState.Remove("SoChungMinhThu");
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
        //        var request = new RestRequest(Method.PUT);
        //        request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
        //        request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
        //        request.AddParameter("password", ConfigHelper.GetByKey("Password"));
        //        request.AddParameter("grant_type", "password");
        //        IRestResponse response = client.Execute(request);

        //        HttpPostedFileBase anhCmndMatTruoc = model.AnhCmndMatTruoc;
        //        HttpPostedFileBase anhCmndMatSau = model.AnhCmndMatSau;
        //        HttpPostedFileBase tapTinDinhKem = model.TapTinDinhKem;
        //        HttpPostedFileBase tapAvatar = model.FileAvatar;
        //        model.AnhCmndMatTruoc = null;
        //        model.AnhCmndMatSau = null;
        //        model.TapTinDinhKem = null;



        //        var userByEmail = await _userManager.FindByEmailAsync(model.Email);

        //        if (userByEmail != null)
        //        {
        //            ModelState.AddModelError("email", @"Email đã tồn tại");
        //            return View("Register", model);
        //        }
        //        var userByUserName = await _userManager.FindByNameAsync(model.UserName);
        //        if (userByUserName != null)
        //        {
        //            ModelState.AddModelError("username", @"Tài khoản đã tồn tại");
        //            return View("Register", model);
        //        }
        //        var user = new AppUser()
        //        {
        //            UserName = model.UserName,
        //            Email = model.Email,
        //            EmailConfirmed = false,
        //            FullName = model.FullName,
        //            PhoneNumber = model.PhoneNumber,
        //            Address = model.Address,
        //            Gender = model.Gender,
        //            NguoiDaiDien = model.NguoiDaiDien,
        //            Status = false,
        //            IsSystem = false,
        //            CreatedDate = DateTime.Now,
        //            IsToChucCaNhan = model.IsToChucCaNhan,
        //            SoChungMinhThu = model.SoChungMinhThu,
        //            IsTaoBVDienDan = true,
        //            IsThongTinDuAn = false,
        //            IsHopDong = false,
        //            Fax = model.Fax,
        //            NgayCap = model.NgayCap,
        //            NoiCap = model.NoiCap,
        //            AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
        //            {
        //                IdPhanMem = item.Id
        //            }).ToList()
        //        };

        //        var userApp = new UserAppApi
        //        {
        //            UserName = model.UserName,
        //            Email = model.Email,
        //            Password = model.Password,
        //            EmailConfirmed = false,
        //            FullName = model.FullName,
        //            PhoneNumber = model.PhoneNumber,
        //            NguoiDaiDien = model.NguoiDaiDien,
        //            Address = model.Address,
        //            Gender = model.Gender,
        //            Status = false,
        //            IsSystem = false,
        //            IsTaoBVDienDan = true,
        //            IsThongTinDuAn = false,
        //            IsHopDong = false,
        //            CreatedDate = DateTime.Now,
        //            IsToChucCaNhan = model.IsToChucCaNhan,
        //            SoChungMinhThu = model.SoChungMinhThu,
        //            Fax = model.Fax,
        //            NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null,
        //            NoiCap = model.NoiCap,
        //            ThoiHanTaiKhoan = 0,
        //            AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
        //            {
        //                IdPhanMem = item.Id
        //            }).ToList(),
        //            AnhCmndMatTruoc = "",
        //            AnhCmndMatSau = "",
        //            TapTinDinhKem = ""
        //        };
        //        try
        //        {
        //            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
        //            patchUpload = patchUpload + "/DangKy/";
        //            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
        //            {
        //                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
        //            }
        //            if (anhCmndMatTruoc != null && anhCmndMatTruoc.ContentLength > 0)
        //            {
        //                string fileName = Path.GetFileName(anhCmndMatTruoc.FileName);
        //                fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
        //                string path = Path.Combine(Server.MapPath(patchUpload),
        //                    fileName);
        //                anhCmndMatTruoc.SaveAs(path);
        //                user.AnhCmndMatTruoc = patchUpload + fileName;
        //                userApp.AnhCmndMatTruoc = patchUpload + fileName;
        //            }

        //            if (anhCmndMatSau != null && anhCmndMatSau.ContentLength > 0)
        //            {
        //                string fileName = Path.GetFileName(anhCmndMatSau.FileName);
        //                fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
        //                string path = Path.Combine(Server.MapPath(patchUpload),
        //                    fileName);
        //                anhCmndMatSau.SaveAs(path);
        //                user.AnhCmndMatSau = patchUpload + fileName;
        //                userApp.AnhCmndMatSau = patchUpload + fileName;
        //            }

        //            if (tapTinDinhKem != null && tapTinDinhKem.ContentLength > 0)
        //            {
        //                string fileName = Path.GetFileName(tapTinDinhKem.FileName);
        //                fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
        //                string path = Path.Combine(Server.MapPath(patchUpload),
        //                    fileName);
        //                tapTinDinhKem.SaveAs(path);
        //                user.TapTinDinhKem = patchUpload + fileName;
        //                userApp.TapTinDinhKem = patchUpload + fileName;
        //            }

        //            if (tapAvatar != null && tapAvatar.ContentLength > 0)
        //            {
        //                string fileName = Path.GetFileName(tapAvatar.FileName);
        //                fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
        //                string path = Path.Combine(Server.MapPath(patchUpload),
        //                    fileName);
        //                tapAvatar.SaveAs(path);
        //                user.Avatar = patchUpload + fileName;
        //                userApp.Avatar = patchUpload + fileName;
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
        //            ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
        //            return View("Register", model);
        //        }

        //        if (response.StatusCode == HttpStatusCode.OK)
        //        {

        //            var jsonBody = new JavaScriptSerializer().Serialize(userApp);
        //            var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
        //            var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/add");
        //            var requestNew = new RestRequest(Method.POST);
        //            requestNew.AddHeader("content-type", "application/json");
        //            requestNew.AddHeader("authorization", "Bearer " + content.access_token);
        //            requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
        //            IRestResponse responseNew = clientNew.Execute(requestNew);
        //            if (responseNew.StatusCode != HttpStatusCode.OK)
        //            {
        //                ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
        //            }
        //        }
        //        else
        //        {
        //            ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
        //        }

        //        await _userManager.CreateAsync(user, model.Password);


        //        var adminUser = await _userManager.FindByEmailAsync(model.Email);
        //        if (adminUser != null)
        //            await _userManager.AddToRolesAsync(adminUser.Id);

        //        if (adminUser != null)
        //        {
        //            var callbackUrl = Url.Action("EmailConfirmed", "Account", new { userName = user.UserName }, protocol: Request.Url.Scheme);
        //            var conf = _cauHinhSiteRepository.GetAll().FirstOrDefault();
        //            string content = "<p>Kính gửi: " + model.FullName + " </p>";
        //            //content += "<p> Cảm ơn bạn đã đăng ký vào Cổng thông tin Cục Kinh Tế Xây Dựng</p>";
        //            content += conf.EmailKichHoat;
        //            content += "<p> Vui lòng <a href=\"" + callbackUrl + "\">Nhấn vào đây</a> để xác nhận email và chờ kiểm duyệt</p>";
        //            SendMail.Sendmail(model.Email, "Tài khoản đang chờ kích hoạt", content);
        //        }
        //        var dieukhoan = _contactDetailRepository.GetAll().ToList();
        //        model.DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan);
        //        ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
        //        ViewData["SuccessMsg"] = "Đăng ký thành công";
        //    }
        //    else
        //    {
        //        var dieukhoan = _contactDetailRepository.GetAll().ToList();
        //        model.DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan);
        //        ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
        //        // Reset the captcha if your app's workflow continues with the same view
        //        //MvcCaptcha.ResetCaptcha("SampleCaptcha");
        //        MvcCaptcha newcaptcha = new MvcCaptcha("SampleCaptcha");
        //        newcaptcha.Reset();
        //        ViewData["CaptchaErr"] = "Kiểm tra lại captcha";
        //        ViewData["SuccessMsg"] = null;
        //        return View("Register", model);
        //    }
        //    MvcCaptcha captcha = new MvcCaptcha("SampleCaptcha");
        //    captcha.Reset();
        //    return View("Register", model);
        //}
        #endregion

        private string GetUserNameFromName(string fullName, int loai)
        {
            var arr = fullName.Split(' ');
            string userName = "";
            if (loai == 0)
            {
                userName += NonUnicode(arr[arr.Length - 1]).ToLower();
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    userName += arr[i].Substring(0, 1).ToLower();
                }
            }
            else
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    userName += arr[i].Substring(0, 1).ToLower();
                }
            }
            var chars = "0123456789";
            var random = new Random();
            var result = new string(Enumerable.Repeat(chars, 6).Select(s => s[random.Next(s.Length)]).ToArray());
            userName += result;
            return userName;
        }

        public static string NonUnicode(string text)
        {
            string[] arr1 = new string[] { "á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ",
            "đ",
            "é","è","ẻ","ẽ","ẹ","ê","ế","ề","ể","ễ","ệ",
            "í","ì","ỉ","ĩ","ị",
            "ó","ò","ỏ","õ","ọ","ô","ố","ồ","ổ","ỗ","ộ","ơ","ớ","ờ","ở","ỡ","ợ",
            "ú","ù","ủ","ũ","ụ","ư","ứ","ừ","ử","ữ","ự",
            "ý","ỳ","ỷ","ỹ","ỵ",};
            string[] arr2 = new string[] { "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
            "d",
            "e","e","e","e","e","e","e","e","e","e","e",
            "i","i","i","i","i",
            "o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o","o",
            "u","u","u","u","u","u","u","u","u","u","u",
            "y","y","y","y","y",};
            for (int i = 0; i < arr1.Length; i++)
            {
                text = text.Replace(arr1[i], arr2[i]);
                text = text.Replace(arr1[i].ToUpper(), arr2[i].ToUpper());
            }
            return text;
        }

        [Route("dang-ky-ca-nhan.html")]
        [HttpPost]
        [CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã kiểm tra không đúng!")]
        public async Task<ActionResult> RegisterCaNhan(RegisterViewModel model, string returnUrl)
        {
            using(var conn = new SqlConnection(ConnectString))
            {
                if(conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }

                model.UserName = "cn." + GetUserNameFromName(model.FullName, 0); 
                IEnumerable<TinhAppViewModel> listTinhThanh = await conn.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);
                IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);
                model.PhamVi = listTinhThanh;
                model.LinhVucHoatDong = listLinhVuc;
                var dieukhoan = _contactDetailRepository.GetAll().ToList();

                if (ModelState.IsValid)
                {
                    var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                    request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                    request.AddParameter("grant_type", "password");
                    IRestResponse response = client.Execute(request);

                    HttpPostedFileBase anhCmndMatTruoc = model.AnhCmndMatTruoc;
                    HttpPostedFileBase anhCmndMatSau = model.AnhCmndMatSau;
                    HttpPostedFileBase tapTinDinhKem = model.TapTinDinhKem;
                    HttpPostedFileBase tapAvatar = model.FileAvatar;
                    model.AnhCmndMatTruoc = null;
                    model.AnhCmndMatSau = null;
                    model.TapTinDinhKem = null;


                    var userByEmail = await _userManager.FindByEmailAsync(model.Email);

                    if (userByEmail != null)
                    {
                        ModelState.AddModelError("email", @"Email đã tồn tại");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterCaNhan", model);
                    }
                    var userByUserName = await _userManager.FindByNameAsync(model.UserName);
                    if (userByUserName != null)
                    {
                        ModelState.AddModelError("username", @"Tài khoản đã tồn tại");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterCaNhan", model);
                    }
                    var userByCMT = _appUserRepository.CheckUserBySoCMT(model.SoChungMinhThu);
                    if(userByCMT)
                    {
                        ModelState.AddModelError("sochungminhthu", @"Số chứng minh thư đã tồn tại");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterCaNhan", model);
                    }
                    var user = new AppUser()
                    {
                        UserName = model.UserName,
                        Email = model.Email,
                        EmailConfirmed = false,
                        FullName = model.FullName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        Gender = model.Gender == null? true : model.Gender,
                        NguoiDaiDien = model.NguoiDaiDien,
                        Status = false,
                        IsSystem = false,
                        CreatedDate = DateTime.Now,
                        IsToChucCaNhan = false,
                        SoChungMinhThu = model.SoChungMinhThu,
                        IsTaoBVDienDan = true,
                        IsThongTinDuAn = false,
                        IsHopDong = false,
                        Fax = model.Fax,
                        NgayCap = model.NgayCap,
                        NoiCap = model.NoiCap,
                        BirthDay = model.BirthDay,
                        PhamViDiaDiem = model.PhamViDiaDiem,
                        IdLinhVucHoatDong = model.IdLinhVucHoatDong,
                        AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList()
                    };

                    //Phạm vi địa điểm bên db new = IdTinh bên db app
                    var userApp = new UserAppApi();
                    if (model.PhamViDiaDiem == null)
                    {
                        userApp.UserName = model.UserName;
                        userApp.Email = model.Email;
                        userApp.Password = model.Password;
                        userApp.EmailConfirmed = false;
                        userApp.FullName = model.FullName;
                        userApp.PhoneNumber = model.PhoneNumber;
                        userApp.NguoiDaiDien = model.NguoiDaiDien;
                        userApp.Address = model.Address;
                        userApp.Gender = model.Gender == null ? true : model.Gender;
                        userApp.Status = false;
                        userApp.IsSystem = false;
                        userApp.IsTaoBVDienDan = true;
                        userApp.IsThongTinDuAn = false;
                        userApp.IsHopDong = false;
                        userApp.CreatedDate = DateTime.Now;
                        userApp.IsToChucCaNhan = false;
                        userApp.SoChungMinhThu = model.SoChungMinhThu;
                        userApp.Fax = model.Fax;
                        userApp.NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null;
                        userApp.NoiCap = model.NoiCap;
                        userApp.BirthDay = model.BirthDay.HasValue ? Convert.ToDateTime(model.BirthDay).ToString("dd/MM/yyyy") : null;
                        userApp.IdTinh = null;
                        userApp.IdLinhVucHoatDong = model.IdLinhVucHoatDong;
                        userApp.ThoiHanTaiKhoan = 0;
                        userApp.AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList();
                        userApp.AnhCmndMatTruoc = "";
                        userApp.AnhCmndMatSau = "";
                        userApp.TapTinDinhKem = "";
                    } 
                    else
                    {
                        userApp.UserName = model.UserName;
                        userApp.Email = model.Email;
                        userApp.Password = model.Password;
                        userApp.EmailConfirmed = false;
                        userApp.FullName = model.FullName;
                        userApp.PhoneNumber = model.PhoneNumber;
                        userApp.NguoiDaiDien = model.NguoiDaiDien;
                        userApp.Address = model.Address;
                        userApp.Gender = model.Gender == null ? true : model.Gender;
                        userApp.Status = false;
                        userApp.IsSystem = false;
                        userApp.IsTaoBVDienDan = true;
                        userApp.IsThongTinDuAn = false;
                        userApp.IsHopDong = false;
                        userApp.CreatedDate = DateTime.Now;
                        userApp.IsToChucCaNhan = false;
                        userApp.SoChungMinhThu = model.SoChungMinhThu;
                        userApp.Fax = model.Fax;
                        userApp.NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null;
                        userApp.NoiCap = model.NoiCap;
                        userApp.BirthDay = model.BirthDay.HasValue ? Convert.ToDateTime(model.BirthDay).ToString("dd/MM/yyyy") : null;
                        userApp.IdTinh = Convert.ToInt32(model.PhamViDiaDiem);
                        userApp.IdLinhVucHoatDong = model.IdLinhVucHoatDong;
                        userApp.ThoiHanTaiKhoan = 0;
                        userApp.AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList();
                        userApp.AnhCmndMatTruoc = "";
                        userApp.AnhCmndMatSau = "";
                        userApp.TapTinDinhKem = "";
                    }
                    try
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/DangKy/";
                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                        }
                        if (anhCmndMatTruoc != null && anhCmndMatTruoc.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(anhCmndMatTruoc.FileName).Replace(" ", "_");
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            anhCmndMatTruoc.SaveAs(path);

                            string pathAPI = "D:\\DMDG_APP\\UploadedFiles\\DangKy\\" + fileName;
                            anhCmndMatTruoc.SaveAs(pathAPI);

                            user.AnhCmndMatTruoc = patchUpload + fileName;
                            userApp.AnhCmndMatTruoc = patchUpload + fileName;
                        }

                        if (anhCmndMatSau != null && anhCmndMatSau.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(anhCmndMatSau.FileName).Replace(" ", "_");
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            anhCmndMatSau.SaveAs(path);

                            string pathAPI = "D:\\DMDG_APP\\UploadedFiles\\DangKy\\" + fileName;
                            anhCmndMatSau.SaveAs(pathAPI);

                            user.AnhCmndMatSau = patchUpload + fileName;
                            userApp.AnhCmndMatSau = patchUpload + fileName;
                        }

                        if (tapTinDinhKem != null && tapTinDinhKem.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(tapTinDinhKem.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            tapTinDinhKem.SaveAs(path);

                            string pathAPI = "D:\\DMDG_APP\\UploadedFiles\\DangKy\\" + fileName;
                            tapTinDinhKem.SaveAs(pathAPI);

                            user.TapTinDinhKem = patchUpload + fileName;
                            userApp.TapTinDinhKem = patchUpload + fileName;
                        }

                        if (tapAvatar != null && tapAvatar.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(tapAvatar.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            tapAvatar.SaveAs(path);
                            user.Avatar = patchUpload + fileName;
                            userApp.Avatar = patchUpload + fileName;
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterCaNhan", model);
                    }

                    if (response.StatusCode == HttpStatusCode.OK)
                    {

                        var jsonBody = new JavaScriptSerializer().Serialize(userApp);
                        var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                        var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/add");
                        var requestNew = new RestRequest(Method.POST);
                        requestNew.AddHeader("content-type", "application/json");
                        requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                        requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                        IRestResponse responseNew = clientNew.Execute(requestNew);
                        if (responseNew.StatusCode != HttpStatusCode.OK)
                        {
                            ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                    }

                    await _userManager.CreateAsync(user, model.Password);


                    var adminUser = await _userManager.FindByEmailAsync(model.Email);
                    if (adminUser != null)
                        await _userManager.AddToRolesAsync(adminUser.Id);

                    ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                    ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                    ViewData["SuccessMsg"] = "Đăng ký thành công";
                    TempData["SuccessMsg"] = "OK";
                }
                else
                {
                    model.DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan);
                    ViewData["dieukhoandangky"] = model.DieuKhoan.FirstOrDefault().DieuKhoanDangKy;
                    ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                    // Reset the captcha if your app's workflow continues with the same view
                    //MvcCaptcha.ResetCaptcha("SampleCaptcha");
                    MvcCaptcha newcaptcha = new MvcCaptcha("SampleCaptcha");
                    newcaptcha.Reset();
                    var checkErr = (from item in ModelState
                                    where item.Key == "CaptchaCode"
                                    select item.Value).ToList();
                    if (checkErr.Count() > 0)
                    {
                        if (checkErr.FirstOrDefault().Errors != null)
                        {
                            ViewData["CaptchaErr"] = "Kiểm tra lại captcha";
                        }
                    }
                    ViewData["SuccessMsg"] = null;
                    TempData["SuccessMsg"] = null;
                    return View("RegisterCaNhan", model);
                }
                MvcCaptcha captcha = new MvcCaptcha("SampleCaptcha");
                captcha.Reset();
                return View("RegisterCaNhan", model);
            }
            
        }

        [Route("dang-ky-to-chuc.html")]
        [HttpPost]
        [CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã kiểm tra không đúng!")]
        public async Task<ActionResult> RegisterToChuc(RegisterViewModel model, string returnUrl)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                ModelState.Remove("AnhCmndMatTruoc");
                ModelState.Remove("AnhCmndMatSau");

                model.UserName = "tc." + GetUserNameFromName(model.FullName, 1);
                IEnumerable<TinhAppViewModel> listTinhThanh = await conn.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);
                IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);
                model.LinhVucHoatDong = listLinhVuc;
                model.PhamVi = listTinhThanh;
                var dieukhoan = _contactDetailRepository.GetAll().ToList();

                if (ModelState.IsValid)
                {

                    var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                    var request = new RestRequest(Method.PUT);
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                    request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                    request.AddParameter("grant_type", "password");
                    IRestResponse response = client.Execute(request);

                    HttpPostedFileBase anhCmndMatTruoc = model.AnhCmndMatTruoc;
                    HttpPostedFileBase anhCmndMatSau = model.AnhCmndMatSau;
                    HttpPostedFileBase tapTinDinhKem = model.TapTinDinhKem;
                    HttpPostedFileBase tapAvatar = model.FileAvatar;
                    model.AnhCmndMatTruoc = null;
                    model.AnhCmndMatSau = null;


                    var userByEmail = await _userManager.FindByEmailAsync(model.Email);

                    if (userByEmail != null)
                    {
                        ModelState.AddModelError("email", @"Email đã tồn tại");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterToChuc", model);
                    }
                    var userByUserName = await _userManager.FindByNameAsync(model.UserName);
                    if (userByUserName != null)
                    {
                        ModelState.AddModelError("username", @"Tài khoản đã tồn tại");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterToChuc", model);
                    }
                    var user = new AppUser()
                    {
                        UserName = model.UserName,
                        Email = model.Email,
                        EmailConfirmed = false,
                        FullName = model.FullName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        Gender = model.Gender == null ? true : model.Gender,
                        NguoiDaiDien = model.NguoiDaiDien,
                        Status = false,
                        IsSystem = false,
                        CreatedDate = DateTime.Now,
                        IsToChucCaNhan = true,
                        IsThongTinDuAn = false,
                        IsHopDong = false,
                        SoChungMinhThu = model.SoChungMinhThu,
                        IsTaoBVDienDan = true,
                        Fax = model.Fax,
                        NgayCap = model.NgayCap,
                        NoiCap = model.NoiCap,
                        IdLinhVucHoatDong = model.IdLinhVucHoatDong,
                        PhamViDiaDiem = model.PhamViDiaDiem,
                        BirthDay = model.BirthDay,
                        EmailNguoiDaiDien = model.EmailNguoiDaiDien,
                        AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList(),
                        ChucVuNguoiDaiDien = model.ChucVuNguoiDaiDien,
                        HoTenNguoiQuanLy = model.HoTenNguoiQuanLy,
                        ChucVuNguoiQuanLy = model.ChucVuNguoiQuanLy,
                        DonViPhongBan = model.DonViPhongBan,
                        DienThoaiNguoiQuanLy = model.DienThoaiNguoiQuanLy 
                    };

                    //Phạm vi địa điểm bên db new = IdTinh bên db app
                    var userApp = new UserAppApi();
                    if(model.PhamViDiaDiem == null)
                    {
                        userApp.UserName = model.UserName;
                        userApp.Email = model.Email;
                        userApp.Password = model.Password;
                        userApp.EmailConfirmed = false;
                        userApp.FullName = model.FullName;
                        userApp.PhoneNumber = model.PhoneNumber;
                        userApp.NguoiDaiDien = model.NguoiDaiDien;
                        userApp.Address = model.Address;
                        userApp.Gender = model.Gender == null ? true : model.Gender;
                        userApp.Status = false;
                        userApp.IsSystem = false;
                        userApp.IsTaoBVDienDan = true;
                        userApp.CreatedDate = DateTime.Now;
                        userApp.IsToChucCaNhan = true;
                        userApp.IsThongTinDuAn = false;
                        userApp.IsHopDong = false;
                        //userApp.SoChungMinhThu = model.NewSoChungMinhThu;
                        userApp.SoChungMinhThu = model.SoChungMinhThu;
                        userApp.Fax = model.Fax;
                        //userApp.NgayCap = model.NewNgayCap.HasValue ? Convert.ToDateTime(model.NewNgayCap).ToString("dd/MM/yyyy") : null;
                        userApp.NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null;
                        userApp.NoiCap = model.NoiCap;
                        userApp.IdLinhVucHoatDong = model.IdLinhVucHoatDong;
                        userApp.IdTinh = null;
                        userApp.BirthDay = model.BirthDay.HasValue ? Convert.ToDateTime(model.BirthDay).ToString("dd/MM/yyyy") : null;
                        userApp.ThoiHanTaiKhoan = 0;
                        userApp.AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList();
                        userApp.AnhCmndMatTruoc = "";
                        userApp.AnhCmndMatSau = "";
                        userApp.TapTinDinhKem = "";
                        userApp.EmailNguoiDaiDien = model.EmailNguoiDaiDien;
                        userApp.ChucVuNguoiDaiDien = model.ChucVuNguoiDaiDien;
                        userApp.HoTenNguoiQuanLy = model.HoTenNguoiQuanLy;
                        userApp.ChucVuNguoiQuanLy = model.ChucVuNguoiQuanLy;
                        userApp.DonViPhongBan = model.DonViPhongBan;
                        userApp.DienThoaiNguoiQuanLy = model.DienThoaiNguoiQuanLy;
                    }
                    else
                    {
                        userApp.UserName = model.UserName;
                        userApp.Email = model.Email;
                        userApp.Password = model.Password;
                        userApp.EmailConfirmed = false;
                        userApp.FullName = model.FullName;
                        userApp.PhoneNumber = model.PhoneNumber;
                        userApp.NguoiDaiDien = model.NguoiDaiDien;
                        userApp.Address = model.Address;
                        userApp.Gender = model.Gender == null ? true : model.Gender;
                        userApp.Status = false;
                        userApp.IsSystem = false;
                        userApp.IsTaoBVDienDan = true;
                        userApp.CreatedDate = DateTime.Now;
                        userApp.IsToChucCaNhan = true;
                        userApp.IsThongTinDuAn = false;
                        userApp.IsHopDong = false;
                        userApp.SoChungMinhThu = model.SoChungMinhThu;
                        userApp.Fax = model.Fax;
                        userApp.NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null;
                        userApp.NoiCap = model.NoiCap;
                        userApp.IdLinhVucHoatDong = model.IdLinhVucHoatDong;
                        userApp.IdTinh = Convert.ToInt32(model.PhamViDiaDiem);
                        userApp.BirthDay = model.BirthDay.HasValue ? Convert.ToDateTime(model.BirthDay).ToString("dd/MM/yyyy") : null;
                        userApp.ThoiHanTaiKhoan = 0;
                        userApp.AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                        {
                            IdPhanMem = item.Id,
                            RegiterFromWeb = true
                        }).ToList();
                        userApp.AnhCmndMatTruoc = "";
                        userApp.AnhCmndMatSau = "";
                        userApp.TapTinDinhKem = "";
                        userApp.EmailNguoiDaiDien = model.EmailNguoiDaiDien;
                        userApp.ChucVuNguoiDaiDien = model.ChucVuNguoiDaiDien;
                        userApp.HoTenNguoiQuanLy = model.HoTenNguoiQuanLy;
                        userApp.ChucVuNguoiQuanLy = model.ChucVuNguoiQuanLy;
                        userApp.DonViPhongBan = model.DonViPhongBan;
                        userApp.DienThoaiNguoiQuanLy = model.DienThoaiNguoiQuanLy;
                    }

                    #region code user app cũ
                    //var userApp = new UserAppApi
                    //{
                    //    UserName = model.UserName,
                    //    Email = model.Email,
                    //    Password = model.Password,
                    //    EmailConfirmed = false,
                    //    FullName = model.FullName,
                    //    PhoneNumber = model.PhoneNumber,
                    //    NguoiDaiDien = model.NguoiDaiDien,
                    //    Address = model.Address,
                    //    Gender = model.Gender,
                    //    Status = false,
                    //    IsSystem = false,
                    //    IsTaoBVDienDan = true,
                    //    CreatedDate = DateTime.Now,
                    //    IsToChucCaNhan = true,
                    //    IsThongTinDuAn = false,
                    //    IsHopDong = false,
                    //    SoChungMinhThu = model.SoChungMinhThu,
                    //    Fax = model.Fax,
                    //    NgayCap = model.NgayCap.HasValue ? Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy") : null,
                    //    NoiCap = model.NoiCap,
                    //    IdLinhVucHoatDong = model.IdLinhVucHoatDong,
                    //    IdTinh = Convert.ToInt32(model.PhamViDiaDiem),
                    //    BirthDay = model.BirthDay.HasValue ? Convert.ToDateTime(model.BirthDay).ToString("dd/MM/yyyy") : null,
                    //    ThoiHanTaiKhoan = 0,
                    //    AppUserPhanMems = model.PhanMems.Where(x => x.Checked).Select(item => new AppUserPhanMem()
                    //    {
                    //        IdPhanMem = item.Id
                    //    }).ToList(),
                    //    AnhCmndMatTruoc = "",
                    //    AnhCmndMatSau = "",
                    //    TapTinDinhKem = ""
                    //};
                    #endregion
                    try
                    {
                        string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                        patchUpload = patchUpload + "/DangKy/";
                        if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                        {
                            Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                        }
                        if (anhCmndMatTruoc != null && anhCmndMatTruoc.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(anhCmndMatTruoc.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            anhCmndMatTruoc.SaveAs(path);
                            user.AnhCmndMatTruoc = patchUpload + fileName;
                            userApp.AnhCmndMatTruoc = patchUpload + fileName;
                        }

                        if (anhCmndMatSau != null && anhCmndMatSau.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(anhCmndMatSau.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            anhCmndMatSau.SaveAs(path);
                            user.AnhCmndMatSau = patchUpload + fileName;
                            userApp.AnhCmndMatSau = patchUpload + fileName;
                        }

                        if (tapTinDinhKem != null && tapTinDinhKem.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(tapTinDinhKem.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            tapTinDinhKem.SaveAs(path);

                            string pathAPI = "D:\\DMDG_APP\\UploadedFiles\\DangKy\\" + fileName;
                            tapTinDinhKem.SaveAs(pathAPI);

                            user.TapTinDinhKem = patchUpload + fileName;
                            userApp.TapTinDinhKem = patchUpload + fileName;
                        }

                        if (tapAvatar != null && tapAvatar.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(tapAvatar.FileName);
                            fileName = model.UserName + "_" + DateTime.Now.ToString("yyyyMMdd") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileName);
                            tapAvatar.SaveAs(path);
                            user.Avatar = patchUpload + fileName;
                            userApp.Avatar = patchUpload + fileName;
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                        ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                        ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                        return View("RegisterToChuc", model);
                    }

                    if (response.StatusCode == HttpStatusCode.OK)
                    {

                        var jsonBody = new JavaScriptSerializer().Serialize(userApp);
                        var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                        var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/add");
                        var requestNew = new RestRequest(Method.POST);
                        requestNew.AddHeader("content-type", "application/json");
                        requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                        requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                        IRestResponse responseNew = clientNew.Execute(requestNew);
                        if (responseNew.StatusCode != HttpStatusCode.OK)
                        {
                            ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("email", @"Lỗi đăng ký tài khoản");
                    }

                    await _userManager.CreateAsync(user, model.Password);


                    var adminUser = await _userManager.FindByEmailAsync(model.Email);
                    if (adminUser != null)
                        await _userManager.AddToRolesAsync(adminUser.Id);

                    //if (adminUser != null)
                    //{
                    //    var callbackUrl = Url.Action("EmailConfirmed", "Account", new { userName = user.UserName }, protocol: Request.Url.Scheme);
                    //    var conf = _cauHinhSiteRepository.GetAll().FirstOrDefault();
                    //    string content = "<p>Kính gửi: " + model.FullName + " </p>";
                    //    content += conf.EmailKichHoat;
                    //    content += "<p> Vui lòng <a href=\"" + callbackUrl + "\">Nhấn vào đây</a> để xác nhận email và chờ kiểm duyệt</p>";
                    //    SendMail.Sendmail(model.Email, "Tài khoản đang chờ kích hoạt", content);
                    //}
                    model.DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan);
                    ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                    ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                    ViewData["SuccessMsg"] = "Đăng ký thành công";
                    TempData["SuccessMsg"] = "OK";
                }
                else
                {
                    model.DieuKhoan = Mapper.Map<List<PortalContactDetail>, List<PortalContactDetailViewModel>>(dieukhoan);
                    ViewData["dieukhoandangky"] = dieukhoan.FirstOrDefault().DieuKhoanDangKy;
                    ViewData["filemauurl"] = dieukhoan.FirstOrDefault().FileMauDangKyUrl;
                    // Reset the captcha if your app's workflow continues with the same view
                    //MvcCaptcha.ResetCaptcha("SampleCaptcha");
                    MvcCaptcha newcaptcha = new MvcCaptcha("SampleCaptcha");
                    newcaptcha.Reset();
                    var checkErr = (from item in ModelState
                                   where item.Key == "CaptchaCode"
                                   select item.Value).ToList();
                    if(checkErr.Count() > 0)
                    {
                        if (checkErr.FirstOrDefault().Errors != null )
                        {
                            ViewData["CaptchaErr"] = "Kiểm tra lại captcha";
                        }
                    }
                    ViewData["SuccessMsg"] = null;
                    TempData["SuccessMsg"] = null;
                    return View("RegisterToChuc", model);
                }
                MvcCaptcha captcha = new MvcCaptcha("SampleCaptcha");
                captcha.Reset();
                return View("RegisterToChuc", model);
            }
        }

        //SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();
        [Route("thong-tin-tai-khoan.html")]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> SuaThongTin(TaiKhoanViewModel model)
        {
            if (ModelState.IsValid)
            {
                using(var connNEw = new SqlConnection(connectionAppNew))
                {
                    if(connNEw.State == ConnectionState.Closed)
                    {
                        connNEw.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@Address", model.Address);
                    paramaters.Add("@FullName", model.FullName);
                    paramaters.Add("@PhoneNumber", model.PhoneNumber);
                    paramaters.Add("@BirthDay", model.BirthDay);
                    paramaters.Add("@Gender", model.Gender == true ? 1 : 0);
                    paramaters.Add("@SoChungMinhThu", model.SoChungMinhThu);
                    paramaters.Add("@NgayCap", model.NgayCap);
                    paramaters.Add("@NoiCap", model.NoiCap);
                    paramaters.Add("@Skype", model.Skype);
                    paramaters.Add("@Facebook", model.Facebook);
                    paramaters.Add("@Twitter", model.Twitter);
                    paramaters.Add("@UserName", model.UserName);
                    paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                    paramaters.Add("@ChucVuNguoiDaiDien", model.ChucVuNguoiDaiDien);
                    paramaters.Add("@EmailNguoiDaiDien", model.EmailNguoiDaiDien);
                    paramaters.Add("@HoTenNguoiQuanLy", model.HoTenNguoiQuanLy);
                    paramaters.Add("@DonViPhongBan", model.DonViPhongBan);
                    paramaters.Add("@ChucVuNguoiQuanLy", model.ChucVuNguoiQuanLy);
                    paramaters.Add("@DienThoaiNguoiQuanLy", model.DienThoaiNguoiQuanLy);
                    paramaters.Add("@PhamViDiaDiem", model.PhamViDiaDiem);
                    try
                    {
                        if (model.TapTins != null)
                        {
                            if (model.TapTins[0] != null)
                            {
                                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                                patchUpload = patchUpload + "/UploadedFiles/Avatars/";
                                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                                {
                                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                                }
                                HttpPostedFileBase file = model.TapTins[0];
                                string fileName = Path.GetFileName(file.FileName);
                                var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                                string path = Path.Combine(Server.MapPath(patchUpload), fileNamenew);
                                file.SaveAs(path);

                                paramaters.Add("@Avatar", patchUpload + fileNamenew);
                            }
                            else
                            {
                                paramaters.Add("@Avatar", model.Avatar);
                            }
                        }
                        else
                        {
                                paramaters.Add("@Avatar", model.Avatar);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }

                    try
                    {
                        await connNEw.ExecuteAsync("AppUser_Update_App", paramaters, null, 1800,
                            CommandType.StoredProcedure);
                    }catch(Exception ex)
                    {
                        string aaa = ex.ToString();
                    }
                }
                using (var conn = new SqlConnection(connectionApp))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@Address", model.Address);
                    paramaters.Add("@FullName", model.FullName);
                    paramaters.Add("@PhoneNumber", model.PhoneNumber);
                    paramaters.Add("@BirthDay", model.BirthDay);
                    paramaters.Add("@Gender", model.Gender == true ? 1:0);
                    paramaters.Add("@SoChungMinhThu", model.SoChungMinhThu);
                    paramaters.Add("@NgayCap", model.NgayCap);
                    paramaters.Add("@NoiCap", model.NoiCap);
                    paramaters.Add("@Skype", model.Skype);
                    paramaters.Add("@Facebook", model.Facebook);
                    paramaters.Add("@Twitter", model.Twitter);
                    paramaters.Add("@UserName", model.UserName);
                    paramaters.Add("@UpdatedBy", User.Identity.GetUserId());
                    paramaters.Add("@ChucVuNguoiDaiDien", model.ChucVuNguoiDaiDien);
                    paramaters.Add("@EmailNguoiDaiDien", model.EmailNguoiDaiDien);
                    paramaters.Add("@HoTenNguoiQuanLy", model.HoTenNguoiQuanLy);
                    paramaters.Add("@DonViPhongBan", model.DonViPhongBan);
                    paramaters.Add("@ChucVuNguoiQuanLy", model.ChucVuNguoiQuanLy);
                    paramaters.Add("@DienThoaiNguoiQuanLy", model.DienThoaiNguoiQuanLy);
                    paramaters.Add("@PhamViDiaDiem", model.PhamViDiaDiem);

                    try
                    {
                        if (model.TapTins != null)
                        {
                            if (model.TapTins[0] != null) { 
                                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                                patchUpload = patchUpload + "/UploadedFiles/Avatars/";
                                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                                {
                                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                                }
                                HttpPostedFileBase file = model.TapTins[0];
                                string fileName = Path.GetFileName(file.FileName);
                                var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                                string path = Path.Combine(Server.MapPath(patchUpload), fileNamenew);
                                file.SaveAs(path);

                                paramaters.Add("@Avatar", patchUpload + fileNamenew);
                            }
                            else
                            {
                                paramaters.Add("@Avatar", model.Avatar);
                            }
                        }
                        else
                        {
                                paramaters.Add("@Avatar", model.Avatar);
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }



                    await conn.ExecuteAsync("Account_Update_ByUserName", paramaters, null, 1800,
                        CommandType.StoredProcedure);
                    ViewData["SuccessMsg"] = "Cập nhật thông tin thành công!";
                    TempData["SuccessMsg"] = "Cập nhật thông tin thành công!";

                    // ghi log
                    string str = "Cổng thông tin -> Sửa thông tin Tài khoản|1|" + model.UserName + "|" + DateTime.Now + "|" + User.Identity.GetUserId();
                    var paramaterLogs = new DynamicParameters();
                    paramaters.Add("@data", str);
                    try
                    {
                        await conn.ExecuteAsync("HeThong_GhiNhatKy", paramaters, null, null, CommandType.StoredProcedure);
                    }
                    catch (Exception ex)
                    {
                        var aaaaaa = ex.ToString();
                    }
                    //---------------------------------------------------

                    var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                    request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                    request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                    request.AddParameter("grant_type", "password");
                    IRestResponse response = client.Execute(request);
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var jsonBody = new JavaScriptSerializer().Serialize(new
                        {
                            Title = "Sửa thông tin Tài khoản",
                            Content = model.UserName,
                            Link = model.IsToChucCaNhan ? "/main/system/user/taikhoantochuc" : "/main/system/user/taikhoancanhan",
                            CreatedDate = DateTime.Now,
                            CreatedBy = User.Identity.GetUserId(),
                            Status = 1
                        });
                        var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                        var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/thongbao/add");
                        var requestNew = new RestRequest(Method.POST);
                        requestNew.AddHeader("content-type", "application/json");
                        requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                        requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                        IRestResponse responseNew = clientNew.Execute(requestNew);
                    }

                    var paramater1s = new DynamicParameters();
                    paramater1s.Add("@UserName", User.Identity.Name);
                    var taiKhoan = await conn.QueryAsync<TaiKhoanViewModel>("Account_ByUserName", paramater1s, null, 1800, CommandType.StoredProcedure);
                    var tk = taiKhoan.FirstOrDefault();
                    using (var conn1 = new SqlConnection(ConnectString))
                    {

                        if (conn1.State == ConnectionState.Closed)
                        {
                            await conn1.OpenAsync();
                        }

                        IEnumerable<TinhAppViewModel> listTinhThanh = await conn1.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);
                        IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn1.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);
                        tk.PhamVi = listTinhThanh;
                        tk.LinhVucHoatDong = listLinhVuc;
                    }
                    return View("ThongTinTaiKhoan", tk);
                }
            }
            return View("ThongTinTaiKhoan", model);
        }

        [Authorize]
        [Route("thong-tin-tai-khoan.html")]
        public async Task<ActionResult> SuaThongTin()
        {
           
                
            using (var connapp = new SqlConnection(connectionApp))
            {

                if (connapp.State == ConnectionState.Closed)
                {
                    connapp.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@UserName", User.Identity.Name);
                var taiKhoan = await connapp.QueryAsync<TaiKhoanViewModel>("Account_ByUserName", paramaters, null, 1800, CommandType.StoredProcedure);
                TaiKhoanViewModel tk = taiKhoan.FirstOrDefault();
                using (var conn = new SqlConnection(ConnectString))
                {

                    if (conn.State == ConnectionState.Closed)
                    {
                        await conn.OpenAsync();
                    }

                    IEnumerable<TinhAppViewModel> listTinhThanh = await conn.QueryAsync<TinhAppViewModel>("GetTinhAppForCreateUser", null, null, null, CommandType.StoredProcedure);
                    IEnumerable<LinhVucHoatDongViewModel> listLinhVuc = await conn.QueryAsync<LinhVucHoatDongViewModel>("GetLinhVucHoatDong_DbApp", null, null, null, CommandType.StoredProcedure);
                    tk.PhamVi = listTinhThanh;
                    tk.LinhVucHoatDong = listLinhVuc;
                }
                return View("ThongTinTaiKhoan", tk);
            }
        }

        public ActionResult PrintHtml()
        {
            var model = Mapper.Map<AppUser, TaiKhoanViewModel>(_userManager.FindById(User.Identity.GetUserId()));
            string strHtml = "";
            if (model.IsToChucCaNhan)
            {
                model.SoChungMinhThu = "";
                model.NgayCap = new DateTime();
                model.NoiCap = "";
            }

            strHtml = System.IO.File.ReadAllText(Server.MapPath("/assets/Template/mauin.html"));
            strHtml = strHtml.Replace("{Ngay}", DateTime.Now.Day.ToString());
            strHtml = strHtml.Replace("{Thang}", DateTime.Now.Month.ToString());
            strHtml = strHtml.Replace("{Nam}", DateTime.Now.Year.ToString());
            strHtml = strHtml.Replace("{FullName}", model.FullName);
            strHtml = strHtml.Replace("{SoCMTND}", model.SoChungMinhThu);
            strHtml = strHtml.Replace("{NgayCap}", model.NgayCap == null?"": Convert.ToDateTime(model.NgayCap).ToString("dd/MM/yyyy"));
            strHtml = strHtml.Replace("{NoiCap}", model.NoiCap);
            strHtml = strHtml.Replace("{DiaChi}", model.Address);
            strHtml = strHtml.Replace("{DienThoai}", model.PhoneNumber);
            strHtml = strHtml.Replace("{Email}", model.Email);
            strHtml = strHtml.Replace("{Fax}", model.Fax);
            strHtml = strHtml.Replace("{DanhMucNoiDung}", model.DanhMucNoiDung);
            strHtml = strHtml.Replace("{TuNgay}", model.KhaiThacTuNgay == null?"": model.KhaiThacTuNgay.GetValueOrDefault().ToString("dd/MM/yyyy"));
            strHtml = strHtml.Replace("{DenNgay}", model.KhaiThacDenNgay == null ? "" : model.KhaiThacDenNgay.GetValueOrDefault().ToString("dd/MM/yyyy"));
            strHtml = strHtml.Replace("{IsNhanThongTinSoLieu}", model.IsNhanThongTinSoLieu? "checked":"");
            strHtml = strHtml.Replace("{IsKhaiThacQuaInternet}", model.IsKhaiThacQuaInternet ? "checked" : "");
            strHtml = strHtml.Replace("{IsNhanQuaBuiDien}", model.IsNhanQuaBuiDien ? "checked" : "");
            strHtml = strHtml.Replace("{IsNhanQuaCongVan}", model.IsNhanQuaCongVan ? "checked" : "");
            strHtml = strHtml.Replace("{IsNhanQuaEmail}", model.IsNhanQuaEmail ? "checked" : "");
            strHtml = strHtml.Replace("{IsNhanQuaFax}", model.IsNhanQuaFax ? "checked" : "");
            strHtml = strHtml.Replace("{IsNhanTrucTiep}", model.IsNhanTrucTiep ? "checked" : "");
            model.PrintNoiDung = strHtml;

            return View(model);
        }

        //[HttpPost]
        //[AllowAnonymous]
        //[ValidateAntiForgeryToken]
        //public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        //{

        //    if (ModelState.IsValid)
        //    {
        //        // Get the information about the user from the external login provider
        //        var info = await AuthenticationManager.GetExternalLoginInfoAsync();
        //        if (info == null)
        //        {
        //            return View("ExternalLoginFailure");
        //        }
        //        var user = new AppUser { UserName = model.Email, Email = model.Email };
        //        var result = await UserManager.CreateAsync(user);
        //        if (result.Succeeded)
        //        {
        //            result = await UserManager.AddLoginAsync(user.Id, info.Login);
        //            if (result.Succeeded)
        //            {
        //                await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
        //                return RedirectToLocal(returnUrl);
        //            }
        //        }
        //        AddErrors(result);
        //    }

        //    ViewBag.ReturnUrl = returnUrl;
        //    return View(model);
        //}

        #region Helpers
        //// Used for XSRF protection when adding external logins
        //private const string XsrfKey = "XsrfId";

        //private IAuthenticationManager AuthenticationManager
        //{
        //    get
        //    {
        //        return HttpContext.GetOwinContext().Authentication;
        //    }
        //}

        //private void AddErrors(IdentityResult result)
        //{
        //    foreach (var error in result.Errors)
        //    {
        //        ModelState.AddModelError("", error);
        //    }
        //}

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            //public override void ExecuteResult(ControllerContext context)
            //{
            //    var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
            //    if (UserId != null)
            //    {
            //        properties.Dictionary[XsrfKey] = UserId;
            //    }
            //    context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            //}
        }
        #endregion

        [Route("lay-lai-mat-khau.html")]
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [Route("lay-lai-mat-khau.html")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByEmailAsync(model.Email);
                if (user == null || !(await UserManager.IsEmailConfirmedAsync(user.Id)))
                {
                    ModelState.AddModelError("", @"Địa chỉ email không tồn tại.");
                    return View("ForgotPassword");
                }
                if (!user.Status)
                {
                    ModelState.AddModelError("", @"Tài khoản chưa được kích hoạt.");
                    return View("ForgotPassword");
                }

                var conf = _cauHinhSiteRepository.GetAll().FirstOrDefault();

                var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                string code = await userManager.GeneratePasswordResetTokenAsync(user.Id);
                var callbackUrl = Url.Action("ResetPassword", "Account", new ResetPasswordViewModel(){ Id = user.Id, Code = code , Email = user.Email}, protocol: Request.Url.Scheme);
                string content = "<p>Kính gửi: " + user.FullName + "</p>";
                content += "<p>Bạn nhận được thư này vì chúng tôi nhận được yêu cầu đặt lại mật khẩu cho tài khoản của bạn.</p>";
                content += "<p>Vui lòng <a href =\"" + callbackUrl + "\">Nhấn vào đây</a> để đặt lại mật khẩu.</p>";
                content += conf.EmailDoiMatKhau;
                SendMail.Sendmail(model.Email, "Đặt lại mật khẩu", content);
                return RedirectToAction("ForgotPasswordConfirmation", "Account");

            }
            ModelState.AddModelError("", @"Bạn chưa nhập địa chỉ email.");
            return View("ForgotPassword");
        }

        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        public ActionResult ResetPassword(string Code, string Id, string Email)
        {
            return ((Code == null) && (Id == null) && (Email == null)) ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await UserManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                ModelState.AddModelError("", @"Địa chỉ mail không đúng.");
                return RedirectToAction("ResetPassword", "Account");
            }  
            var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var result = await userManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            //var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
            request.AddParameter("password", ConfigHelper.GetByKey("Password"));
            request.AddParameter("grant_type", "password");
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                var jsonBody = new JavaScriptSerializer().Serialize(new ResetPasswordViewModel()
                {
                    Email = user.Email,
                    Password = model.Password,
                    Code = content.access_token,
                    Id = model.Id
                });
                var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/ResetPass");
                var requestNew = new RestRequest(Method.PUT);
                requestNew.AddHeader("content-type", "application/json");
                requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                IRestResponse responseNew = clientNew.Execute(requestNew);
                if (responseNew.StatusCode == HttpStatusCode.OK)
                {
                    ViewBag.SuccessMsg = "OK";
                    return RedirectToAction("ResetPasswordConfirmation", "Account");
                }
                else
                {
                    AddErrors(IdentityResult.Failed());
                }
            }
            else
            {
                AddErrors(IdentityResult.Failed());
            }
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            AddErrors(result);
            return View();
        }


        public ActionResult EmailConfirmed()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> EmailConfirmed(string userName)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var user = UserManager.FindByName(userName);
            if (user != null)
            {
                user.EmailConfirmed = true;
                UserManager.Update(user);
                _unitOfWork.Commit();

                using (var conn = new SqlConnection(connectionApp))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    var paramaters = new DynamicParameters();
                    paramaters.Add("@UserName", userName);
                    await conn.ExecuteAsync("Account_ConfirmEmail", paramaters, null, 1800, CommandType.StoredProcedure);
                    ModelState.Clear();
                    var conf = _cauHinhSiteRepository.GetAll().FirstOrDefault();
                    ViewData["SuccessMsg"] = conf.ThongBaoXacThuc;
                    TempData["SuccessMsg"] = conf.ThongBaoXacThuc;
                    //"<div style='color: red; text-align: center; font-weight: bold; padding-bottom: 5px;'>Xác nhận địa chỉ email thành công!<br />Bạn vui lòng đợi Hệ thống kích hoạt tài khoản và gửi email thông tin tài khoản để bạn đăng nhập Hệ thống</div>";
                    return View("EmailOk");
                }
            }
            else
            {
                ViewData["SuccessMsg"] = "Không tìm thấy tài khoản!";
                TempData["SuccessMsg"] = "Không tìm thấy tài khoản!";
                return View();
            }
        }

        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        [Route("mat-khau-va-bao-mat.html")]
        [HttpGet]
        [Authorize]
        public ActionResult DoiMatKhau()
        {
            return View();
        }

        [Route("mat-khau-va-bao-mat.html")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<ActionResult> DoiMatKhau(DoiMatKhauViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await UserManager.FindByNameAsync(User.Identity.Name);

           
            if (user == null)
            {
                // Don't reveal that the user does not exist
                ModelState.AddModelError("CustomError", @"Mật khẩu cũ không đúng không đúng.");
                return RedirectToAction("DoiMatKhau", "Account");
            }
            else
            {
                var client1 = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                var request1 = new RestRequest(Method.POST);
                request1.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request1.AddParameter("userName", User.Identity.GetUserName());
                request1.AddParameter("password", model.CurrentPassword);
                request1.AddParameter("grant_type", "password");
                IRestResponse response1 = client1.Execute(request1);
                if (response1.StatusCode != HttpStatusCode.OK)
                {
                    ModelState.AddModelError("CustomError", @"Mật khẩu cũ không chính xác.");
                    //return RedirectToAction("DoiMatKhau", "Account");
                    return View();
                }
                
            }
            //var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
            request.AddParameter("password", ConfigHelper.GetByKey("Password"));
            request.AddParameter("grant_type", "password");
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var jsonBody = new JavaScriptSerializer().Serialize(new ChangePasswordViewModel()
                {
                    UserName = user.UserName,
                    Password = model.Password,
                    CurrentPassword = model.CurrentPassword
                });
                var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/appUser/updatePassByportal");
                var requestNew = new RestRequest(Method.PUT);
                requestNew.AddHeader("content-type", "application/json");
                requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                IRestResponse responseNew = clientNew.Execute(requestNew);
                if (responseNew.StatusCode == HttpStatusCode.OK)
                {
                    ViewBag.SuccessMsg = "OK";
                    return View();
                }
                else
                {
                    AddErrors(IdentityResult.Failed());
                }
            }
            else
            {
                AddErrors(IdentityResult.Failed());
            }
            ModelState.Clear();
            return View();
        }

        [Route("yeu-cau-thay-doi-thong-tin-tai-khoan.html")]
        [HttpGet]
        [Authorize]
        public async Task<ActionResult> YeuCauThayDoi()
        {
            var dieukhoan = _contactDetailRepository.GetAll().ToList();
            ViewData["filethaydoiurl"] = dieukhoan.FirstOrDefault().FileMauThayDoiUrl;

            using (var connapp = new SqlConnection(connectionApp))
            {

                if (connapp.State == ConnectionState.Closed)
                {
                    connapp.Open();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@UserName", User.Identity.Name);
                var taiKhoan = await connapp.QueryAsync<TaiKhoanViewModel>("Account_ByUserName", paramaters, null, 1800, CommandType.StoredProcedure);
                TaiKhoanViewModel tk = taiKhoan.FirstOrDefault();

                ViewBag.IsToChuc = tk.IsToChucCaNhan;
            }
            var userId = User.Identity.GetUserId();
            var list = _phanMemRepository.GetByUser(userId).ToList();
            var listPhanMems = list.Select(item=> new PhanMemViewModel()
            {
                Id = item.Id,
                Ten = item.Ten,
                Checked = item.AppUserPhanMems?.Count > 0
            }).ToList();
            var yeuCau = new YeuCauThayDoiViewModel()
            {
                PhanMemCus = listPhanMems,
                PhanMems = listPhanMems
            };
            
            return View(yeuCau);
        }
        [Route("yeu-cau-thay-doi-thong-tin-tai-khoan.html")]
        [HttpPost]
        [Authorize]
        public async Task<ActionResult> YeuCauThayDoi(YeuCauThayDoiViewModel yeuCauThayDoiViewModel)
        {

            try
            {
                ModelState.Remove("TapTinDinhKem");
                if (ModelState.IsValid)
                {
                    using (var conn = new SqlConnection(connectionApp))
                    {
                        if (conn.State == ConnectionState.Closed)
                        {
                            conn.Open();
                        }

                        HttpPostedFileBase tapTinDinhKem = yeuCauThayDoiViewModel.TapTinDinhKem;

                        var paramaters = new DynamicParameters();
                        paramaters.Add("@NoiDung", yeuCauThayDoiViewModel.NoiDung);
                        paramaters.Add("@Ten", yeuCauThayDoiViewModel.Ten);
                        paramaters.Add("@UserName", User.Identity.Name);
                        try
                        {
                            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                            patchUpload = patchUpload + "/YeuCauThayDoi/";
                            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                            {
                                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                            }
                            if (tapTinDinhKem != null && tapTinDinhKem.ContentLength > 0)
                            {
                                string fileName = Path.GetFileName(tapTinDinhKem.FileName);
                                fileName = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                                string path = Path.Combine(Server.MapPath(patchUpload),
                                    fileName);
                                tapTinDinhKem.SaveAs(path);
                                paramaters.Add("@TapTinDinhKem", patchUpload + fileName);
                            }
                        }
                        catch(Exception ex)
                        {

                        }

                        var isToChucCaNhan = _appUserRepository.GetSingleByCondition(x => x.UserName == User.Identity.Name).IsToChucCaNhan;
                        ViewBag.IsToChuc = isToChucCaNhan;
                        await conn.ExecuteAsync("YeuCauThayDoi_Insert", paramaters, null, 1800,
                           CommandType.StoredProcedure);

                        var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                        var request = new RestRequest(Method.POST);
                        request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                        request.AddParameter("userName", ConfigHelper.GetByKey("UserName"));
                        request.AddParameter("password", ConfigHelper.GetByKey("Password"));
                        request.AddParameter("grant_type", "password");
                        IRestResponse response = client.Execute(request);
                        if (response.StatusCode == HttpStatusCode.OK)
                        {
                            var jsonBody = new JavaScriptSerializer().Serialize(new
                            {
                                Title = "Tài khoản gửi yêu cầu mới",
                                Content = User.Identity.Name,
                                Link = isToChucCaNhan ? "/main/system/user/taikhoantochuc" : "/main/system/user/taikhoancanhan",
                                CreatedDate = DateTime.Now,
                                CreatedBy = User.Identity.GetUserId(),
                                Status = 1
                            });
                            var content = JsonConvert.DeserializeObject<AuthorViewModel>(response.Content);
                            var clientNew = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/thongbao/add");
                            var requestNew = new RestRequest(Method.POST);
                            requestNew.AddHeader("content-type", "application/json");
                            requestNew.AddHeader("authorization", "Bearer " + content.access_token);
                            requestNew.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                            IRestResponse responseNew = clientNew.Execute(requestNew);
                            if (responseNew.StatusCode == HttpStatusCode.OK)
                            {
                                ViewBag.SuccessMsg = "OK";
                                return View();
                            }
                            else
                            {
                                AddErrors(IdentityResult.Failed());
                            }
                        }
                        else
                        {
                            AddErrors(IdentityResult.Failed());
                        }

                        ViewData["SuccessMsg"] = "Gửi yêu cầu thành công!";
                        TempData["SuccessMsg"] = "Gửi yêu cầu thành công!";
                    }
                }
                ModelState.Clear();
                return View();
            }
            catch (Exception e)
            {
                return View();
            }
            
        }
    }

    public class UserAppApi
    {
        public string FullName { set; get; }
        public string UserName { set; get; }
        public string Email { set; get; }
        public string Password { set; get; }
        public bool EmailConfirmed { set; get; }
        public string PhoneNumber { set; get; }
        public string Address { set; get; }
        public string Avatar { get; set; }
        public string BirthDay { set; get; }
        public bool IsSystem { set; get; }
        public bool Status { get; set; }

        public bool? Gender { get; set; }
        public DateTime? CreatedDate { set; get; }
        public bool IsToChucCaNhan { set; get; }
        public bool IsTaoBVDienDan { set; get; }
        public bool IsThongTinDuAn { set; get; }
        public bool IsHopDong { set; get; }
        public string SoChungMinhThu { set; get; }
        public string NguoiDaiDien { set; get; }
        public string NgayCap { set; get; }
        public string NoiCap { set; get; }
        public string Fax { set; get; }
        public string AnhCmndMatTruoc { set; get; }
        public string AnhCmndMatSau { set; get; }
        public string TapTinDinhKem { set; get; }
        public int ThoiHanTaiKhoan { set; get; }
        public int? IdTinh { get; set; }
        public int? IdLinhVucHoatDong { get; set; }
        public string EmailNguoiDaiDien { get; set; }
        public virtual ICollection<AppUserPhanMem> AppUserPhanMems { set; get; }
        public string ChucVuNguoiDaiDien { get; set; }
        public string HoTenNguoiQuanLy { get; set; }
        public string ChucVuNguoiQuanLy { get; set; }
        public string DonViPhongBan { get; set; }
        public string DienThoaiNguoiQuanLy { get; set; }
    }

    public class AppUserAsync
    {
        public string UserName { get; set; }
        public bool Status { get; set; }
        public DateTime NgayHetHan { get; set; }
    }

    public class TinhApp
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string Ma { get;set; }
    }
}