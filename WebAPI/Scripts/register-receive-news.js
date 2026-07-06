
$('#btndangkynt').on('click', function (e) {
    RegisterReceiveNew(e);
});
function RegisterReceiveNew(e) {
    $("#contactForm").validate({
        submitHandler: function (form) {
            var response = grecaptcha.getResponse();
            //recaptcha failed validation
            if (response.length == 0) {
                $('#recaptcha-error').show();
                return false;
            }
            //recaptcha passed validation
            else {
                $('#recaptcha-error').hide();
                return true;
            }
        }
    });


    if ($('#frmdangkynt').valid()) {
        e.preventDefault();
        var response = grecaptcha.getResponse();
        if (response.length == 0) {
           alert("Bạn hãy điển đủ thông tin.");
        }
        else {
            var fullName = $('#txthotennt').val();
            var email = $('#txtemalnt').val();
            $.ajax({
                type: "POST",
                url: "/api/dangkynhantin/add",
                data: {
                    FullName: fullName,
                    Email: email
                },
                dataType: "Json",
                success: function () {
                    $('#frmdangkynt')[0].reset();
                    alert("Bạn đăng ký thành công");
                },
                error: function () {
                    alert("Lỗi đăng ký.");
                }
            });
            grecaptcha.reset();
        }
        
    } else {
        alert("Bạn hãy điển đủ thông tin.");   
    }
}

$('#btnLogout').off('click').on('click', function (e) {
    e.preventDefault();
    console.log("OK");
    $('#frmLogout').submit();
});

$('#btnLogoutMobile').off('click').on('click', function (e) {
    e.preventDefault();
    $('#frmLogoutMobile').submit();
});