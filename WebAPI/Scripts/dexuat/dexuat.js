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
    'TenDinhMuc': 'Tên định mức',
    //'Order':'Số thứ tự',
    'Nhom': 'Nhóm',
    'LoaiCongViec': 'Loại công việc',
    'CapBac': 'Cấp bậc',
    'TrinhDo': 'Trình độ',
    'DieuKienLamViec': 'Điều kiện làm việc',
    'DonGia': 'Đơn giá',
    'ThuongHieu': 'Thương hiệu',
    'QuyCach': 'Quy cách',
    'XuatXu': 'Xuất xứ',
    'Gia': 'Giá',
    'Huyen': 'Huyện',
    'ChiSoGiaSoVoiNamGoc': 'Chỉ số giá so với năm gốc',
    'ChiSoGiaSoVoiCungKyNamTruoc': 'Chỉ số giá so với cùng kỳ năm trước',
    'ChiSoGiaSoVoiQuyTruoc': 'Chỉ số giá so với quý trước',
    'ChiPhiXayDung': 'Chi phí xây dựng',
    'ChiPhiThietBi': 'Chi phí thiết bị',
    'HinhThucLuaChonNhaThau': 'Hình thức lựa chọn nhà thầu',
    'GiaTriHopDong': 'Giá trị hợp đồng',
    'NgayKyHopDong': 'Ngày ký hợp đồng',
    'GiaTriQuyetToan': 'Giá trị quyết toán',
    'GiaTrungThau': 'Giá trúng thầu',
    'GiaGoiThau': 'Giá gói thầu',
    'TongMucDauTu': 'Tổng mục đầu tư',
    'DiaDiem': 'Đỉa điểm',
    'DuAn': 'Dự án',
    'GoiThau': 'Gói thầu',
    'SuatVonDauTu': 'Suất vốn đầu tư',
    'Vung': 'Vùng',
    'KhuVuc': 'Khu vực',
    'May': 'Máy (đồng)',
    'VatLieu': 'Vật liệu (đồng)',
    'CongTac': 'Công tác',
    'MayVaThietBiThiCong': 'Máy và thiết bị thi công',
    'KhauHao': 'Định mức chi phí gián tiếp (%) Khấu hao',
    'SuaChua': 'Định mức chi phí gián tiếp (%) Sửa chữa',
    'ChiPhiKhac': 'Định mức chi phí gián tiếp (%) Chi phí khác',
    'TieuHaoNhienLieuNangLuong': 'Định mức chi phí trực tiếp Tiêu hao nhiên liệu, năng lượng',
    'NhanCongDkMay': 'Định mức chi phí trực tiếp Nhân công điều khiển máy',
    'CPNhienLieuNangLuong': 'Giá ca máy (đồng) Chi phí nhiên liệu, năng lượng',
    'ChiPhiTienLuong': 'Giá ca máy (đồng) Chi phí tiền lương',
    'TongSo': 'Giá ca máy (đồng) Tổng số',
    'NhomVatLieu': 'Nhóm vật liệu',
    'TenVatLieu': 'Tên vật liệu',
    'ChiTieuKyThuat': 'Chỉ tiêu kĩ thuật',
    'DieuKienThuongMai': 'Điều kiện thương mại',
    'VanChuyen': 'Vận chuyển',
    'CongTrinh': 'Công trình',
    'GiaChuaVAT': 'Giá (chưa VAT)',
    'GiaVAT': 'Giá (có VAT)'
}
columnIgnore = ["Id", "ParentId", "IdDinhMuc", 'Order'];
lstKeyCongViec = [];

