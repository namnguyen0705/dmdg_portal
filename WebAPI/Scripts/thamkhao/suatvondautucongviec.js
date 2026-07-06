$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    //hScroll(40);
    GetData(1, false);
});
var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
var pageIndexNext = 0;
var idCM;
var idCV;
var loaiCurrent = "";
var changeLoai = false;
InitData();
$('#btntimkiemdongia').on('click', function (e) {
    e.preventDefault();
    if (changeLoai) {
        $('#ddlPhamVi').val = "";
        InitData();
        changeLoai = false;
    }
    GetData(1);
});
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
$('#idfrmtimkiem').submit(function () {
    GetData(1);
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

function changePhamVi() {
    GetData(1);
}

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

function InitData() {
    $('#loadding').show();
    var idSuatVonDauTu = $('#idSuatVonDauTu').val();
    var loaiSuatVonDauTu = $('#idLoaiSuatVonDauTu').val();
    var tenLoaiCongTrinh = $('#txtTemSuatVonDauTu').val();
    $.ajax({
        url: '/ThamKhaoSuatVonDauTu/GetPhamVi?idSuatVonDauTu=' + idSuatVonDauTu + '&loaiSuatVonDauTu=' + loaiSuatVonDauTu,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            phamvis = data.PhamVis;
            ddlPhamVi = $('#ddlPhamVi');
            ddlPhamVi.empty();
            phamvis.forEach(item => {
                ddlPhamVi.append('<option value="' + item + '">' + item + '</option>');
            });

            GetData(1);
        }
    });
}


function GetData(pageIndex = 1, excel = false) {
    $('#loadding').show();
    var idSuatVonDauTu = $('#idSuatVonDauTu').val();
    var loaiSuatVonDauTu = $('#idLoaiSuatVonDauTu').val();
    var tenLoaiCongTrinh = $('#txtTemSuatVonDauTu').val();
    var pv = $('#ddlPhamVi').val() == null ? "" : $('#ddlPhamVi').val();
    $.ajax({
        url: '/ThamKhaoSuatVonDauTu/SearchSuatVonDauTu?pageIndex=' + pageIndex + '&idSuatVonDauTu=' + idSuatVonDauTu + '&loaiSuatVonDauTu=' + loaiSuatVonDauTu + '&tenLoaiCongTrinh=' + tenLoaiCongTrinh + '&phamvi=' + pv + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "danhsachcongviec.xlsx";
                link.href = data;
                link.click();
            } else {
                var temp = '<tr>';
                temp = temp + '<th class="col-mahieu-svdt">Mã hiệu</th>';
                //temp = temp + '<th class="col-loaicongtrinh">Loại công trình</th>';
                //temp = temp + '<th class="col-nhomcongtrinh">Nhóm công trình</th>';
                if (loaiSuatVonDauTu == 1) {
                    temp = temp + '<th>Công trình</th>';
                    temp = temp + '<th>Đơn vị</th>';
                    temp = temp + '<th>Suất vốn đầu tư</th>';
                    temp = temp + '<th>Chi phí xây dựng/Lắp đặt</th>';
                    temp = temp + '<th>Chi phí thiết bị</th>';
                } else {
                    temp = temp + '<th>Bộ phận kết cấu</th>';
                    temp = temp + '<th>Đơn vị</th>';
                    temp = temp + '<th>Giá bộ phận kết cấu</th>';
                }
                $('#tbheadersuatvon').empty();
                $('#tbheadersuatvon').append(temp);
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
                        var maHieu = "";
                        if (item.MaHieu != null)
                            maHieu = item.MaHieu;
                        var temp = '<tr>';
                        temp = temp + '<td class="col-mahieu-svdt">' + maHieu + '</td>';
                        //temp = temp + '<td class="col-loaicongtrinh">' + item.LoaiCongTrinh + '</td>';
                        //temp = temp + '<td class="col-nhomcongtrinh">' + item.NhomCongTrinh + '</td>';
                        if (loaiSuatVonDauTu == 1) {
                            temp = temp + '<td>' + item.CongTrinh + '</td>';
                        }
                        if (loaiSuatVonDauTu == 2) {
                            temp = temp + '<td>' + item.BoPhanKetCau + '</td>';
                        }
                        temp = temp + '<td>' + (item.DonVi == null ? "" : item.DonVi) + '</td>';
                        //temp = temp + '<td class="col-so-luong number">' + item.SuatVonDauTu + '</td>';
                        if (loaiSuatVonDauTu == 1) {
                            temp = temp + '<td class="col-so-luong number">' + item.SuatVonDauTu + '</td>';
                            temp = temp + '<td class="col-so-luong number">' + item.ChiPhiXayDung + '</td>';
                            temp = temp + '<td class="col-so-luong number">' + item.ChiPhiThietBi + '</td>';
                        }
                        else {
                            temp = temp + '<td class="col-so-luong number">' + item.GiaBoPhanKetCau + '</td>';
                        }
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
            console.log(error);
            $('#loadding').hide();
        }
    });
}

function changeLoaiSuatVonDauTu() {
    if (loaiCurrent != $('#idLoaiSuatVonDauTu').val()) {
        loaiCurrent = $('#idLoaiSuatVonDauTu').val();
        changeLoai = true;
    }
    else {
        changeLoai = false;
    }

}
