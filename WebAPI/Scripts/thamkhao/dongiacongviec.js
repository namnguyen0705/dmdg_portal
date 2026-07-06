$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    //hScroll(40);
});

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

$('#excelcongviec').on('click',
    function (e) {
        e.preventDefault();
        GetData(1, true);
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
    var idDonGia = $('#idDonGia').val();
    var maCongViec = $('#txtMaHieu').val();
    var tenCongViec = $('#txtTenCongViec').val();
    $.ajax({
        url: '/ThamKhaoDonGia/SearchDonGiaCongViec?pageIndex=' + pageIndex + '&maCongViec=' + maCongViec + '&tenCongViec=' + tenCongViec + '&idDonGia=' + idDonGia + '&excel=' + excel,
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
                        var temp = '<tr onclick="showCongViec(' + item.IDChuongMuc + ',' + item.Id + ',\'' + item.Ten + '\',' + item.VatLieu + ',' + item.NhanCong + ',' + item.MayThiCong + ',' + item.DonGia + ',' + ((pageIndex - 1) * pageSize + index + 1) + ')">';
                        temp = temp + '<td>' + item.Ma + '</td>';
                        temp = temp + '<td class="col-ten-cv text-justify">' + item.Ten + '</td>';
                        temp = temp + '<td class="col-donvi">' + (item.DonVi == null ? "" : item.DonVi) + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.VatLieu + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.NhanCong + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.MayThiCong + '</td>';
                        temp = temp + '<td class="col-so-luong number">' + item.DonGia + '</td>';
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

$('#idNam').change(function () {
    var nam = $('#idNam').val();
    if (nam != "") {
        GetThang();
    } else {
        $('#idQuyThang').empty();
        $('#idQuyThang').append('<option value="">Tất cả</option>');
    }
    GetDinhMuc();
});

$('#idTinh').change(function () {
    GetDonGia();
});

$('#idQuyThang').change(function () {
    GetDonGia();
});

$('#idNhomDinhMuc').change(function () {
    GetDonGia();
});

function GetThang() {
    $('#idQuyThang').empty();
    $('#idQuyThang').append('<option value="">Tất cả</option>');
    $('#idQuyThang').append('<option value="21">Quý I</option>');
    $('#idQuyThang').append('<option value="22">Quý II</option>');
    $('#idQuyThang').append('<option value="23">Quý III</option>');
    $('#idQuyThang').append('<option value="24">Quý IV</option>');
    for (var i = 0; i < 12; i++) {
        $('#idQuyThang').append('<option value="' + (i + 1) + '">Tháng ' + (i + 1) + '</option>');
    }
}

function GetDonGia() {
    $('#loadding').show();
    var idLoaiDonGia = $('#idLoaiDonGia').val();
    console.log(idLoaiDonGia);
    var nam = $('#idNam').val();
    var idQuyThang = $('#idQuyThang').val();
    var idTinh = $('#idTinh').val();
    $.ajax({
        url: '/ThamKhaoDonGia/TimKiemDonGia?idLoaiDonGia=' + idLoaiDonGia + '&idTinh=' + idTinh + '&nam=' + nam + '&idQuyThang=' + idQuyThang + '&pageIndex=1000000',
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $('#idDonGia').empty();
            $('#idDonGia').append('<option value="">Chọn đơn giá</option>');
            data.Items.forEach(item => {
                $('#idDonGia').append('<option value="' + item.IDDonGia + '">' + item.Ten + '</option>');
            })
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

function showCongViec(idChuongMuc, idCongViec, tenCongViec, vl, nc, mtc, dg, page) {
    $('#mySmallModalLabel').empty();
    $('#mySmallModalLabel').append(tenCongViec);
    GetChuongMucCongViec(idChuongMuc, idCongViec, false, vl, nc, mtc, dg);
    pageIndexNext = page;
    $('#next-previous').empty();
    if (pageIndexNext > 1) {
        $('#next-previous').append(
            `<a href="javascript:void(0);" onclick=NextPrevious(-1)>
                <img src="../../assets/img/left-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="top"
                    title="Quay về bản ghi trước"/>
            </a>`);
    }
    if (pageIndexNext < totalRow) {
        $('#next-previous').append(
            `<a href="javascript:void(0);" onclick=NextPrevious(1)>
                <img src="../../assets/img/right-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="right"
                    title="Xem bản ghi tiếp theo" style="margin-left: 15px"/>
            </a>`);
    }
    $('#modalCongViec').modal('show');
}

function GetChuongMucCongViec(idChuongMuc, idCongViec, excel = false, vl, nc, mtc, dg) {
    idCM = idChuongMuc;
    idCV = idCongViec;
    $.ajax({
        url: '/ThamKhaoDonGia/GetChuongMucDonGia?idChuongMuc=' + idChuongMuc + '&idCongViec=' + idCongViec + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "congviecdinhmuc.xlsx";
                link.href = data;
                link.click();
            } else {
                $('#listChuongMuc').empty();
                $('#bodyhaophi').empty();
                var listChuongMucs = data.ChuongMucs.reverse();
                listChuongMucs.forEach((item, index) => {
                    $('#listChuongMuc').append('<li><a style="padding-left:' + (index * 10) + 'px;">' + item.Ma + ': ' + item.Ten + '</a><a data-html="true" href="javascript:void(0);" title="' + item.Ten + '" data-toggle="popover" data-trigger="focus" data-content=\'' + (item.MoTa == null ? '' : item.MoTa) + '\' class="chuong-info" ><i class="glyphicon glyphicon-info-sign"></i></a></li>');
                });
                var temp = '<tr>';
                temp = temp + '<td class="col-so-luong number">' + vl + '</td>';
                temp = temp + '<td class="col-so-luong number">' + nc + '</td>';
                temp = temp + '<td class="col-so-luong number">' + mtc + '</td>';
                temp = temp + '<td class="col-so-luong number">' + dg + '</td>';
                temp = temp + '</tr>';
                $('#bodyhaophi').append(temp);
                $('.number').number(true, 0, ',', '.');
                $('[data-toggle="popover"]').popover({
                    container: 'body',
                    trigger: "focus"
                });
            }

            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

function NextPrevious(next) {
    $('#loadding').show();
    var idDonGia = $('#idDonGia').val();
    var maCongViec = $('#txtMaHieu').val();
    var tenCongViec = $('#txtTenCongViec').val();
    pageIndexNext = pageIndexNext + next;
    $.ajax({
        url: '/ThamKhaoDonGia/SearchDonGiaCongViec?pageIndex=' + pageIndexNext + '&maCongViec=' + maCongViec + '&tenCongViec=' + tenCongViec + '&idDonGia=' + idDonGia + '&isNext=true',
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $('#mySmallModalLabel').empty();
            $('#mySmallModalLabel').append(data.Items[0].Ten);
            GetChuongMucCongViec(data.Items[0].IDChuongMuc, data.Items[0].Id, false, data.Items[0].VatLieu, data.Items[0].NhanCong, data.Items[0].MayThiCong, data.Items[0].DonGia);
            $('#next-previous').empty();
            if (pageIndexNext > 1) {
                $('#next-previous').append(
                    `<a href="javascript:void(0);" onclick=NextPrevious(-1)>
                        <img src="../../assets/img/left-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="top"
                            title="Quay về bản ghi trước"/>
                    </a>`
                );
            }
            if (pageIndexNext < totalRow) {
                $('#next-previous').append(
                    `<a href="javascript:void(0);" onclick=NextPrevious(1)>
                        <img src="../../assets/img/right-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="right"
                            title="Xem bản ghi tiếp theo" style="margin-left: 15px"/>
                    </a>`
                );
            }
            $('#loadding').hide();
        }
        ,
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

