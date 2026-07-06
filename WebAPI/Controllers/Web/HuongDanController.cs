using AutoMapper;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers.Web
{
    public class HuongDanController : Controller
    {
        private readonly IHuongDanRepository _huongDanRepository;
        public HuongDanController(IHuongDanRepository huongDanRepository)
        {
            _huongDanRepository = huongDanRepository;
        }
        // GET: HuongDan
        [Route("huong-dan.html")]
        public ActionResult Index(int? id)
        {
            var idHuongDan = id ?? 4;
            var huongDan = Mapper.Map<PortalHuongDan, PortalHuongDanViewModel>(_huongDanRepository.GetSingleById(idHuongDan));
            return View(huongDan);
        }
    }
}