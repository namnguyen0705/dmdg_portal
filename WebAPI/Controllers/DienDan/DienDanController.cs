using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using AutoMapper;
using Common;
using Data.Infrastructure;
using Data.Models;
using Data.Models.DienDan;
using Data.Repositories;
using Data.Repositories.DienDan;
using Microsoft.AspNet.Identity;
using WebAPI.Controllers.Api;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.DienDan;

namespace WebAPI.Controllers.DienDan
{
    [RoutePrefix("diendan")]
    public class DienDanController : Controller
    {
        readonly IDienDanNhomChuDeRepository _nhomChuDeRepository;
        private readonly IDienDanBaiVietRepository _baiVietRepository;
        private readonly IDienDanChuDeRepository _chuDeRepository;
        private readonly IDienDanNhomChuDeRepository _dienDanNhomChuDeRepository;
        private readonly IDienDanBinhLuanRepository _binhLuanRepository;
        private readonly IDienDanTapTinDinhKemRepository _dienDanTapTinDinhKemRepository;
        private readonly ILikeRepository _likeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAppUserRepository _appUserRepository;
        public ThongBaoController _thongBaoController;
        public DienDanController(IDienDanNhomChuDeRepository nhomChuDeRepository, ThongBaoController thongBaoController, IDienDanBaiVietRepository baiVietRepository, IDienDanChuDeRepository chuDeRepository, IUnitOfWork unitOfWork, IDienDanBinhLuanRepository binhLuanRepository, ILikeRepository likeRepository,
            IAppUserRepository appUserRepository, IDienDanTapTinDinhKemRepository dienDanTapTinDinhKemRepository, IDienDanNhomChuDeRepository dienDanNhomChuDeRepository)
        {
            _nhomChuDeRepository = nhomChuDeRepository;
            _baiVietRepository = baiVietRepository;
            _chuDeRepository = chuDeRepository;
            _unitOfWork = unitOfWork;
            _binhLuanRepository = binhLuanRepository;
            _likeRepository = likeRepository;
            _appUserRepository = appUserRepository;
            _dienDanTapTinDinhKemRepository = dienDanTapTinDinhKemRepository;
            _thongBaoController = thongBaoController;
            _dienDanNhomChuDeRepository = dienDanNhomChuDeRepository;
        }
        // GET: DienDan
        [Route("index.html")]
        public ActionResult Index()
        {
            var query = _nhomChuDeRepository.GetViewAll().OrderBy(z => z.SoThuTu);
            var model = query.Select(item => new DienDanNhomChuDeViewModel()
            {
                Ten = item.Ten,
                ChuDes = item.ChuDes.Select(g => new DienDanChuDeViewModel()
                {
                    Id = g.Id,
                    Ten = g.Ten,
                    Alias = g.Alias,
                    Icon = g.Icon,
                    SoBaiViet = _baiVietRepository.GetAll().Where(b => b.IdChuDe == g.Id && b.PheDuyet == 2).Count(),
                    SoChuDe = g.SoChuDe,
                    IdNhomChuDe = g.IdNhomChuDe,
                    MoTa = g.MoTa,
                    BaiViets = g.BaiViets?.Where(b => b.PheDuyet == 2).Select(b => new DienDanBaiVietViewModel()
                    {
                        Id = b.Id,
                        Ten = b.Ten,
                        Alias = b.Alias,
                        TenTaiKhoanTao = b.TaiKhoanTao?.UserName,
                        UpdatedDate = b.UpdatedDate,
                        Avatar = b.TaiKhoanTao?.Avatar
                    }).ToList()
                }).ToList()
            }).ToList();
            return View(model);
        }

