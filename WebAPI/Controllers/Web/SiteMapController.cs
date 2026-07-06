using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Data.Models;
using Data.Repositories;
using WebAPI.Models;

namespace WebAPI.Controllers.Web
{
    public class SiteMapController : Controller
    {
        readonly IMenuRepository _menuRepository;

        public SiteMapController(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository;
        }

        // GET: SiteMap
        [Route("so-do-web.html")]
        public ActionResult Index()
        {
            var listMenus =
                Mapper.Map<IEnumerable<PortalMenu>, IEnumerable<PortalMenuViewModel>>(
                    _menuRepository.GetAllChild().OrderBy(z=>z.DisplayOrder)).ToList();
            return View(listMenus);
        }
    }
}