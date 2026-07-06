$(function () {

    $('#slideshow3').desoSlide({
        thumbs: $('#slideshow3_thumbs li > a'),
        effect: {
            provider: 'animate',
            name: 'fade'
        },
        thumbEvent: 'mouseover',
        auto: {
            start: true
        },
        first: 0,
        caption: true,
        interval: 5000,
        controls: {
            show: true,
            keys: false
        } 
    });
});