        [Route("{alias}.cd-{id}.html")]
        public ActionResult ChuDe(int id, int trang = 1)
        {
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            int totalRow = 0;
            var query = _baiVietRepository.GetAllByChuDe(id, false);
            totalRow = query.Count();
            var ghim = _baiVietRepository.GetAllByChuDe(id, true);
            query = query.OrderByDescending(x => x.UpdatedDate).Skip((trang - 1) * pageSize).Take(pageSize);

            var model = query.Select(item => new DienDanBaiVietViewModel()
            {
                Id = item.Id,
                Ten = item.Ten,
                TenTaiKhoanTao = item.TaiKhoanTao?.UserName,
                SoBinhLuan = item.SoBinhLuan,
                View = item.View,
                Alias = item.Alias,
                UpdatedDate = item.UpdatedDate,
                Avatar = item.TaiKhoanTao?.Avatar,
                BinhLuans = item.BinhLuans?.Select(g => new DienDanBinhLuanViewModel()
                {
                    Id = item.Id,
                    Avatar = item.TaiKhoanTao?.Avatar,
                    TenTaiKhoanTao = item.TaiKhoanTao?.UserName,
                    UpdatedDate = item.UpdatedDate,
                    CreatedDate = item.CreatedDate
                }).ToList()

            });
            var listBaiViet = new PaginationSet<DienDanBaiVietViewModel>()
            {
                Items = model,
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = trang,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            var listGhims = ghim.Select(item => new DienDanBaiVietViewModel()
            {
                Id = item.Id,
                Ten = item.Ten,
                TenTaiKhoanTao = item.TaiKhoanTao?.UserName,
                SoBinhLuan = item.SoBinhLuan,
                View = item.View,
                Alias = item.Alias,
                UpdatedDate = item.UpdatedDate,
                Avatar = item.TaiKhoanTao?.Avatar,
                BinhLuans = item.BinhLuans?.Select(g => new DienDanBinhLuanViewModel()
                {
                    Id = item.Id,
                    Avatar = item.TaiKhoanTao?.Avatar,
                    TenTaiKhoanTao = item.TaiKhoanTao?.UserName,
                    UpdatedDate = item.UpdatedDate,
                    CreatedDate = item.CreatedDate
                }).ToList()
            }).ToList();
            var chuDe = _chuDeRepository.GetSingleByCondition(x => x.Id == id, new string[] { "NhomChuDe" });
            var checkDienDan = false;
            var checkNhom = chuDe.NhomChuDe.NhomQuanTri;
            var idUser = System.Web.HttpContext.Current.User.Identity.GetUserId();
            if (idUser != null)
            {
                if (checkNhom == 0)
                { checkDienDan = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaoBVDienDan; }
                else
                {
                    var checkRole = _appUserRepository.GetRoles(idUser).Where(x => x.Name == "DIENDAN").Count() > 0;
                    if (checkRole)
                        checkDienDan = true;
                    //checkDienDan = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaoBVDienDan;
                }
            }
            var baiViet = new BaiVietPageViewModel()
            {
                Ghims = listGhims,
                BaiViet = listBaiViet,
                ChuDe = new DienDanChuDeViewModel()
                {
                    Id = chuDe.Id,
                    Ten = chuDe.Ten,
                    Alias = chuDe.Alias
                },
                IsTaoChuDe = checkDienDan
            };
            return View(baiViet);
        }

        [Route("them-bai-viet/{idChuDe}")]
        public ActionResult TaoBaiViet(int idChuDe)
        {
            var model = new DienDanBaiVietViewModel();
            List<DienDanNhomChuDe> nhomchuDe = new List<DienDanNhomChuDe>();
            var query = _nhomChuDeRepository.GetAll().ToList();
            var queryChuDe = _chuDeRepository.GetAll().ToList();
            if (!User.IsInRole("Admin"))
            {
                nhomchuDe = query;
            }
            else
            {
                nhomchuDe = query.Where(x => x.NhomQuanTri == 0).ToList();
            }
            var chuDe = queryChuDe.Where(x => x.Id == idChuDe).FirstOrDefault();
            var chuDes = queryChuDe.Where(x => x.IdNhomChuDe == chuDe.IdNhomChuDe).ToList();
            ViewBag.urlString = "/diendan/" + chuDe.Alias + ".cd-" + chuDe.Id + ".html";
            ViewBag.NhomChuDe = nhomchuDe;
            ViewBag.ChuDes = chuDes;
            ViewBag.TenChuDe = chuDe.Ten;
            ViewBag.IdChuDe = idChuDe;
            ViewBag.IdNhomChuDe = chuDe.IdNhomChuDe;
            return View(model);
        }


        [HttpPost]
        public ActionResult ChangeNhomChuDe(int idNhomChuDe)
        {

            var queryChuDe = _chuDeRepository.GetMulti(x => x.IdNhomChuDe == idNhomChuDe).ToList();
            return Json(queryChuDe);
        }

        SystemHistorysAPIController _systemHistorysAPIController = new SystemHistorysAPIController();

        [Route("them-bai-viet/{idChuDe}")]
        [HttpPost]
        [Authorize]
        public ActionResult TaoBaiVietPost(int idChuDe, int nhomchudes, int chudes, DienDanBaiVietViewModel baiVietViewModel)
        {
            var baiViet = new DienDanBaiViet()
            {
                Ten = baiVietViewModel.Ten,
                NoiDung = baiVietViewModel.NoiDung,
                TenTaiKhoanTao = User.Identity.Name,
                Alias = StringHelper.ToUnsignString(baiVietViewModel.Ten),
                IdChuDe = chudes,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
                CreatedBy = User.Identity.GetUserId(),
                UpdatedBy = User.Identity.GetUserId(),
                IdTaiKhoanTao = User.Identity.GetUserId(),
                Status = true,
                Delete = false,
                Ghim = false,
                FlagHome = false,
                SoBinhLuan = 0,
                View = 0,
                PheDuyet = 1
            };
            if (User.IsInRole("Admin"))
            {
                baiViet.Ghim = baiVietViewModel.Ghim;
                baiViet.FlagHome = baiVietViewModel.FlagHome;
                baiViet.PheDuyet = 2;
            }
            var chuDe = _chuDeRepository.GetSingleById(chudes);
            try
            {
                
                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                patchUpload = patchUpload + "/DienDan/";
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                }

                if (baiVietViewModel.TapTins != null)
                {
                    var listTaptin = new List<DienDanTapTinDinhKem>();
                    foreach (var tapTin in baiVietViewModel.TapTins)
                    {
                        if (tapTin != null)
                        {
                            int MaxContentLength = 1024 * 1024 * 3; ; //Size = 1 MB
                            var AllowedFileExtensions = ConfigHelper.GetByKey("FileType").Split('|');
                            var ext = tapTin.FileName.Substring(tapTin.FileName.LastIndexOf('.'));
                            var extension = ext.ToLower();
                            if (!AllowedFileExtensions.Contains(extension))
                            {
                                TempData["successmessage"] = "Vui lòng chọn đúng kiểu tập tin.";
                                return View("TaoBaiViet");
                            }
                            else if (tapTin.ContentLength > MaxContentLength)
                            {
                                TempData["successmessage"] = "Vui lòng chọn file dụng lượng nhỏ hơn 3MB";
                                return View("TaoBaiViet");
                            }
                            else
                            {
                                string fileName = Path.GetFileName(tapTin.FileName);
                                var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                                string path = Path.Combine(Server.MapPath(patchUpload),
                                    fileNamenew);
                                tapTin.SaveAs(path);
                                listTaptin.Add(new DienDanTapTinDinhKem()
                                {
                                    TenTapTin = fileName,
                                    DuongDan = patchUpload + fileNamenew,
                                    Size = tapTin.ContentLength
                                });
                            }
                        }
                    }

                    baiViet.TapTinDinhKems = listTaptin;

                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            _baiVietRepository.Add(baiViet);
            //chuDe.SoChuDe = chuDe.SoChuDe + 1;

            var newData = new ThongBaoViewModel();
            newData.Title = "Tạo mới bài viết diễn đàn";
            newData.Content = baiViet.Ten;
            newData.Link = "/main/diendan/diendanbaiviet";
            newData.Status = 1;
            newData.CreatedDate = DateTime.Now;
            newData.CreatedBy = null;
            _thongBaoController.ThemThongBao(newData);

            _unitOfWork.Commit();
            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Diễn đàn >> Bài viết",
                HanhDong = 0,
                NoiDung = chuDe.Ten + " >> " + baiVietViewModel.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });
            TempData["successmessage"] = "OK";
            return Redirect("/diendan/" + chuDe.Alias + ".cd-" + chuDe.Id + ".html");
            //return Redirect("/diendan/them-bai-viet/" + chudes);
        }

