using AutoMapper;
using BotDetect.Web.Mvc;
using Common;
using Dapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using DocumentFormat.OpenXml.Office.CustomUI;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Controllers.Api;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;
//using BotDetect.Web.Mvc;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class GiaThiTruongTiepNhanController : Controller
    {
        public readonly string ConnectString = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        private readonly IGTTCategoryRepository _GTTCategoryRepository;
        readonly IGTTTiepNhanRepository _GTTTiepNhanRepository;
        private readonly IPortalGTTNhomRepository _portalGTTNhomRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ThongBaoController _thongBaoController;
        public GiaThiTruongTiepNhanController(IGTTCategoryRepository GTTCategoryRepository, ThongBaoController thongBaoController, IGTTTiepNhanRepository GTTTiepNhanRepository, IUnitOfWork unitOfWork, IPortalGTTNhomRepository portalGTTNhomRepository)
        {
            _GTTCategoryRepository = GTTCategoryRepository;
            _GTTTiepNhanRepository = GTTTiepNhanRepository;
            _portalGTTNhomRepository = portalGTTNhomRepository;
            _unitOfWork = unitOfWork;
            _thongBaoController = thongBaoController;
        }

        [Route("tiep-nhan-gia-thi-truong.html")]
        [Audit]
        public async Task<ActionResult> Index()
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IsTinh", 1);
                IEnumerable<Dc_dmTinhViewModel> listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, null, CommandType.StoredProcedure);
                List<SelectListItem> listItems = new List<SelectListItem>();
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
                var viewData = new PortalPageTiepNhanNewViewModel
                {
                    TreePostCategory = treePostCategory,
                    TiepNhan = new PortalFormTiepNhanViewModel(),
                    TinhThanhs = listTinhThanh
                };
                return View(viewData);
            }
        }

        [Route("tiep-nhan-gia-thi-truong.html")]
        [HttpPost]
        [CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã xác nhận không đúng!")]
        public async Task<ActionResult> Index(PortalPageTiepNhanNewViewModel portalPageTiepNhanViewModel)
        {
            using (var conn = new SqlConnection(ConnectString))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                var paramaters = new DynamicParameters();
                paramaters.Add("@IsTinh", 1);
                //IEnumerable<Dc_dmTinhViewModel> listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAll", paramaters, null, null, CommandType.StoredProcedure);
                IEnumerable<Dc_dmTinhViewModel> listTinhThanh = await conn.QueryAsync<Dc_dmTinhViewModel>("Dc_dmTinh_GetAllAndVung", paramaters, null, null, CommandType.StoredProcedure);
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
                    TreePortalGTTCategoryNewViewModel newTreeData = new TreePortalGTTCategoryNewViewModel();
                    newTreeData.PostCategory = item;
                    newTreeData.Childrens = mapcategorieAlls.Where(x => x.ParentId == item.Id).ToList();
                    treePostCategory.Add(newTreeData);
                }
                if (ModelState.IsValid)
                {
                    PortalFormTiepNhanViewModel formData = portalPageTiepNhanViewModel.TiepNhan;
                    PortalGTTTiepNhan newData = new PortalGTTTiepNhan();
                    newData.Name = formData.Name;
                    newData.Content = formData.Content;
                    newData.ToChucBaoGia = formData.TenDonViBaoGia;
                    newData.CreatedDate = DateTime.Now;
                    newData.DiaDiemBaoGia = formData.DiaDiemBaoGia;
                    if (!string.IsNullOrEmpty(formData.ThoiDiemBaoGia))
                    {
                        newData.ThoiDiemBaoGia = DateTime.ParseExact(formData.ThoiDiemBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    if (!string.IsNullOrEmpty(formData.ThoiHanBaoGia))
                    {
                        newData.ThoiHanBaoGia = DateTime.ParseExact(formData.ThoiHanBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
                    }
                    newData.CreatedBy = User.Identity.GetUserId();
                    newData.Status = true;
                    try
                    {
                        if (formData.TapTins != null)
                        {
                            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                            patchUpload = patchUpload + "/UploadedFiles/tiep nhan/";
                            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                            {
                                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                            }
                            HttpPostedFileBase file = formData.TapTins;
                            string fileName = Path.GetFileName(file.FileName);
                            var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload), fileNamenew);
                            file.SaveAs(path);

                            newData.FilePath = patchUpload + fileNamenew;
                        }

                        if (formData.TapTinsAvatar[0] != null)
                        {
                            string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                            patchUpload = patchUpload + "/UploadedFiles/Avatars/";
                            if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                            {
                                Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                            }
                            HttpPostedFileBase fileAvatar = formData.TapTinsAvatar[0];
                            string fileNameAvatar = Path.GetFileName(fileAvatar.FileName);
                            var fileNameAvatarnew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileNameAvatar;
                            string path = Path.Combine(Server.MapPath(patchUpload), fileNameAvatarnew);
                            fileAvatar.SaveAs(path);

                            newData.Avatar = patchUpload + fileNameAvatarnew;
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }

                    _GTTTiepNhanRepository.Add(newData);

                    var newDataTB = new ThongBaoViewModel();
                    newDataTB.Title = "Doanh nghiệp gửi báo giá mới";
                    newDataTB.Content = portalPageTiepNhanViewModel.TiepNhan.Name;
                    newDataTB.Link = "/main/giathitruong/giathitruongtiepnhan";
                    newDataTB.Status = 1;
                    newDataTB.CreatedDate = DateTime.Now;
                    newDataTB.CreatedBy = null;
                    _thongBaoController.ThemThongBao(newDataTB);

                    foreach (var itemTree in portalPageTiepNhanViewModel.TreePostCategory)
                    {
                        foreach (var itemC in itemTree.Childrens.Where(x => x.IsSelected != null && Convert.ToBoolean(x.IsSelected)))
                        {
                            _portalGTTNhomRepository.Add(new PortalGTTNhom()
                            {
                                IDGTTTiepNhan = newData.Id,
                                CategoryId = itemC.Id,
                            });
                        }
                    }
                    try
                    {
                        _unitOfWork.Commit();
                    }catch(Exception ex)
                    {
                        string err = ex.ToString();
                    }
                    var viewData = new PortalPageTiepNhanNewViewModel
                    {
                        TreePostCategory = treePostCategory,
                        TiepNhan = new PortalFormTiepNhanViewModel(),
                        TinhThanhs = listTinhThanh
                    };
                    ModelState.Clear();
                    ViewData["SuccessMsg"] = "Đơn vị đã gửi báo giá thành công";
                    return View(viewData);
                }
                else
                {
                    // Reset the captcha if your app's workflow continues with the same view
                    MvcCaptcha.ResetCaptcha("SampleCaptcha");
                    ViewData["SuccessMsg"] = null;
                    var viewData = new PortalPageTiepNhanNewViewModel
                    {
                        TreePostCategory = treePostCategory,
                        TiepNhan = new PortalFormTiepNhanViewModel(),
                        TinhThanhs = listTinhThanh
                    };
                    return View(viewData);
                }
            }
        }

    }
}