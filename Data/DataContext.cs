using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;
using Data.Models;
using Data.Models.BangGia;
using Data.Models.DienDan;

namespace Data
{
    public class DataContext : IdentityDbContext<AppUser>
    {
        public DataContext() : base("DataConnection")
        {
            Configuration.LazyLoadingEnabled = false;
        }

        public DbSet<Function> Functions { set; get; }
        public DbSet<Permission> Permissions { set; get; }
        public DbSet<AppRole> AppRoles { set; get; }
        public DbSet<IdentityUserRole> UserRoles { set; get; }
        public DbSet<Error> Errors { set; get; }
        
        //Web
        public DbSet<PortalFolder> Folders { set; get; }
        public DbSet<PortalFile> Files { set; get; }
        public DbSet<PortalComment> PortalComments { set; get; }
        public DbSet<PortalContactDetail> PortalContactDetails { set; get; }
        public DbSet<PortalFeedback> PortalFeedbacks { set; get; }
        public DbSet<PortalLinkWeb> PortalLinkWebs { set; get; }
        public DbSet<PortalPage> PortalPages { set; get; }
        public DbSet<PortalPost> PortalPosts { set; get; }
        public DbSet<PortalPostCategory> PortalPostCategories { set; get; }
        public DbSet<PortalPostTag> PortalPostTags { set; get; }
        public DbSet<PortalSlide> PortalSlides { set; get; }
        public DbSet<PortalTag> PortalTags { set; get; }
        public DbSet<SystemLog> SystemLogs { set; get; }
        public DbSet<PortalLibrary> PortalLibraries { set; get; }
        public DbSet<PortalReceiveNew> PortalReceiveNews { set; get; }
        public DbSet<PortalDocument> PortalDocuments { set; get; }
        public DbSet<PortalLibraryDetail> PortalLibraryDetails { set; get; }
        public DbSet<PortalContact> PortalContacts { set; get; }
        public DbSet<PortalDocumentCategory> PortalDocumentCategories { set; get; }
        public DbSet<PortalCoQuanBanHanh> PortalCoQuanBanHanhs { set; get; }
        public DbSet<PortalDanhMucHuongDan> DanhMucHuongDans { set; get; }
        public DbSet<PortalHuongDan> HuongDans { set; get; }
        public DbSet<PortalMenu> PortalMenus { set; get; }
        public DbSet<PortalPagePhanMem> PagePhanMems { set; get; }
        public DbSet<PortalReceiveEmail> PortalReceiveEmails { set; get; }


        public DbSet<PortalCoQuanLoai> PortalCoQuanLoais { set; get; }

