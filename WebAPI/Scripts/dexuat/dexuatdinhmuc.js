columnNameCongViec = {
    'MaHieu': 'Mã hiệu',
    'LoaiCongTrinh': 'Loại công trình',
    'NhomCongTrinh': 'Nhóm công trình',
    'HangMucBoPhanKetCau': 'Hạng mục, bộ phận kết cấu công trình',
    'CongTacXayDung': 'Công tác xây dựng',
    'CongNghe': 'Công nghệ',
    'ThongSoKyThuat': 'Thông số kỹ thuật',
    'DonViTinh': 'Đơn vị tính',
    'VatLieuXayDung': 'Vật liệu sử dụng',
    'DonVi': 'Đơn vị',
    'KhoiLuong': 'Khối lượng',
    'ChiPhiXayDungVaThietBi': 'Chi phí xây dựng và thiết bị (chưa có thuế GTGT) (tỷ đồng)',
    'ChiPhiXayDung': 'Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)',
    'ChiPhiThietBi': 'Chi phí thiết bị (chưa có thuế GTGT) (tỷ đồng)',
    'DinhMucChiPhi': 'Định mức chi phí (%)',
    'HeSoDieuChinh': 'Hệ số điều chỉnh',
    'CapCongTrinh': 'Cấp công trình',
    'DinhMucChiPhiTheoCPXD': 'Định mức chi phí (%) theo chi phí xây dựng',
    'DinhMucChiPhiTheoCPTB': 'Chi phí xây dựng (chưa có thuế GTGT) (tỷ đồng)',
    'GiaTriTuyetDoi': 'Giá trị tuyệt đối',
    'HeSoDieuChinh1': 'Hệ số điều chỉnh Hệ số thứ 1',
    'HeSoDieuChinh2': 'Hệ số điều chỉnh Hệ số thứ 2',
    'HeSoDieuChinhThuN': 'Hệ số điều chỉnh Hệ số thứ n',
    'TenCongTac': 'Tên công tác',
    'ThanhPhanHaoPhi': 'Thành phần hao phí',
    'NhanCong': 'Nhân công',
    'MayThiBiThiCongSuDung': 'Máy/thiết bị thi công sử dụng',
    'ChiPhiXayDung1': 'Định mức chi phí (%) theo chi phí xây dựng',
    'TenDinhMuc': 'Tên định mức'
        //'Order':'Số thứ tự'
}
columnIgnore = ["Id", "ParentId", "IdDinhMuc", 'Order'];
lstKeyCongViec = [];

function loadProp(loaiDinhMuc) {
    var lstProp = [];
    if (loaiDinhMuc == 1) {
        // $('#idTapTin').text('Định mức vật liệu');
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'NhomCongTrinh', 'HangMucBoPhanKetCau', 'CongTacXayDung', 'CongNghe', 'ThongSoKyThuat', 'DonViTinh', 'VatLieuXayDung', 'DonVi', 'KhoiLuong'];
    } else if (loaiDinhMuc == 2) {
        // $('#idTapTin').text('Định mức nhân công');
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'NhomCongTrinh', 'HangMucBoPhanKetCau', 'CongTacXayDung', 'CongNghe', 'ThongSoKyThuat', 'DonViTinh', 'NhanCong', 'DonVi', 'KhoiLuong'];
    } else if (loaiDinhMuc == 3) {
        // $('#idTapTin').text('Định mức máy thi công');
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'NhomCongTrinh', 'HangMucBoPhanKetCau', 'CongTacXayDung', 'CongNghe', 'ThongSoKyThuat', 'DonViTinh', 'MayThiBiThiCongSuDung', 'DonVi', 'KhoiLuong'];
    } else if (loaiDinhMuc == 4) {
        // $('#idTapTin').text('Định mức dự toán xây dựng công trình');
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'NhomCongTrinh', 'HangMucBoPhanKetCau', 'CongTacXayDung', 'CongNghe', 'ThongSoKyThuat', 'DonViTinh', 'ThanhPhanHaoPhi', 'DonVi', 'KhoiLuong'];
    } else if (loaiDinhMuc == 5) {
        // $('#idTapTin').text('Định mức chi phí quản lý dự án và tư vấn đầu tư xây dụng công trình');
        lstProp = ['TenDinhMuc', 'LoaiCongTrinh', 'CapCongTrinh', 'ChiPhiXayDung', 'DinhMucChiPhiTheoCPXD', 'ChiPhiXayDung1', 'DinhMucChiPhiTheoCPTB', 'GiaTriTuyetDoi', 'HeSoThu1', 'HeSoThu2', 'HeSoThuN'];
    } else if (loaiDinhMuc == 6) {
        // $('#idTapTin').text('Định mức chi phí gián tiếp');
        lstProp = ['TenDinhMuc', 'LoaiCongTrinh', 'ChiPhiXayDungVaThietBi', 'ChiPhiXayDung', 'ChiPhiThietBi', 'DinhMucChiPhi', 'HeSoDieuChinh'];
    }
    return lstProp;
}

function loadType(loaiDinhMuc) {
    var lstType = [];
    if (loaiDinhMuc == 1) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number'];
    } else if (loaiDinhMuc == 2) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number'];
    } else if (loaiDinhMuc == 3) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number'];
    } else if (loaiDinhMuc == 4) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number'];
    } else if (loaiDinhMuc == 5) {
        lstType = ['text', 'text', 'text', 'number', 'number', 'number', 'number', 'number', 'number', 'number', 'number'];
    } else if (loaiDinhMuc == 6) {
        lstType = ['text', 'text', 'number', 'number', 'number', 'number', 'number'];
    }
    return lstType;
}

function isEmptyCongViec(cv) {
    for (const prop in cv) {
        if (prop == 'IdDinhMuc') continue;
        if (cv[prop]) return false;
    }
    return true;
}