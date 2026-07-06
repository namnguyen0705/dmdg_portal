$(document).ready(function () {
    $("a[title ~= 'BotDetect']").removeAttr("style");
    $("a[title ~= 'BotDetect']").removeAttr("href");
    $("a[title ~= 'BotDetect']").css('visibility', 'hidden');
    $(".select2-container").css('width', '100%');
});


$(".noWhite").on("keypress", function (e) {
    if (e.which === 32)
        e.preventDefault();
});