        public DbSet<PortalGTT> PortalGTTs { set; get; }
        public DbSet<PortalGTTNhom> PortalGTTNhoms { set; get; }
        public DbSet<PortalGTTCategory> PortalGTTCategorys { set; get; }
        public DbSet<PortalGTTTiepNhan> PortalGTTTiepNhans { set; get; }
        public DbSet<CauHinhSite> CauHinhSites { set; get; }
        //add
        public DbSet<Bg_BangGia> Bg_BangGia { set; get; }
        public DbSet<Bg_BangGiaMTC> Bg_BangGiaMTC { set; get; }
        public DbSet<Bg_BangGiaNC> Bg_BangGiaNC { set; get; }
        public DbSet<Bg_BangGiaVL> Bg_BangGiaVL { set; get; }
        public DbSet<Bg_DmLoaiBangGia> Bg_DmLoaiBangGia { set; get; }
        public DbSet<Cpqh_ChiPhi> Cpqh_ChiPhi { set; get; }
        public DbSet<Cpqh_ChiTietChiPhi> Cpqh_ChiTietChiPhi { set; get; }
        public DbSet<Cpqh_DinhMuc> Cpqh_DinhMuc { set; get; }
        public DbSet<Cpqh_LoaiChiPhi> Cpqh_LoaiChiPhi { set; get; }
        public DbSet<Cpqh_QuyMo> Cpqh_QuyMo { set; get; }
        public DbSet<Cpqlda_CapCongTrinh> Cpqlda_CapCongTrinh { set; get; }
        public DbSet<Cpqlda_ChiPhi> Cpqlda_ChiPhi { set; get; }
        public DbSet<Cpqlda_ChiPhiChiTiet> Cpqlda_ChiPhiChiTiet { set; get; }
        public DbSet<Cpqlda_ChuongMucDinhMuc> Cpqlda_ChuongMucDinhMuc { set; get; }
        public DbSet<Cpqlda_DinhMuc> Cpqlda_DinhMuc { set; get; }
        public DbSet<Cpqlda_LoaiChiPhi> Cpqlda_LoaiChiPhi { set; get; }
        public DbSet<Cpqlda_LoaiCongTrinh> Cpqlda_LoaiCongTrinh { set; get; }
        public DbSet<Csg_ChiSoGiaXayDungCongTrinh> Csg_ChiSoGiaXayDungCongTrinh { set; get; }
        public DbSet<Csg_DuLieuCongTrinh> Csg_DuLieuCongTrinh { set; get; }
        public DbSet<Csg_MayThiCongCongTrinh> Csg_MayThiCongCongTrinh { set; get; }
        public DbSet<Csg_NhanCongCongTrinh> Csg_NhanCongCongTrinh { set; get; }
        public DbSet<Csg_VatLieuCongTrinh> Csg_VatLieuCongTrinh { set; get; }
        public DbSet<Dc_dmTinh> Dc_dmTinh { set; get; }
        public DbSet<Dg_CongViecDonGia> Dg_CongViecDonGia { set; get; }
        public DbSet<Dg_dmChuongMucDonGia> Dg_dmChuongMucDonGia { set; get; }
        public DbSet<Dg_dmLoaiDonGia> Dg_dmLoaiDonGia { set; get; }
        public DbSet<Dg_DonGia> Dg_DonGia { set; get; }
        public DbSet<Dg_DonGiaMayThiCong> Dg_DonGiaMayThiCong { set; get; }
        public DbSet<Dg_DonGiaNhanCong> Dg_DonGiaNhanCong { set; get; }
        public DbSet<Dg_DonGiaVatLieu> Dg_DonGiaVatLieu { set; get; }
        public DbSet<Dg_LoaiDonGia_NhomDinhMuc> Dg_LoaiDonGia_NhomDinhMuc { set; get; }
        public DbSet<Dm_ChuongMucDinhMuc> Dm_ChuongMucDinhMuc { set; get; }
        public DbSet<Dm_CongViecDinhMuc> Dm_CongViecDinhMuc { set; get; }
        public DbSet<Dm_DinhMuc> Dm_DinhMuc { set; get; }
        public DbSet<Dm_dmNhomDinhMuc> Dm_dmNhomDinhMuc { set; get; }
        public DbSet<Hp_HaoPhiCongViecDinhMucMTC> Hp_HaoPhiCongViecDinhMucMTC { set; get; }
        public DbSet<Hp_HaoPhiCongViecDinhMucNC> Hp_HaoPhiCongViecDinhMucNC { set; get; }
        public DbSet<Hp_HaoPhiCongViecDinhMucVL> Hp_HaoPhiCongViecDinhMucVL { set; get; }
        public DbSet<Hp_HaoPhiCongViecDinhMucVLTH> Hp_HaoPhiCongViecDinhMucVLTH { set; get; }
        public DbSet<Hstl_CoQuanBanHanh> Hstl_CoQuanBanHanh { set; get; }
        public DbSet<Hstl_dmLoaiTaiLieu> Hstl_dmLoaiTaiLieu { set; get; }
        public DbSet<Hstl_TaiLieu> Hstl_TaiLieu { set; get; }
        public DbSet<Hstl_TaiLieuBangGia> Hstl_TaiLieuBangGia { set; get; }
        public DbSet<Hstl_TaiLieuDinhMuc> Hstl_TaiLieuDinhMuc { set; get; }
        public DbSet<Hstl_ThuMuc> Hstl_ThuMuc { set; get; }
        public DbSet<Mtc_dmBangMayThiCong> Mtc_dmBangMayThiCong { set; get; }
        public DbSet<Mtc_dmLoaiBangMayThiCong> Mtc_dmLoaiBangMayThiCong { set; get; }
        public DbSet<Mtc_dmNhomMayThiCong> Mtc_dmNhomMayThiCong { set; get; }
        public DbSet<Mtc_MayThiCong> Mtc_MayThiCong { set; get; }
        public DbSet<Mtc_QuyChuanTieuChuanMTC> Mtc_QuyChuanTieuChuanMTC { set; get; }
        public DbSet<Nc_dmBangNhanCong> Nc_dmBangNhanCong { set; get; }
        public DbSet<Nc_dmLoaiBangNhanCong> Nc_dmLoaiBangNhanCong { set; get; }
        public DbSet<Nc_dmNhomNhanCong> Nc_dmNhomNhanCong { set; get; }
        public DbSet<Nc_NhanCong> Nc_NhanCong { set; get; }
        public DbSet<Nc_QuyChuanTieuChuanNC> Nc_QuyChuanTieuChuanNC { set; get; }
        public DbSet<Svdt_BoPhanKetCauCongTrinh> Svdt_BoPhanKetCauCongTrinh { set; get; }
        public DbSet<Svdt_CongTrinh> Svdt_CongTrinh { set; get; }
        public DbSet<Svdt_dmCapCongTrinh> Svdt_dmCapCongTrinh { set; get; }
        public DbSet<Svdt_dmLoaiCongTrinh> Svdt_dmLoaiCongTrinh { set; get; }
        public DbSet<Svdt_dmNhomCongTrinh> Svdt_dmNhomCongTrinh { set; get; }
        public DbSet<Svdt_DuLieuBoPhanKetCauCongTrinh> Svdt_DuLieuBoPhanKetCauCongTrinh { set; get; }
        public DbSet<Svdt_DuLieuCongTrinh> Svdt_DuLieuCongTrinh { set; get; }
        public DbSet<Svdt_SuatVonDauTuBPKCCongTrinh> Svdt_SuatVonDauTuBPKCCongTrinh { set; get; }
        public DbSet<Svdt_SuatVonDauTuCongTrinh> Svdt_SuatVonDauTuCongTrinh { set; get; }
        public DbSet<Vl_dmBangVatLieu> Vl_dmBangVatLieu { set; get; }
        public DbSet<Vl_dmLoaiBangVatLieu> Vl_dmLoaiBangVatLieu { set; get; }
        public DbSet<Vl_dmNhomVatLieu> Vl_dmNhomVatLieu { set; get; }
        public DbSet<Vl_dmNhomVatLieuToHop> Vl_dmNhomVatLieuToHop { set; get; }
        public DbSet<Vl_HaoPhiVatLieuToHop> Vl_HaoPhiVatLieuToHop { set; get; }
        public DbSet<Vl_QuyChuanTieuChuanVL> Vl_QuyChuanTieuChuanVL { set; get; }
        public DbSet<Vl_QuyChuanTieuChuanVLTH> Vl_QuyChuanTieuChuanVLTH { set; get; }
        public DbSet<Vl_VatLieu> Vl_VatLieu { set; get; }
        public DbSet<Vl_VatLieuToHop> Vl_VatLieuToHop { set; get; }
        public DbSet<Portal_LoaiDinhMuc> Portal_LoaiDinhMuc { set; get; }
        public DbSet<Portal_DanhMucTrangThaiDinhMuc> Portal_DanhMucTrangThaiDinhMuc { set; get; }
        public DbSet<Portal_DanhMucHieuLucDinhMuc> Portal_DanhMucHieuLucDinhMuc { set; get; }
        public DbSet<Portal_DinhMuc> Portal_DinhMuc { set; get; }
        public DbSet<Portal_CongViecDinhMucVatLieu> Portal_CongViecDinhMucVatLieu { set; get; }
        public DbSet<Portal_CongViecDinhMuc_NSLD> Portal_CongViecDinhMuc_NSLD { set; get; }
        public DbSet<Portal_CongViecDinhMuc_DuToanXayDung> Portal_CongViecDinhMuc_DuToanXayDung { set; get; }
        public DbSet<Portal_CongViecDinhMuc_ChiPhiGianTiep> Portal_CongViecDinhMuc_ChiPhiGianTiep { set; get; }
        public DbSet<Portal_CongViecDinhMuc_ChiPhiTKXD> Portal_CongViecDinhMuc_ChiPhiTKXD { set; get; }
        public DbSet<Portal_CongViecDinhMuc_NSMVaTBTC> Portal_CongViecDinhMuc_NSMVaTBTC { set; get; }
        public DbSet<Portal_FileDeXuat> Portal_FileDeXuat { get; set; }
        public DbSet<Portal_DeXuatDonGia> Portal_DeXuatDonGias { get; set; }
        public DbSet<Portal_CongViecDonGia> Portal_CongViecDonGias { get; set; }
        public DbSet<Portal_DeXuatGiaVatLieu> Portal_DeXuatVatLieus { get; set; }
        public DbSet<Portal_CongViecVatLieu> Portal_CongViecVatLieus { get; set; }
        public DbSet<Portal_DeXuatGIaNhanCong> Portal_DeXuatGIaNhanCongs { get; set; }
        public DbSet<Portal_CongViecNhanCong> Portal_CongViecNhanCongs { get; set; }
        public DbSet<Portal_DeXuatChiSoGia> Portal_DeXuatChiSoGias { get; set; }
        public DbSet<Portal_CongViecChiSoGia> Portal_CongViecChiSoGias { get; set; }
        public DbSet<Portal_DeXuatQuanLyHopDongXayDung> Portal_DeXuatQuanLyHopDongXayDungs { get; set; }
        public DbSet<Portal_CongViecHopDongXayDung> Portal_CongViecHopDongXayDungs { get; set; }
        public DbSet<Portal_DeXuatSuatVonDauTu> Portal_DeXuatSuatVonDauTus { get; set; }
        public DbSet<Portal_CongViecSuatVonDauTu> Portal_CongViecSuatVonDauTus { get; set; }
        public DbSet<Portal_DeXuatCaMayVaTBTC> Portal_DeXuatCaMayVaTBTCs { get; set; }
        public DbSet<Portal_CongViecGiaCaMayVaTBTC> Portal_CongViecGiaCaMayVaTBTCs { get; set; }
        public DbSet<DienDanNhomChuDe> DienDanNhomChuDes { set; get; }
        public DbSet<DienDanChuDe> DienDanChuDes { set; get; }
        public DbSet<DienDanBaiViet> DienDanBaiViets { set; get; }
        public DbSet<DienDanBinhLuan> DienDanBinhLuans { set; get; }
        public DbSet<DienDanTapTinDinhKem> DienDanTapTinDinhKems { set; get; }
        public DbSet<PhanMem> PhanMems { set; get; }
        public DbSet<AppUserPhanMem> AppUserPhanMems { set; get; }
        public DbSet<YeuCauThayDoi> YeuCauThayDois { set; get; }
        public DbSet<YeuCauThayDoiPhanMem> YeuCauThayDoiPhanMems { set; get; }
        public DbSet<Like> Likes { set; get; }

