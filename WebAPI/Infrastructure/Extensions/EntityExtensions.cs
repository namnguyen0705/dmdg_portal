using System;
using System.Globalization;
using System.Linq;
using Data.Models;
using Data.Models.DienDan;
using WebAPI.Models;
using WebAPI.Models.DeXuat;
using WebAPI.Models.DienDan;
using WebAPI.Models.DuAn;
using WebAPI.Models.Systems;

namespace WebAPI.Infrastructure.Extensions
{
    public static class EntityExtensions
    {

        public static void UpdateFunction(this Function function, FunctionViewModel functionVm)
        {
            function.Name = functionVm.Name;
            function.DisplayOrder = functionVm.DisplayOrder;
            function.IconCss = functionVm.IconCss;
            function.Status = functionVm.Status;
            function.ParentId = functionVm.ParentId;
            function.Status = functionVm.Status;
            function.Url = functionVm.Url;
            function.IdFunction = functionVm.IdFunction;
            function.Menu = functionVm.Menu;
            function.Color = functionVm.Color;
        }

        public static void UpdateGTTTiepNhan(this PortalGTTTiepNhan function, PortalGTTTiepNhanViewModel functionVm)
        {
            function.Name = functionVm.Name;
            function.Content = functionVm.Content;
            
            if (function.ThoiDiemBaoGia != null)
            {
                function.ThoiDiemBaoGia = DateTime.ParseExact(functionVm.ThoiDiemBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            if (function.ThoiHanBaoGia != null)
            {
                function.ThoiHanBaoGia = DateTime.ParseExact(functionVm.ThoiHanBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
        }

        public static void ThongBao(this ThongBao appUser, ThongBaoViewModel tbViewModel)
        {
            appUser.Title = tbViewModel.Title;
            appUser.Content = tbViewModel.Content;
            appUser.Link = tbViewModel.Link;
            appUser.Status = tbViewModel.Status;
        }

        public static void UpdatePermission(this Permission permission, PermissionViewModel permissionVm)
        {
            permission.RoleId = permissionVm.RoleId;
            permission.FunctionId = permissionVm.FunctionId;
            permission.CanCreate = permissionVm.CanCreate;
            permission.CanDelete = permissionVm.CanDelete;
            permission.CanRead = permissionVm.CanRead;
            permission.CanUpdate = permissionVm.CanUpdate;
            permission.CanGet = permissionVm.CanGet;
        }

        public static void UpdateApplicationRole(this AppRole appRole, ApplicationRoleViewModel appRoleViewModel,
            string action = "add")
        {
            if (action == "update")
                appRole.Id = appRoleViewModel.Id;
            else
                appRole.Id = Guid.NewGuid().ToString();
            appRole.Name = appRoleViewModel.Name;
            appRole.Description = appRoleViewModel.Description;
            appRole.GhiChu = appRoleViewModel.GhiChu;
            appRole.Status = appRoleViewModel.Status;
        }



        public static void UpdateDuAnCongTrinh(this DuAnCongTrinh da, DuAnCongTrinhViewModel vm)
        {
            da.TenDuAn = vm.TenDuAn;
            da.IdGiaiDoanDuAn = vm.IdGiaiDoanDuAn;
            da.ThoiDiemXayDung = vm.ThoiDiemXayDung;
            da.DuaVaoSuDungNam = vm.DuaVaoSuDungNam;
            da.DuaVaoSuDungThang = vm.DuaVaoSuDungThang;
            da.DiaDiem = vm.DiaDiem;
            da.ChuDauTu = vm.ChuDauTu;
            da.HinhThucDauTu = vm.HinhThucDauTu;
            da.NguonVon = vm.NguonVon;
            da.IdLoaiCongTrinh = vm.IdLoaiCongTrinh;
            da.IdCapCongTrinh = vm.IdCapCongTrinh;
            da.IdNhomCongTrinh = vm.IdNhomCongTrinh;
            da.QuyMoCongSuatThietKeDonVi = vm.QuyMoCongSuatThietKeDonVi;
            da.QuyMoCongSuatThietKeGiaTri = vm.QuyMoCongSuatThietKeGiaTri;
            da.QuyChuanApDung = vm.QuyChuanApDung;
            da.TieuChuanApDung = vm.TieuChuanApDung;
            da.TMDT = vm.TMDT;
            da.SuatDauTuDonVi = vm.SuatDauTuDonVi;
            da.SuatDauTuGiaTri = vm.SuatDauTuGiaTri;
            da.DuongDanFile = vm.DuongDanFile;
            da.Order = vm.Order;
            da.Status = vm.Status;
            da.TenCongTrinh = vm.TenCongTrinh;
            da.IdTinh = vm.IdTinh;
            da.IdCongTrinh = vm.IdCongTrinh;
            da.GhiChu = vm.GhiChu;
        }

        public static void UpdateUser(this AppUser appUser, AppUserViewModel appUserViewModel, string action = "add")
        {
            appUser.Id = appUserViewModel.Id;
            appUser.FullName = appUserViewModel.FullName;
            appUser.Email = appUserViewModel.Email;
            appUser.Address = appUserViewModel.Address;
            appUser.UserName = appUserViewModel.UserName;
            appUser.PhoneNumber = appUserViewModel.PhoneNumber;
            appUser.Gender = appUserViewModel.Gender == "True";
            appUser.Status = appUserViewModel.Status;
            appUser.Address = appUserViewModel.Address;
            appUser.Avatar = appUserViewModel.Avatar;
            appUser.IsSystem = appUserViewModel.IsSystem;
            if (appUserViewModel.BirthDay != null)
            {
                appUser.BirthDay = DateTime.ParseExact(appUserViewModel.BirthDay, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (appUserViewModel.Avatar == null)
            {
                appUser.Avatar = "/UploadedFiles/Avatars/avatar.png";
            }

            appUser.IsToChucCaNhan = appUserViewModel.IsToChucCaNhan;
            appUser.SoChungMinhThu = appUserViewModel.SoChungMinhThu;
            if (appUserViewModel.NgayCap != null)
            {
                appUser.NgayCap = DateTime.ParseExact(appUserViewModel.NgayCap, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            appUser.NoiCap = appUserViewModel.NoiCap;
            appUser.Fax = appUserViewModel.Fax;
            appUser.DanhMucNoiDung = appUserViewModel.DanhMucNoiDung;
            appUser.IsNhanThongTinSoLieu = appUserViewModel.IsNhanThongTinSoLieu;
            appUser.IsKhaiThacQuaInternet = appUserViewModel.IsKhaiThacQuaInternet;
            if (appUserViewModel.KhaiThacTuNgay != null)
            {
                appUser.KhaiThacTuNgay = DateTime.ParseExact(appUserViewModel.KhaiThacTuNgay, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (appUserViewModel.KhaiThacDenNgay != null)
            {
                appUser.KhaiThacDenNgay = DateTime.ParseExact(appUserViewModel.KhaiThacDenNgay, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            appUser.IsNhanTrucTiep = appUserViewModel.IsNhanTrucTiep;
            appUser.IsNhanQuaBuiDien = appUserViewModel.IsNhanQuaBuiDien;
            appUser.IsNhanQuaCongVan = appUserViewModel.IsNhanQuaCongVan;
            appUser.IsNhanQuaEmail = appUserViewModel.IsNhanQuaEmail;
            appUser.IsNhanQuaFax = appUserViewModel.IsNhanQuaFax;
            appUser.IsThongTinDuAn = appUserViewModel.IsThongTinDuAn;
            appUser.IsDoanhNghiepBG = appUserViewModel.IsDoanhNghiepBG;
            appUser.IsExcel = appUserViewModel.IsExcel;
        }

        public static void UpdateFolder(this PortalFolder folder, PortalFolderViewModel folderViewModel)
        {
            folder.Name = folderViewModel.Name;
            folder.ParentId = folderViewModel.ParentId;
        }

        public static void UpdateFile(this PortalFile file, PortalFileViewModel fileViewModel)
        {
            file.Name = fileViewModel.Name;
            file.IdFolder = fileViewModel.IdFolder;
            file.CreatedDate = fileViewModel.CreatedDate;
            file.CreatedBy = fileViewModel.CreatedBy;
        }

        public static void UpdateContactDetail(this PortalContactDetail contactDetail,
            PortalContactDetailViewModel contactDetailViewModel)
        {
            contactDetail.Name = contactDetailViewModel.Name;
            contactDetail.Address = contactDetailViewModel.Address;
            contactDetail.Description = contactDetailViewModel.Description;
            contactDetail.Email = contactDetailViewModel.Email;
            contactDetail.Facebook = contactDetailViewModel.Facebook;
            contactDetail.Fax = contactDetailViewModel.Fax;
            contactDetail.Lat = contactDetailViewModel.Lat;
            contactDetail.Lng = contactDetailViewModel.Lng;
            contactDetail.Logo = contactDetailViewModel.Logo;
            contactDetail.Phone = contactDetailViewModel.Phone;
            contactDetail.Website = contactDetailViewModel.Website;
            contactDetail.Phone = contactDetailViewModel.Phone;
            contactDetail.Youtube = contactDetailViewModel.Youtube;
            contactDetail.YoutubeDetail = contactDetailViewModel.YoutubeDetail;
            contactDetail.Other = contactDetailViewModel.Other;
            contactDetail.Office = contactDetailViewModel.Office;
            contactDetail.TenTiengAnh = contactDetailViewModel.TenTiengAnh;
            contactDetail.Twitter = contactDetailViewModel.Twitter;
            contactDetail.Google = contactDetailViewModel.Google;
            contactDetail.Linkedin = contactDetailViewModel.Linkedin;
            contactDetail.facebookImg = contactDetailViewModel.facebookImg;
            contactDetail.youtubeImg = contactDetailViewModel.youtubeImg;
            contactDetail.googleImg = contactDetailViewModel.googleImg;
            contactDetail.twitterImg = contactDetailViewModel.twitterImg;
            contactDetail.instagramImg = contactDetailViewModel.instagramImg;
            contactDetail.Favicon = contactDetailViewModel.Favicon;
            contactDetail.DieuKhoanDangKy = contactDetailViewModel.DieuKhoanDangKy;
        }

        public static void UpdatePage(this PortalPage page, PortalPageViewModel pageViewModel)
        {
            page.Name = pageViewModel.Name;
            page.Alias = pageViewModel.Alias;
            page.Content = pageViewModel.Content;
            page.Image = pageViewModel.Image;
            page.Description = pageViewModel.Description;
            page.HomeFlag = pageViewModel.HomeFlag;
            page.DisplaySort = pageViewModel.DisplaySort;
        }

        public static void UpdateDienDanBaiViet(this DienDanBaiViet db, DienDanBaiVietViewModel vm)
        {
            db.IdChuDe = vm.IdChuDe;
            db.Alias = vm.Alias;
            db.Ten = vm.Ten;
            db.MoTa = vm.MoTa;
            db.NoiDung = vm.NoiDung;
            db.View = vm.View;
            db.SoBinhLuan = vm.SoBinhLuan;
            db.TenTaiKhoanTao = vm.TenTaiKhoanTao;
            db.SoLike = vm.SoLike;
            db.Ghim = vm.Ghim;
            db.FlagHome = vm.FlagHome;
            db.Status = vm.Status;
            db.isViPham = vm.isViPham;
        }

        public static void UpdatePostCategory(this PortalPostCategory postCategory, PortalPostCategoryViewModel postCategoryVm)
        {
            postCategory.Id = postCategoryVm.Id;
            postCategory.Name = postCategoryVm.Name;
            postCategory.Description = postCategoryVm.Description;
            postCategory.Alias = postCategoryVm.Alias;
            postCategory.ParentId = postCategoryVm.ParentId;
            postCategory.DisplayOrder = postCategoryVm.DisplayOrder;
            postCategory.Image = postCategoryVm.Image;
            postCategory.HomeFlag = postCategoryVm.HomeFlag;
            postCategory.IconCss = postCategoryVm.IconCss;
            postCategory.Status = postCategoryVm.Status;
            postCategory.MetaKeyword = postCategoryVm.MetaKeyword;
            postCategory.MetaDescription = postCategoryVm.MetaDescription;
        }

        public static void UpdateDanhMucKhuVuc(this DanhMucKhuVuc dmkv, DanhMucKhuVucViewModel dmkvVM)
        {
            dmkv.Ten = dmkvVM.Ten;
            dmkv.Ma = dmkvVM.Ma;
        }

        public static void UpdateGTTCategory(this PortalGTTCategory postCategory, PortalGTTCategoryViewModel postCategoryVm)
        {
            postCategory.Id = postCategoryVm.Id;
            postCategory.Name = postCategoryVm.Name;
            postCategory.Description = postCategoryVm.Description;
            postCategory.Alias = postCategoryVm.Alias;
            postCategory.ParentId = postCategoryVm.ParentId;
            postCategory.DisplayOrder = postCategoryVm.DisplayOrder;
            postCategory.Image = postCategoryVm.Image;
            postCategory.HomeFlag = postCategoryVm.HomeFlag;
            postCategory.IconCss = postCategoryVm.IconCss;
            postCategory.Status = postCategoryVm.Status;
            postCategory.MetaKeyword = postCategoryVm.MetaKeyword;
            postCategory.MetaDescription = postCategoryVm.MetaDescription;
        }

        public static void UpdatePost(this PortalPost post, PortalPostViewModel postVm)
        {
            post.Id = postVm.Id;
            post.Name = postVm.Name;
            post.Description = postVm.Description;
            post.Alias = postVm.Alias;
            post.CategoryId = postVm.CategoryId;
            post.Content = postVm.Content;
            post.Image = postVm.Image;
            post.HomeFlag = postVm.HomeFlag;
            post.HotFlag = postVm.HotFlag;
            post.ViewCount = postVm.ViewCount;
            post.HienThi = postVm.HienThi;
            post.MetaKeyword = postVm.MetaKeyword;
            post.MetaDescription = postVm.MetaDescription;
            post.Status = postVm.Status;
            post.CreatedDate = postVm.CreatedDate;
            post.Tags = postVm.Tags;
            post.isViPham = postVm.isViPham;
        }

        public static void UpdateGTT(this PortalGTT post, PortalGTTViewModel postVm)
        {
            post.Name = postVm.Name;
            post.Description = postVm.Description;
            post.Alias = postVm.Alias;
            post.Content = postVm.Content;
            post.Image = postVm.Image;
            post.HomeFlag = postVm.HomeFlag;
            post.HotFlag = postVm.HotFlag;
            post.ViewCount = postVm.ViewCount;
            post.HienThi = postVm.HienThi;
            post.MetaKeyword = postVm.MetaKeyword;
            post.MetaDescription = postVm.MetaDescription;
            post.Status = postVm.Status;
            post.FilePath = postVm.FilePath;
            post.Order = postVm.Order;
            post.IdCoQuanBanHanh = postVm.IdCoQuanBanHanh;
            if (!string.IsNullOrEmpty(postVm.NgayBanHanh))
            {
                post.NgayBanHanh = DateTime.ParseExact(postVm.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            if (!string.IsNullOrEmpty(postVm.ThoiDiemBaoGia) && postVm.ThoiDiemBaoGia != "Invalid date")
            {
                post.ThoiDiemBaoGia = DateTime.ParseExact(postVm.ThoiDiemBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(postVm.ThoiHanBaoGia) && postVm.ThoiHanBaoGia != "Invalid date")
            {
                post.ThoiHanBaoGia = DateTime.ParseExact(postVm.ThoiHanBaoGia, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            post.DonViBaoGia = postVm.ToChucBaoGia;
            post.AvatarDonVi = postVm.AvatarDonVi;
        }

        public static void UpdateSlide(this PortalSlide slide, PortalSlideViewModel slideViewModel)
        {
            slide.Content = slideViewModel.Content;
            slide.Name = slideViewModel.Name;
            slide.Description = slideViewModel.Description;
            slide.DisplayOrder = slideViewModel.DisplayOrder;
            slide.Image = slideViewModel.Image;
            slide.Status = slideViewModel.Status;
            slide.Url = slideViewModel.Url;
            slide.ThumbnailImage = slideViewModel.ThumbnailImage;
            slide.Type = slideViewModel.Type;
        }

        public static void UpdateLinkWeb(this PortalLinkWeb linkWeb, PortalLinkWebViewModel linkWebViewModel)
        {
            linkWeb.Name = linkWebViewModel.Name;
            linkWeb.Url = linkWebViewModel.Url;
            linkWeb.Image = linkWebViewModel.Image;
            linkWeb.Status = linkWebViewModel.Status;
            linkWeb.DisplayOrder = linkWebViewModel.DisplayOrder;
            linkWeb.Description = linkWebViewModel.Description;
            linkWeb.TypeLink = linkWebViewModel.TypeLink;
            linkWeb.CreatedDate = linkWebViewModel.CreatedDate;
            if (!string.IsNullOrEmpty(linkWebViewModel.ThoiGianDang))
            {
                linkWeb.ThoiGianDang = DateTime.ParseExact(linkWebViewModel.ThoiGianDang, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(linkWebViewModel.ThoiGianHetHan))
            {
                linkWeb.ThoiGianHetHan = DateTime.ParseExact(linkWebViewModel.ThoiGianHetHan, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
        }

        public static void UpdateLibrary(this PortalLibrary library, PortalLibraryViewModel libraryViewModel)
        {
            library.Name = libraryViewModel.Name;
            library.Alias = libraryViewModel.Alias;
            library.Type = libraryViewModel.Type;
            library.Url = libraryViewModel.Url;
            library.Description = libraryViewModel.Description;
            library.ThumbnailImage = libraryViewModel.ThumbnailImage;
            library.HomeFlag = libraryViewModel.HomeFlag;
            library.Status = libraryViewModel.Status;
            library.PortalLibraryDetails = libraryViewModel.PortalLibraryDetails.Select(item =>
                new PortalLibraryDetail()
                {
                    Path = item.Path,
                    ThumbnailImage = item.ThumbnailImage,
                    Caption = item.Caption,
                    DisplayOrder = item.DisplayOrder
                }).ToList();
        }

        public static void UpdateReceiveNew(this PortalReceiveNew receiveNew,
            PortalReceiveNewViewModel receiveNewViewModel)
        {
            receiveNew.FullName = receiveNewViewModel.FullName;
            receiveNew.Email = receiveNewViewModel.Email;
            receiveNew.Status = receiveNewViewModel.Status;
        }

        public static void UpdateDocument(this PortalDocument document, PortalDocumentViewModel documentViewModel)
        {
            document.IdCategory = documentViewModel.IdCategory;
            document.Code = documentViewModel.Code;
            document.Name = documentViewModel.Name;
            document.Alias = documentViewModel.Alias;
            if (documentViewModel.DateIssued != "Invalid date" && !string.IsNullOrEmpty(documentViewModel.DateIssued))
            {
                document.DateIssued = DateTime.ParseExact(documentViewModel.DateIssued, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            if (!string.IsNullOrEmpty(documentViewModel.EffectiveDate))
            {
                document.EffectiveDate = DateTime.ParseExact(documentViewModel.EffectiveDate, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }

            document.IdCoQuanBanHanh = documentViewModel.IdCoQuanBanHanh;
            document.IdThayTheVanBan = documentViewModel.IdThayTheVanBan;
            document.TinhTrang = documentViewModel.TinhTrang;
            document.Signer = documentViewModel.Signer;
            document.AgencyIssued = documentViewModel.AgencyIssued;
            document.FilePath = documentViewModel.FilePath;
            document.Description = documentViewModel.Description;
            document.Content = documentViewModel.Content;
            document.Source = documentViewModel.Source;
            document.Status = documentViewModel.Status;
            document.ToChucCaNhan = documentViewModel.ToChucCaNhan;
        }

        public static void UpdateDocumentCategory(this PortalDocumentCategory documentCategory,
            PortalDocumentCategoryViewModel documentCategoryViewModel)
        {
            documentCategory.Name = documentCategoryViewModel.Name;
            documentCategory.Alias = documentCategoryViewModel.Alias;
            documentCategory.Description = documentCategoryViewModel.Description;
            documentCategory.DisplayOrder = documentCategoryViewModel.DisplayOrder;
            documentCategory.Note = documentCategoryViewModel.Note;
            documentCategory.Status = documentCategoryViewModel.Status;
        }

        public static void UpdateCoQuanBanHanh(this PortalCoQuanBanHanh coQuanBanHanh,
            PortalCoQuanBanHanhViewModel coQuanBanHanhViewModel)
        {
            coQuanBanHanh.TenCoQuan = coQuanBanHanhViewModel.TenCoQuan;
            coQuanBanHanh.DienThoai = coQuanBanHanhViewModel.DienThoai;
            coQuanBanHanh.DiaChi = coQuanBanHanhViewModel.DiaChi;
            coQuanBanHanh.Email = coQuanBanHanhViewModel.Email;
            coQuanBanHanh.GhiChu = coQuanBanHanhViewModel.GhiChu;
            coQuanBanHanh.Status = coQuanBanHanhViewModel.Status;
            coQuanBanHanh.DisplayOrder = coQuanBanHanhViewModel.DisplayOrder;
        }

        public static void UpdateDanhMucHuongDan(this PortalDanhMucHuongDan danhMucHuongDan,
            PortalDanhMucHuongDanViewModel danhMucHuongDanViewModel)
        {
            danhMucHuongDan.Ten = danhMucHuongDanViewModel.Ten;
            danhMucHuongDan.GhiChu = danhMucHuongDanViewModel.GhiChu;
            danhMucHuongDan.ParentId = danhMucHuongDanViewModel.ParentId;
            danhMucHuongDan.Status = danhMucHuongDanViewModel.Status;
            danhMucHuongDan.DisplayOrder = danhMucHuongDanViewModel.DisplayOrder;
        }

        public static void UpdateDeXuatDinhMuc(this Portal_DinhMuc dinhMuc,
            Portal_DinhMucViewModel dinhMucViewModel)
        {
            dinhMuc.TenDinhMuc = dinhMucViewModel.TenDinhMuc;
            dinhMuc.SoBanHanh = dinhMucViewModel.SoBanHanh;
            dinhMuc.IdCoQuanBanHanh = dinhMucViewModel.IdCoQuanBanHanh;
            dinhMuc.IdHieuLucDinhMuc = dinhMucViewModel.IdHieuLucDinhMuc;
            dinhMuc.IdLoaiDinhMuc = dinhMucViewModel.IdLoaiDinhMuc;
            dinhMuc.IdTrangThaiDinhMuc = dinhMucViewModel.IdTrangThaiDinhMuc;
            dinhMuc.DuongDanFile = dinhMucViewModel.DuongDanFile;
            dinhMuc.NgayBanHanh = dinhMucViewModel.NgayBanHanh;
            dinhMuc.HieuLuc = dinhMucViewModel.HieuLuc;
            dinhMuc.TenCoQuanBanHanh = dinhMucViewModel.TenCoQuanBanHanh;
        }


        public static void UpdatePortalDXDinhMuc(this Portal_DXDinhMuc dm,
            Portal_DXDinhMucViewModel dmv)
        {
            dm.Ten = dmv.Ten;
            dm.SoBanHanh = dmv.SoBanHanh;
            dm.IdCoQuanBanHanh = dmv.IdCoQuanBanHanh;
            dm.IdHieuLucDinhMuc = dmv.IdHieuLucDinhMuc;
            dm.IdTrangThai = dmv.IdTrangThai;
            if (!string.IsNullOrEmpty(dmv.NgayBanHanh))
            {
                dm.NgayBanHanh = DateTime.ParseExact(dmv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dmv.HieuLuc))
            {
                dm.HieuLuc = DateTime.ParseExact(dmv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dm.TenCoQuanBanHanh = dmv.TenCoQuanBanHanh;
        }

        public static void UpdateDeXuatDonGia(this Portal_DXDonGia dg,
            Portal_DXDonGiaViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
        }

        public static void UpdateDeXuatGiaVatLieu(this Portal_DXGiaVatLieu dg,
            Portal_DXGiaVatLieuViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            dg.DuongDanFile = dgv.DuongDanFile;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
            dg.IdTinh = dgv.IdCoQuanBanHanh;
            dg.Nam = dgv.Nam;
            dg.ThangQuy = dgv.ThangQuy;
        }

        public static void UpdateDeXuatGiaNhanCong(this Portal_DXGiaNhanCong dg,
            Portal_DXGiaNhanCongViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            dg.DuongDanFile = dgv.DuongDanFile;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
            dg.IdTinh = dgv.IdCoQuanBanHanh;
            dg.Nam = dgv.Nam;
            dg.ThangQuy = dgv.ThangQuy;
        }

        public static void UpdateDeXuatGiaMayThiCong(this Portal_DXGiaMayThiCong dg,
            Portal_DXGiaMayThiCongViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            dg.DuongDanFile = dgv.DuongDanFile;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
            dg.IdTinh = dgv.IdCoQuanBanHanh;
            dg.Nam = dgv.Nam;
            dg.ThangQuy = dgv.ThangQuy;
        }
        
        public static void UpdateDeXuatHopDongXayDung(this Portal_DXHopDongXayDung dg,
            Portal_DXHopDongXayDungViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
        }

        public static void UpdateDeXuatChiSoGia(this Portal_DXChiSoGia dg,
            Portal_DXChiSoGiaViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
        }

        public static void UpdateDeXuatSuatVonDauTu(this Portal_DXSuatVonDauTu dg,
           Portal_DXSuatVonDauTuViewModel dgv)
        {
            dg.Ten = dgv.Ten;
            dg.SoBanHanh = dgv.SoBanHanh;
            dg.IdCoQuanBanHanh = dgv.IdCoQuanBanHanh;
            dg.IdHieuLucDinhMuc = dgv.IdHieuLucDinhMuc;
            dg.IdTrangThai = dgv.IdTrangThai;
            if (!string.IsNullOrEmpty(dgv.NgayBanHanh))
            {
                dg.NgayBanHanh = DateTime.ParseExact(dgv.NgayBanHanh, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            if (!string.IsNullOrEmpty(dgv.HieuLuc))
            {
                dg.HieuLuc = DateTime.ParseExact(dgv.HieuLuc, "dd/MM/yyyy", new CultureInfo("vi-VN"));
            }
            dg.TenCoQuanBanHanh = dgv.TenCoQuanBanHanh;
        }

        public static void UpdateHuongDan(this PortalHuongDan huongDan, PortalHuongDanViewModel huongDanViewModel)
        {
            huongDan.TenHuongDan = huongDanViewModel.TenHuongDan;
            huongDan.NoiDung = huongDanViewModel.NoiDung;
            huongDan.IdDanhMuc = huongDanViewModel.IdDanhMuc;
            huongDan.Status = huongDanViewModel.Status;
            huongDan.DisplayOrder = huongDanViewModel.DisplayOrder;
        }

        public static void UpdateMenu(this PortalMenu menu, PortalMenuViewModel menuViewModel)
        {
            menu.Name = menuViewModel.Name;
            menu.ParentId = menuViewModel.ParentId;
            menu.Description = menuViewModel.Description;
            menu.Controller = menuViewModel.Controller;
            menu.Action = menuViewModel.Action;
            menu.DisplayOrder = menuViewModel.DisplayOrder;
            menu.Url = menuViewModel.Url;
            menu.IconCss = menuViewModel.IconCss;
            menu.Status = menuViewModel.Status;
            menu.IsMenuChinh = menuViewModel.IsMenuChinh;
            menu.IsMenuTraCuu = menuViewModel.IsMenuTraCuu;
        }

        public static void UpdatePagePhanMem(this PortalPagePhanMem page, PortalPagePhanMemViewModel pageViewModel)
        {
            page.Name = pageViewModel.Name;
            page.Alias = pageViewModel.Alias;
            page.Content = pageViewModel.Content;
            page.Image = pageViewModel.Image;
            page.Description = pageViewModel.Description;
            page.HomeFlag = pageViewModel.HomeFlag;
            page.DisplaySort = pageViewModel.DisplaySort;
            page.CreatedDate = pageViewModel.CreatedDate;
        }

        public static void UpdateNhomChuDe(this DienDanNhomChuDe nhomChuDe,
            DienDanNhomChuDeViewModel nhomChuDeViewModel)
        {
            nhomChuDe.Ten = nhomChuDeViewModel.Ten;
            nhomChuDe.MoTa = nhomChuDeViewModel.MoTa;
            nhomChuDe.SoThuTu = nhomChuDeViewModel.SoThuTu;
            nhomChuDe.Status = nhomChuDeViewModel.Status;
            nhomChuDe.NhomQuanTri = nhomChuDeViewModel.NhomQuanTri;
        }

        public static void UpdateChuDe(this DienDanChuDe chuDe, DienDanChuDeViewModel chuDeViewModel)
        {
            chuDe.Ten = chuDeViewModel.Ten;
            chuDe.Alias = chuDeViewModel.Alias;
            chuDe.SoThuTu = chuDeViewModel.SoThuTu;
            chuDe.Icon = chuDeViewModel.Icon;
            chuDe.MoTa = chuDeViewModel.MoTa;
            chuDe.IdNhomChuDe = chuDeViewModel.IdNhomChuDe;
            chuDe.Status = chuDeViewModel.Status;
        }

        public static void UpdatePhanMem(this PhanMem phanMem, PhanMemViewModel phanMemViewModel)
        {
            phanMem.Ma = phanMemViewModel.Ma;
            phanMem.Ten = phanMemViewModel.Ten;
            phanMem.Status = phanMemViewModel.Status;
        }

        public static void UpdateGiaiDoanDuAn(this GiaiDoanDuAn giaiDoanDuAn, GiaiDoanDuAnViewModel giaiDoanDuAnViewModel)
        {
            giaiDoanDuAn.Ten = giaiDoanDuAnViewModel.Ten;
        }

        public static void UpdateFileMauDeXuat(this FileMauDeXuat fileMauDeXuat, FileMauDeXuatViewModel fileMauDeXuatViewModel)
        {
            fileMauDeXuat.Ma = fileMauDeXuatViewModel.Ma;
            fileMauDeXuat.Ten = fileMauDeXuatViewModel.Ten;
            fileMauDeXuat.TapTin = fileMauDeXuatViewModel.TapTin;
            fileMauDeXuat.TenTapTin = fileMauDeXuatViewModel.TenTapTin;
            fileMauDeXuat.DungLuongTapTin = fileMauDeXuatViewModel.DungLuongTapTin;
        }

        public static void UpdateHangMucCongTrinh(this HangMucCongTrinh hm , HangMucCongTrinhViewModel vm)
        {
            hm.IdLoaiCongTrinh = vm.IdLoaiCongTrinh;
            hm.TenHangMuc = vm.TenHangMuc;
        }

        public static void UpdateTuNhayCam(this TuNhayCam tnc, TuNhayCamViewModel vm)
        {
            tnc.Ten = vm.Ten;
        }

        public static void UpdateDocumentTapTin(this Portal_DocumentTapTin doctaptin, PortalFileViewModel vm)
        {
            //doctaptin.IdDocument = vm.IdDocument;
            doctaptin.IdTapTin = vm.Id;
            doctaptin.IdFolder = vm.IdFolder;
            doctaptin.Name = vm.Name;
            doctaptin.FilePath = vm.Path;
        }

        public static void UpdateVanBanThayThePortalDocument(this PortalDocumentThayThe docthaythe, PortalDocumentThayTheViewModel vm)
        {
            docthaythe.IdVanBan = vm.IdVanBan;
            docthaythe.IdVanBanThayThe = vm.IdVanBanThayThe;
        }

        public static void UpdateLinhVucHoatDong(this LinhVucHoatDong linhVucHoatDong, LinhVucHoatDongViewModel vm)
        {
            linhVucHoatDong.Ma = vm.Ma;
            linhVucHoatDong.Ten = vm.Ten;
            linhVucHoatDong.ParentId = vm.ParentId;
        }

        public static void UpdatePortalSendEmailUser(this PortalSendEmailUser portalSendEmailUser, PortalSendEmailUserViewModel vm)
        {
            portalSendEmailUser.Subject = vm.Subject;
            portalSendEmailUser.Body = vm.Body;
        }
    }
}



