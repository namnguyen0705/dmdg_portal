$(document).ready(function () {
    $('[data-toggle="tooltip"]').tooltip();
});

$('#idNam').change(function () {
    var nam = $('#idNam').val();
    if (nam != "") {
        GetThang();
    } else {
        $('#idQuyThang').empty();
        $('#idQuyThang').append('<option value="">Tất cả</option>');
    }
    GetBangGia();
});

$('#idTinh').change(function () {
    GetBangGia();
});

$('#idQuyThang').change(function () {
    GetBangGia();
});

$('#idLoaiBangGia').change(function() {
    GetBangGia();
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

function GetBangGia() {
    $('#loadding').show();
    var idLoaiBangGia = $('#idLoaiBangGia').val();
    var nam = $('#idNam').val();
    var idQuyThang = $('#idQuyThang').val();
    var idTinh = $('#idTinh').val();
    $.ajax({
        url: '/BangGiaVatLieu/GetBangGia?idLoaiBangGia=' + idLoaiBangGia + '&idTinh=' + idTinh + '&nam=' + nam + '&idQuyThang=' + idQuyThang,
        tupe: "GET",
        dataType: "json",
        success: function (data) {
            $('#idBangGia').empty();
            $('#idBangGia').append('<option value="">Chọn bảng giá</option>');
            data.forEach(item => {
                $('#idBangGia').append('<option value="' + item.IDBangGia + '">' + item.Ten + '</option>');
            })
            $('#loadding').hide();
        },
        error: function (error) {
            $('#loadding').hide();
        }
    });
}