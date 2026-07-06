$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();   
});
var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;
var pageIndexNext = 0;
var idCM;
var idCV;
GetData(1);
$('#btntimkiemdinhmuc').on('click', function(e) {
    e.preventDefault();
    GetData(1);

});

$('#idfrmtimkiem').submit(function() {
    GetData(1);
});

$('#excelcongviec').on('click',
    function(e) {
        e.preventDefault();
        GetData(1, true);
    });
//$('#excelcongviec').click(() => {
//    location = '/SearchDinhMuc/ExportToXlsx'
//})
$('#excelcongviechp').on('click',
    function(e) {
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
            $('#idListTrang').append('<option value="' + (i + 1) + '"' + (pageIndex == (i + 1) ?"selected":"") + '>' + (i+1) + '</option>');   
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
    var idDinhMuc = $('#idDinhMuc').val();
    var maCongViec = $('#txtMaHieu').val();
    var tenCongViec = $('#txtTenCongViec').val();
    $.ajax({
        url: '/SearchDinhMuc/SearchDinhMuc?pageIndex=' + pageIndex + '&maCongViec=' + maCongViec + '&tenCongViec=' + tenCongViec + '&idDinhMuc=' + idDinhMuc + '&excel=' + excel,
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
                        var temp = '<tr onclick="showCongViec(' + item.IDChuongMucDinhMuc + ',' + item.IDCongViecDinhMuc + ',\'' + item.Ten + '\',' + ((pageIndex - 1) * pageSize + index + 1) + ')">';
                        temp = temp + '<td>' + item.Ma + '</td>';
                        //<a href="javascript:void(0);" onclick="showCongViec(' + item.IDChuongMucDinhMuc + ',' + item.IDCongViecDinhMuc + ',\'' + item.Ten + '\',' + ((pageIndex - 1) * pageSize + index + 1) + ')">
                        temp = temp + '<td class="col-ten-cv text-justify">' + item.Ten + '</td>';
                        temp = temp + '<td class="col-donvi">' + item.DonViTinh + '</td>';
                        temp = temp + '</tr>';
                        $('#bodynoidung').append(temp);
                    });
                }
                buildphanTrang(pageIndex, data);
            }
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}


