$('#idtangsize').on('click', function (e) {
    e.preventDefault();
    fontPlus();
});
$('#idgiamsize').on('click', function (e) {
    e.preventDefault();
    fontMinus();
});

function fontPlus() {
    var styleClass = ".noi-dung-detail p span";
    var size = parseInt($(styleClass).css('font-size'));

    var styleClass1 = ".noi-dung-detail p";
    var size1 = parseInt($(styleClass1).css('font-size'));

    if (size > 20) size = 20;
    $(styleClass).css({
        "font-size": (size + 1) + "px"
    });

    if (size1 > 20) size1 = 20;
    $(styleClass1).css({
        "font-size": (size1 + 1) + "px"
    });

}

function fontMinus() {
    var styleClass = ".noi-dung-detail p span";
    var size = parseInt($(styleClass).css('font-size'));

    var styleClass1 = ".noi-dung-detail p";
    var size1 = parseInt($(styleClass1).css('font-size'));

    if (size < 8) size = 8;
    $(styleClass).css({
        "font-size": (size - 1) + "px"
    });

    if (size1 < 8) size1 = 8;
    $(styleClass1).css({
        "font-size": (size1 - 1) + "px"
    });
}