        public DbSet<AppUserWeb> AppUserWebs { set; get; }
        public DbSet<ChucNangWeb> ChucNangWebs { set; get; }
        public DbSet<DanhMucKhuVuc> DanhMucKhuVucs { set; get; }
        public DbSet<FileMauDeXuat> FileMauDeXuats { get; set; }

        // dự án công trình
        public DbSet<DuAnCongTrinh> DuAnCongTrinhs { set; get; }
        public DbSet<DuAnCongTrinhChiPhi> DuAnCongTrinhChiPhis { set; get; }
        public DbSet<GiaiDoanDuAn> GiaiDoanDuAns { set; get; }
        public DbSet<LoaiCongTrinh> LoaiCongTrinhs { set; get; }
        public DbSet<CapCongTrinh> CapCongTrinhs { set; get; }
        public DbSet<NhomCongTrinh> NhomCongTrinhs { set; get; }
        public DbSet<FileDuAn> FileDuAns { set; get; }
        public DbSet<HangMucCongTrinh> HangMucCongTrinhs { get; set; }
        public DbSet<TuNhayCam> TuNhayCams { get; set; }

        public DbSet<Portal_DXChiSoGia> Portal_DXChiSoGias { set; get; }
        public DbSet<Portal_DXCMDonGia> Portal_DXCMDonGias { set; get; }
        public DbSet<Portal_DXCVDonGia> Portal_DXCVDonGias { set; get; }
        public DbSet<Portal_DXDonGia> Portal_DXDonGias { set; get; }
        public DbSet<Portal_DXGiaMayThiCong> Portal_DXGiaMayThiCongs { set; get; }
        public DbSet<Portal_DXGiaNhanCong> Portal_DXGiaNhanCongs { set; get; }
        public DbSet<Portal_DXGiaVatLieu> Portal_DXGiaVatLieus { set; get; }
        public DbSet<Portal_DXHopDongXayDung> Portal_DXHopDongXayDungs { set; get; }
        public DbSet<Portal_DXSuatVonDauTu> Portal_DXSuatVonDauTus { set; get; }
        public DbSet<Portal_DXCongViecVatLieu> Portal_DXCongViecVatLieus { set; get; }
        public DbSet<Portal_DXCongViecNhanCong> Portal_DXCongViecNhanCongs { set; get; }
        public DbSet<Portal_DXCongViecGiaCaMayVaTBTC> Portal_DXCongViecGiaCaMayVaTBTCs { set; get; }
        public DbSet<Portal_DXCongViecHopDongXayDung> Portal_DXCongViecHopDongXayDungs { set; get; }
        public DbSet<Portal_DXSVDTXayDung> Portal_DXSVDTXayDungs { set; get; }
        public DbSet<Portal_DXSVDTBoPhan> Portal_DXSVDTBoPhans { set; get; }
        public DbSet<Portal_DXSVDTLoaiCongTrinh> Portal_DXSVDTLoaiCongTrinhs { set; get; }

