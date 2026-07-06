
$('#btnguibinhluan').on('click', function (e) {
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
    if ($('#frmbinhluan').valid()) {
        e.preventDefault();
        e.preventDefault();
        var response = grecaptcha.getResponse();
        if (response.length == 0) {
            alert("Bạn hãy điển đủ thông tin.");
        }
        else {
            var fullName = $('#txtfullname').val();
            var email = $('#txtemail').val();
            var content = $('#txtcontent').val();
            var idpost = $('#txtidpost').val();
            var idlibrary = $('#txtidlibrary').val();
            $.ajax({
                type: "POST",
                url: "/post/PostComment",
                data: {
                    FullName: fullName,
                    Email: email,
                    Content: content,
                    IdPost: idpost,
                    IdLibrary: idlibrary
                },
                dataType: "Json",
                success: function () {
                    $('#txtfullname').val('');
                    $('#txtemail').val('');
                    $('#txtcontent').val('');
                    $('#viewcommentss').removeClass("hidden");
                },
                error: function () {
                    alert("Lỗi gửi bình luận.");
                }
            });
            grecaptcha.reset();
        }
    } else {
        alert("Bạn hãy điển đủ thông tin.");   
    }
}