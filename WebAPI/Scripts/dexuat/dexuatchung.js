$('.date').datepicker({
    format: "dd/mm/yyyy",
    clearBtn: true,
    autoclose: true,
    language: 'vi'
});

var input1 = document.getElementById('FileImport');
var infoArea1 = document.getElementById('lbFileImport');
if (input1 != null)
    input1.addEventListener('change', showFileName1);

function showFileName1(event) {
    var input = event.srcElement;
    var fileName = text_truncate(input.files[0].name);
    infoArea1.textContent = fileName;
}

var input2 = document.getElementById('FileImportEx');
var infoArea2 = document.getElementById('lbFileImportEx');
if (input2 != null)
    input2.addEventListener('change', showFileName2);

function showFileName2(event) {
    debugger
    var input = event.srcElement;
    if (input.files.length > 1) {
        infoArea2.textContent = input.files.length + " tệp tin";
    } else if (input.files.length == 1) {
        var fileName = text_truncate(input.files[0].name);
        infoArea2.textContent = fileName;
    }
}

function text_truncate(str) {
    var length = 35;
    var ending = '.....';
    if (str.length > length) {
        var s1 = str.substring(0, 15);
        var s2 = str.substring(str.length - 15, str.length);
        return s1 + ending + s2;
    } else {
        return str;
    }
}

function getFormattedDate(date) {
    let year = date.getFullYear();
    let month = (1 + date.getMonth()).toString().padStart(2, '0');
    let day = date.getDate().toString().padStart(2, '0');

    return day + '/' + month + '/' + year;
}