function loadProp(loaiDinhMuc) {
    var lstProp = [];
    //đơn giá
    if (loaiDinhMuc == 1) {
        lstProp = ['MaHieu', 'CongTac', 'DonVi', 'VatLieu', 'NhanCong', 'May', 'DonGia'];
    }
    //vật liệu
    else if (loaiDinhMuc == 2) {
        lstProp = ['MaHieu', 'Huyen', 'NhomVatLieu', 'TenVatLieu', 'DonViTinh', 'ChiTieuKyThuat', 'QuyCach', 'ThuongHieu', 'XuatXu', 'DieuKienThuongMai', 'VanChuyen', 'GiaChuaVAT','GiaVAT'];
    }
    // nhân công
    else if (loaiDinhMuc == 3) {
        lstProp = ['MaHieu', 'Vung', 'KhuVuc', 'Huyen', 'Nhom', 'LoaiCongViec', 'CapBac', 'TrinhDo', 'DieuKienLamViec', 'DonVi', 'DonGia'];
    }
    // giá ca máy
    else if (loaiDinhMuc == 4) {
        lstProp = ['MaHieu', 'MayVaThietBiThiCong', 'KhauHao', 'SuaChua', 'ChiPhiKhac', 'TieuHaoNhienLieuNangLuong', 'NhanCongDkMay', 'CPNhienLieuNangLuong', 'ChiPhiTienLuong', 'TongSo'];
    }
    // chỉ số giá
    else if (loaiDinhMuc == 5) {
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'ChiSoGiaSoVoiNamGoc', 'ChiSoGiaSoVoiCungKyNamTruoc', 'ChiSoGiaSoVoiQuyTruoc'];
    }
    // suất vốn đầu tư
    else if (loaiDinhMuc == 6) {
        lstProp = ['MaHieu', 'LoaiCongTrinh', 'NhomCongTrinh', 'CongTrinh', 'DonVi', 'SuatVonDauTu', 'ChiPhiXayDung', 'ChiPhiThietBi'];
    }
    // quản lý hợp đồng
    else {
        lstProp = ['GoiThau', 'DuAn', 'DiaDiem', 'TongMucDauTu', 'GiaGoiThau', 'GiaTrungThau', 'HinhThucLuaChonNhaThau', 'GiaTriHopDong', 'NgayKyHopDong', 'GiaTriQuyetToan'];
    }
    return lstProp;
}

var defaultWidth = 120;

function loadWidthColumn(loaiDinhMuc) {
    var lstProp = [];
    //đơn giá
    if (loaiDinhMuc == 1) {
        lstProp = [defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth];
    }
    //vật liệu
    else if (loaiDinhMuc == 2) {
        lstProp = [defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, 150, defaultWidth, defaultWidth, defaultWidth];
    }
    // nhân công
    else if (loaiDinhMuc == 3) {
        lstProp = [defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, 150, defaultWidth, defaultWidth];
    }
    // giá ca máy
    else if (loaiDinhMuc == 4) {
        lstProp = [defaultWidth, 200, 300, 300, 300, 350, 350, 300, 300, 200];
    }
    // chỉ số giá
    else if (loaiDinhMuc == 5) {
        lstProp = [defaultWidth, defaultWidth, 200, 220, 220];
    }
    // suất vốn đầu tư
    else if (loaiDinhMuc == 6) {
        lstProp = [defaultWidth, defaultWidth, defaultWidth, defaultWidth, defaultWidth, 150, 150, 150];
    }
    // quản lý hợp đồng
    else {
        lstProp = [defaultWidth, defaultWidth, defaultWidth, 150, defaultWidth, defaultWidth, 200, 150, 150, 150];
    }
    return lstProp;
}

function loadType(loaiDinhMuc) {
    var lstType = [];
    if (loaiDinhMuc == 1) {
        lstType = ['text', 'text', 'text', 'number', 'number', 'number', 'number'];
    } else if (loaiDinhMuc == 2) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number', 'number'];
    } else if (loaiDinhMuc == 3) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'text', 'number'];
    } else if (loaiDinhMuc == 4) {
        lstType = ['text', 'text', 'number', 'number', 'number', 'number', 'number', 'number', 'number', 'number'];
    } else if (loaiDinhMuc == 5) {
        lstType = ['text', 'text', 'text', 'number', 'number', 'number'];
    } else if (loaiDinhMuc == 6) {
        lstType = ['text', 'text', 'text', 'text', 'text', 'text', 'number', 'number'];
    } else {
        lstType = ['text', 'text', 'text', 'text', 'number', 'number', 'text', 'number', 'text', 'text'];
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