        [Route("sua-bai-viet/{idBaiViet}")]
        public ActionResult SuaBaiViet(int idBaiViet)
        {
            var baiViet = Mapper.Map<DienDanBaiViet, DienDanBaiVietViewModel>(_baiVietRepository.GetSingleByCondition(x => x.Id == idBaiViet, new string[] { "TapTinDinhKems" }));
            int idChuDe = baiViet.IdChuDe;
            List<DienDanNhomChuDe> nhomchuDe = new List<DienDanNhomChuDe>();
            var query = _nhomChuDeRepository.GetAll().ToList();
            var queryChuDe = _chuDeRepository.GetAll().ToList();
            if (!User.IsInRole("Admin"))
            {
                nhomchuDe = query;
            }
            else
            {
                nhomchuDe = query.Where(x => x.NhomQuanTri == 0).ToList();
            }
            var chuDe = queryChuDe.Where(x => x.Id == idChuDe).FirstOrDefault();
            var chuDes = queryChuDe.Where(x => x.IdNhomChuDe == chuDe.IdNhomChuDe).ToList();
            ViewBag.urlString = "/diendan/" + chuDe.Alias + ".cd-" + chuDe.Id + ".html";
            ViewBag.NhomChuDe = nhomchuDe;
            ViewBag.ChuDes = chuDes;
            ViewBag.TenChuDe = chuDe.Ten;
            ViewBag.IdChuDe = idChuDe;
            ViewBag.IdNhomChuDe = chuDe.IdNhomChuDe;
            return View(baiViet);
        }

