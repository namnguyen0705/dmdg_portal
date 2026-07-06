using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common;
using Common.Enums;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Web;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("tin-tuc")]
    public class PostController : Controller
    {
        private readonly IContactDetailRepository _contactDetailRepository;
        private readonly IPostCategoryRepository _postCategoryRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PostController(IPostCategoryRepository postCategoryRepository, IPostRepository postRepository, ICommentRepository commentRepository, IUnitOfWork unitOfWork, IContactDetailRepository contactDetailRepository)
        {
            _contactDetailRepository = contactDetailRepository;
            _postCategoryRepository = postCategoryRepository;
            _postRepository = postRepository;
            _commentRepository = commentRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: Post
        [Route("tin-tuc.html")]
        [Route("{alias}.tt-{id}.html")]
        public ActionResult Index(int? id = null, int page = 1)
        {
            var postCategory = _postCategoryRepository.GetMulti(x => x.HomeFlag == true && x.Status == true).ToList();
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            int totalRow = 0;
            var posts = _postRepository.GetMulti(x => (id == null || x.CategoryId == id) && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong) && x.Status && !x.Delete);
            totalRow = posts.Count();
            posts = posts.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);

            //foreach (var item in posts)
            //{
            //    string aaaaa = new HtmlString(item.Description).ToHtmlString();
            //}
            var listPosts = new PaginationSet<PortalPostViewModel>()
            {
                Items = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(posts),
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = page,
                TotalCount = totalRow,
                TotalPages = (int) Math.Ceiling((double) totalRow / pageSize)
            };
            var postCateroty = new PortalPostCategoryViewModel()
            {
                Name = "Tin tức"
            };
            List<PostGroup> grpPost = new List<PostGroup>();
            if (id != null)
            {
                postCateroty = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(
                    postCategory.Where(x=> x.Id == Convert.ToInt32(id)).FirstOrDefault());
            }
            else
            {
                var grpModel = _postRepository.GetMulti(x => x.PostCategory.HomeFlag == true && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong) && x.Status && !x.Delete, new string[] { "PostCategory" });
                grpPost = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(grpModel)
                    .GroupBy(x => new { x.CategoryId }, (key, group) => new PostGroup
                    { 
                        ID = key.CategoryId,
                        Ten = postCategory.Where(x => x.Id == key.CategoryId).FirstOrDefault().Name,
                        Url = "/tin-tuc/" + postCategory.Where(x => x.Id == key.CategoryId).FirstOrDefault().Alias + ".tt-" + key.CategoryId + ".html",
                        ListPost = group.OrderByDescending(x => x.CreatedDate).Take(5).ToList()
                    }).ToList();
            }

          
            var postPage = new PostPageViewModel()
            {
                Posts = listPosts,
                PostCategory = postCateroty,
                ListPostHot = Mapper
                    .Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(_postRepository
                        .GetMulti(x => x.Status && x.HotFlag == true).Take(4)).ToList(),
                GroupPost = grpPost
            };
            return View(postPage);
        }

        [Route("{alias}.t-{id}.html")]
        public ActionResult Detail(int id)
        {
            var post = _postRepository.GetSingleById(id);
            post.ViewCount = (post.ViewCount??0)+1;
            _unitOfWork.Commit();
            var postViewModel = Mapper.Map<PortalPost, PortalPostViewModel>(post);
            var postCategory = Mapper.Map<PortalPostCategory, PortalPostCategoryViewModel>(
                _postCategoryRepository.GetSingleById(post.CategoryId));
            var comments = _commentRepository.GetMulti(x => x.IdPost == post.Id && x.Status).OrderByDescending(z => z.Id);
            var totalComment = comments.Count();
            var listComments = Mapper.Map<IEnumerable<PortalComment>, IEnumerable<PortalCommentViewModel>>(
                comments.Take(10));
            var postDetail = new PostDetailViewModel()
            {
                PostCategory = postCategory,
                Post = postViewModel,
                RelatedPosts = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(_postRepository.GetMulti(x=>x.CategoryId == postCategory.Id && x.Status && x.Id != id && (x.HienThi == null || x.HienThi == HienThiEnum.HienThiCong)).OrderByDescending(z=>z.Id).Take(10)).ToList(),
                ListComments = listComments.ToList(),
                TotalComment = totalComment
            };
            return View(postDetail);
        }

        [Route("tim-kiem.html")]
        public ActionResult Search(string search, int page = 1)
        {
            
            ViewBag.Search = search;
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            var posts = _postRepository.GetMulti(x => x.Status && !x.Delete);
            if (!string.IsNullOrEmpty(search))
            {
                search = StringHelper.ConvertToUnString(search);
                posts = posts.Where(x => StringHelper.ConvertToUnString(x.Name).Contains(search));
            }
            var totalRow = posts.Count();
            posts = posts.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
            var seachPaginationSet = new PaginationSet<PortalPostViewModel>()
            {
                Items = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(posts),
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = page,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            return View(seachPaginationSet);
        }

        [HttpPost]
        public ActionResult PostComment(PortalCommentViewModel commentViewModel)
        {
            
            try
            {
                var comment = new PortalComment()
                {
                    IdPost = commentViewModel.IdPost,
                    IdLibrary = commentViewModel.IdLibrary,
                    FullName = commentViewModel.FullName,
                    Email = commentViewModel.Email,
                    Content = commentViewModel.Content,
                    Status = false,
                    CreatedDate = DateTime.Now
                };
                var result = _commentRepository.Add(comment);
                
                _unitOfWork.Commit();
                return Json(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                //throw;
                return View("error");
            }
        }

        [Route("print-{id}.html")]
        public ActionResult PrintPost(int id)
        {
            var post = Mapper.Map<PortalPost, PortalPostViewModel>(_postRepository.GetSingleById(id));
            var contactDetail = Mapper.Map<PortalContactDetail, PortalContactDetailViewModel>(_contactDetailRepository.GetAll().FirstOrDefault());
            var print = new PrintViewModel()
            {
                PostViewModel = post,
                ContactDetailViewModel = contactDetail
            };
            return View(print);
        }
    }
}