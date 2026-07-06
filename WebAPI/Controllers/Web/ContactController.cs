using System;
using System.Linq;
using System.Web.Mvc;
using AutoMapper;
using BotDetect.Web.Mvc;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using WebAPI.Controllers.Api;
using WebAPI.Models;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    //[RoutePrefix("contact")]
    public class ContactController : Controller
    {
        readonly IContactDetailRepository _contactDetailRepository;
        readonly IContactRepository _contactRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ThongBaoController _thongBaoController;
        public ContactController(IContactDetailRepository contactDetailRepository, IContactRepository contactRepository, ThongBaoController thongBaoController, IUnitOfWork unitOfWork)
        {
            _thongBaoController = thongBaoController;
            _contactDetailRepository = contactDetailRepository;
            _contactRepository = contactRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: Contact
        [Route("lien-he.html")]
        [Audit]
        public ActionResult Index()
        {
            var viewModel =
                Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(_contactDetailRepository.GetAll()
                    .FirstOrDefault());
            var freedback = new PortalContactViewModel()
            {
                ContactDetail = viewModel
            };
            return View(freedback);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CaptchaValidationActionFilter("CaptchaCode", "sampleCaptcha", "Mã xác nhận không đúng!")]
        public ActionResult SendContact(PortalContactViewModel contactViewModel)
        {
            if (ModelState.IsValid)
            {
                PortalContact newContact = new PortalContact();
                newContact.Name = contactViewModel.Name;
                newContact.Phone = contactViewModel.Phone;
                newContact.Email = contactViewModel.Email;
                newContact.Message = contactViewModel.Message;
                newContact.CreatedDate = DateTime.Now;
                newContact.Status = true;
                _contactRepository.Add(newContact);
                _unitOfWork.Commit();


                var newData = new ThongBaoViewModel();
                newData.Title = "Quản lý liên hệ";
                newData.Content = newContact.Name;
                newData.Link = "/main/congthongtin/utility/contact";
                newData.Status = 1;
                newData.CreatedDate = DateTime.Now;
                newData.CreatedBy = null;
                _thongBaoController.ThemThongBao(newData);

                ViewData["SuccessMsg"] = "Gửi phản hổi thành công";
            }
            else
            {
                ViewData["CaptchaErr"] = "Kiểm tra lại captcha";
            }
            ModelState.Clear();
            contactViewModel = new PortalContactViewModel();
            var contactDetail = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(_contactDetailRepository.GetAll().FirstOrDefault());
            contactViewModel.ContactDetail = contactDetail;
            return View("Index", contactViewModel);
        }
    }
}