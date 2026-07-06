using AutoMapper;
using BotDetect.Web.Mvc;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAPI.Controllers.Api;
using WebAPI.Models;

namespace WebAPI.Controllers.Web
{
    public class FeedbackController : Controller
    {
        readonly IFeedbackRepository _feedbackRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ThongBaoController _thongBaoController;
        public FeedbackController(IFeedbackRepository feedbackRepository, ThongBaoController thongBaoController, IUnitOfWork unitOfWork)
        {
            _feedbackRepository = feedbackRepository;
            _thongBaoController = thongBaoController;
            _unitOfWork = unitOfWork;
        }

        [Route("gop-y.html")]
        // GET: Feedback
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã xác nhận không đúng!")]
        public ActionResult SendFeedback(PortalFeedbackViewModel feedbackViewModel)
        {
            if (ModelState.IsValid)
            {
                PortalFeedback newFeedback = new PortalFeedback();
                newFeedback.Name = feedbackViewModel.Name;
                newFeedback.Phone = feedbackViewModel.Phone;
                newFeedback.Email = feedbackViewModel.Email;
                newFeedback.Subject = feedbackViewModel.Subject;
                newFeedback.Message = feedbackViewModel.Message;
                newFeedback.CreatedDate = DateTime.Now;
                newFeedback.Status = true;
                newFeedback.MucDongGop = feedbackViewModel.MucDongGop;
                _feedbackRepository.Add(newFeedback);
                _unitOfWork.Commit();

                var newData = new ThongBaoViewModel();
                newData.Title = "Ý kiến đóng góp mới";
                newData.Content = newFeedback.Name;
                newData.Link = "/main/congthongtin/utility/feedback";
                newData.Status = 1;
                newData.CreatedDate = DateTime.Now;
                newData.CreatedBy = null;
                _thongBaoController.ThemThongBaoNoneLogin(newData);

                ViewData["SuccessMsg"] = "Gửi ý kiến thành công";
            }
            else
            {
                ViewBag.CaptchaErr = "Kiểm tra lại captcha";
            }
            return View("Index", feedbackViewModel);
        }
    }
}