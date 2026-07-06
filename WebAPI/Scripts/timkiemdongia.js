var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;

if (sessionStorage.getItem("DGTINH") != null) {
    $("#idTinh").val(sessionStorage.getItem("DGTINH").toString()).trigger('change');
    GetData(1);
}
else {
    GetData(1);
}

$("#idTinh").change(function () {
    sessionStorage.setItem("DGTINH", $('#idTinh').val());
    GetData(1);
});


$('#btntimkiemdongia').on('click', function (e) {
    e.preventDefault();
    GetData(1);

});
$('#idfrmtimkiem').submit(function () {
    GetData(1);
});
$('#idfrmtimkiem').on('reset',
    function () {
        $("#idTinh").val('').trigger('change');
        $("#idDonVi").val('').trigger('change');
        $("#idNam").val('').trigger('change');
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
    var tenDonGia = $('#txtTenDonGia').val();
    var nam = $('#idNam').val();
    var idTinh = $('#idTinh').val();
    var idDonVi = $('#idDonVi').val();
    var hieuluc = $('#hieuluc').val();
    $.ajax({
        url: '/DonGia/TimKiemDonGia?pageIndex=' + pageIndex + '&soVanBan=' + soVanban + '&tenDonGia=' + tenDonGia
            + '&idTinh=' + idTinh + '&idDonVi=' + idDonVi + '&nam=' + nam + '&hieuluc=' + hieuluc,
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
                    var url = "/tc/tra-cuu-don-gia.html?idDonGia=" +
                        item.IDDonGia +
                        '&idTinh=' +
                        idTinh +
                        '&nam=' +
                        nam;
                    var temp = '<tr data-id="'+item.IDDonGia+'">';
                    temp = temp + '<td class="text-center">' + ((pageIndex - 1) * pageSize + index + 1) + '</td>';
                    temp = temp + '<td class="col-mahieu">' + (item.TenTinh == null ? "" : item.TenTinh) + '</td>';
                    temp = temp + '<td class="col-mahieu">' + (item.SoHieu == null ? "" : item.SoHieu) + '</td>';
                    temp = temp + '<td class="col-ngay">' + (item.NgayBanHanh == null ? "" : item.NgayBanHanh) + '</td>';
                    temp = temp + '<td class="col-ten-cv text-justify">' + item.Ten + '</td>';
                    temp = temp + '<td class="col-chuc-nang text-center">';
                    if (item.TongFile != null && item.TongFile > 0) {
                        //if (item.TapTin == "false") {
                        //    temp = temp +
                        //        '<a href="/dang-nhap.html" title="Danh sách tập tin"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>';
                        //} else {
                        //    if (data.IsDownload) {
                                temp = temp + '<a onclick="ShowTapTin(' + item.IDDonGia + ')"><i class="glyphicon glyphicon-paperclip" aria-hidden="true"></i></a>'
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
            console.log(error);
            $('#loadding').hide();
        }
    });
}
function ShowDetail(id) {
    $.ajax({
        url: '/DonGia/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            var lstHieuLuc = [{ id: 0, text: "Hết hiệu lực" },
            { id: 1, text: "Còn hiệu lực" },
            { id: 2, text: "Hết hiệu lực 1 phần" },]
            var dg = data.dongia;
            var thaythe = data.thaythe;
            var duocthaythe = data.duocthaythe;
            var tenhieuluc = lstHieuLuc.filter(x => x.id == dg.HieuLucNew).map(y => y.text)[0];
            var taptins = data.taptin;
            var auth = data.auth;
            var isdownload = data.isdownload;
            $('#myModalLabel').empty();
            $('#myModalLabel').append("Thông tin đơn giá");
            var temp = '<tr>';
            temp = temp + '<td>Tên đơn giá</td><td colspan="3">' + dg.Ten + '</td></tr><tr>';
            temp = temp + '<td>Số văn bản</td><td class="dulieu">' + dg.SoQuyetDinh + '</td><td class="col-width-140">Ngày ban hành</td><td>' + dg.NgayBanHanh + '</td></tr><tr>';
            temp = temp + '<td>Loại đơn giá</td><td class="dulieu">' + (dg.TenLoaiDonGia == null ? '' : dg.TenLoaiDonGia) + '</td><td class="col-width-140">Ngày hiệu lực</td><td>' + (dg.NgayHieuLuc == null ? '' : dg.NgayHieuLuc) + '</td></tr><tr>';
            temp = temp + '<td>Đơn vị ban hành</td><td class="dulieu">' + (dg.TemDonViBanHanh == null ? '' : dg.TemDonViBanHanh) + '</td><td class="col-width-140">Tỉnh/Thành phố</td><td>' + (dg.TenTinh == null ? '' : dg.TenTinh) + '</td></tr><tr>';
            temp = temp + '<td>Người ký</td><td class="dulieu">' + (dg.NguoiKy == null ? '' : dg.NguoiKy) + '</td>' + '<td class="col-width-140">Hiệu lực</td><td>' + (tenhieuluc == undefined ? "" : tenhieuluc) + '</td></tr > <tr>';
            //temp = temp + '<td>Thay thế, sửa đổi/bổ sung</td><td id="thaythedm" data-id-thaythe="' + dg.IDThayTheDonGia + '">' + (dg.IDThayTheDonGia == null || dg.IDThayTheDonGia == 0 ? '' : dg.ThayTheDonGia?.Ma) + '</td><td class="col-width-140">Được thay thế, sửa đổi/bổ sung</td><td>' + (dg.DuocThayTheDonGia.length == 0 ? '' : multipleData(dg.DuocThayTheDonGia)) + '</td></tr><tr>';
            temp = temp + '<td>Thay thế, sửa đổi/bổ sung</td><td>' + (thaythe.length == 0 ? '' : multipleDataThayThe(thaythe)) + '</td><td class="col-width-140">Được thay thế, sửa đổi/bổ sung</td><td>' + (duocthaythe.length == 0 ? '' : multipleDataDuocThayThe(duocthaythe)) + '</td></tr><tr>';
            temp = temp + '<td>Trích yếu</td><td class="dulieu" colspan="3">' + (dg.TrichYeu == null ? '' : dg.TrichYeu) + '</td></tr><tr>';
            temp = temp + '<td>Thuyết minh</td><td colspan="3"><div class="td-tm" colspan="3">' + (dg.MoTa == null ? '' : dg.MoTa) + '</div></td></tr><tr>';
            temp = temp + '<td>Tệp tin</td><td colspan="3">';
            temp = temp + '<ul class="ul-files">';
            taptins.forEach((f, index) => {
                temp = temp + '<li><i class="fa fa-circle" aria-hidden="true"></i><span class="control-label"><a> ' + f.TenTapTin + '</a></span>';
                //if (auth == 1) {// nếu đăng nhập
                    //if (isdownload) {
                        temp = temp + '<span class="control-button">';
                        temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>';
                        temp = temp + '</span><span class="control-button">';
                        if (checkName(f.TapTin) == 1) {
                            temp = temp + '<a href="' + f.TapTin + '" target="_blank" title="Xem tập tin dạnh ảnh chụp, scan trực tiếp"><i class="glyphicon glyphicon-eye-open"></i></a>';
                        } else {
                            temp = temp + '<a href="https://view.officeapps.live.com/op/view.aspx?src=' + location.hostname + f.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                        }
                        temp = temp + '</span>';
                    //}
                    //else {
                    //    temp = temp + '<span class="control-button">';
                    //    temp = temp + '<i class="glyphicon glyphicon-save"></i>';
                    //    temp = temp + '</span><span class="control-button">';
                    //    temp = temp + '<i class="glyphicon glyphicon-eye-open"></i>';
                    //    temp = temp + '</span>';
                    //}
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

//function multipleData(arr) {
//    var array = [];
//    for (var i = 0; i < arr.length; i++) {
//        array.push('<p class="margin-bottom-0 duocthaythedinhmuc" data-id-duocthaythe="' + arr[i].IDDonGia + '">' + arr[i].Ten + ';' + '</p>');
//    }
//    return array.join("");
//}

function multipleDataDuocThayThe(arr) {
    var array = [];
    for (var i = 0; i < arr.length; i++) {
        array.push('<p class="margin-bottom-0 duocthaythedinhmuc" data-id-duocthaythe="' + arr[i].IDDonGia + '">' + arr[i].Ten + ';' + '</p>');
    }
    return array.join("");
}

function multipleDataThayThe(arr) {
    var array = [];
    for (var i = 0; i < arr.length; i++) {
        array.push('<p class="margin-bottom-0 thaythedinhmuc" data-id-thaythe="' + arr[i].IDDonGia + '">' + arr[i].Ten + ';' + '</p>');
    }
    return array.join("");
}

function ShowTapTin(id) {
    $.ajax({
        url: '/DonGia/GetDetail?id=' + id,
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
                    temp = temp + '<a href="https://view.officeapps.live.com/op/view.aspx?src=' + location.hostname + f.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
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

$('#bodydetail').on('click', 'tr td#thaythedm', function (e) {
    e.preventDefault();
    var id = $(this).attr('data-id-thaythe');
    //ShowDetail($(this).parent('td#thaythedm').attr('data-id-thaythe'), $(this).parent('td#thaythedm').attr('data-loai-thaythe'));
    if ((id) || (id != 0)) {
        ShowDetail(id);
    } else {
        e.preventDefault();
    }
})

$('#bodydetail').on('click', 'tr td p.duocthaythedinhmuc', function (e) {
    e.preventDefault();
    var id = $(this).attr('data-id-duocthaythe');
    //ShowDetail($(this).parent('td#thaythedm').attr('data-id-thaythe'), $(this).parent('td#thaythedm').attr('data-loai-thaythe'));
    if ((id) || (id != 0)) {
        ShowDetail(id);
    } else {
        e.preventDefault();
    }
})

$('#bodydetail').on('click', 'tr td p.thaythedinhmuc', function (e) {
    e.preventDefault();
    var id = $(this).attr('data-id-thaythe');
    //ShowDetail($(this).parent('td#thaythedm').attr('data-id-thaythe'), $(this).parent('td#thaythedm').attr('data-loai-thaythe'));
    if ((id) || (id != 0)) {
        ShowDetail(id);
    } else {
        e.preventDefault();
    }
})