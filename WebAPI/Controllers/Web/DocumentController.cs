using AutoMapper;
using Common;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;
using WebAPI.Providers;

namespace WebAPI.Controllers.Web
{
    public class DocumentController : Controller
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IDocumentCategoryRepository _documentCategoryRepository;
        private readonly ICoQuanBanHanhRepository _coQuanBanHanhRepository;
        private readonly IPortalCoQuanLoaiRepository _coQuanLoaiRepository;
        private readonly IPortalDocumentTapTinRepository _portalDocumentTapTinRepository;
        private readonly IPortalDocumentThayTheRepository _portalDocumentThayTheRepository;
        public DocumentController(IDocumentRepository documentRepository, IDocumentCategoryRepository documentCategoryRepository, ICoQuanBanHanhRepository coQuanBanHanhRepository, IPortalDocumentTapTinRepository portalDocumentTapTinRepository
            , IPortalDocumentThayTheRepository portalDocumentThayTheRepository, IPortalCoQuanLoaiRepository coQuanLoaiRepository)
        {
            _documentRepository = documentRepository;
            _documentCategoryRepository = documentCategoryRepository;
            _coQuanBanHanhRepository = coQuanBanHanhRepository;
            _portalDocumentTapTinRepository = portalDocumentTapTinRepository;
            _portalDocumentThayTheRepository = portalDocumentThayTheRepository;
            _coQuanLoaiRepository = coQuanLoaiRepository;
        }
        // GET: Document
        [Route("van-ban.html")]
        [Audit]
        public ActionResult Index(int? isLoai = null, int ? loaiVanBan = null,int? coQuanBanHanh = null, int? tinhTrang = null, int? namBanHanh = null, string filter = null, int page = 1)
        {
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            var result = _documentRepository.GetMulti(x => x.Status && !x.Delete);
            if(loaiVanBan == 11)
            {
                tinhTrang = null;
            }
            else
            {
                result = result.Where(x => x.IdCategory != 11);
            }
            if (loaiVanBan != null)
            {
                result = result.Where(x => x.IdCategory == loaiVanBan);
            }

            if (coQuanBanHanh != null)
            {
                result = result.Where(x => x.IdCoQuanBanHanh == coQuanBanHanh);
            }

            if (tinhTrang != null)
            {
                result = result.Where(x => x.TinhTrang == tinhTrang);
            }

            if (!string.IsNullOrEmpty(filter))
            {
                var newfilter = StringHelper.ConvertToUnString(filter);
                result = result.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(newfilter) || StringHelper.ConvertToUnString(x.Code).Contains(newfilter) || StringHelper.ConvertToUnString(x.Description).Contains(newfilter) || StringHelper.ConvertToUnString(x.ToChucCaNhan).Contains(newfilter));
            }
            var totalRow = result.Count();
            var namData = result.Where(x => x.DateIssued != null).GroupBy(x => x.DateIssued.GetValueOrDefault().Year).Select(x => Convert.ToInt32(x.Key)).OrderByDescending(x => x).ToList<int>();

