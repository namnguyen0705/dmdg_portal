$('#idLoaiSuatVonDauTu').change(function() {
    var loaiSuatVonDauTu = $('#idLoaiSuatVonDauTu').val();
    $('#idTapTin').empty();
    var temp = '<tr>';
    if (loaiSuatVonDauTu == 1) {
        $('#idTapTin').append('<a heft="#"> Suất vốn đầu tư xây dụng công trình</a>');
        temp = temp + '<th>Mã hiệu</th>';
        temp = temp + '<th>Loại công trình</th>';
        temp = temp + '<th>Nhóm công trình</th>';
        temp = temp + '<th>Công trình</th>';
        temp = temp + '<th>Đơn vị</th>';
        temp = temp + '<th>Suất vốn đầu tư</th>';
        temp = temp + '<th>Chi phí xây dụng</th>';
        temp = temp + '<th>Chi phí thiết bị</th>';
    }
    else if (loaiSuatVonDauTu == 2) {
        $('#idTapTin').append('<a heft="#"> Hệ số điều chỉnh suất vốn đầu tư xây dụng công trình</a>');
        temp = temp + '<th>STT</th>';
        temp = temp + '<th>Nội dung</th>';
        temp = temp + '<th>Hệ số</th>';
    }
    else if (loaiSuatVonDauTu == 3) {
        $('#idTapTin').append('<a heft="#"> Giá xây dựng tổng hợp bộ phận kết cấu công trình</a>');
        temp = temp + '<th>Mã hiệu</th>';
        temp = temp + '<th>Loại công trình</th>';
        temp = temp + '<th>Nhóm công trình</th>';
        temp = temp + '<th>Công trình</th>';
        temp = temp + '<th>Bộ phận kết cấu</th>';
        temp = temp + '<th>Đơn vị</th>';
        temp = temp + '<th>Giá bộ phận kết cấu</th>';
        temp = temp + '<th>Ghi chú</th>';
    }
    temp = temp + '</tr>';
    $('#tbheader').empty();
    $('#tbheader').append(temp);
});

$('#idLoaiChiSoGia').trigger('change');