        [Route("sua-bai-viet/{idBaiViet}")]
        [HttpPost]
        public ActionResult SuaBaiViet(DienDanBaiVietViewModel baiVietViewModel, int nhomchudes, int chudes)
        {
            var baiViet = _baiVietRepository.GetSingleById(baiVietViewModel.Id);
            baiViet.Ten = baiVietViewModel.Ten;
            baiViet.NoiDung = baiVietViewModel.NoiDung;
            baiViet.TenTaiKhoanTao = User.Identity.Name;
            baiViet.IdChuDe = chudes;
            baiViet.Alias = StringHelper.ToUnsignString(baiVietViewModel.Ten);
            baiViet.UpdatedDate = DateTime.Now;
            baiViet.UpdatedBy = User.Identity.GetUserId();
            if (User.IsInRole("Admin"))
            {
                baiViet.Ghim = baiVietViewModel.Ghim;
                baiViet.FlagHome = baiVietViewModel.FlagHome;
            }
            try
            {
                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                patchUpload = patchUpload + "/DienDan/";
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                }

                if (baiVietViewModel.TapTins != null)
                {
                    var listTaptin = new List<DienDanTapTinDinhKem>();
                    foreach (var tapTin in baiVietViewModel.TapTins)
                    {
                        if (tapTin != null)
                        {
                            int MaxContentLength = 1024 * 1024 * 3; ; //Size = 1 MB
                            var AllowedFileExtensions = ConfigHelper.GetByKey("FileType").Split('|');
                            var ext = tapTin.FileName.Substring(tapTin.FileName.LastIndexOf('.'));
                            var extension = ext.ToLower();
                            if (!AllowedFileExtensions.Contains(extension))
                            {
                                TempData["successmessage"] = "Vui lòng chọn đúng kiểu tập tin.";
                                return View("TaoBaiViet");
                            }
                            else if (tapTin.ContentLength > MaxContentLength)
                            {
                                TempData["successmessage"] = "Vui lòng chọn file dụng lượng nhỏ hơn 3MB";
                                return View("TaoBaiViet");
                            }
                            else
                            {
                                string fileName = Path.GetFileName(tapTin.FileName);
                                var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                                string path = Path.Combine(Server.MapPath(patchUpload),
                                    fileNamenew);
                                tapTin.SaveAs(path);
                                listTaptin.Add(new DienDanTapTinDinhKem()
                                {
                                    TenTapTin = fileName,
                                    DuongDan = patchUpload + fileNamenew,
                                    Size = tapTin.ContentLength
                                });
                            }
                        }
                    }

                    baiViet.TapTinDinhKems = listTaptin;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            _unitOfWork.Commit();

            var chuDe = _chuDeRepository.GetSingleById(baiViet.IdChuDe);

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Diễn đàn >> Bài viết",
                HanhDong = 1,
                NoiDung = chuDe.Ten + " >> " + baiViet.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });
            return Redirect("/diendan/sua-bai-viet/" + baiViet.Id);
        }