            if (namBanHanh != null)
            {
                result = result.Where(x => x.DateIssued != null && x.DateIssued.GetValueOrDefault().Year == namBanHanh);
            }
            var model = result.OrderByDescending(x => x.DateIssued).Skip((page - 1) * pageSize).Take(pageSize);
            //danh sach id co quan ban hanh cho van ban hoi dap
            var lst = new List<int>();
            lst.Add(2);
            //lst.Add(5);
            lst.Add(6);
            var categories = _documentCategoryRepository.GetMulti(x => x.Status && !x.Delete).OrderBy(x => x.DisplayOrder);
            var coQuanBanHanhs = loaiVanBan == 11 ? _coQuanBanHanhRepository.GetMulti(x => lst.Contains(x.Id) && x.Status && !x.Delete).OrderBy(x => x.DisplayOrder) : _coQuanBanHanhRepository.GetMulti(x => x.Status).OrderBy(x => x.DisplayOrder);
            var listDocuments = new PaginationSet<PortalDocumentViewModel>()
            {
                Items = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(model),
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = page,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            var DocumentCategories = Mapper
                    .Map<IEnumerable<PortalDocumentCategory>, IEnumerable<PortalDocumentCategoryViewModel>>(categories)
                    .ToList();

            var CoQuanBanHanhs = Mapper.Map<IEnumerable<PortalCoQuanBanHanh>, IEnumerable<PortalCoQuanBanHanhViewModel>>(coQuanBanHanhs).ToList();

            ViewBag.CoQuanBanHanh = CoQuanBanHanhs;
            ViewBag.LoaiVanBan = DocumentCategories;

            List<PortalCoQuanBanHanhViewModel> comboCoQuanBanHanh = new List<PortalCoQuanBanHanhViewModel>();
            comboCoQuanBanHanh = CoQuanBanHanhs;

            List<PortalDocumentCategoryViewModel> comboLoaiVanBan = new List<PortalDocumentCategoryViewModel>();
            comboLoaiVanBan = DocumentCategories;
            if (isLoai == 0)
            {
                int idCoQuan = Convert.ToInt32(coQuanBanHanh);
                comboCoQuanBanHanh = comboCoQuanBanHanh.Where(x => x.Id == idCoQuan).ToList();
                var coquanloais = _coQuanLoaiRepository.GetMulti(x => x.IDCoQuanBanHanh == idCoQuan).Select(x => x.IDPortalDocumentCategory).ToList();
                comboLoaiVanBan = comboLoaiVanBan.Where(x => coquanloais.Contains(x.Id)).ToList();
            }
            if (isLoai == 1)
            {
                int idLoaiVanBan = Convert.ToInt32(loaiVanBan);
                comboLoaiVanBan = comboLoaiVanBan.Where(x => x.Id == idLoaiVanBan).ToList();
                var coquanloais = _coQuanLoaiRepository.GetMulti(x => x.IDPortalDocumentCategory == idLoaiVanBan).Select(x => x.IDCoQuanBanHanh).Distinct().ToList();
                comboCoQuanBanHanh = comboCoQuanBanHanh.Where(x => coquanloais.Contains(x.Id)).ToList();
            }

            var documentPage = new DocumentPageViewModel()
            {
                Document = listDocuments,
                DocumentCategories = comboLoaiVanBan,
                CoQuanBanHanhs = comboCoQuanBanHanh,
                IdLoaiVanBan = loaiVanBan,
                IdCoQuanBanHanh = coQuanBanHanh,
                NamBanHanh = namBanHanh,
                NamBanHanhs = namData,
                TinhTrang = tinhTrang,
                TenVanban = filter,
                isVanBanHoiDap = loaiVanBan == 11 ? true : false,
                isLoai = isLoai
            };
            return View(documentPage);
        }

        //public ActionResult TimKiemVanBan(int? loaiVanBan = null, int? coQuanBanHanh = null, int? tinhTrang = null,
        //    int? namBanHanh = null)
        //{

        //}

        [Route("van-ban/{alias}.vb-{id}.html")]
        public ActionResult Detail(int id)
        {
            var urlDomain = Regex.Match(System.Web.HttpContext.Current.Request.Url.AbsoluteUri, @"(http:|https:)\/\/(.*?)\/");
            var document = Mapper.Map<PortalDocument, PortalDocumentViewModel>(_documentRepository.GetById(id));
            var relates = _documentRepository.GetMulti(x => !x.Delete && x.Status && x.Id != id).Take(10);
            var taptins = Mapper.Map<IEnumerable<Portal_DocumentTapTin>, IEnumerable<PortalDocumentTapTinViewModel>>(_portalDocumentTapTinRepository.GetAll().Where(x=>x.IdDocument == id)).ToList();
            var lstidvbduocthaythe = _portalDocumentThayTheRepository.GetMulti(x => x.IdVanBanThayThe == id).Select(x => x.IdVanBan).Distinct().ToList();
            var lstidvbthaythe = _portalDocumentThayTheRepository.GetMulti(x => x.IdVanBan == id).Select(y=>y.IdVanBanThayThe).Distinct().ToList();

            var DocThayThe = new List<PortalDocument>();
            foreach(var item in lstidvbthaythe)
            {
                DocThayThe.Add(_documentRepository.GetById(item));
            }
            var DocDuocThayThe = new List<PortalDocument>();
            foreach (var item in lstidvbduocthaythe)
            {
                DocDuocThayThe.Add(_documentRepository.GetById(item));
            }
            ViewBag.Hostname = urlDomain;
            var documentDetail = new DocumentDetailViewModel()
            {
                PortalDocument = document,
                RelatedDocuments = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(relates).ToList(),
                PortalDocumentsTapTin = taptins,
                VanBanDuocThayThe = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(DocDuocThayThe).ToList(),
                VanBanThayThe = Mapper.Map<IEnumerable<PortalDocument>, IEnumerable<PortalDocumentViewModel>>(DocThayThe).ToList(),
                isVanBanThayThe = document.IdCategory == 11 ? true : false
            };
            return View(documentDetail);
        }
    }
}