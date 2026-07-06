//(function () {
    
//        var owl = $('.owl-carousel');
//        owl.owlCarousel({
//            items: 4,
//            rtl: true,
//            loop: true,
//            margin: 20,
//            autoplay: true,
//            slideTransition: 'linear',
//            autoplayTimeout: 0,
//            autoplaySpeed: 3000,
//            autoplayHoverPause: false

//        });

  
//})

$(document).ready(function () {
    var owl = $('.owl-carousel');
    owl.owlCarousel({
        items: 10,
        loop: true,
        margin: 10,
        autoplay: true,
        slideTransition: 'linear',
        autoplayTimeout: 3000,
        autoplaySpeed: 3000,
        autoplayHoverPause: true
    })
});