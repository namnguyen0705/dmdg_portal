using AutoMapper;
using Common;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tham-khao")]
    public class ThamKhaoDuAnCongTrinhController : ControllerWeb
    {
        private readonly IAppUserWebRepository _appUserWebRepository;
        private readonly IAppUserRepository _appUserRepository;
        private readonly IFileDuAnRepository _fileDuAnRepository;
        private readonly IDuAnCongTrinhRepository _duAnCongTrinhRepository;

        public ThamKhaoDuAnCongTrinhController(IAppUserWebRepository appUserWebRepository, IAppUserRepository appUserRepository,
             IDuAnCongTrinhRepository duAnCongTrinhRepository, IFileDuAnRepository fileDuAnRepository)
        {
            _duAnCongTrinhRepository = duAnCongTrinhRepository;
            _appUserWebRepository = appUserWebRepository;
            _appUserRepository = appUserRepository;
            _fileDuAnRepository = fileDuAnRepository;
        }
        // GET: DuAnCongTrinh
        [Route("thong-tin-du-an-cong-trinh.html")]
        [Audit]
        public ActionResult Index()
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsThongTinDuAn)
                {
                    return View();
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
            }
        }

        public ActionResult TimKiem(string tenduan = null, string chudautu = null, int pageIndex = 1)
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsThongTinDuAn)
                {
                    int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
                    int totalRow = 0;
                    var query = _duAnCongTrinhRepository.GetDuAnCongTrinhPortal();
                    if (tenduan != null)
                    {
                        query = query.Where(x => x.TenDuAn.ToLower().Contains(tenduan.ToLower())).ToList();
                    }
                    if (chudautu != null)
                    {
                        query = query.Where(x => x.ChuDauTu.ToLower().Contains(chudautu.ToLower())).ToList();
                    }
                    totalRow = query.Count();
                    var model = query.OrderBy(x => x.TenDuAn).Skip((pageIndex - 1) * pageSize).Take(pageSize);
                    var checkTai = false;
                    if (idUser != null)
                    {
                        checkTai = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaiXuatFile;
                    }
                    return Json(new
                    {
                        Items = query.ToList(),
                        TotalRow = totalRow,
                        PageIndex = pageIndex,
                        pageSize = pageSize,
                        IsDownload = checkTai
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
            }
        }

        public ActionResult GetDetail(int id)
        {
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                var userLogged = _appUserRepository.GetSingleByCondition(x => x.Id == idUser);
                if (userLogged.IsThongTinDuAn)
                {
                    var model = _duAnCongTrinhRepository.GetSingleByCondition(x => x.IdDuAn == id, new[] { "DuAnCongTrinhChiPhis", "GiaiDoanDuAn", "LoaiCongTrinh", "CapCongTrinh", "NhomCongTrinh" });
                    var modelVm = Mapper.Map<DuAnCongTrinh, DuAnCongTrinhViewModel>(model);
                    var lstFileId = !string.IsNullOrEmpty(modelVm.DuongDanFile) ? modelVm.DuongDanFile.Split(';') : new string[] { };
                    List<FileDuAn> lstFile = _fileDuAnRepository.GetMulti(x => lstFileId.Contains(x.Id.ToString())).ToList();
                    modelVm.ListFile = Mapper.Map<List<FileDuAn>, List<FileDuAnViewModel>>(lstFile);
                    return Json(modelVm, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Redirect("~/");
                }
            }
            else
            {
                return Redirect("~/");
            }
        }
    }
}