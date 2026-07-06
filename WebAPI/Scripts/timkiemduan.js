$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    hScroll(40); // You can pass (optionally) scrolling amount
});
var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
GetData(1);
$('#btntimkiemduan').on('click', function (e) {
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
    });
function PhanTrang(pageIndex) {
    GetData(pageIndex);
}
function hScroll(amount) {
    amount = amount || 120;
    $('#box').bind("DOMMouseScroll mousewheel", function (event) {
        var oEvent = event.originalEvent,
            direction = oEvent.detail ? oEvent.detail * -amount : oEvent.wheelDelta,
            position = $('#box').scrollLeft();
        position += direction > 0 ? -amount : amount;
        $('#box').scrollLeft(position);
        event.preventDefault();
    })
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
    var tenDuAn = $('#txtTenDuan').val();
    var chuDauTu = $('#txtChuDauTu').val();
    $.ajax({
        url: '/ThamKhaoDuAnCongTrinh/TimKiem?pageIndex=' + pageIndex + '&tenduan=' + tenDuAn + '&chudautu=' + chuDauTu,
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
                console.log(data)
                data.Items.forEach((item, index) => {
                    var temp = '<tr data-id="' + item.IdDuAn + '">';
                    temp = temp + '<td class="text-center ">' + ((pageIndex - 1) * pageSize + index + 1) + '</td>';
                    temp = temp + '<td>' + item.TenDuAn + '</td>';
                    temp = temp + '<td class="tencongtrinh">' + (item.TenCongTrinh == null? "" : item.TenCongTrinh) + '</td>';
                    temp = temp + '<td>' + item.ChuDauTu + '</td>';
                    temp = temp + '<td>' + (item.DiaDiem == null? "" : item.DiaDiem) + '</td>';
                    temp = temp + '<td><span class="col-so-luong number">' + item.TMDT + '</span> đồng</td>';
                    temp = temp + '<td><span class="col-so-luong number">' + item.SuatDauTuGiaTri + '</span> ' + (item.SuatDauTuDonVi == null ? "" : item.SuatDauTuDonVi) + '</td>';
                    temp = temp + '<td class="col-chuc-nang text-center">';
                    if (item.TapTin != null && item.TapTin != "") {
                        //if (item.TapTin == "false") {
                        //    temp = temp +
                        //        '<a href="/dang-nhap.html" title="Tải tệp tin"><i class="glyphicon glyphicon-save"></i></a>' +
                        //        '<a href="/dang-nhap.html" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                        //} else {
                        //    if (data.IsDownload) {
                                if (checkName(item.TapTin) == 1) {
                                    temp = temp +
                                        '<a href="' + item.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>' +
                                        '<a href="' + item.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                                } else {
                                    temp = temp +
                                        '<a href="' + item.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>' +
                                        '<a href="https://docs.google.com/gview?url=' + location.hostname + item.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                                }
                    //        }
                    //        else {
                    //            if (data.IsDownload) {
                    //                if (checkName(item.TapTin) == 1) {
                    //                    temp = temp +
                    //                        '<a href="' + item.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>' +
                    //                        '<a href="' + item.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                    //                } else {
                    //                    temp = temp +
                    //                        '<a href="' + item.TapTin + '" target="_blank" title="Tải tệp tin" download><i class="glyphicon glyphicon-save"></i></a>' +
                    //                        '<a href="https://docs.google.com/gview?url=' + location.hostname + item.TapTin + '" target="_blank" title="Xem tệp tin"><i class="glyphicon glyphicon-eye-open"></i></a>';
                    //                }
                    //            }
                    //            else {
                    //                temp = temp + '<i class="glyphicon glyphicon-save"></i>' +
                    //                    '<i class="glyphicon glyphicon-eye-open"></i>';
                    //            }
                    //        }
                    //    }
                    //} else {
                    //    temp = temp + '<i class="glyphicon glyphicon-save"></i>' +
                    //        '<i class="glyphicon glyphicon-eye-open"></i>';
                    //}
                    temp = temp + '</td>';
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



function ShowDetail(id) {
    $.ajax({
        url: '/ThamKhaoDuAnCongTrinh/GetDetail?id=' + id,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $('#mLabelDuAn').empty();
            $('#mLabelDuAn').append("Thông tin dự án/công trình");
            console.log(data);
            //thông tin chung
            var gdda = data.GiaiDoanDuAn !== null ? data.GiaiDoanDuAn.Ten : "";
            var lct = data.LoaiCongTrinh !== null ? data.LoaiCongTrinh.Ten : "";
            var cct = data.CapCongTrinh !== null ? data.CapCongTrinh.Ten : "";
            var nct = data.NhomCongTrinh !== null ? data.NhomCongTrinh.Ten : "";
            var temp = '<table class="table table-bordered table-striped table-hover"><tbody id="bodydetail">'
            temp = temp + '<tr><td class="lbtext">Tên dự án</td><td colspan="3">' + data.TenDuAn + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Tên công trình</td><td colspan="3">' + (data.TenCongTrinh == null? "": data.TenCongTrinh) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Giai đoạn dự án</td><td colspan="3">' + gdda  + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Thời điểm xây dựng</td><td>' + (data.ThoiDiemXayDung == null ? "" : data.ThoiDiemXayDung) + '</td><td class="lbtext">Thời gian đưa vào sử dụng </td><td>' + (data.DuaVaoSuDungThang == null || data.DuaVaoSuDungThang == 0 ? "" : "Tháng " + data.DuaVaoSuDungThang) + ' ' + (data.DuaVaoSuDungNam == null || data.DuaVaoSuDungNam == 0 ? "" : "Năm " + data.DuaVaoSuDungNam) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Địa điểm xây dựng</td><td colspan="3">' + (data.DiaDiem == null ? "" : data.DiaDiem) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Chủ đầu tư</td><td colspan="3">' + (data.ChuDauTu == null? "" : data.ChuDauTu) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Hình thức đầu tư</td><td>' + (data.HinhThucDauTu == null ? "" : data.HinhThucDauTu) + '</td><td class="lbtext">Nguồn vốn</td><td>' + (data.NguonVon == null ? "" : data.NguonVon) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Loại công trình</td><td>' + lct + '</td><td class="lbtext">Cấp công trình</td><td>' + cct + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Nhóm công trình</td><td colspan="3">' + nct + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Quy mô, công suất thiết kế</td><td colspan="3"><span class="number">' + data.QuyMoCongSuatThietKeGiaTri + '</span> ' + (data.QuyMoCongSuatThietKeDonVi == null ? "" : data.QuyMoCongSuatThietKeDonVi)  + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Quy chuẩn áp dụng</td><td colspan="3">' + (data.QuyChuanApDung == null? "" : data.QuyChuanApDung) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Tiêu chuẩn áp dụng</td><td colspan="3">' + (data.TieuChuanApDung == null ? "" : data.TieuChuanApDung) + '</td></tr>';
            temp = temp + '<tr><td class="lbtext">Tổng mức đầu tư/dự toán</td><td colspan="3"><span class="number">' + data.TMDT + '</span> đồng</td></tr>';
            temp = temp + '<tr><td class="lbtext">Suất đầu tư</td><td colspan="3" ><span class="number">' + data.SuatDauTuGiaTri + '</span> ' + (data.SuatDauTuDonVi == null ? "" : data.SuatDauTuDonVi) + '</td></tr>';
            temp = temp + '</tbody></table>';
            $('#tab1').empty();
            $('#tab1').append(temp);

            //các chi phí
            var temp1 = '';
            var temp2 = '';
            var temp3 = '';
            var temp4 = '';
            var temp5 = '';
            var temp6 = '';
            var temp7 = '';
            var totalCP1 = 0;
            var totalCP2 = 0;
            var totalCP3 = 0;
            var totalCP4 = 0;
            var totalCP5 = 0;
            var totalCP6 = 0;
            var totalCP7 = 0;
            data.DuAnCongTrinhChiPhis.forEach(cp => {
                var tempCP = '<tr><td>' + cp.NoiDung + '</td><td class="kieu-so">' + cp.GiaTriTruocThue + '</td><td class="kieu-so">' + cp.ThueGTGT + '</td><td class="kieu-so">' + cp.GiaTriSauThue + '</td></tr>';
                switch (cp.LoaiChiPhi) {
                    case 1:
                        {
                            temp1 = temp1 + tempCP;
                            totalCP1 = totalCP1 + cp.GiaTriSauThue;
                            break;
                        }
                    case 2:
                        {
                            temp2 = temp2 + tempCP;
                            totalCP2 = totalCP2 + cp.GiaTriSauThue;
                            break;
                        }
                    case 3:
                        {
                            temp3 = temp3 + tempCP;
                            totalCP3 = totalCP3 + cp.GiaTriSauThue;
                            break;
                        }
                    case 4:
                        {
                            temp4 = temp4 + tempCP;
                            totalCP4 = totalCP4 + cp.GiaTriSauThue;
                            break;
                        }
                    case 5:
                        {
                            temp5 = temp5 + tempCP;
                            totalCP5 = totalCP5 + cp.GiaTriSauThue;
                            break;
                        }
                    case 6:
                        {
                            temp6 = temp6 + tempCP;
                            totalCP6 = totalCP6 + cp.GiaTriSauThue;
                            break;
                        }
                    case 7:
                        {
                            temp7 = temp7 + tempCP;
                            totalCP7 = totalCP7 + cp.GiaTriSauThue;
                            break;
                        }
                }
            });
            $('#tbCP1').empty();
            $('#tbCP1').append(temp1);
            $('#totalCP1').empty();
            $('#totalCP1').append(totalCP1);

            $('#tbCP2').empty();
            $('#tbCP2').append(temp2);
            $('#totalCP2').empty();
            $('#totalCP2').append(totalCP2);

            $('#tbCP3').empty();
            $('#tbCP3').append(temp3);
            $('#totalCP3').empty();
            $('#totalCP3').append(totalCP3);

            $('#tbCP4').empty();
            $('#tbCP4').append(temp4);
            $('#totalCP4').empty();
            $('#totalCP4').append(totalCP4);

            $('#tbCP5').empty();
            $('#tbCP5').append(temp5);
            $('#totalCP5').empty();
            $('#totalCP5').append(totalCP5);

            $('#tbCP6').empty();
            $('#tbCP6').append(temp6);
            $('#totalCP6').empty();
            $('#totalCP6').append(totalCP6);

            $('#tbCP7').empty();
            $('#tbCP7').append(temp7);
            $('#totalCP7').empty();
            $('#totalCP7').append(totalCP7);

            $('#modalDuAnCongTrinh').modal('show');
            $('.kieu-so').number(true, 0, ',', '.');
            $('.number').number(true, 0, ',', '.');
            $('#loadding').hide();
        }
        ,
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

function checkName(e) {
    var name = e.toString().toLowerCase();
    var num = 0;
    var lstDuoiFile = ["pdf", "jpg", "jpeg", "png", "gif"];
    for (var item of lstDuoiFile) {
        if (name.indexOf(item) > -1) {
            num = 1;
            return num;
        }
    }
}