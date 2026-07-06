var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
var pageIndexNext = 0;
var idCM;
var idCV;
GetData(1);
$('#btntimkiemdongia').on('click', function (e) {
    e.preventDefault();
    GetData(1);

});

$('#idfrmtimkiem').submit(function () {
    GetData(1);
});

$('#idfrmtimkiem').on('reset',
    function () {
        $("#idLoaiHopDong").val('');
    });

$('#excelcongviec').on('click',
    function (e) {
        e.preventDefault();
        //GetData(1, true);
    });
$('#excelcongviechp').on('click',
    function (e) {
        e.preventDefault();
        GetChuongMucCongViec(idCM, idCV, true);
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


function GetData(pageIndex = 1, excel = false) {
    $('#loadding').show();
    var idCongTrinh = $('#idCongTrinh').val();
    var loaiHopDong = $('#idLoaiHopDong').val();
    var thoiGianThucHien = $('#txtThoiGian').val();
    var idLinhVucDauThau = $('#idLinhVucDauThau').val();
    var idTinhChatHopDong = $('#idTinhChatHopDong').val();
    var hinhthucluachonnhathau = $('#hinhthucluachonnhathau').val();
    var goiThau = $('#txtGoiThau').val();
    $.ajax({
        url: '/QuanLyHopDong/SearchHopDongChiTiet?pageIndex=' + pageIndex + '&idCongTrinh=' + idCongTrinh + '&idLinhVucDauThau=' + idLinhVucDauThau + '&idTinhChatHopDong=' + idTinhChatHopDong + '&loaiHopDong=' + loaiHopDong + '&hinhthucluachonnhathau=' + hinhthucluachonnhathau + '&thoiGianThucHien=' + thoiGianThucHien + '&goiThau=' + goiThau + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "danhsachcongviec.xlsx";
                link.href = data;
                link.click();
            } else {
                pageSize = data.pageSize;
                totalRow = data.TotalRow;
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
                        var temp = '<tr>';
                        temp = temp + '<td class="col-stt">' + ((pageIndex - 1) * pageSize + index + 1) + '</td>';
                        temp = temp + '<td>' + item.Ten + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.GiaGoiThau + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.GiaTrungThau + '</td>';
                        temp = temp + '<td>' + item.HinhThucLuaChonNhaThau + '</td>';
                        temp = temp + '<td>' + (item.TenLinhVuc != null ? item.TenLinhVuc:"") + '</td>';
                        temp = temp + '<td>' + (item.LoaiHopDong == null ? "" : item.LoaiHopDong) + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.GiaHopDong + '</td>';
                        temp = temp + '<td>' + (item.TenTinhChat != null ? item.TenTinhChat : "") + '</td>';
                        temp = temp + '<td>' + (item.SoKyHieuHopDong != null ? item.SoKyHieuHopDong : "") + '</td>';
                        temp = temp + '<td>' + (item.NgayKy != null ? item.NgayKy : "") + '</td>';
                        temp = temp + '<td>' + (item.ThoiGianThucHien != null ? item.ThoiGianThucHien : "") + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.GiaTriQuyetToan + '</td>';
                        temp = temp + '<td>' + (item.GhiChu != null ? item.GhiChu : "") + '</td>';
                        temp = temp + '</tr>';
                        $('#bodynoidung').append(temp);
                    });
                    //                    console.log(data);
                    $('.number').number(true, 0, ',', '.');
                    buildphanTrang(pageIndex, data);
                }
            }
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}
