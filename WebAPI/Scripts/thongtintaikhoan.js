$(document).ready(function () {
    $("a[title ~= 'BotDetect']").removeAttr("style");
    $("a[title ~= 'BotDetect']").removeAttr("href");
    $("a[title ~= 'BotDetect']").css('visibility', 'hidden');    
});

$("input[name=IsToChucCaNhan]").on("change", function () {
    ThayDoiToChucCaNhan();
});
var input = document.getElementById('fileCMTT');
var infoArea = document.getElementById('lbFileCMTT');
if (input != null)
    input.addEventListener('change', showFileName);
function showFileName(event) {
    var input = event.srcElement;
    var fileName = text_truncate(input.files[0].name);
    infoArea.textContent = fileName;
}

$(".check-dieukhoan").on("change", function (e) {
    if (e.target.checked === true) {
        $(".btn-dangky").removeAttr("disabled");
    } else {
        $(".btn-dangky").attr("disabled",true);
    }
})

var input1 = document.getElementById('fileCMTS');
var infoArea1 = document.getElementById('lbFileCMTS');
if (input1 != null)
    input1.addEventListener('change', showFileName1);
function showFileName1(event) {
    var input = event.srcElement;
    var fileName = text_truncate(input.files[0].name);
    infoArea1.textContent = fileName;
}

var input2 = document.getElementById('fileDinhKem');
var infoArea2 = document.getElementById('lbFileDinhKem');
if (input2 != null)
    input2.addEventListener('change', showFileName2);
function showFileName2(event) {
    var input = event.srcElement;
    var fileName = text_truncate(input.files[0].name);
    infoArea2.textContent = fileName;
}

var input3 = document.getElementById('fileAvarta');
var infoArea3 = document.getElementById('lbFileAvarta');
if (input3 != null)
    input3.addEventListener('change', showFileName3);
function showFileName3(event) {
    var input = event.srcElement;
    var fileName = text_truncate(input.files[0].name);
    infoArea3.textContent = fileName;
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

function ThayDoiToChucCaNhan() {
    var isToChucCaNhan = $("input:radio[name ='IsToChucCaNhan']:checked").val();
    var date = "2/2/2020 12: 00: 00 AM";
    if (isToChucCaNhan == "True") {
        $('.form-group').trigger("reset");
        $(".ca-nhan").addClass('hidden');
        $(".tochuc").removeClass('hidden');
        $("#AnhCmndMatTruoc").removeAttr('required');
        $("#AnhCmndMatSau").removeAttr('required');
        $("#SoChungMinhThu").removeAttr('required');
        $("#NgayCap").removeAttr('required');
        $("#NoiCap").removeAttr('required');
        $("#TapTinDinhKem").attr('required', 'required');
        $(".cong-ty").removeClass('hidden');
        $(".cong-ty").removeClass('disabled');
        $(".canhan-congty").removeClass("col-sm-4");
        $(".changeName").removeClass("hotenValidate");
        $(".canhan-congty").addClass("col-sm-10");
        $("#SoChungMinhThu").val();
        $("#NgayCap").val(date);
        $("#AnhCmndMatTruoc").val();
        $("#AnhCmndMatSau").val();
        $("#NoiCap").val();
    } else {
        $(".ca-nhan").removeClass('hidden');
        $(".tochuc").addClass('hidden');
        $("#AnhCmndMatTruoc").attr('required', 'required');
        $("#AnhCmndMatSau").attr('required', 'required');
        $("#SoChungMinhThu").attr('required', 'required');
        $("#NgayCap").attr('required', 'required');
        $("#NoiCap").attr('required', 'required');
        $("#TapTinDinhKem").removeAttr('required');
        $(".cong-ty").addClass('hidden');
        $(".canhan-congty").removeClass("col-sm-10");
        $(".canhan-congty").addClass("col-sm-4");
        $(".changeName").addClass("hotenValidate");
        $("#SoChungMinhThu").val();
        $("#NgayCap").val();
        $("#AnhCmndMatTruoc").val();
        $("#AnhCmndMatSau").val();
        $("#NoiCap").val();
    }
}
ThayDoiToChucCaNhan();
$('#btnprint').on('click', function (e) {
    e.preventDefault();
    document.getElementById("print-iframe").contentWindow.print();
});

$(".noWhite").on("keypress", function (e) {
    if (e.which === 32)
        e.preventDefault();
});

$('.textvalidate').on('keypress', function (event) {
    //var regex = new RegExp("^[a-zA-Z0-9]+$");
    var regex = new RegExp("^[\sa-zA-Z0-9 ._-]*$");
    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
    if (!regex.test(key)) {
        event.preventDefault();
        return false;
    }
});

$(".hotenValidate").on('keypress', function (event) {
    //var regex = new RegExp("^[a-zA-Z0-9]+$");
    var regex = new RegExp("^[a-zA-Z ]*$");
    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
    if (!regex.test(key)) {
        event.preventDefault();
        return false;
    }
});   

$('.numberValidate').on('keypress', function (event) {
    var regex = new RegExp("^[0-9]+$");
    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
    if (!regex.test(key)) {
        event.preventDefault();
        return false;
    }
});

$('.cmtValidate').on('keypress', function (event) {
    var regex = new RegExp(/^[A-Za-z0-9 ]+$/);
    var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
    if (!regex.test(key)) {
        event.preventDefault();
        return false;
    }
});