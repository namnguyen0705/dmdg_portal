$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
});

var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;

if (sessionStorage.getItem("DMCPTINH") != null) {
    $("#idTinh").val(sessionStorage.getItem("DMCPTINH").toString()).trigger('change');
    GetData(1);
    GetChuongMucCongViec(1);
}
else {
    GetData(1);
    GetChuongMucCongViec(1);
}

$("#idTinh").change(function () {
    sessionStorage.setItem("DMCPTINH", $('#idTinh').val());
    GetData(1);
    GetChuongMucCongViec(1);
});


//$('idChiPhi').ready(function (e) {
//    GetData(1);
//})
$('#btntimkiemdinhmuc').on('click', function (e) {
    e.preventDefault();
    GetData(1);
    GetChuongMucCongViec(1);
});
$('#excelcongviec').on('click',
    function (e) {
        e.preventDefault();        
        GetData(1, true);
    });

$('#idLoaiChiPhi').change(function () {
    GetChuongMucCongViec(1);
    GetData(1);
});

$('#idChiPhi').change(function () {
    loadLoaiChiPhiByChiPhi();
    
});

function PhanTrang(page) {
    GetData(page);
}

function loadLoaiChiPhiByChiPhi() {
    var query = window.location.search.substring(1);
    var dau = query.indexOf("&");
    var idDinhMuc = query.substring(10, dau);
    var idChiPhi = $('#idChiPhi').val();
    $.ajax({
        url: '/DinhMucChiPhi/ChangeChiPhi?idChiPhi=' + idChiPhi + "&idDinhMuc=" + idDinhMuc,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $("#idLoaiChiPhi").empty();
            data.data.forEach(item => {
                $('#idLoaiChiPhi').append("<option value='" + item.IdChiPhiCha + "'>" + item.TenChiPhiCha + "</option>")
            });
            $('#tenloaichiphi').html($("#idLoaiChiPhi option:selected").text());
            GetChuongMucCongViec(1);
            GetData(1);
        },
        error: function (error) {
            console.log(error);
            $('#loadding').hide();
        }
    });
}

function GetData(pageIndex = 1, excel = false) {
    $('#loadding').show();
    var query = window.location.search.substring(1);
    var dauten = query.lastIndexOf("=");
    var tenDinhMuc = query.substring(dauten + 1, query.length)
    var dau = query.indexOf("&");
    var idDinhMuc = query.substring(10, dau);
    var idChiPhi = $('#idChiPhi').val();
    var loai = $('#loai').val();
    var loaiChiPhi = $('#idLoaiChiPhi').val();
    if (idChiPhi == null) {
        return;
    }

    $.ajax({
        url: '/DinhMucChiphi/GetChuongMucByChiPhi?idChiPhi=' + idChiPhi + "&idDinhMuc=" + idDinhMuc + '&excel=' + excel,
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
                    $('#listChuongMuc').append('<li><a style="padding-left:' + (index * 10) + 'px;">' + item.Ma + ': ' + item.Ten + '</a><a data-html="true" href="javascript:void(0);" data-toggle="popover" data-trigger="focus" data-content=\'' + (item.MoTa == null ? '' : item.MoTa) + '\' class="chuong-info"><i class="glyphicon glyphicon-info-sign"></i></a></li>');
                });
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

    $.ajax({
        url: '/DinhMucChiPhi/SearchChiPhi?idChiPhi=' + idChiPhi + "&idDinhMuc=" + idDinhMuc + '&loai=' + loai + '&excel=' + excel + '&pageIndex=' + pageIndex + '&tenDinhMuc=' + tenDinhMuc + '&idLoaiChiPhi=' + loaiChiPhi,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            console.log(data)
            if (excel) {
                var link = document.createElement("a");
                if (loai == 1) {
                    link.download = "DinhMucChiPhiTraCuu.xlsx";
                } else {
                    link.download = "DinhMucChiPhiQuyHoach.xlsx";
                }
                link.href = data;
                link.click();
            } else {
                pageSize = data.pageSize;
                totalRow = data.TotalRow;
                if (data.totalRow == 0) {
                    $('#bodynoidung').empty();
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append(" 0 kết quả");
                    $('#bodynoidung').append("<tr><td colspan='100%'>Không có bản ghi nào được tìm thấy</td></tr>");
                } else {
                    $('#bodynoidung').empty();
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append($.number(data.TotalRow) + " kết quả");

                    $("#idLoaiChiPhi").empty();
                    data.LoaiChiPhi.forEach(item => {
                        $('#idLoaiChiPhi').append("<option value='" + item.IdChiPhiCha + "'>" + item.TenChiPhiCha + "</option>")
                    });
                    $('#tenloaichiphi').html($("#idLoaiChiPhi option:selected").text());
                    data.Items.forEach((item, index) => {
                        var temp = '<tr>';
                        if (item.Loai == 1) {
                            temp = temp +
                                '<td>' +
                                (item.TenLoaiCongTrinh == null ? '' : item.TenLoaiCongTrinh) +
                                '</td>';
                            temp = temp + '<td>' + (item.TenCapCongTrinh == null ? '' : item.TenCapCongTrinh) + '</td>';
                            temp = temp +
                                '<td  class="col-so-luong number">' +
                                (item.TenLoaiChiPhi == null ? '' : item.TenLoaiChiPhi) +
                                '</td>';
                            temp = temp + '<td class="col-so-luong">' + (item.TyLe == (null || 0 || "") ? '' : $.number(item.TyLe, 5, ',', '.')) + '</td>';
                            temp = temp + '<td class="col-so-luong">' + (item.GiaTri ==  (null || 0 || "") ? '' : $.number(item.GiaTri, 5, ',', '.')) + '</td>';
                        } else {
                            temp = temp +
                                '<td>' +
                                (item.TenLoaiChiPhi == null ? '' : item.TenLoaiChiPhi) +
                                '</td>';
                            temp = temp + '<td>' + (item.TenQuyMo == null ? '' : item.TenQuyMo) + '</td>';
                            temp = temp + '<td>' + (item.DonViTinh == null ? '' : (item.DonViTinh == '1' ? 'Triệu đồng' : 'Tỷ lệ %')) + '</td>';
                            temp = temp + '<td class="col-so-luong number">' + (item.DinhMucChiPhi == (null || 0 || "") ? '' : $.number(item.DinhMucChiPhi, 5, ',')) + '</td>';
                            temp = temp + '<td class="col-so-luong number">' + (item.GiaTri == (null || 0 || "") ? '' : $.number(item.GiaTri, 5, ',')) + '</td>';
                        }

                        temp = temp + '<td>' + ((item.HeSoDieuChinh == null || item.HeSoDieuChinh == 0 || item.HeSoDieuChinh == "") ? '' : item.HeSoDieuChinh )+ '</td>';
                        temp = temp + '</tr>';
                        $('#bodynoidung').append(temp);
                    });
                    //$('.number').number(true, 0, ',');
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


function GetChuongMucCongViec(excel = false) {
   
    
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