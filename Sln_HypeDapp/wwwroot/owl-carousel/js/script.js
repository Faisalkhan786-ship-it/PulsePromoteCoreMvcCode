function showContent(index) {
    const tab_contents=document.querySelectorAll(".tab-content");
    const tab_buttons=document.querySelectorAll(".show-tab");
    tab_contents.forEach(tab_content => tab_content.classList.remove('active'));
    tab_buttons.forEach(tab_button => tab_button.classList.remove('active'));

    document.getElementById(`tab-link-${index}`).classList.add('active');
    tab_buttons[index].classList.add('active');
}
document.addEventListener('DOMContentLoaded', () => {
    showContent(0);
});
const counts=document.querySelectorAll(".counter-main");
const speed=65;
counts.forEach((counter)=>{
    function upData() {
        const target=Number(counter.getAttribute('data-target'));
        const count=Number(counter.innerText);
        const inc=target / speed;
        if (count < target) {
            counter.innerText=Math.floor(inc + count);
            setTimeout(upData,1);
        }
        else{
            counter.innerText =target;
        }

    }
    upData();
});


        
    
        const showMenu = (toggleId, navId) =>{
            const toggle = document.getElementById(toggleId),
                    nav = document.getElementById(navId)

            toggle.addEventListener('click', () =>{
                // Add show-menu class to nav menu
                nav.classList.toggle('show-menu');
                

                // Add show-icon to show and hide the menu icon
                toggle.classList.toggle('show-icon');
            })
        }

        showMenu('nav_toggle_burger_','nav_show_mobile');
        // const showPlus=(plusId)=>{
        //     const id=document.getElementById(plusId);
        //     const menu_drop_1=document.getElementById("show_minus_plus");
        //     menu_drop_1.addEventListener('click',()=>{
        //         id.classList.toggle('show-minus');
        //     });
        // }
        // showPlus('plus-minus');
        // document.addEventListener('DOMContentLoaded', function() {
        //     const jahaElements = document.querySelectorAll('.jaha');

        //     jahaElements.forEach(element => {
        //         element.addEventListener('click', function() {
        //             // Remove 'plus_minus' class from all children of 'jaha' elements
                    

        //             // Add 'plus_minus' class to the child of the clicked element
        //             const child = this.querySelector('.plus-minus');
        //             if (child) {
        //                 child.classList.toggle('show-minus');
        //             }

        //             jahaElements.forEach(el => {
        //                 const child = el.querySelector('.plus-minus');
        //                 if (child) {
        //                     child.classList.remove('show-minus');
        //                 }
        //             });
        //         });
        //     });
        // });

        document.addEventListener('DOMContentLoaded', function() {
            const jahaElements = document.querySelectorAll('.jaha');

            jahaElements.forEach(element => {
                element.addEventListener('click', function() {
                    const clickedChild = this.querySelector('.plus-minus');

                    // Remove 'plus_minus' class from all children of 'jaha' elements
                    jahaElements.forEach(el => {
                        const child = el.querySelector('.plus-minus');
                        if (child && child !== clickedChild) {
                            child.classList.remove('show-minus');
                        }
                    });

                    // Toggle 'plus_minus' class on the child of the clicked element
                    if (clickedChild) {
                        clickedChild.classList.toggle('show-minus');
                    }
                });
            });
        });  
$('#carousel-5').owlCarousel({ 
    loop: true, 
    autoplay: true,
    autoplayTimeout: 2500,
    autoplaySpeed: 3000,
    autoplayHoverPause: true,
    responsive:{
        0:{
            items:1,
            nav:false
        },
        600:{
            items:1,
            nav:false
        },
        1000:{
            items:4,
        }
    }
});


$(document).ready(function () {
    var owl = $('#carousel-6');
    owl.owlCarousel({
        loop: true,
        autoplay: true,
        autoplayTimeout: 2500,
        autoplaySpeed: 3000,
        autoplayHoverPause: true, 
        rtl: true, 

    });

});

//$('#carousel-6').owlCarousel({
//    loop:true,
//    autoplay:true,
//    autoplayTimeout:400,
//    autoplayHoverPause:true,
//    fluidSpeed:1000,
//    // smartSpeed:3000,
//    rtl: true,
//    margin:10,
//    nav:true,
//    responsive:{
//        0:{
//            items:1,
//            nav:false
//        },
//        600:{
//            items:1,
//            nav:false
//        },
//        1000:{
//            items:4,
//        }
//    }
//});


