namespace Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTableNew291101 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bg_BangGia",
                c => new
                    {
                        IDBangGia = c.Int(nullable: false, identity: true),
                        IDTinh = c.Int(),
                        IDLoaiBangGia = c.Int(),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDBangVatLieu = c.Int(),
                        IDBangNhanCong = c.Int(),
                        IDBangMayThiCong = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDBangGia);
            
            CreateTable(
                "dbo.Bg_BangGiaMTC",
                c => new
                    {
                        IDBangGiaMTC = c.Int(nullable: false, identity: true),
                        IDMayThiCong = c.Int(nullable: false),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDBangGiaMTC);
            
            CreateTable(
                "dbo.Bg_BangGiaNC",
                c => new
                    {
                        IDBangGiaNC = c.Int(nullable: false, identity: true),
                        IDNhanCong = c.Int(nullable: false),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDBangGiaNC);
            
            CreateTable(
                "dbo.Bg_BangGiaVL",
                c => new
                    {
                        IDBangGiaVL = c.Int(nullable: false, identity: true),
                        IDVatLieu = c.Int(nullable: false),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDBangGiaVL);
            
            CreateTable(
                "dbo.Bg_DmLoaiBangGia",
                c => new
                    {
                        IDLoaiBangGia = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiBangGia);
            
            CreateTable(
                "dbo.Cpqh_ChiPhi",
                c => new
                    {
                        IDChiPhi = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDDinhMuc = c.Int(),
                        IDLoaiChiPhi = c.Int(),
                    })
                .PrimaryKey(t => t.IDChiPhi);
            
            CreateTable(
                "dbo.Cpqh_ChiTietChiPhi",
                c => new
                    {
                        IDChiTietChiPhi = c.Int(nullable: false, identity: true),
                        IDQuyMo = c.Int(nullable: false),
                        DinhMucChiPhi = c.Double(),
                        MoTa = c.String(),
                        IDChiPhi = c.Int(),
                    })
                .PrimaryKey(t => t.IDChiTietChiPhi);
            
            CreateTable(
                "dbo.Cpqh_DinhMuc",
                c => new
                    {
                        IDDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDTInh = c.Int(),
                        SoHieu = c.String(),
                        NgayBanHanh = c.DateTime(),
                    })
                .PrimaryKey(t => t.IDDinhMuc);
            
            CreateTable(
                "dbo.Cpqh_LoaiChiPhi",
                c => new
                    {
                        IDLoaiChiPhi = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDParent = c.Int(),
                    })
                .PrimaryKey(t => t.IDLoaiChiPhi);
            
            CreateTable(
                "dbo.Cpqh_QuyMo",
                c => new
                    {
                        IDQuyMo = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDQuyMo);
            
            CreateTable(
                "dbo.Cpqlda_CapCongTrinh",
                c => new
                    {
                        IDCapCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDParent = c.Int(),
                    })
                .PrimaryKey(t => t.IDCapCongTrinh);
            
            CreateTable(
                "dbo.Cpqlda_ChiPhi",
                c => new
                    {
                        IDChiPhi = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDChuongMucDinhMuc = c.Int(),
                    })
                .PrimaryKey(t => t.IDChiPhi);
            
            CreateTable(
                "dbo.Cpqlda_ChiPhiChiTiet",
                c => new
                    {
                        IDChiPhiChiTiet = c.Int(nullable: false, identity: true),
                        IDLoaiCongTrinh = c.Int(),
                        IDLoaiChiPhi = c.Int(),
                        IDCapCongTrinh = c.Int(),
                        TyLe = c.Double(),
                        MoTa = c.String(),
                        IDChiPhi = c.Int(),
                    })
                .PrimaryKey(t => t.IDChiPhiChiTiet);
            
            CreateTable(
                "dbo.Cpqlda_ChuongMucDinhMuc",
                c => new
                    {
                        IDChuongMucDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDParent = c.Int(),
                        MoTa = c.String(),
                        IDDinhMuc = c.Int(),
                    })
                .PrimaryKey(t => t.IDChuongMucDinhMuc);
            
            CreateTable(
                "dbo.Cpqlda_DinhMuc",
                c => new
                    {
                        IDDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDTInh = c.Int(),
                        SoHieu = c.String(),
                        NgayBanHanh = c.DateTime(),
                    })
                .PrimaryKey(t => t.IDDinhMuc);
            
            CreateTable(
                "dbo.Cpqlda_LoaiChiPhi",
                c => new
                    {
                        IDLoaiChiPhi = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDParent = c.Int(),
                    })
                .PrimaryKey(t => t.IDLoaiChiPhi);
            
            CreateTable(
                "dbo.Cpqlda_LoaiCongTrinh",
                c => new
                    {
                        IDLoaiCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDParent = c.Int(),
                    })
                .PrimaryKey(t => t.IDLoaiCongTrinh);
            
            CreateTable(
                "dbo.Csg_ChiSoGiaXayDungCongTrinh",
                c => new
                    {
                        IDChiSoGiaXayDungCongTrinh = c.Int(nullable: false, identity: true),
                        IDCongTrinh = c.Int(),
                        ChiSoGiaXD = c.Double(),
                        ChiSoGiaVLNCMTC = c.Double(),
                        ChiSoGiaPhanXD = c.Double(),
                        ChiSoGiaLoaiVatLieu = c.Double(),
                    })
                .PrimaryKey(t => t.IDChiSoGiaXayDungCongTrinh);
            
            CreateTable(
                "dbo.Csg_DuLieuCongTrinh",
                c => new
                    {
                        IDDuLieuCongTrinhCSGXD = c.Int(nullable: false, identity: true),
                        ThongTinChung = c.String(),
                        ThongTinTaiChinh = c.String(),
                        ChiPhiDauTuXayDung = c.Double(),
                        ChiPhiThietBi = c.Double(),
                        ChiPhiKhac = c.Double(),
                        IDCongTrinh = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDDuLieuCongTrinhCSGXD);
            
            CreateTable(
                "dbo.Csg_MayThiCongCongTrinh",
                c => new
                    {
                        IDMayThiCongCongTrinh = c.Int(nullable: false, identity: true),
                        IDDuLieuCongTrinhCSGXD = c.Int(),
                        IDMayThiCong = c.Int(),
                        ThoiDiemTinh = c.String(),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDMayThiCongCongTrinh);
            
            CreateTable(
                "dbo.Csg_NhanCongCongTrinh",
                c => new
                    {
                        IDNhanCongCongTrinh = c.Int(nullable: false, identity: true),
                        IDDuLieuCongTrinhCSGXD = c.Int(),
                        IDNhanCong = c.Int(),
                        ThoiDiemTinh = c.String(),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDNhanCongCongTrinh);
            
            CreateTable(
                "dbo.Csg_VatLieuCongTrinh",
                c => new
                    {
                        IDVatLieuCongTrinh = c.Int(nullable: false, identity: true),
                        IDDuLieuCongTrinhCSGXD = c.Int(),
                        IDVatLieu = c.Int(),
                        ThoiDiemTinh = c.String(),
                        Gia = c.Double(),
                    })
                .PrimaryKey(t => t.IDVatLieuCongTrinh);
            
            CreateTable(
                "dbo.Dc_dmTinh",
                c => new
                    {
                        IDTinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.IDTinh);
            
            CreateTable(
                "dbo.Dg_CongViecDonGia",
                c => new
                    {
                        IDCongViecDonGia = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDChuongMucDonGia = c.Int(),
                        IDDonGiaVL = c.Int(),
                        IDDonGiaNC = c.Int(),
                        IDDonGiaMTC = c.Int(),
                        DonViTinh = c.String(),
                        IDCongViecDinhMuc = c.Int(),
                        VatLieuKhac = c.Double(),
                        NhanCongKhac = c.Double(),
                        MayThiCongKhac = c.Double(),
                        TinhChiPhiKhac = c.Boolean(),
                    })
                .PrimaryKey(t => t.IDCongViecDonGia);
            
            CreateTable(
                "dbo.Dg_dmChuongMucDonGia",
                c => new
                    {
                        IDChuongMucDonGia = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDDonGia = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDChuongMucDonGia);
            
            CreateTable(
                "dbo.Dg_dmLoaiDonGia",
                c => new
                    {
                        IDLoaiDonGia = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiDonGia);
            
            CreateTable(
                "dbo.Dg_DonGia",
                c => new
                    {
                        IDDonGia = c.Int(nullable: false, identity: true),
                        IDTinh = c.Int(),
                        IDDinhMuc = c.Int(),
                        IDBangGia = c.Int(),
                        IDLoaiDonGia = c.Int(),
                        Ma = c.String(),
                        Ten = c.String(),
                        TheoMau = c.Boolean(),
                    })
                .PrimaryKey(t => t.IDDonGia);
            
            CreateTable(
                "dbo.Dg_DonGiaMayThiCong",
                c => new
                    {
                        IDDonGiaMayThiCong = c.Int(nullable: false, identity: true),
                        IDCongViecDonGia = c.Int(),
                        DonGia = c.Double(),
                        IDMayThiCong = c.Int(),
                        KhoiLuong = c.Double(),
                        IDBangGiaMTC = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDDonGiaMayThiCong);
            
            CreateTable(
                "dbo.Dg_DonGiaNhanCong",
                c => new
                    {
                        IDDonGiaNhanCong = c.Int(nullable: false, identity: true),
                        IDCongViecDonGia = c.Int(),
                        DonGia = c.Double(),
                        IDNhanCong = c.Int(),
                        KhoiLuong = c.Double(),
                        IDBangGiaNC = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDDonGiaNhanCong);
            
            CreateTable(
                "dbo.Dg_DonGiaVatLieu",
                c => new
                    {
                        IDDonGiaVatLieu = c.Int(nullable: false, identity: true),
                        IDCongViecDonGia = c.Int(),
                        DonGia = c.Double(),
                        IDVatLieu = c.Int(),
                        KhoiLuong = c.Double(),
                        IDBangGiaVL = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDDonGiaVatLieu);
            
            CreateTable(
                "dbo.Dg_LoaiDonGia_NhomDinhMuc",
                c => new
                    {
                        IDLoaiDonGiaNhomDinhMuc = c.Int(nullable: false, identity: true),
                        IDLoaiDonGia = c.Int(nullable: false),
                        IDNhomDinhMuc = c.Int(nullable: false),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiDonGiaNhomDinhMuc);
            
            CreateTable(
                "dbo.Dm_ChuongMucDinhMuc",
                c => new
                    {
                        IDChuongMucDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDDinhMuc = c.Int(),
                        MoTa = c.String(),
                        IDParent = c.Int(),
                    })
                .PrimaryKey(t => t.IDChuongMucDinhMuc);
            
            CreateTable(
                "dbo.Dm_CongViecDinhMuc",
                c => new
                    {
                        IDCongViecDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDChuongMucDinhMuc = c.Int(),
                        MoTa = c.String(),
                        VatLieuKhac = c.Double(),
                        NhanCongKhac = c.Double(),
                        MayThiCongKhac = c.Double(),
                        TinhChiPhiKhac = c.Boolean(),
                        NC_SoCa = c.Double(),
                        NC_LaoDong = c.Double(),
                        MTC_SoCaNam = c.Double(),
                        MTC_DMKhauHao = c.Double(),
                        MTC_DMSuaChua = c.Double(),
                        MTC_DMChiPhiKhac = c.Double(),
                    })
                .PrimaryKey(t => t.IDCongViecDinhMuc);
            
            CreateTable(
                "dbo.Dm_DinhMuc",
                c => new
                    {
                        IDDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDNhomDinhMuc = c.Int(),
                        IDBangVatLieu = c.Int(),
                        IDBangNhanCong = c.Int(),
                        IDBangMayThiCong = c.Int(),
                        IDNhomVatLieuToHop = c.Int(),
                        SoHieu = c.String(),
                        NgayBanHanh = c.DateTime(),
                    })
                .PrimaryKey(t => t.IDDinhMuc);
            
            CreateTable(
                "dbo.Dm_dmNhomDinhMuc",
                c => new
                    {
                        IDNhomDinhMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhomDinhMuc);
            
            CreateTable(
                "dbo.Hp_HaoPhiCongViecDinhMucMTC",
                c => new
                    {
                        IDHaoPhiCongViecDinhMucMTC = c.Int(nullable: false, identity: true),
                        IDCongViecDinhMuc = c.Int(),
                        IDMayThiCong = c.Int(),
                        KhoiLuong = c.Double(),
                    })
                .PrimaryKey(t => t.IDHaoPhiCongViecDinhMucMTC);
            
            CreateTable(
                "dbo.Hp_HaoPhiCongViecDinhMucNC",
                c => new
                    {
                        IDHaoPhiCongViecDinhMucNC = c.Int(nullable: false, identity: true),
                        IDCongViecDinhMuc = c.Int(),
                        IDNhanCong = c.Int(),
                        KhoiLuong = c.Double(),
                    })
                .PrimaryKey(t => t.IDHaoPhiCongViecDinhMucNC);
            
            CreateTable(
                "dbo.Hp_HaoPhiCongViecDinhMucVL",
                c => new
                    {
                        IDHaoPhiCongViecDinhMucVL = c.Int(nullable: false, identity: true),
                        IDCongViecDinhMuc = c.Int(),
                        IDVatLieu = c.Int(),
                        KhoiLuong = c.Double(),
                    })
                .PrimaryKey(t => t.IDHaoPhiCongViecDinhMucVL);
            
            CreateTable(
                "dbo.Hp_HaoPhiCongViecDinhMucVLTH",
                c => new
                    {
                        IDHaoPhiCongViecDinhMucVLTH = c.Int(nullable: false, identity: true),
                        IDCongViecDinhMuc = c.Int(),
                        IDVatLieuToHop = c.Int(),
                        KhoiLuong = c.Double(),
                    })
                .PrimaryKey(t => t.IDHaoPhiCongViecDinhMucVLTH);
            
            CreateTable(
                "dbo.Hstl_CoQuanBanHanh",
                c => new
                    {
                        IDCoQuanBanHanh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDCoQuanBanHanh);
            
            CreateTable(
                "dbo.Hstl_dmLoaiTaiLieu",
                c => new
                    {
                        IDLoaiTaiLieu = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiTaiLieu);
            
            CreateTable(
                "dbo.Hstl_TaiLieu",
                c => new
                    {
                        IDTaiLieu = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        KyHieu = c.String(),
                        IDLoaiTaiLieu = c.Int(),
                        NgayBanHanh = c.DateTime(),
                        NgayCoHieuLuc = c.DateTime(),
                        IDCoQuanBanHanh = c.Int(),
                        HieuLuc = c.Boolean(),
                        TrichYeu = c.String(),
                        TepDinhKem = c.String(),
                        IDThuMuc = c.Int(),
                    })
                .PrimaryKey(t => t.IDTaiLieu);
            
            CreateTable(
                "dbo.Hstl_TaiLieuBangGia",
                c => new
                    {
                        IDTaiLieuBangGia = c.Int(nullable: false, identity: true),
                        IDBangGia = c.Int(nullable: false),
                        IDTaiLieu = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDTaiLieuBangGia);
            
            CreateTable(
                "dbo.Hstl_TaiLieuDinhMuc",
                c => new
                    {
                        IDTaiLieuDinhMuc = c.Int(nullable: false, identity: true),
                        IDDinhMuc = c.Int(nullable: false),
                        IDTaiLieu = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDTaiLieuDinhMuc);
            
            CreateTable(
                "dbo.Hstl_ThuMuc",
                c => new
                    {
                        IDThuMuc = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDThuMucCha = c.Int(),
                    })
                .PrimaryKey(t => t.IDThuMuc);
            
            CreateTable(
                "dbo.Mtc_dmBangMayThiCong",
                c => new
                    {
                        IDBangMayThiCong = c.Int(nullable: false, identity: true),
                        IDLoaiBangMayThiCong = c.Int(),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDBangMayThiCong);
            
            CreateTable(
                "dbo.Mtc_dmLoaiBangMayThiCong",
                c => new
                    {
                        IDLoaiBangMayThiCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiBangMayThiCong);
            
            CreateTable(
                "dbo.Mtc_dmNhomMayThiCong",
                c => new
                    {
                        IDNhomMayThiCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhomMayThiCong);
            
            CreateTable(
                "dbo.Mtc_MayThiCong",
                c => new
                    {
                        IDMayThiCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDNhomMayThiCong = c.Int(),
                        IDBangMayThiCong = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDMayThiCong);
            
            CreateTable(
                "dbo.Mtc_QuyChuanTieuChuanMTC",
                c => new
                    {
                        IDQuyChuanTieuChuanMTC = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDBangMayThiCong = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDQuyChuanTieuChuanMTC);
            
            CreateTable(
                "dbo.Nc_dmBangNhanCong",
                c => new
                    {
                        IDBangNhanCong = c.Int(nullable: false, identity: true),
                        IDLoaiBangNhanCong = c.Int(),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDBangNhanCong);
            
            CreateTable(
                "dbo.Nc_dmLoaiBangNhanCong",
                c => new
                    {
                        IDLoaiBangNhanCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiBangNhanCong);
            
            CreateTable(
                "dbo.Nc_dmNhomNhanCong",
                c => new
                    {
                        IDNhomNhanCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhomNhanCong);
            
            CreateTable(
                "dbo.Nc_NhanCong",
                c => new
                    {
                        IDNhanCong = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDNhomNhanCong = c.Int(nullable: false),
                        IDBangNhanCong = c.Int(nullable: false),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhanCong);
            
            CreateTable(
                "dbo.Nc_QuyChuanTieuChuanNC",
                c => new
                    {
                        IDQuyChuanTieuChuanNC = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDBangNhanCong = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDQuyChuanTieuChuanNC);
            
            CreateTable(
                "dbo.Svdt_BoPhanKetCauCongTrinh",
                c => new
                    {
                        IDBoPhanKetCauCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDDuLieuBoPhanKetCauCongTrinh = c.Int(),
                        IDCongTrinh = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDBoPhanKetCauCongTrinh);
            
            CreateTable(
                "dbo.Svdt_CongTrinh",
                c => new
                    {
                        IDCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDCapCongTrinh = c.Int(),
                        IDNhomCongTrinh = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDCongTrinh);
            
            CreateTable(
                "dbo.Svdt_dmCapCongTrinh",
                c => new
                    {
                        IDCapCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.IDCapCongTrinh);
            
            CreateTable(
                "dbo.Svdt_dmLoaiCongTrinh",
                c => new
                    {
                        IDLoaiCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiCongTrinh);
            
            CreateTable(
                "dbo.Svdt_dmNhomCongTrinh",
                c => new
                    {
                        IDNhomCongTrinh = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDLoaiCongTrinh = c.Int(),
                    })
                .PrimaryKey(t => t.IDNhomCongTrinh);
            
            CreateTable(
                "dbo.Svdt_DuLieuBoPhanKetCauCongTrinh",
                c => new
                    {
                        IDDuLieuBoPhanKetCauCongTrinh = c.Int(nullable: false, identity: true),
                        ThongTinChung = c.String(),
                        ThongTinKinhTeTaiChinh = c.String(),
                        IDCapCongTrinh = c.Int(),
                        ChiPhiDauTuXayDung = c.Double(),
                    })
                .PrimaryKey(t => t.IDDuLieuBoPhanKetCauCongTrinh);
            
            CreateTable(
                "dbo.Svdt_DuLieuCongTrinh",
                c => new
                    {
                        IDDuLieuCongTrinhSVDT = c.Int(nullable: false, identity: true),
                        ThongTinChung = c.String(),
                        ThongTinTaiChinh = c.String(),
                        ChiPhiDauTuXayDung = c.Double(),
                        IDCongTrinh = c.Int(),
                    })
                .PrimaryKey(t => t.IDDuLieuCongTrinhSVDT);
            
            CreateTable(
                "dbo.Svdt_SuatVonDauTuBPKCCongTrinh",
                c => new
                    {
                        IDSuatVonDauTuBPKCCongTrinh = c.Int(nullable: false, identity: true),
                        IDBoPhanKetCauCongTrinh = c.Int(nullable: false),
                        GiaBoPhanKetCau = c.Double(),
                        ChiPhiXayDung = c.Double(),
                        ChiPhiThietBi = c.Double(),
                        IDCongTrinh = c.Int(),
                        IDTinh = c.Int(),
                    })
                .PrimaryKey(t => t.IDSuatVonDauTuBPKCCongTrinh);
            
            CreateTable(
                "dbo.Svdt_SuatVonDauTuCongTrinh",
                c => new
                    {
                        IDSuatVonDauTuCongTrinh = c.Int(nullable: false, identity: true),
                        IDCongTrinh = c.Int(nullable: false),
                        SuatVonDauTu = c.Double(),
                        ChiPhiXayDung = c.Double(),
                        ChiPhiThietBi = c.Double(),
                        IDTinh = c.Int(),
                    })
                .PrimaryKey(t => t.IDSuatVonDauTuCongTrinh);
            
            CreateTable(
                "dbo.Vl_dmBangVatLieu",
                c => new
                    {
                        IDBangVatLieu = c.Int(nullable: false, identity: true),
                        IDLoaiBangVatLieu = c.Int(nullable: false),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDBangVatLieu);
            
            CreateTable(
                "dbo.Vl_dmLoaiBangVatLieu",
                c => new
                    {
                        IDLoaiBangVatLieu = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDLoaiBangVatLieu);
            
            CreateTable(
                "dbo.Vl_dmNhomVatLieu",
                c => new
                    {
                        IDNhomVatLieu = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhomVatLieu);
            
            CreateTable(
                "dbo.Vl_dmNhomVatLieuToHop",
                c => new
                    {
                        IDNhomVatLieuToHop = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDNhomVatLieuToHop);
            
            CreateTable(
                "dbo.Vl_HaoPhiVatLieuToHop",
                c => new
                    {
                        IDHaoPhiVLTH = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        IDVatLieuToHop = c.Int(),
                        IDVatLieu = c.Int(),
                        KhoiLuong = c.Double(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDHaoPhiVLTH);
            
            CreateTable(
                "dbo.Vl_QuyChuanTieuChuanVL",
                c => new
                    {
                        IDQuyChuanTieuChuanVL = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDBangVatLieu = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDQuyChuanTieuChuanVL);
            
            CreateTable(
                "dbo.Vl_QuyChuanTieuChuanVLTH",
                c => new
                    {
                        IDQuyChuanTieuChuanVLTH = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        MoTa = c.String(),
                        IDVatLieuToHop = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.IDQuyChuanTieuChuanVLTH);
            
            CreateTable(
                "dbo.Vl_VatLieu",
                c => new
                    {
                        IDVatLieu = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDNhomVatLieu = c.Int(nullable: false),
                        IDBangVatLieu = c.Int(nullable: false),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDVatLieu);
            
            CreateTable(
                "dbo.Vl_VatLieuToHop",
                c => new
                    {
                        IDVatLieuToHop = c.Int(nullable: false, identity: true),
                        Ma = c.String(),
                        Ten = c.String(),
                        DonViTinh = c.String(),
                        IDNhomVatLieuToHop = c.Int(),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.IDVatLieuToHop);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Vl_VatLieuToHop");
            DropTable("dbo.Vl_VatLieu");
            DropTable("dbo.Vl_QuyChuanTieuChuanVLTH");
            DropTable("dbo.Vl_QuyChuanTieuChuanVL");
            DropTable("dbo.Vl_HaoPhiVatLieuToHop");
            DropTable("dbo.Vl_dmNhomVatLieuToHop");
            DropTable("dbo.Vl_dmNhomVatLieu");
            DropTable("dbo.Vl_dmLoaiBangVatLieu");
            DropTable("dbo.Vl_dmBangVatLieu");
            DropTable("dbo.Svdt_SuatVonDauTuCongTrinh");
            DropTable("dbo.Svdt_SuatVonDauTuBPKCCongTrinh");
            DropTable("dbo.Svdt_DuLieuCongTrinh");
            DropTable("dbo.Svdt_DuLieuBoPhanKetCauCongTrinh");
            DropTable("dbo.Svdt_dmNhomCongTrinh");
            DropTable("dbo.Svdt_dmLoaiCongTrinh");
            DropTable("dbo.Svdt_dmCapCongTrinh");
            DropTable("dbo.Svdt_CongTrinh");
            DropTable("dbo.Svdt_BoPhanKetCauCongTrinh");
            DropTable("dbo.Nc_QuyChuanTieuChuanNC");
            DropTable("dbo.Nc_NhanCong");
            DropTable("dbo.Nc_dmNhomNhanCong");
            DropTable("dbo.Nc_dmLoaiBangNhanCong");
            DropTable("dbo.Nc_dmBangNhanCong");
            DropTable("dbo.Mtc_QuyChuanTieuChuanMTC");
            DropTable("dbo.Mtc_MayThiCong");
            DropTable("dbo.Mtc_dmNhomMayThiCong");
            DropTable("dbo.Mtc_dmLoaiBangMayThiCong");
            DropTable("dbo.Mtc_dmBangMayThiCong");
            DropTable("dbo.Hstl_ThuMuc");
            DropTable("dbo.Hstl_TaiLieuDinhMuc");
            DropTable("dbo.Hstl_TaiLieuBangGia");
            DropTable("dbo.Hstl_TaiLieu");
            DropTable("dbo.Hstl_dmLoaiTaiLieu");
            DropTable("dbo.Hstl_CoQuanBanHanh");
            DropTable("dbo.Hp_HaoPhiCongViecDinhMucVLTH");
            DropTable("dbo.Hp_HaoPhiCongViecDinhMucVL");
            DropTable("dbo.Hp_HaoPhiCongViecDinhMucNC");
            DropTable("dbo.Hp_HaoPhiCongViecDinhMucMTC");
            DropTable("dbo.Dm_dmNhomDinhMuc");
            DropTable("dbo.Dm_DinhMuc");
            DropTable("dbo.Dm_CongViecDinhMuc");
            DropTable("dbo.Dm_ChuongMucDinhMuc");
            DropTable("dbo.Dg_LoaiDonGia_NhomDinhMuc");
            DropTable("dbo.Dg_DonGiaVatLieu");
            DropTable("dbo.Dg_DonGiaNhanCong");
            DropTable("dbo.Dg_DonGiaMayThiCong");
            DropTable("dbo.Dg_DonGia");
            DropTable("dbo.Dg_dmLoaiDonGia");
            DropTable("dbo.Dg_dmChuongMucDonGia");
            DropTable("dbo.Dg_CongViecDonGia");
            DropTable("dbo.Dc_dmTinh");
            DropTable("dbo.Csg_VatLieuCongTrinh");
            DropTable("dbo.Csg_NhanCongCongTrinh");
            DropTable("dbo.Csg_MayThiCongCongTrinh");
            DropTable("dbo.Csg_DuLieuCongTrinh");
            DropTable("dbo.Csg_ChiSoGiaXayDungCongTrinh");
            DropTable("dbo.Cpqlda_LoaiCongTrinh");
            DropTable("dbo.Cpqlda_LoaiChiPhi");
            DropTable("dbo.Cpqlda_DinhMuc");
            DropTable("dbo.Cpqlda_ChuongMucDinhMuc");
            DropTable("dbo.Cpqlda_ChiPhiChiTiet");
            DropTable("dbo.Cpqlda_ChiPhi");
            DropTable("dbo.Cpqlda_CapCongTrinh");
            DropTable("dbo.Cpqh_QuyMo");
            DropTable("dbo.Cpqh_LoaiChiPhi");
            DropTable("dbo.Cpqh_DinhMuc");
            DropTable("dbo.Cpqh_ChiTietChiPhi");
            DropTable("dbo.Cpqh_ChiPhi");
            DropTable("dbo.Bg_DmLoaiBangGia");
            DropTable("dbo.Bg_BangGiaVL");
            DropTable("dbo.Bg_BangGiaNC");
            DropTable("dbo.Bg_BangGiaMTC");
            DropTable("dbo.Bg_BangGia");
        }
    }
}
