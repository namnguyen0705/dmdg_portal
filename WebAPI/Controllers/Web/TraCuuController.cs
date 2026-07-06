using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common;
using Common.Enums;
using Data.Models;
using Data.Repositories;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;

namespace WebAPI.Controllers.Web
{
    public class TraCuuController : Controller
    {
        private readonly IPostRepository _postRepository;
        private readonly IPageRepository _pageRepository;

        public TraCuuController(IPostRepository postRepository, IPageRepository pageRepository)
        {
            _postRepository = postRepository;
            _pageRepository = pageRepository;
        }

        // GET: TraCuu
        [Route("tra-cuu-csdl.html")]
        public ActionResult Index()
        {

            var page = _pageRepository.GetSingleByCondition(x => x.Alias == "tra-cuu-csdl");

            var model = Mapper.Map<PortalPage, PortalPageViewModel>(page);
            return View(model);
        }
    }
}