        public DbSet<Portal_DXDinhMuc> Portal_DXDinhMucs { set; get; }
        public DbSet<Portal_DXCMDinhMuc> Portal_DXCMDinhMucs { set; get; }
        public DbSet<Portal_DXCVDinhMuc> Portal_DXCVDinhMucs { set; get; }
        public DbSet<Portal_DXHPDinhMuc> Portal_DXHPDinhMucs { set; get; }
        public DbSet<Portal_DXDinhMucTapTins> Portal_DXDinhMucTapTins { set; get; }

        public DbSet<Portal_DXDonGiaTapTins> Portal_DXDonGiaTapTins { set; get; }
        public DbSet<Portal_DXGiaVatLieuTapTins> Portal_DXGiaVatLieuTapTins { set; get; }
        public DbSet<Portal_DXGiaNhanCongTapTins> Portal_DXGiaNhanCongTapTins { set; get; }
        public DbSet<Portal_DXGiaMayThiCongTapTins> Portal_DXGiaMayThiCongTapTins { set; get; }
        public DbSet<Portal_DXChiSoGiaTapTins> Portal_DXChiSoGiaTapTins { set; get; }
        public DbSet<Portal_DXSuatVonDauTuTapTins> Portal_DXSuatVonDauTuTapTins { set; get; }
        public DbSet<Portal_DXHopDongXayDungTapTins> Portal_DXHopDongXayDungTapTins { set; get; }

