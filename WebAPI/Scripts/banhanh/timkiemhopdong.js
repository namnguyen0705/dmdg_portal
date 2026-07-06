var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
GetData(1);
$('#btntimkiemdongia').on('click', function (e) {
    e.preventDefault();
    GetData(1);

});
$('#idfrmtimkiem').submit(function () {
    GetData(1);
});

function PhanTrang(pageIndex) {
    GetData(pageIndex);
}

function buildphanTrang(pageIndex, data) {
    var totalPage = Math.ceil(data.TotalRow / pageSize);
    var startPage = pageIndex - 2 < 1 ? 1 : pageIndex - 2;
    var endPage = pageIndex + 2 > totalPage ? totalPage : pageIndex + 2;
    $('#idTongTrang').empty();
    $('#idListTrang').empty();
    $('#phanTrang').empty();
    $('#viewTonTrang').hide();
    if (totalPage > 1) {
        $('#viewTonTrang').show();
        $('#idTongTrang').append(" / " + totalPage);
        for (var i = 0; i < totalPage; i++) {
            $('#idListTrang').append('<option value="' + (i + 1) + '"' + (pageIndex == (i + 1) ? "selected" : "") + '>' + (i + 1) + '</option>');
        }

        $('#phanTrang')
            .append('<li onclick="PhanTrang(1)"><a href="javascript:void(0);" aria-label="Trang đầu"><span aria-hidden="true">&laquo;</span></a></li>');
    }
    for (var p = startPage; p <= endPage; p++) {
        if (p == pageIndex) {
            $('#phanTrang').append('<li onclick="PhanTrang(' + p + ')" class="active"><a href="javascript:void(0);">' + p + '</a></li>');
        } else {
            $('#phanTrang').append('<li onclick="PhanTrang(' + p + ')"><a href="javascript:void(0);">' + p + '</a></li>');
        }
    }
    if (totalPage > 1) {
        $('#phanTrang')
            .append('<li onclick="PhanTrang(' + (totalPage) + ')"><a href="javascript:void(0);" aria-label="Trang cuối"><span aria-hidden="true">&raquo;</span></a></li>');
    }
}

$('#idListTrang').change(function () {
    var page = $('#idListTrang').val();
    GetData(parseInt(page));
});

