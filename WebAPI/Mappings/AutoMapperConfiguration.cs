using AutoMapper;
using Data.Models;
using Data.Models.DienDan;
using WebAPI.Models;
using WebAPI.Models.DeXuat;
using WebAPI.Models.DienDan;
using WebAPI.Models.DuAn;
using WebAPI.Models.Systems;
using WebAPI.Models.Web;
using WebAPI.Models.Web.DeXuat;

namespace WebAPI.Mappings
{
    public class AutoMapperConfiguration
    {
        public static void Configure()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.CreateMap<AppRole, ApplicationRoleViewModel>();
                cfg.CreateMap<AppUser, AppUserViewModel>();
                cfg.CreateMap<Function, FunctionViewModel>();
                cfg.CreateMap<Permission, PermissionViewModel>();
                cfg.CreateMap<PortalFolder, PortalFolderViewModel>();
                cfg.CreateMap<PortalFile, PortalFileViewModel>();
                cfg.CreateMap<PortalComment, PortalCommentViewModel>();
                cfg.CreateMap<AppUser, TaiKhoanViewModel>();
                cfg.CreateMap<PortalContact, PortalContactViewModel>();
                cfg.CreateMap<PortalDocument, PortalDocumentViewModel>()
                    .ForMember(dest => dest.NguoiTao, opt => opt.Ignore())
                    .ForMember(dest => dest.NguoiDuyet, opt => opt.Ignore());
                cfg.CreateMap<Portal_DinhMuc, Portal_DinhMucViewModel>();
                cfg.CreateMap<PortalPage, PortalPageViewModel>();
                // đề xuất
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatCaMayVaTBTC>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatChiSoGia>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatDonGia>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatGIaNhanCong>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatGiaVatLieu>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatQuanLyHopDongXayDung>();
                cfg.CreateMap<DeXuatViewModel, Portal_DeXuatSuatVonDauTu>();
                cfg.CreateMap<PhanMem, PhanMemViewModel>();
                cfg.CreateMap<YeuCauThayDoi, YeuCauThayDoiViewModel>();
                cfg.CreateMap<PortalDanhMucHuongDan, PortalDanhMucHuongDanViewModel>();
                cfg.CreateMap<DienDanBaiViet, DienDanBaiVietViewModel>();
                cfg.CreateMap<FileMauDeXuat, FileMauDeXuatViewModel>();

                cfg.CreateMap<Portal_DXDonGia, Portal_DXDonGiaViewModel>();
                cfg.CreateMap<Portal_DXGiaVatLieu, Portal_DXGiaVatLieuViewModel>();
                cfg.CreateMap<Portal_DXGiaNhanCong, Portal_DXGiaNhanCongViewModel>();
                cfg.CreateMap<Portal_DXGiaMayThiCong, Portal_DXGiaMayThiCongViewModel>();
                cfg.CreateMap<Portal_DXChiSoGia, Portal_DXChiSoGiaViewModel>();
                cfg.CreateMap<Portal_DXSuatVonDauTu, Portal_DXSuatVonDauTuViewModel>();
                cfg.CreateMap<Portal_DXHopDongXayDung, Portal_DXHopDongXayDungViewModel>();

                cfg.CreateMap<HangMucCongTrinh, HangMucCongTrinhViewModel>();
                cfg.CreateMap<TuNhayCam, TuNhayCamViewModel>();
            });
        }
    }
}
