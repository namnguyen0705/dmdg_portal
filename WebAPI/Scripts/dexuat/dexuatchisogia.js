
$('#idLoaiChiSoGia').change(function () {
    var idLoaiChiSoGia = $('#idLoaiChiSoGia').val();
    $('#idTapTin').empty();
    var temp = '<tr>';
    if (idLoaiChiSoGia == 1) {
        $('#idTapTin').append('<a heft="#"> Chỉ số giá vùng quốc gia</a>');
        temp = temp + '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
        temp = temp + '<th rowspan="2" class="col-ten-cv">Loại công trình</th>';
        temp = temp +
            '<th colspan="3">Chỉ số giá vùng/quốc gia (quý, năm) so với</th>';
        temp = temp + '</tr>';
        temp = temp + '<tr>';
        temp = temp + '<th id="idNamGoc">Năm gốc</th>';
        temp = temp + '<th>Cùng kỳ năm trước</th>';
        temp = temp + '<th>Quý trước</th>';
        temp = temp + '</tr>';
    }
    else if (idLoaiChiSoGia == 2 || idLoaiChiSoGia == 3) {
        if (idLoaiChiSoGia == 2) {
            $('#idTapTin').append('<a heft="#"> Chỉ số giá xây dựng công trình</a>');
        }
        else {
            $('#idTapTin').append('<a heft="#"> Chỉ số giá phần xây dựng</a>');
        }
        temp = temp + '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
        temp = temp + '<th rowspan="2" class="col-ten-cv">Loại công trình</th>';
        temp = temp +
            '<th colspan="2">Chỉ số giá vùng/quốc gia (quý, năm) với</th>';
        temp = temp + '</tr>';
        temp = temp + '<tr>';
        temp = temp + '<th id="idNamGoc">Năm gốc</th>';
        temp = temp + '<th>Quý trước</th>';
        temp = temp + '</tr>';
    }
    else if (idLoaiChiSoGia == 4) {
        $('#idTapTin').append('<a heft="#"> Chỉ số giá vật liệu, nhân công, máy thi công</a>');
        temp = temp + '<th rowspan="3" class="col-mahieu">Mã hiệu</th>';
        temp = temp + '<th rowspan="3" class="col-ten-cv">Loại công trình</th>';
        temp = temp +
            '<th colspan="6">Chỉ số giá (quý, năm) so với</th>';
        temp = temp + '</tr>';
        temp = temp + '<tr>';
        temp = temp + '<th colspan="3">Năm gốc</th>';
        temp = temp + '<th colspan="3">Quý trước</th>';
        temp = temp + '</tr>';
        temp = temp + '<tr>';
        temp = temp + '<th>Vật liệu</th>';
        temp = temp + '<th>Nhân công</th>';
        temp = temp + '<th>Máy thì công</th>';
        temp = temp + '<th>Vật liệu</th>';
        temp = temp + '<th>Nhân công</th>';
        temp = temp + '<th>Máy thì công</th>';
        temp = temp + '</tr>';
    }
    else if (idLoaiChiSoGia == 5) {
        $('#idTapTin').append('<a heft="#"> Chỉ số giá vật liệu xây dựng</a>');
        temp = temp + '<th rowspan="2" class="col-mahieu">Mã hiệu</th>';
        temp = temp + '<th rowspan="2" class="col-ten-cv">Loại vật liệu</th>';
        temp = temp +
            '<th colspan="2">Chỉ số giá vùng/quốc gia (quý, năm) với</th>';
        temp = temp + '</tr>';
        temp = temp + '<tr>';
        temp = temp + '<th id="idNamGoc">Năm gốc</th>';
        temp = temp + '<th>Quý trước</th>';
        temp = temp + '</tr>';
    }
    temp = temp + '</tr>';
    $('#tbheader').empty();
    $('#tbheader').append(temp);
});

$('#idLoaiChiSoGia').trigger('change');