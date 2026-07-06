using AutoMapper;
using Data.Models;
using Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Syndication;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using WebAPI.Models;
using WebAPI.Models.Web;

namespace WebAPI.Controllers.Web
{
    [RoutePrefix("rss")]
    public class RssController : Controller
    {
        private readonly IPostRepository _postRepository;
        private readonly IPostCategoryRepository _postCategoryRepository;
        public RssController(IPostRepository postRepository, IPostCategoryRepository postCategoryRepository)
        {
            _postRepository = postRepository;
            _postCategoryRepository = postCategoryRepository;
        }
        // GET: Rss
        [Route("tinmoi")]
        public ActionResult TinTucMoi()
        {
            SyndicationFeed feed = null;
            var lastPost = _postRepository.GetMulti(x => x.Status && !x.Delete).OrderByDescending(z => z.Id).Take(5);
            //var model = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(lastPost);
            List<SyndicationItem> items = new List<SyndicationItem>();
            foreach (var post in lastPost)
            {
                
                SyndicationItem item = new SyndicationItem
                {
                    Title = new TextSyndicationContent(post.Name),
                    Content = new TextSyndicationContent(GetPlainText(post.Description)),
                    PublishDate = DateTime.SpecifyKind(post.CreatedDate.GetValueOrDefault(), DateTimeKind.Utc)
                };
                item.Links.Add(new SyndicationLink(new Uri(Request.Url.Scheme + "://" + Request.Url.Host + "/tin-tuc/" + post.Alias + ".t-" + post.Id + ".html")));
                items.Add(item);
            }
            feed = new SyndicationFeed("Công thông tin", "Cổng thông tin", new Uri(Request.Url.Scheme + "://" + Request.Url.Host));
            feed.Items = items;
            return new RssActionResult{ Feed = feed};
        }

        private string GetPlainText(string htmlContent, int lenght = 0)
        {
            string HTML_TAG_PATTERN = "<.*?>";
            string plainText = Regex.Replace(htmlContent, HTML_TAG_PATTERN, string.Empty);
            return lenght > 0 && plainText.Length > lenght ? plainText.Substring(0, lenght):plainText;
        }

        [Route("tintuc")]
        public ActionResult TinTuc(int id)
        {
            SyndicationFeed feed = null;
            var posts = _postRepository.GetMulti(x => x.CategoryId == id && x.Status && !x.Delete);
            posts = posts.OrderByDescending(x => x.Id).Take(20);
            //var model = Mapper.Map<IEnumerable<PortalPost>, IEnumerable<PortalPostViewModel>>(lastPost);
            List<SyndicationItem> items = new List<SyndicationItem>();
            foreach (var post in posts)
            {

                SyndicationItem item = new SyndicationItem
                {
                    Title = new TextSyndicationContent(post.Name),
                    Content = new TextSyndicationContent(GetPlainText(post.Description)),
                    PublishDate = DateTime.SpecifyKind(post.CreatedDate.GetValueOrDefault(), DateTimeKind.Utc)
                };
                item.Links.Add(new SyndicationLink(new Uri(Request.Url.Scheme + "://" + Request.Url.Host + "/tin-tuc/" + post.Alias + ".t-" + post.Id + ".html")));
                items.Add(item);
            }
            feed = new SyndicationFeed("Công thông tin", "Cổng thông tin", new Uri(Request.Url.Scheme + "://" + Request.Url.Host));
            feed.Items = items;
            return new RssActionResult { Feed = feed };
        }

        [Route("rss.html")]
        public ActionResult Rss()
        {
            var listCategories = _postCategoryRepository.GetMulti(x => x.Status && !x.Delete);
            var model = Mapper.Map<IEnumerable<PortalPostCategory>, IEnumerable<PortalPostCategoryViewModel>>(listCategories);
            return View(model);
        }
    }

}