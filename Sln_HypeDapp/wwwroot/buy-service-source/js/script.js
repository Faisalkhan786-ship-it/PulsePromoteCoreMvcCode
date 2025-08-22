$('.owl-carousel').owlCarousel({
    loop:true,
    autoplay:true,
    autoplayTimeout:1000,
    autoplayHoverPause:true,
    // smartSpeed:5000,
    margin:10,
    nav:true,
    responsive:{
        0:{
            items:1,
            nav:false,
            dots:false
        },
        600:{
            items:3,
            nav:false,
            dots:false
        },
        1000:{
            items:4,
            nav:true,
            dots:false
        }
    }
});

// $('.button_logo_parent').hover(function() {    
//     $('.service__list').css({"display" : "block", "pointer-events": "initial"})
// });  
