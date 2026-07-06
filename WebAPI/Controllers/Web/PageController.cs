using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.UI;
using AutoMapper;
using Data.Models;
using Data.Repositories;
using WebAPI.Models;
using WebAPI.Models.Web;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("page")]
    public class PageController : Controller
    {
        readonly IPageRepository _pageRepository;
        public PageController(IPageRepository pageRepository)
        {
            _pageRepository = pageRepository;
        }
        // GET: Page
        [Route("{alias}.html")]
        //[OutputCache(Duration = 86400, VaryByParam = "alias", Location = System.Web.UI.OutputCacheLocation.Server)]
        public ActionResult Index(string alias)
        {
            var page = _pageRepository.GetSingleByCondition(x=>x.Alias == alias);
            
            var model = Mapper.Map<PortalPage, PortalPageViewModel>(page);
            return View(model);
        }
    }
}