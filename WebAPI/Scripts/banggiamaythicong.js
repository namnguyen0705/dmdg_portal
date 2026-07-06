$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    hScroll(40); // You can pass (optionally) scrolling amount
});

var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
GetData(1);
$('#btntkbanggiamtc').on('click', function (e) {
    e.preventDefault();
    GetData(1);
});



$('#idfrmtimkiem').submit(function () {
    GetData(1);
});

$('#excelmaythicong').on('click',
    function (e) {
        e.preventDefault();
        GetData(1, true);
    });

function PhanTrang(pageIndex) {
    GetData(pageIndex);
}

function GetData(pageIndex = 1, excel = false) {
    $('#loadding').show();
    var idBangGia = $('#idBangGia').val();
    var tenMayThiCong = $('#txtTenMayThiCong').val();
    var idLoaiBangGia = $('#idLoaiBangGia').val();
    var nam = $('#idNam').val();
    var idQuyThang = $('#idQuyThang').val();
    var idTinh = $('#idTinh').val();
    var tenTinh = $('#tenTinh').val();

    $.ajax({
        url: '/BangGiaMayThiCong/SearchBangGiaMayThiCong?pageIndex=' + pageIndex + '&tenMayThiCong=' + tenMayThiCong + '&idBangGia=' + idBangGia
            + '&idTinh=' + idTinh + '&idQuyThang=' + idQuyThang + '&nam=' + nam + '&idLoaiBangGia=' + idLoaiBangGia + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "banggiamaythicong.xlsx";
                link.href = data;
                link.click();
            } else {
                pageSize = data.pageSize;
                if (data.TotalRow == 0) {
                    $('#idTotalRow').append(" 0 kết quả");
                    $('#bodynoidung').empty();
                    $('#bodynoidung').empty();
                    $('#bodynoidung').append("<tr><td colspan='100%'>Không có bản ghi nào được tìm thấy</td></tr>");
                } else {
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append($.number(data.TotalRow) + " kết quả");
                    $('#bodynoidung').empty();
                    data.Items.forEach(item => {
                        var temp = '<tr>';
                        temp = temp + '<td style="width: 200px">' + (item.Huyen == null ? tenTinh : item.Huyen) + '</td>';
                        temp = temp + '<td style="width: 60px"></td>';
                        temp = temp + '<td class="col-tenthietbi-new">' + item.Ten + '</td>';
                        temp = temp + '<td >' + (item.KhauHao == null ? "" : DotToComma(item.KhauHao)) + '</td>';
                        temp = temp + '<td >' + (item.SuaChua == null ? "" : DotToComma(item.SuaChua)) + '</td>';
                        temp = temp + '<td >' + (item.ChiPhiKhac == null ? "" : DotToComma(item.ChiPhiKhac)) + '</td>';
                        temp = temp + '<td >' + (item.DinhMucTieuHaoNhienLieuNangLuong == null ? "" : item.DinhMucTieuHaoNhienLieuNangLuong) + '</td>';
                        temp = temp + '<td >' + (item.NhanCongDieuKhienMay == null ? "" : item.NhanCongDieuKhienMay) + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + (item.NguyenGia == null ? "" : item.NguyenGia) + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + (item.ChiPhiNhienLieuNangLuong == null ? "" : item.ChiPhiNhienLieuNangLuong) + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + (item.ChiPhiTienLuong == null ? "" : item.ChiPhiTienLuong) + '</td>';
                        //temp = temp + '<td class="col-donvi">' + item.DonViTinh + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + (item.Gia == null? "" : item.Gia) + '</td>'; 
                        //temp = temp + '<td class="col-so-luong number">' + item.GiaVat + '</td>';
                        temp = temp + '</tr>';
                        $('#bodynoidung').append(temp);
                    });
                    $('.number').number(true, 0, ',', '.');
                    buildphanTrang(pageIndex, data);
                }
            }
            $('#loadding').hide();
        },
        error: function (error) {
            $('#loadding').hide();
        }
    });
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

function DotToComma(num) {
    return num.toString().replace(/\./g, ',');
}