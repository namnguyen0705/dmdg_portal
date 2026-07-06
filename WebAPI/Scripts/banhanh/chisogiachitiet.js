$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    //hScroll(40);
});

var pageIndex = 1;
var pageSize = 15;
var totalRow = 0;
var pageIndexNext = 0;
GetData(1);
$('#btntimkiemdongia').on('click', function (e) {
    e.preventDefault();;
    GetData(1);

});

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

function PhanTrang(pageIndex) {
    GetData(pageIndex);
}
function changeLoaiChiSoGia() {
    GetData(1);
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
    var chiSoGia = $('#chiSoGia').val();
    var loaiChiSoGia = $('#loaiChiSoGia').val();
    var loaiCongTrinh = $('#loaiCongTrinh').val();
    var thangquy = $('#thangquy').val();
    var isQ4 = thangquy == "Quý IV" ? true : false;
    var namGocTitle = $('#namGoc').val();
    var khuvuc = $('#khuvuc').val();
    var namcongbo = parseInt($('#namcongbo').val());
    $('#tbheader').empty();
    $.ajax({
        url: '/ChiSoGia/SearchChiSoGiaChiTiet?pageIndex=' + pageIndex
            + '&loaiChiSoGia=' + loaiChiSoGia
            + '&chiSoGia=' + chiSoGia
            + '&loaiCongTrinh=' + loaiCongTrinh
            + '&khuvuc=' + khuvuc
            + '&namcongbo=' + namcongbo
            + '&thangquy=' + thangquy
            + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "chisogiachitiet.xlsx";
                link.href = data;
                link.click();
            } else {
                pageSize = data.pageSize;
                totalRow = data.TotalRow;
                if (loaiChiSoGia == 6) {
                    var headTemp = '<tr>';
                    headTemp += '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
                    headTemp += '<th rowspan="2" class="col-ten-cv">Loại công trình</th>';
                    headTemp += '<th rowspan="2" class="col-ten-cv" >Công trình</th>';
                    headTemp += '<th colspan = "3" class="stc0">' + thangquy + '</th>';
                    headTemp += '</tr>';
                    headTemp += '<tr>';
                    headTemp += '<th>Năm gốc ' + namGocTitle + '</th><th>Cùng kỳ năm trước</th><th>So với quý trước</th>';
                    headTemp += '</tr>';
                    $('#tbheader').append(headTemp);
                }
                if (data.TotalRow == 0) {
                    $('#bodynoidung').empty();
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append(" 0 kết quả");
                    $('#bodynoidung').append("<tr><td colspan='100%'>Không có bản ghi nào được tìm thấy</td></tr>");
                } else {
                    $('#tbheader').empty();
                    $('#bodynoidung').empty();
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append($.number(data.TotalRow) + " kết quả");
                    var tenLoaiCongTrinh = "";
                    $('#idNamGoc').empty();
                    $('#idNamGoc').append("Năm gốc " + data.Items[0].NamGoc);
                    var itemFirst = data.Items[0];
                    var thangSS = itemFirst.ThangSoSanh != null ? itemFirst.ThangSoSanh:"";
                    var quySS = itemFirst.QuySoSanh != null ? itemFirst.QuySoSanh : ""
                    var namSS = itemFirst.NamSoSanh != null ? itemFirst.NamSoSanh : ""
                    var titteSoSanh = "";
                    if (thangquy.indexOf("Tháng") > -1) {
                            titteSoSanh = "tháng trước";
                    }
                    else if (thangquy.indexOf("Quý") > -1) {
                            titteSoSanh = "quý trước";
                    } else {
                            titteSoSanh = "năm trước";
                    }
                    if (loaiChiSoGia == 6) {
                        var headTemp = '<tr>';
                        headTemp += '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv">Loại công trình</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv" >Công trình</th>';
                        headTemp += '<th colspan = "3" class="stc0">' + thangquy + '</th>';
                        headTemp += '</tr>';
                        headTemp += '<tr>';
                        headTemp += '<th>Năm gốc ' + namGocTitle + '</th><th>Cùng kỳ năm trước</th><th>So với quý trước</th>';
                        headTemp += '</tr>';
                        $('#tbheader').append(headTemp);
                    }
                    if (loaiChiSoGia == 1 || loaiChiSoGia == 2) {
                        var headTemp = '<tr>';
                        headTemp +='<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
                        headTemp +='<th rowspan="2" class="col-ten-cv">Loại công trình</th>';
                        headTemp +='<th rowspan="2" class="col-ten-cv" >Công trình</th>';
                        headTemp += '<th colspan="2">' + thangquy + '</th>';
                        headTemp +='</tr>';
                        headTemp +='<tr>';
                        headTemp += '<th>Năm gốc ' + namGocTitle + '</th><th>Chỉ số giá so với ' + titteSoSanh + '</th>';
                        headTemp +='</tr>';
                        $('#tbheader').append(headTemp);
                    } 				

                    if (loaiChiSoGia == 3) {
                        var headTemp = '<tr class="stc0">';
                        headTemp += '<th rowspan="2" class="col-mahieu tdstc tdstc0">Mã hiệu</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv tdstc tdstc1">Loại công trình</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv tdstc tdstc2" >Công trình</th>';
                        headTemp += '<th colspan="6" class="stcColBor">' + thangquy + '</th>';
                        headTemp += '</tr>';
                        headTemp += '<tr class="stc1">';
                        headTemp += '<th>Chỉ số giá Vật liệu</th><th>Chỉ số giá Nhân công</th><th>Chỉ số giá Máy thi công</th>';
                        headTemp += '<th>Vật liệu so với ' + titteSoSanh + '</th><th>Nhân công so với ' + titteSoSanh + '</th><th>Máy thi công so với ' + titteSoSanh + '</th>';
                        headTemp += '</tr>';
                        $('#tbheader').append(headTemp);
                    }
                    if (loaiChiSoGia == 5) {
                        var headTemp = '<tr class="stc0">';
                        headTemp += '<th rowspan="2" class="col-mahieu tdstc tdstc0">Mã hiệu</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv tdstc tdstc1">Loại công trình</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv tdstc tdstc2" >Công trình</th>';
                        headTemp += '<th colspan="6" class="stcColBor">' + thangquy + '</th>';
                        headTemp += '</tr>';
                        headTemp += '<tr class="stc1">';
                        headTemp += '<th>Phần xây dựng</th><th>Phần thiết bị</th><th>Phần chi phí khác</th>';
                        headTemp += '<th>Phần xây dựng so với ' + titteSoSanh + '</th><th>Phần thiết bị so với ' + titteSoSanh + '</th><th>Phần chi phí khác so với ' + titteSoSanh + '</th>';
                        headTemp += '</tr>';
                        $('#tbheader').append(headTemp);
                    }
                    if (loaiChiSoGia == 4) {
                        var headTemp = '<tr>';
                        headTemp += '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
                        headTemp += '<th rowspan="2" class="col-ten-cv">Loại vật liệu</th>';
                        headTemp += '<th colspan = "2"> ' + thangquy + '</th>';
                        headTemp += '</tr>';
                        headTemp += '<tr>';
                        headTemp += '<th>Năm gốc ' + namGocTitle + '</th><th>Chỉ số giá so với ' + titteSoSanh + '</th>';
                        headTemp += '</tr>';
                        $('#tbheader').append(headTemp);
                    }
                    data.Items.forEach((item, index) => {
                        if (item.TenCongTrinh != null) {
                            var maHieu = "";
                            if (item.MaHieu != null)
                                maHieu = item.MaHieu;
                            var temp = '<tr>';
                            var loaiCongTrinh = "";
                            if (item.LoaiCongTrinh != null)
                                loaiCongTrinh = item.LoaiCongTrinh;
                            if (loaiChiSoGia == 6) {
                                //var szChiSoGia0 = item.ChiSoGia != null && item.ChiSoGia != 0 ? item.ChiSoGia.toString() : '';
                                //var szChiSoGiaSoSanh0 = item.ChiSoGiaSoSanh != null && item.ChiSoGiaSoSanh != 0 ? item.ChiSoGiaSoSanh : '';
                                //temp += '<td class="col-ma">' + maHieu + '</td>';
                                //temp += '<td class="col-ten-cv">' + loaiCongTrinh + '</td>';
                                //temp += '<td class="col-ten-cv">' + item.TenCongTrinh + '</td>';
                                //temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGia0) + '</td>';
                                //temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGiaSoSanh0) + '</td>';
                            }
                            if (loaiChiSoGia == 1 || loaiChiSoGia == 2) {
                                var szChiSoGia12 = item.ChiSoGia != null && item.ChiSoGia != 0 ? item.ChiSoGia.toString() : '';
                                var szChiSoGiaSoSanh12 = item.ChiSoGiaSoSanh != null && item.ChiSoGiaSoSanh != 0 ? item.ChiSoGiaSoSanh : '';

                                temp += '<td class="col-ma">' + maHieu + '</td>';
                                temp += '<td class="col-ten-cv">' + loaiCongTrinh + '</td>';
                                temp += '<td class="col-ten-cv">' + item.TenCongTrinh + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGia12) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGiaSoSanh12) + '</td>';
                            }

                            if (loaiChiSoGia == 3) {
                                var szVL = item.VL != null && item.VL != 0 ? item.VL.toString() : '';
                                var szNC = item.NC != null && item.NC != 0 ? item.NC.toString() : '';
                                var szMTC = item.MTC != null && item.MTC != 0 ? item.MTC.toString() : '';
                                var szSSVL = item.SoSanhVL != null && item.SoSanhVL != 0 ? item.SoSanhVL.toString() : '';
                                var szSSNC = item.SoSanhNC != null && item.SoSanhNC != 0 ? item.SoSanhNC.toString() : '';
                                var szSSMTC = item.SoSanhMTC != null && item.SoSanhMTC != 0 ? item.SoSanhMTC.toString() : '';

                                temp += '<td class="col-ma tdstc tdstc0">' + maHieu + '</td>';
                                temp += '<td class="col-ten-cv tdstc tdstc1">' + loaiCongTrinh + '</td>';
                                temp += '<td class="col-ten-cv tdstc tdstc2">' + item.TenCongTrinh + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szVL) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szNC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szMTC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSVL) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSNC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSMTC) + '</td>';
                            }
                            if (loaiChiSoGia == 5) {
                                var szVL = item.XayDung != null && item.XayDung != 0 ? item.XayDung.toString() : '';
                                var szNC = item.ThietBi != null && item.ThietBi != 0 ? item.ThietBi.toString() : '';
                                var szMTC = item.Khac != null && item.Khac != 0 ? item.Khac.toString() : '';
                                var szSSVL = item.XayDungSoSanh != null && item.XayDungSoSanh != 0 ? item.XayDungSoSanh.toString() : '';
                                var szSSNC = item.ThietBiSoSanh != null && item.ThietBiSoSanh != 0 ? item.ThietBiSoSanh.toString() : '';
                                var szSSMTC = item.KhacSoSanh != null && item.KhacSoSanh != 0 ? item.KhacSoSanh.toString() : '';

                                temp += '<td class="col-ma tdstc tdstc0">' + maHieu + '</td>';
                                temp += '<td class="col-ten-cv tdstc tdstc1">' + loaiCongTrinh + '</td>';
                                temp += '<td class="col-ten-cv tdstc tdstc2">' + item.TenCongTrinh + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szVL) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szNC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szMTC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSVL) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSNC) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szSSMTC) + '</td>';
                            }
                            if (loaiChiSoGia == 4) {
                                var szChiSoGia = item.ChiSoGia != null && item.ChiSoGia != 0 ? item.ChiSoGia.toString() : '';
                                var szChiSoGiaSoSanh = item.ChiSoGiaSoSanh != null && item.ChiSoGiaSoSanh != 0 ? item.ChiSoGiaSoSanh : '';

                                temp += '<td class="col-ma">' + maHieu + '</td>';
                                temp += '<td class="col-ten-cv">' + item.TenCongTrinh + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGia) + '</td>';
                                temp += '<td class="col-so-luong number">' + DotToComma(szChiSoGiaSoSanh) + '</td>';
                            }
                            temp += '</tr>';
                        }
                        $('#bodynoidung').append(temp);
                    });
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

function DotToComma(num) {
    return num.toString().replace(/\./g, ',');
}

function romanize(num) {
    var lookup = { M: 1000, CM: 900, D: 500, CD: 400, C: 100, XC: 90, L: 50, XL: 40, X: 10, IX: 9, V: 5, IV: 4, I: 1 },
        roman = '',
        i;
    for(i in lookup) {
        while (num >= lookup[i]) {
            roman += i;
            num -= lookup[i];
        }
    }
    return roman;
}