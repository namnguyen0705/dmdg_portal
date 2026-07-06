var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;

if (sessionStorage.getItem("GNCTINH") != null) {
    $("#idTinh").val(sessionStorage.getItem("GNCTINH").toString()).trigger('change');
    GetData(1);
}
else {
    sessionStorage.setItem("GNCTINH", 1);
    GetData(1);
}

$("#idTinh").change(function () {
    sessionStorage.setItem("GNCTINH", $('#idTinh').val());
    GetData(1);
});

$('#btntimkiembanggia').on('click', function (e) {
    e.preventDefault();
    GetData(1);

});
$('#idfrmtimkiem').submit(function () {
    GetData(1);
});
$('#idfrmtimkiem').on('reset',
    function () {
        $("#idTinh").val('').trigger('change');
        $("#idNam").val('').trigger('change');
        $("#idDonVi").val('').trigger('change');
        $("#idLoaiBangGia").val('');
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
    var soVanban = $('#txtSoVanBan').val();
    var tenBangGia = $('#txtTenBangGia').val();
    var idLoaiBangGia = $('#idLoaiBangGia').val();
    var nam = $('#idNam').val();
    var idTinh = $('#idTinh').val();
    var idDonVi = $('#idDonVi').val();
    var tuNgay = $('#txtTuNgay').val();
    var denNgay = $('#txtDenNgay').val();
    var hieuluc = $('#hieuluc').val();
    var nambanhanh = $('#idNamBanHanh').val();
    $.ajax({
        url: '/BangGiaVatLieu/TimKiemBangGia?pageIndex=' + pageIndex + '&soVanBan=' + soVanban + '&tenBangGia=' + tenBangGia + '&idTinh=' + idTinh + '&idDonVi=' + idDonVi
            + '&nam=' + nam + '&idLoaiBangGia=' + idLoaiBangGia + '&tuNgay=' + tuNgay + '&denNgay=' + denNgay + '&loai=2' + '&hieuluc=' + hieuluc + '&nambanhanh=' + nambanhanh,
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
                    var url = "/tc/bang-gia-nhan-cong.html?bangGia=" +
                        item.IDBangGia +
                        '&tinh=' +
                        idTinh +
                        '&loaiBangGia=' +
                        idLoaiBangGia +
                        '&nam=' +
                        nam;
                    var temp = '<tr  data-id="' + item.IDBangGia +'">';
                    temp = temp + '<td class="text-center">' + ((pageIndex - 1) * pageSize + index + 1) + '</td>';
                    temp = temp + '<td class="col-mahieu">' + (item.TenTinh == null ? "" : item.TenTinh) + '</td>';
                    temp = temp + '<td class="col-mahieu">' + (item.SoQD == null ? "" : item.SoQD) + '</td>';
                    temp = temp + '<td class="col-ngay">' + (item.NgayBanHanh == null ? "" : item.NgayBanHanh) + '</td>';
                    temp = temp + '<td class="col-ten-cv text-justify">' + item.Ten + '</td>';
                    temp = temp + '<td class="col-chuc-nang text-center">';
                    if (item.TongFile != null && item.TongFile > 0) {
                        //if (item.TapTin == "false") {
                        //    temp = temp +
                        //        '<a href="/dang-nhap.html" title="Danh sách tập tin"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>';
                        //} else {
                        //    if (data.IsDownload) {
                                temp = temp + '<a onclick="ShowTapTin(' + item.IDBangGia + ')"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>'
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
            buildphanTrang(pageIndex, data);
            $('#loadding').hide();
        },
        error: function (error) {
            $('#loadding').hide();
        }
    });
}

function ShowDetail(id) {
    $.ajax({
        url: '/BangGiaVatLieu/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            var bg = data.banggia;
            var taptins = data.taptin;
            var auth = data.auth;
            var isdownload = data.isdownload;
            $('#myModalLabel').empty();
            $('#myModalLabel').append("Thông tin bảng giá");
            var temp = '<tr>';
            temp = temp + '<td>Tên bảng giá</td><td colspan="3">' + bg.Ten + '</td></tr><tr>';
            temp = temp + '<td>Số văn bản</td><td>' + bg.Ma + '</td><td>Ngày ban hành</td><td>' + bg.NgayBanHanh + '</td></tr><tr>';
            temp = temp + '<td>Loại bảng giá</td><td>' + (bg.TenLoaiBangGia == null ? '' : bg.TenLoaiBangGia) + '</td><td>Ngày hiệu lực</td><td>' + (bg.NgayHieuLuc == null ? '' : bg.NgayHieuLuc) + '</td></tr><tr>';
            temp = temp + '<td>Đơn vị ban hành</td><td>' + (bg.TemDonViBanHanh == null ? '' : bg.TemDonViBanHanh) + '</td><td>Tỉnh/Thành phố</td><td>' + (bg.TenTinh == null ? '' : bg.TenTinh) + '</td></tr><tr>';
            temp = temp + '<td>Người ký</td><td>' + (bg.NguoiKy == null ? '' : bg.NguoiKy) + '</td></tr > <tr>';
            temp = temp + '<td>Trích yếu</td><td colspan="3">' + (bg.TrichYeu == null ? '' : bg.TrichYeu) + '</td></tr><tr>';
            temp = temp + '<td>Thuyết minh</td><td colspan="3"><div class="td-tm td-tm-bg">' + (bg.MoTa == null ? '' : bg.MoTa) + '</div></td></tr><tr>';
            temp = temp + '<td>Tệp tin</td><td colspan="3">';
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
                            temp = temp + '<a href="https://view.officeapps.live.com/op/view.aspx?src=' + location.hostname  + f.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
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
            $('#bodydetail').empty();
            $('#bodydetail').append(temp);
            $('#modaldetail').modal('show');
            $('#loadding').hide();
        }
        ,
        error: function (error) {
            $('#loadding').hide();
        }
    });
}

function ShowTapTin(id) {
    $.ajax({
        url: '/BangGiaVatLieu/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            var bg = data.banggia;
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

$('#bodynoidung').on('click', 'tr td:not(:last-child)',
    function (e) {
        e.preventDefault();
        ShowDetail($(this).parent('tr').attr('data-id'));
    });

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