        public DbSet<Portal_DXChiSoGia_XayDungs> Portal_DXChiSoGia_XayDungs { set; get; }
        public DbSet<Portal_DXChiSoGia_XayDungCongTrinhs> Portal_DXChiSoGia_XayDungCongTrinhs { set; get; }
        public DbSet<Portal_DXChiSoGia_VLNCMTCs> Portal_DXChiSoGia_VLNCMTCs { set; get; }
        public DbSet<Portal_DXChiSoGia_VLYCs> Portal_DXChiSoGia_VLYCs { set; get; }
        public DbSet<Portal_DocumentTapTin> Portal_DocumentTapTins { get; set; }
        public DbSet<PortalDocumentThayThe> PortalDocumentThayThes { get; set; }
        public DbSet<Dm_DinhMucThayThe> Dm_DinhMucThayThe { get; set; }
        public DbSet<Dg_DonGiaThayThe> Dg_DonGiaThayThe { get; set; }
        public DbSet<Bg_BangGiaThayThe> Bg_BangGiaThayThe { get; set; }
        public DbSet<VanBanThayTheDinhMucs> VanBanThayTheDinhMucs { get; set; }
        public DbSet<VanBanThayTheDinhMucChiPhis> VanBanThayTheDinhMucChiPhis { get; set; }
        public DbSet<VanBanThayTheDonGias> VanBanThayTheDonGias { get; set; }
        public DbSet<LinhVucHoatDong> LinhVucHoatDongs { get; set; }

        public DbSet<ThongBao> ThongBaos { get; set; }
        public DbSet<ThongBaoUser> ThongBaoUsers { get; set; }
        public DbSet<PortalSendEmailUser> PortalSendEmailUsers { get; set; }
        public DbSet<SendMailHistory> SendMailHistorys { get; set; }
        public static DataContext Create()
        {
            return new DataContext();
        }

        protected override void OnModelCreating(DbModelBuilder builder)
        {
            builder.Entity<IdentityRole>().HasKey(r => r.Id).ToTable("AppRoles");
            builder.Entity<IdentityUserRole>().HasKey(i => new { i.UserId, i.RoleId }).ToTable("AppUserRoles");
            builder.Entity<IdentityUserLogin>().HasKey(i => i.UserId).ToTable("AppUserLogins");
            builder.Entity<IdentityUserClaim>().HasKey(i => i.UserId).ToTable("AppUserClaims");

            //builder.Entity<HoaDonKhachSanChiTiet>()
            //    .HasOptional(x => x.PhongKhachSan)
            //    .WithMany(a => a.HoaDonKhachSans)
            //    .HasForeignKey(y => y.IdPhong)
            //    .WillCascadeOnDelete(false);
        }
    }
}
