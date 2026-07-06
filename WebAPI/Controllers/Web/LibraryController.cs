using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common;
using Data.Models;
using Data.Repositories;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;

namespace WebAPI.Controllers.Web
{
    public class LibraryController : Controller
    {
        private readonly ILibraryRepository _libraryRepository;
        private readonly ILibraryDetailRepository _libraryDetailRepository;
        private readonly ICommentRepository _commentRepository;

        public LibraryController(ILibraryRepository libraryRepository, ILibraryDetailRepository libraryDetailRepository, ICommentRepository commentRepository)
        {
            _libraryRepository = libraryRepository;
            _libraryDetailRepository = libraryDetailRepository;
            _commentRepository = commentRepository;
        }

        // GET: Library
        [Route("thu-vien.html")]
        public ActionResult Index(int page = 1)
        {
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            var listLibrary = _libraryRepository.GetMulti(x => !x.Delete && x.Status);
            int totalRow = 0;
            totalRow = listLibrary.Count();
            listLibrary = listLibrary.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
            var library = new PaginationSet<PortalLibraryViewModel>()
            {
                Items = Mapper.Map<IEnumerable<PortalLibrary>, IEnumerable<PortalLibraryViewModel>>(listLibrary),
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = page,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            return View(library);
        }
        [Route("thu-vien/{alias}.tv-{id}.html")]
        public ActionResult Detail(int id)
        {
            var result = _libraryDetailRepository.GetMulti(x => x.IdLibrary == id).OrderBy(z => z.DisplayOrder);
            var model = Mapper.Map<IEnumerable<PortalLibraryDetail>, IEnumerable<PortalLibraryDetailViewModel>>(result);
            var listRelated =
                Mapper.Map<IEnumerable<PortalLibrary>, IEnumerable<PortalLibraryViewModel>>(_libraryRepository
                    .GetMulti(x => x.Status).OrderByDescending(x => x.Id).Take(8));
            var library = Mapper.Map<PortalLibrary, PortalLibraryViewModel>(_libraryRepository.GetSingleById(id));
            var comments = _commentRepository.GetMulti(x => x.IdLibrary == library.Id && x.Status).OrderByDescending(z => z.Id);
            var totalComment = comments.Count();
            var listComments = Mapper.Map<IEnumerable<PortalComment>, IEnumerable<PortalCommentViewModel>>(
                comments.Take(10));
            var pageLibraryDetail = new PageLibraryDetailViewModel()
            {
                PortalLibrary = library,
                PortalLibraryDetails = model.ToList(),
                RelatedPosts = listRelated.ToList(),
                ListComments = listComments.ToList(),
                TotalComment = totalComment
            };
            return View(pageLibraryDetail);
        }
        
    }
}