        [Route("{alias}.bv-{id}.html")]
        public ActionResult BaiViet(int id, int trang = 1)
        {
            var idUser = User.Identity.GetUserId();
            var baiViet = _baiVietRepository.GetById(id, idUser);
            baiViet.View = baiViet.View + 1;
            _unitOfWork.Commit();
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            int totalRow = 0;
            var query = _binhLuanRepository.GetByBaiViet(id, idUser);
            totalRow = query.Count();
            query = query.OrderBy(x => x.UpdatedDate).Skip((trang - 1) * pageSize).Take(pageSize);

            var model = query.Select(item => new DienDanBinhLuanViewModel()
            {
                Id = item.Id,
                NoiDung = item.NoiDung,
                TenTaiKhoanTao = item.TaiKhoanTao?.UserName,
                Avatar = item.TaiKhoanTao?.Avatar,
                SoLike = item.SoLike,
                IsLike = item.Likes.Count > 0,
                CreatedDate = item.CreatedDate,
                TapTinDinhKems = item.TapTinDinhKems.Select(g => new DienDanTapTinDinhKemViewModel()
                {
                    TenTapTin = g.TenTapTin,
                    Size = g.Size,
                    DuongDan = g.DuongDan,
                    View = g.View
                }).ToList()
            });
            var binhLuan = new PaginationSet<DienDanBinhLuanViewModel>()
            {
                Items = model,
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = trang,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            var chuDe = _chuDeRepository.GetSingleById(baiViet.IdChuDe);

            var checkDienDan = false;
            if (idUser != null)
            {
                checkDienDan = _appUserRepository.GetSingleByCondition(x => x.Id == idUser).IsTaoBVDienDan;
            }

            var baiVietPage = new BinhLuanPageViewModel();
            if (baiViet.IdChuDe == 16 || baiViet.IdChuDe == 17)
            {
                baiVietPage = new BinhLuanPageViewModel()
                {
                    BaiViet = new DienDanBaiVietViewModel()
                    {
                        Id = baiViet.Id,
                        Ten = baiViet.Ten,
                        UpdatedDate = baiViet.UpdatedDate,
                        NoiDung = baiViet.NoiDung,
                        TenTaiKhoanTao = baiViet.TaiKhoanTao?.UserName,
                        Avatar = baiViet.TaiKhoanTao?.Avatar,
                        SoLike = baiViet.SoLike,
                        IsLike = baiViet.Likes.Count > 0,
                        TapTinDinhKems = baiViet.TapTinDinhKems.Select(g => new DienDanTapTinDinhKemViewModel()
                        {
                            TenTapTin = g.TenTapTin,
                            Size = g.Size,
                            DuongDan = g.DuongDan,
                            View = g.View
                        }).ToList()
                    },
                    ChuDe = new DienDanChuDeViewModel()
                    {
                        Id = chuDe.Id,
                        Ten = chuDe.Ten,
                        Alias = chuDe.Alias,
                    },
                    BinhLuans = binhLuan,
                    IdBaiViet = baiViet.Id,
                    IsTaoChuDe = ((_appUserRepository.GetSingleByCondition(x => x.UserName == "Admin").Id) == idUser) ? true : false
                };
            } else
            {
                baiVietPage = new BinhLuanPageViewModel()
                {
                    BaiViet = new DienDanBaiVietViewModel()
                    {
                        Id = baiViet.Id,
                        Ten = baiViet.Ten,
                        UpdatedDate = baiViet.UpdatedDate,
                        NoiDung = baiViet.NoiDung,
                        TenTaiKhoanTao = baiViet.TaiKhoanTao?.UserName,
                        Avatar = baiViet.TaiKhoanTao?.Avatar,
                        SoLike = baiViet.SoLike,
                        IsLike = baiViet.Likes.Count > 0,
                        TapTinDinhKems = baiViet.TapTinDinhKems.Select(g => new DienDanTapTinDinhKemViewModel()
                        {
                            TenTapTin = g.TenTapTin,
                            Size = g.Size,
                            DuongDan = g.DuongDan,
                            View = g.View
                        }).ToList()
                    },
                    ChuDe = new DienDanChuDeViewModel()
                    {
                        Id = chuDe.Id,
                        Ten = chuDe.Ten,
                        Alias = chuDe.Alias,
                    },
                    BinhLuans = binhLuan,
                    IdBaiViet = baiViet.Id,
                    IsTaoChuDe = checkDienDan
                };
            }
            
            return View(baiVietPage);
        }

        [Route("tim-kiem.html")]
        public ActionResult Search(string search, int page = 1)
        {
            ViewBag.Search = search;
            int pageSize = int.Parse(ConfigHelper.GetByKey("PageSize"));
            var posts = _baiVietRepository.GetMulti(x => x.Status && !x.Delete && x.PheDuyet == 2);
            if (!string.IsNullOrEmpty(search))
            {
                search = StringHelper.ConvertToUnString(search);
                posts = posts.Where(x => StringHelper.ConvertToUnString(x.Ten).Contains(search));
            }
            var totalRow = posts.Count();
            posts = posts.OrderByDescending(x => x.Id).Skip((page - 1) * pageSize).Take(pageSize);
            var seachPaginationSet = new PaginationSet<DienDanBaiVietViewModel>()
            {
                Items = Mapper.Map<IEnumerable<DienDanBaiViet>, IEnumerable<DienDanBaiVietViewModel>>(posts),
                MaxPages = int.Parse(ConfigHelper.GetByKey("MaxPage")),
                Page = page,
                TotalCount = totalRow,
                TotalPages = (int)Math.Ceiling((double)totalRow / pageSize)
            };
            return View(seachPaginationSet);
        }


        [HttpPost]
        [Authorize]
        public ActionResult AddBinhLuan(DienDanBinhLuanViewModel binhLuanViewModel)
        {
            var binhLuan = new DienDanBinhLuan()
            {
                NoiDung = binhLuanViewModel.NoiDung,
                TenTaiKhoanTao = User.Identity.Name,
                IdBaiViet = binhLuanViewModel.IdBaiViet,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now,
                CreatedBy = User.Identity.GetUserId(),
                UpdatedBy = User.Identity.GetUserId(),
                IdTaiKhoanTao = User.Identity.GetUserId(),
                Status = true,
                Delete = false,
            };
            try
            {
                string patchUpload = ConfigHelper.GetByKey("PatchUpload");
                patchUpload = patchUpload + "/DienDan/";
                if (!Directory.Exists(System.Web.HttpContext.Current.Server.MapPath(patchUpload)))
                {
                    Directory.CreateDirectory(System.Web.HttpContext.Current.Server.MapPath(patchUpload));
                }

                if (binhLuanViewModel.TapTins != null)
                {
                    var listTaptin = new List<DienDanTapTinDinhKem>();
                    foreach (var tapTin in binhLuanViewModel.TapTins)
                    {
                        if (tapTin != null && tapTin.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(tapTin.FileName);
                            var fileNamenew = DateTime.Now.ToString("yyyyMMddhhmmsss") + "_" + fileName;
                            string path = Path.Combine(Server.MapPath(patchUpload),
                                fileNamenew);
                            tapTin.SaveAs(path);
                            listTaptin.Add(new DienDanTapTinDinhKem()
                            {
                                TenTapTin = fileName,
                                DuongDan = patchUpload + fileNamenew,
                                Size = tapTin.ContentLength
                            });
                        }
                    }

                    binhLuan.TapTinDinhKems = listTaptin;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            _binhLuanRepository.Add(binhLuan);
            var baiViet = _baiVietRepository.GetSingleById(binhLuanViewModel.IdBaiViet);
            var chuDe = _chuDeRepository.GetSingleById(baiViet.IdChuDe);
            //chuDe.SoBaiViet = chuDe.SoBaiViet + 1;
            baiViet.SoBinhLuan = baiViet.SoBinhLuan + 1;
            baiViet.UpdatedDate = DateTime.Now;

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Diễn đàn >> Bài viết >> Bình luận",
                HanhDong = 0,
                NoiDung = chuDe.Ten + " >> " + baiViet.Ten + " >> " + binhLuanViewModel.NoiDung,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            _unitOfWork.Commit();

            return Redirect("/diendan/" + baiViet.Alias + ".bv-" + baiViet.Id + ".html");
        }

        [ChildActionOnly]
        //[OutputCache(Duration = 300)]
        public ActionResult HeaderDienDan()
        {
            var listMoiNhat = _baiVietRepository.GetMulti(x => !x.Delete && x.Status && x.PheDuyet == 2)
                .OrderByDescending(z => z.CreatedDate).Take(10).ToList();
            var listXemNhieuNhats = _baiVietRepository.GetMulti(x => !x.Delete && x.Status && x.PheDuyet == 2)
                .OrderByDescending(z => z.View).Take(10).ToList();
            var listGhims = _baiVietRepository.GetMulti(x => !x.Delete && x.Status && x.FlagHome && x.PheDuyet == 2).Take(10).ToList();
            var listTop = _baiVietRepository.GetMulti(x => !x.Delete && x.Status && x.PheDuyet == 2).OrderByDescending(z => z.SoLike).Take(10).ToList();
            var headerDienDan = new HeaderDienDanViewModel()
            {
                BaiVietMoiNhats = listMoiNhat.Select(item => new DienDanBaiVietViewModel()
                {
                    Id = item.Id,
                    IdChuDe = item.IdChuDe,
                    Ten = item.Ten,
                    Alias = item.Alias,
                    TenTaiKhoanTao = item.TenTaiKhoanTao,
                    SoBinhLuan = item.SoBinhLuan
                }).ToList(),
                BaiVietXemNhieuNhats = listXemNhieuNhats.Select(item => new DienDanBaiVietViewModel()
                {
                    Id = item.Id,
                    IdChuDe = item.IdChuDe,
                    Ten = item.Ten,
                    Alias = item.Alias,
                    TenTaiKhoanTao = item.TenTaiKhoanTao,
                    SoBinhLuan = item.SoBinhLuan
                }).ToList(),
                BaiVietNongs = listTop.Select(item => new DienDanBaiVietViewModel()
                {
                    Id = item.Id,
                    IdChuDe = item.IdChuDe,
                    Ten = item.Ten,
                    Alias = item.Alias,
                    TenTaiKhoanTao = item.TenTaiKhoanTao,
                    SoBinhLuan = item.SoBinhLuan
                }).ToList(),
                BaiGhims = listGhims.Select(item => new DienDanBaiVietViewModel()
                {
                    Id = item.Id,
                    IdChuDe = item.IdChuDe,
                    Ten = item.Ten,
                    Alias = item.Alias,
                    TenTaiKhoanTao = item.TenTaiKhoanTao,
                    SoBinhLuan = item.SoBinhLuan
                }).ToList(),
            };
            return PartialView(headerDienDan);
        }

        [HttpPost]
        [Authorize]
        public ActionResult Like(LikeViewModel likeViewModel)
        {
            var idUser = User.Identity.GetUserId();
            var query = _likeRepository.GetMulti(x =>
                x.IdUser == idUser && (likeViewModel.IdBinhLuan == null || x.IdBinhLuan == likeViewModel.IdBinhLuan)
                                   && (likeViewModel.IdBaiViet == null && x.IdBaiViet == likeViewModel.IdBaiViet));
            if (query.Count() > 0)
            {
                return Json(new
                {
                    Status = true
                });
            }
            var like = new Like()
            {
                IdUser = idUser,
                IdBaiViet = likeViewModel.IdBaiViet,
                IdBinhLuan = likeViewModel.IdBinhLuan
            };
            _likeRepository.Add(like);
            if (like.IdBaiViet != null)
            {
                var baiViet = _baiVietRepository.GetSingleById(like.IdBaiViet.GetValueOrDefault());
                baiViet.SoLike++;
            }
            if (like.IdBinhLuan != null)
            {
                var binhLuan = _binhLuanRepository.GetSingleById(like.IdBinhLuan.GetValueOrDefault());
                binhLuan.SoLike++;
            }
            _unitOfWork.Commit();
            return Json(new
            {
                Status = true
            });
        }

        [HttpPost]
        [Authorize]
        public ActionResult HuyLike(LikeViewModel likeViewModel)
        {
            var idUser = User.Identity.GetUserId();
            if (likeViewModel.IdBaiViet != null)
            {
                var baiViet = _baiVietRepository.GetSingleById(likeViewModel.IdBaiViet.GetValueOrDefault());
                baiViet.SoLike++;
                _likeRepository.DeleteMulti(x => x.IdBaiViet == baiViet.Id && x.IdUser == idUser);
            }
            if (likeViewModel.IdBinhLuan != null)
            {
                var binhLuan = _binhLuanRepository.GetSingleById(likeViewModel.IdBinhLuan.GetValueOrDefault());
                binhLuan.SoLike++;
                _likeRepository.DeleteMulti(x => x.IdBinhLuan == binhLuan.Id && x.IdUser == idUser);
            }
            _unitOfWork.Commit();
            return Json(new
            {
                Status = true
            });
        }

        [HttpDelete]
        [Authorize]
        public ActionResult DeleteBaiViet(int idBaiViet)
        {
            var bv = _baiVietRepository.GetSingleById(idBaiViet);
            var idChuDe = bv.IdChuDe;
            var baiViet = _baiVietRepository.Delete(idBaiViet);
            var chuDe = _chuDeRepository.GetSingleById(idChuDe);
            if (baiViet.PheDuyet == 2)
            {
                chuDe.SoChuDe = chuDe.SoChuDe - 1;
            }
            baiViet.Delete = true;

            

            _systemHistorysAPIController.Create(new SystemHistorysViewModel
            {
                ChucNang = "Diễn đàn >> Bài viết >> Bình luận",
                HanhDong = 2,
                NoiDung = bv.Ten,
                NgayThucHien = DateTime.Now,
                NguoiThucHien = User.Identity.GetUserId()
            });

            _chuDeRepository.Update(chuDe);
            _unitOfWork.Commit();
            return Json(new
            {
                Status = true,
                Url = "/diendan/" + chuDe.Alias + ".cd-" + chuDe.Id + ".html"
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpDelete]
        [Authorize]
        public ActionResult DeleteFile(int id, int idbv)
        {
            _dienDanTapTinDinhKemRepository.DeleteMulti(x => x.Id == id);
            _unitOfWork.Commit();
            return Json(new
            {
                Status = true,
                Url = "/diendan/sua-bai-viet/" + idbv
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpDelete]
        [Authorize]
        public ActionResult DeleteBinhLuan(int idBinhLuan)
        {
            var binhLuan = _binhLuanRepository.GetSingleById(idBinhLuan);
            var idBaiViet = binhLuan.IdBaiViet;
            binhLuan.Delete = true;

            var baiViet = _baiVietRepository.GetSingleById(idBaiViet);
            baiViet.SoBinhLuan = baiViet.SoBinhLuan - 1;

            _unitOfWork.Commit();
            return Json(new
            {
                Status = true,
                Url = "/diendan/" + baiViet.Alias + ".bv-" + baiViet.Id + ".html"
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [Authorize]
        public ActionResult UpdateBinhLuan(DienDanBinhLuanViewModel binhLuanViewModel)
        {
            var binhLuan = _binhLuanRepository.GetSingleById(binhLuanViewModel.Id);
            binhLuan.NoiDung = binhLuanViewModel.NoiDung;
            _unitOfWork.Commit();
            return Json(new
            {
                Status = true
            });
        }
    }
}