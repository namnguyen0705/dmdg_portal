using AutoMapper;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("phan-mem")]
    public class PagePhanMemController : Controller
    {
        readonly IPagePhanMemRepository _pagePhanMemRepository;
        public PagePhanMemController(IPagePhanMemRepository pagePageRepository)
        {
            _pagePhanMemRepository = pagePageRepository;
        }
        // GET: Page
        [Route("{alias}.html")]
        //[OutputCache(Duration = 86400, VaryByParam = "alias", Location = System.Web.UI.OutputCacheLocation.Server)]
        public ActionResult Index(string alias)
        {
            var page = _pagePhanMemRepository.GetSingleByCondition(x => x.Alias == alias);

            var model = Mapper.Map<PortalPagePhanMem, PortalPagePhanMemViewModel>(page);
            return View(model);
        }

        [AllowAnonymous]
        public void DownloadCount(string alias)
        {
            var page = _pagePhanMemRepository.GetSingleByCondition(x => x.Alias == alias);
            page.DownloadCount += 1;
            _pagePhanMemRepository.SaveChange();
        }
    }
}