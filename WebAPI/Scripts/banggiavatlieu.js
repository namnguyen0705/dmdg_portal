$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
    //hScroll(40); // You can pass (optionally) scrolling amount
    GetData(1);
});
var pageIndex = 1;
var pageSize = 20;
var totalRow = 0;

$('#btntkbanggiavl').on('click', function (e) {
    e.preventDefault();
    GetData(1);

});

$('#idfrmtimkiem').submit(function () {
    GetData(1);
});

$('#excelvatlieu').on('click',
    function (e) {
        e.preventDefault();
        GetData(1, true);
    });

function PhanTrang(pageIndex) {
    GetData(pageIndex);
}
//function hScroll(amount) {
//        amount = amount || 120;
//        $('#box').bind("DOMMouseScroll mousewheel", function (event) {
//            var oEvent = event.originalEvent,
//                direction = oEvent.detail ? oEvent.detail * -amount : oEvent.wheelDelta,
//                position = $('#box').scrollLeft();
//            position += direction > 0 ? -amount : amount;
//            $('#box').scrollLeft(position);
//            event.preventDefault();
//        })
// }

function GetData(pageIndex = 1, excel = false) {
    $('#loadding').show();
    var idBangGia = $('#idBangGia').val();
    var tenVatLieu = $('#txtTenVatLieu').val();
    var idLoaiBangGia = $('#idLoaiBangGia').val();
    var nam = $('#idNam').val();
   
    var idQuyThang = $('#idQuyThang').val();
    var idTinh = $('#idTinh').val();
    var tenTinh = $('#tenTinh').val();
    
    $.ajax({
        url: '/BangGiaVatLieu/SearchBangGiaVatLieu?pageIndex=' + pageIndex + '&tenVatLieu=' + tenVatLieu + '&idBangGia=' + idBangGia
            + '&idTinh=' + idTinh + '&idQuyThang=' + idQuyThang + '&nam=' + nam + '&idLoaiBangGia=' + idLoaiBangGia + '&excel=' + excel,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            if (excel) {
                var link = document.createElement("a");
                link.download = "banggiavatlieu.xlsx";
                link.href = data;
                link.click();
            } else {
                pageSize = data.pageSize;
                var isMobile = false; //initiate as false
                // device detection
                if (/(android|bb\d+|meego).+mobile|avantgo|bada\/|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|ipad|iris|kindle|Android|Silk|lge |maemo|midp|mmp|netfront|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\/|plucker|pocket|psp|series(4|6)0|symbian|treo|up\.(browser|link)|vodafone|wap|windows (ce|phone)|xda|xiino/i.test(navigator.userAgent)
                    || /1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\-(n|u)|c55\/|capi|ccwa|cdm\-|cell|chtm|cldc|cmd\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\-s|devi|dica|dmob|do(c|p)o|ds(12|\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\-|_)|g1 u|g560|gene|gf\-5|g\-mo|go(\.w|od)|gr(ad|un)|haie|hcit|hd\-(m|p|t)|hei\-|hi(pt|ta)|hp( i|ip)|hs\-c|ht(c(\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\-(20|go|ma)|i230|iac( |\-|\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\/)|klon|kpt |kwc\-|kyo(c|k)|le(no|xi)|lg( g|\/(k|l|u)|50|54|\-[a-w])|libw|lynx|m1\-w|m3ga|m50\/|ma(te|ui|xo)|mc(01|21|ca)|m\-cr|me(rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\-2|po(ck|rt|se)|prox|psio|pt\-g|qa\-a|qc(07|12|21|32|60|\-[2-7]|i\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\-|oo|p\-)|sdk\/|se(c(\-|0|1)|47|mc|nd|ri)|sgh\-|shar|sie(\-|m)|sk\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\-|v\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\-|tdg\-|tel(i|m)|tim\-|t\-mo|to(pl|sh)|ts(70|m\-|m3|m5)|tx\-9|up(\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|yas\-|your|zeto|zte\-/i.test(navigator.userAgent.substr(0, 4))) {
                    isMobile = true;
                }
                if (data.TotalRow == 0) {
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append(" 0 kết quả");
                    $('#bodynoidung').empty();
                    $('#bodynoidung').append("<tr><td colspan='100%'>Không có bản ghi nào được tìm thấy</td></tr>");
                } else {

                    $('#bodynoidung').empty();
                    $('#idTotalRow').empty();
                    $('#idTotalRow').append($.number(data.TotalRow) + " kết quả");
                    if (!isMobile) {
                        data.Items.forEach(item => {
                            var temp = '<tr>';
                            temp = temp + '<td class="col-sticky-1" style="text-align: center;">' + (item.Huyen == null ? tenTinh : item.Huyen) + '</td>';
                            temp = temp + '<td class="col-sticky-2">' + item.Ten + '</td>';
                            temp = temp + '<td class="col-sticky-3" >' + (item.DonViTinh == null ? "" : item.DonViTinh) + '</td>';
                            temp = temp + '<td class="col-so-luong  background-white" >' + item.Gia + '</td>';
                            temp = temp + '<td class="col-so-luong  background-white">' + item.GiaVat + '</td>';
                            temp += '<td class="col-chi-tieu background-white">' + (item.ChiTieuKyThuat == null ? '' : item.ChiTieuKyThuat) + '</td>';
                            temp += '<td class="background-white">' + (item.QuyCach == null ? '' : item.QuyCach) + '</td>';
                            temp = temp + '<td class="background-white">' + (item.ThuongHieu == null ? "" : item.ThuongHieu) + '</td>';
                            temp = temp + '<td class="background-white"></td>';
                            temp = temp + '<td class="background-white">' + (item.TenNhom == null ? "" : item.TenNhom) + '</td>';
                            temp += '<td class="background-white">' + (item.XuatXu == null ? '' : item.XuatXu) + '</td><td class="background-white">' + (item.DieuKienThuongMai == null ? '' : item.DieuKienThuongMai) + '</td>'
                            temp = temp + '<td class="background-white">' + (item.VanChuyen == null ? "" : item.VanChuyen) + '</td>';
                      
                            temp = temp + '</tr>';
                            $('#bodynoidung').append(temp);
                        });
                    } else {
                        data.Items.forEach(item => {
                            var temp = '<tr>';
                            temp = temp + '<td>'
                                + '<span class="bold">Tên: </span>' + '<span> ' + item.Ten + '</span>'
                                + '<br/><span class="bold">Giá: </span>' + '<span class="col-so-luong "> '</span>'
                                + '<br/><span class="bold">Giá VAT: </span>' + '<span class="col-so-luong "> </span>'
                                + '<br/><span class="bold">Chỉ tiêu kỹ thuật: </span>' + '<span> ' + (item.ChiTieuKyThuat == null ? '' : item.ChiTieuKyThuat) + '</span>'
                                + '<br/><span class="bold">Thương hiệu: </span>' + '<span> ' + (item.ThuongHieu == null ? "" : item.ThuongHieu) + '</span>'
                                + '</td>';
                            temp = temp + '</tr>';
                            $('#bodynoidung').append(temp);
                        });
                    }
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

//function buildphanTrang(pageIndex, data) {
//    var totalPage = Math.ceil(data.TotalRow / pageSize);
//    var startPage = pageIndex - 2 < 1 ? 1 : pageIndex - 2;
//    var endPage = pageIndex + 2 > totalPage ? totalPage : pageIndex + 2;
//    $('#phanTrang').empty();
//    if (totalPage > 1) {
//        $('#phanTrang')
//            .append('<li onclick="PhanTrang(1)"><a href="javascript:void(0);" aria-label="Trang đầu"><span aria-hidden="true">&laquo;</span></a></li>');
//    }
//    for (var p = startPage; p <= endPage; p++) {
//        if (p == pageIndex) {
//            $('#phanTrang').append('<li onclick="PhanTrang(' + p + ')" class="active"><a href="javascript:void(0);">' + p + '</a></li>');
//        } else {
//            $('#phanTrang').append('<li onclick="PhanTrang(' + p + ')"><a href="javascript:void(0);">' + p + '</a></li>');
//        }
//    }
//    if (totalPage > 1) {
//        $('#phanTrang')
//            .append('<li onclick="PhanTrang(' + (totalPage) + ')"><a href="javascript:void(0);" aria-label="Trang cuối"><span aria-hidden="true">&raquo;</span></a></li>');
//    }
//}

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