function GetDinhMuc() {
    $('#loadding').show();
    var idNhomDinhMuc = $('#idNhomDinhMuc').val();
    var nam = $('#idNam').val();
    var idQuyThang = $('#idQuyThang').val();
    var idTinh = $('#idTinh').val();
    $.ajax({
        url: '/SearchDinhMuc/GetDinhMuc?idNhomDinhMuc=' + idNhomDinhMuc + '&idTinh=' + idTinh + '&nam=' + nam + '&idQuyThang=' + idQuyThang,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $('#idDinhMuc').empty();
            $('#idDinhMuc').append('<option value="">Chọn định mức</option>');
            data.forEach(item => {
                $('#idDinhMuc').append('<option value="' + item.IDDinhMuc + '">' + item.Ten + '</option>');
            })
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

function showCongViec(idChuongMuc, idCongViec, tenCongViec, page) {
    $('#mySmallModalLabel').empty();
    $('#mySmallModalLabel').append(tenCongViec);
    GetChuongMucCongViec(idChuongMuc, idCongViec);
    $('#next-previous').empty();
    pageIndexNext = page;//<i class="fa fa-arrow-circle-left fa-2x" aria-hidden="true"></i>
    if (pageIndexNext > 1) {
        $('#next-previous').append(
            `<a href="javascript:void(0);" onclick=NextPrevious(-1)>
                <img src="../assets/img/left-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="top"
                    title="Quay về bản ghi trước"/>
            </a>`
        );
    }
    if (pageIndexNext < totalRow) {
        $('#next-previous').append(
            `<a href="javascript:void(0);" onclick=NextPrevious(1)>
                <img src="../assets/img/right-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="right"
                    title="Xem bản ghi tiếp theo" style="margin-left: 15px"/>
            </a>`);
    }
    $('#modalCongViec').modal('show');
}

function NextPrevious(next) {
    $('#loadding').show();
    var idDinhMuc = $('#idDinhMuc').val();
    var maCongViec = $('#txtMaHieu').val();
    var tenCongViec = $('#txtTenCongViec').val();
    pageIndexNext = pageIndexNext + next;
    $.ajax({
        url: '/SearchDinhMuc/SearchDinhMuc?pageIndex=' + pageIndexNext + '&maCongViec=' + maCongViec + '&tenCongViec=' + tenCongViec + '&idDinhMuc=' + idDinhMuc + '&isNext=true',
        tupe: "GET",
        dataType: "json",
        success: function(data) {
            $('#mySmallModalLabel').empty();
            $('#mySmallModalLabel').append(data.Items[0].Ten);
            GetChuongMucCongViec(data.Items[0].IDChuongMucDinhMuc, data.Items[0].IDCongViecDinhMuc);
            $('#next-previous').empty();
            if (pageIndexNext > 1) {
                $('#next-previous').append(
                    `<a href="javascript:void(0);" onclick=NextPrevious(-1)>
                        <img src="../assets/img/left-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="top"
                            title="Quay về bản ghi trước"/>
                    </a>`);
            }
            if (pageIndexNext < totalRow) {
                $('#next-previous').append(
                    `<a href="javascript:void(0);" onclick=NextPrevious(1)>
                        <img src="../assets/img/right-blue-arrow.jfif" width="10%" class=mui-ten data-toggle="tooltip" data-placement="right"
                            title="Xem bản ghi tiếp theo" style="margin-left: 15px"/>
                    </a>`);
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

function GetChuongMucCongViec(idChuongMuc, idCongViec, excel = false) {
    idCM = idChuongMuc;
    idCV = idCongViec;
    $.ajax({
        url: '/SearchDinhMuc/GetChuongMucByCongViec?idChuongMuc=' + idChuongMuc + '&idCongViec=' + idCongViec + '&excel=' + excel,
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
                    var myDefaultWhiteList = $.fn.popover.Constructor.DEFAULTS.whiteList;
                    myDefaultWhiteList.table = [];
                    myDefaultWhiteList.tbody = [];
                    myDefaultWhiteList.tr = [];
                    myDefaultWhiteList.td = [];
                    myDefaultWhiteList.table = ['style'];
                    myDefaultWhiteList.table = ['border'];
                    $(function () {
                        $('[data-toggle="popover"]').popover({
                            whiteList: myDefaultWhiteList
                        });
                    });
                    $('#listChuongMuc').append('<li><a style="padding-left:' + (index * 10) + 'px;">' + item.Ma + ': ' + item.Ten + '</a><a data-html="true" href="javascript:void(0);" title="' + item.Ten + '" data-toggle="popover" data-trigger="focus" data-content=\'' + (item.MoTa == null ? '' : item.MoTa) + '\' class="chuong-info"><i class="glyphicon glyphicon-info-sign"></i></a></li>');
                });
                data.HaoPhis.forEach(item => {
                    var temp = '<tr>';
                    if (item.Nhom === true) {
                        temp = '<tr class="group">';
                        temp = temp + '<td class="col-mahieu">' + item.MaHieu + '</td>';
                    } else {
                        temp = temp + '<td class="col-mahieu"></td>';
                    }
                    
                    temp = temp + '<td>' + item.TenHaoPhi + '</td>';
                    temp = temp + '<td class="col-donvi">' + item.DonViTinh + '</td>';
                    temp = temp + '<td class="col-so-luong">' + item.KhoiLuong + '</td>';
                    temp = temp + '</tr>';
                    $('#bodyhaophi').append(temp);
                });
                $('[data-toggle="popover"]').popover({
                    container: 'body',
                    trigger: "focus"
                });
//                $('.number').number(true, 2);
            }
            
            $('#loadding').hide();
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}