function GetData(pageIndex = 1) {
    $('#loadding').show();
    var tinh = $('#txtTinh').val();
    var chuDauTu = $('#txtChuDauTu').val();
    var tenDuAn = $('#txtTenDuAn').val();
    var donViBanHanh = $('#txtDonViBanHanh').val();
    $.ajax({
        url: '/QuanLyHopDong/TimKiemHopDong?pageIndex=' + pageIndex + '&tinh=' + tinh + '&chuDauTu=' + chuDauTu
            + '&tenDuAn=' + tenDuAn,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            pageSize = data.pageSize;
            if (data.TotalRow == 0) {
                $('#bodynoidung').empty();
                $('#idTotalRow').empty();
                $('#idTotalRow').append(" 0 kết quả");
                $('#bodynoidung').append("<tr><td colspan='100%'>Không có bản ghi nào được tìm thấy</td></tr>");
            } else {
                $('#bodynoidung').empty();
                $('#idTotalRow').empty();
                $('#idTotalRow').append($.number(data.TotalRow) + " kết quả");
                data.Items.forEach((item, index) => {
                    var url = "/tc/quan-ly-hop-dong.html?congTrinh=" +
                        item.IDCongTrinh;
                    var temp = '<tr data-id="' + item.IDCongTrinh +'">';
                    temp = temp + '<td class="text-center">' + ((pageIndex - 1) * pageSize + index + 1) + '</td>';
                    temp = temp + '<td class="col-mahieu">' + (item.Tinh == null ? "" : item.Tinh) + '</td>';
                    temp = temp + '<td>' + (item.TenCongTrinh == null ? "" : item.TenCongTrinh) + '</td>';
                    temp = temp + '<td>' + (item.DiaDiem == null ? "" : item.DiaDiem) + '</td>';
                    temp = temp + '<td>' + (item.ChuDauTu == null ? "" : item.ChuDauTu) + '</td>';
                    temp = temp + '<td class="col-so-luong number">' + item.TMDT + '</td>';
                    temp = temp + '<td class="col-chuc-nang text-center">';
                    if (item.TongFile != null && item.TongFile > 0) {
                        //if (item.TapTin == "false") {
                        //    temp = temp +
                        //        '<a href="/dang-nhap.html" title="Danh sách tập tin"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>';
                        //} else {
                        //    if (data.IsDownload) {
                                temp = temp + '<a onclick="ShowTapTin(' + item.IDCongTrinh + ')"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>'
                        //    }
                        //    else {
                        //        temp = temp + '<i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i>';
                        //    }
                        //}
                    } else {
                        temp = temp + '<i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i>';
                    }
                    temp = temp + '<a href="' +
                        url +
                        '" title="Tra cứu"><i class="glyphicon glyphicon-search"></i></a></td>';
                    temp = temp + '</tr>';
                    $('#bodynoidung').append(temp);
                });
            }
            $('.number').number(true, 0, ',', '.');
            buildphanTrang(pageIndex, data);
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

$('#bodynoidung').on('click', 'tr td:not(:last-child)',
    function (e) {
        e.preventDefault();
        ShowDetail($(this).parent('tr').attr('data-id'));
    });

function ShowDetail(id) {
    $.ajax({
        url: '/QuanLyHopDong/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            var csg = data.dinhmuc;
            var taptins = data.taptin;
            var auth = data.auth;
            var isdownload = data.isdownload;
            $('#myModalLabel').empty();
            $('#myModalLabel').append("Thông tin Công trình/Dự án");
            var temp = '<tr>';
            temp = temp + '<td>Đơn vị cung cấp thông tin</td><td>' + csg.DonViCungCapThongTin + '</td><td>Số điện thoại</td><td>' + csg.SoDienThoai + '</td></tr><tr>';
            temp = temp + '<td>Địa chỉ đơn vị</td><td colspan="3">' + csg.DiaChiDonVi + '</td></tr><tr>';
            temp = temp + '<td>Ngày cung cấp thông tin</td><td>' + (csg.NgayCungCapThongTin == null ? '' : csg.NgayCungCapThongTin) + '</td><td>Chủ đầu tư</td><td>' + (csg.ChuDauTu == null ? '' : csg.ChuDauTu) + '</td></tr><tr>';
            temp = temp + '<td>Tên dự án</td><td colspan="3">' + (csg.TenCongTrinh == null ? '' : csg.TenCongTrinh) + '</td></tr><tr>';
            temp = temp + '<td>Địa chỉ chủ đầu tư</td><td colspan="3">' + (csg.DiaChiChuDauTu == null ? '' : csg.DiaChiChuDauTu) + '</td></tr><tr>';
            temp = temp + '<td>Địa điểm xây dựng</td><td colspan="3">' + (csg.DiaDiemXayDung == null ? '' : csg.DiaDiemXayDung) + '</td></tr><tr>';
            temp = temp + '<td>Hình thức đầu tư</td><td>' + (csg.HinhThucDauTu == null ? '' : csg.HinhThucDauTu) + '</td><td>Nhóm dự án</td><td>' + (csg.NhomDuAn == null ? '' : csg.NhomDuAn) + '</td></tr><tr>';
            temp = temp + '<td>Cấp công trình</td><td>' + (csg.CapCongTrinh == null ? '' : csg.CapCongTrinh) + '</td><td>Nhóm công trình</td><td>' + (csg.NhomCongTrinh == null ? '' : csg.NhomCongTrinh) + '</td></tr><tr>';
            temp = temp + '<td>Công suất</td><td colspan="3">' + (csg.CongSuat == null ? '' : csg.CongSuat) + '</td></tr><tr>';
            temp = temp + '<td>Năng lực</td><td colspan="3">' + (csg.NangLuc == null ? '' : csg.NangLuc) + '</td></tr><tr>';
            temp = temp + '<td>Số quyết định phê duyệt TMĐT</td><td>' + (csg.SoQuyetDinh == null ? '' : csg.SoQuyetDinh) + '</td><td>Ngày quyết định phê duyệt TMĐT</td><td class="col-ngay">' + (csg.NgayQuyetDinh == null ? '' : csg.NgayQuyetDinh) + '</td></tr><tr>';
            //temp = temp + '<td>Còn hiệu lực</td><td>' + (csg.SoQuyetDinh == null ? '' : csg.SoQuyetDinh) + '</td></tr><tr>';
            temp = temp + '<td></td><td>Giá trị(đã gồm VAT)</td><td colspan="2">Ghi chú</td></tr><tr>';
            temp = temp + '<td>Tổng mức đầu tư</td><td class="col-so-luong number">' + (csg.TMDT == null ? '' : csg.TMDT) + '</td><td colspan="2">' + (csg.TongMucDauTu_GhiChu == null ? '' : csg.TongMucDauTu_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí bồi thường, hỗ trợ và tái định cư</td><td class="col-so-luong number">' + (csg.CPBoiThuongHoTroTaiDinhCu == null ? '' : csg.CPBoiThuongHoTroTaiDinhCu) + '</td><td colspan="2">' + (csg.CPBoiThuongHoTroTaiDinhCu_GhiChu == null ? '' : csg.CPBoiThuongHoTroTaiDinhCu_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí xây dựng</td><td class="col-so-luong number">' + (csg.CPXayDung == null ? '' : csg.CPXayDung) + '</td><td colspan="2">' + (csg.CPXayDung_GhiChu == null ? '' : csg.CPXayDung_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí thiết bị</td><td class="col-so-luong number">' + (csg.CPThietBi == null ? '' : csg.CPThietBi) + '</td><td colspan="2">' + (csg.CPThietBi_GhiChu == null ? '' : csg.CPThietBi_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí quản lý dự án</td><td class="col-so-luong number">' + (csg.CPQuanLyDuAn == null ? '' : csg.CPQuanLyDuAn) + '</td><td colspan="2">' + (csg.CPQuanLyDuAn_GhiChu == null ? '' : csg.CPQuanLyDuAn_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí tư vấn đầu tư xây dựng</td><td class="col-so-luong number">' + (csg.CPTuVanDauTuXayDung == null ? '' : csg.CPTuVanDauTuXayDung) + '</td><td colspan="2">' + (csg.CPTuVanDauTuXayDung_GhiChu == null ? '' : csg.CPTuVanDauTuXayDung_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí khác</td><td class="col-so-luong number">' + (csg.CPKhac == null ? '' : csg.CPKhac) + '</td><td colspan="2">' + (csg.CPKhac_GhiChu == null ? '' : csg.CPKhac_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Chi phí dự phòng</td><td class="col-so-luong number">' + (csg.CPDuPhong == null ? '' : csg.CPDuPhong) + '</td><td colspan="2">' + (csg.CPDuPhong_GhiChu == null ? '' : csg.CPDuPhong_GhiChu) + '</td></tr><tr>';
            temp = temp + '<td>Tập tin</td><td colspan="3">';
            temp = temp + '<ul class="ul-files">';
            taptins.forEach((f, index) => {
                temp = temp + '<li><i class="fa fa-circle" aria-hidden="true"></i><span class="control-label"><a> ' + f.TenTapTin + '</a></span>';
                //if (auth == 1) {// nếu đăng nhập
                //    if (isdownload) {
                        temp = temp + '<span class="control-button">';
                        temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>';
                        temp = temp + '</span><span class="control-button">';
                        if (checkName(f.TapTin) == 1) {
                            temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Xem tập tin dạnh ảnh chụp, scan trực tiếp"><i class="glyphicon glyphicon-eye-open"></i></a>';
                        } else {
                            temp = temp + '<a href="https://view.officeapps.live.com/op/view.aspx?src=' + location.hostname + f.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                        }
                        temp = temp + '</span>';
                //    }
                //    else {
                //        temp = temp + '<span class="control-button">';
                //        temp = temp + '<i class="glyphicon glyphicon-save"></i>';
                //        temp = temp + '</span><span class="control-button">';
                //        temp = temp + '<i class="glyphicon glyphicon-eye-open"></i>';
                //        temp = temp + '</span>';
                //    }
                //}
                //else {// nếu không đăng nhập
                //    temp = temp + '<span class="control-button">';
                //    temp = temp + '<i class="glyphicon glyphicon-save"></i>';
                //    temp = temp + '</span><span class="control-button">';
                //    temp = temp + '<i class="glyphicon glyphicon-eye-open"></i>';
                //    temp = temp + '</span>';
                //}
                temp = temp + '</li>';
            });
            temp = temp + '</ul>';
            temp = temp + '</td></tr>';
            $('#bodydetail').empty();
            $('#bodydetail').append(temp);
            $('#modaldetail').modal('show');
            $('#loadding').hide();
        }
        ,
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}


function ShowTapTin(id) {
    $.ajax({
        url: '/QuanLyHopDong/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            var taptins = data.taptin;
            $('#titModalTapTin').empty();
            $('#titModalTapTin').append("Tập tin");
            var temp = "";
            taptins.forEach((f, index) => {
                temp = temp + '<tr>';
                temp = temp + '<td>' + (index + 1) + '</td>';
                temp = temp + '<td>';
                temp = temp + '<ul class="ul-files">';
                temp = temp + '<li><i class="fa fa-circle" aria-hidden="true"></i><span class="control-label"><a> ' + f.TenTapTin + '</a></span>';
                temp = temp + '<span class="control-button">';
                temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>';
                temp = temp + '</span><span class="control-button">';
                if (checkName(f.TapTin) == 1) {
                    temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Xem tập tin dạnh ảnh chụp, scan trực tiếp"><i class="glyphicon glyphicon-eye-open"></i></a>';
                } else {
                    temp = temp + '<a href="https://view.officeapps.live.com/op/view.aspx?src=' + location.hostname  + f.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                }
                tepm = temp + '</span></li>';
                temp = temp + '</ul>';
                temp = temp + '</td></tr>';
            });
            $('#bodytaptin').empty();
            $('#bodytaptin').append(temp);
            $('#modaltaptin').modal('show');
            $('#loadding').hide();
        }
        ,
        error: function (error) {
            $('#loadding').hide();
        }
    });
}

function checkName(e) {
    var name = e.toString().toLowerCase();
    var num = 0;
    var lstDuoiFile = [".pdf", ".jpg", ".jpeg", ".png", ".gif"];
    for (var item of lstDuoiFile) {
        if (name.indexOf(item) > -1) {
            num = 1;
            return num;
        }
    }
}
