function showContent(index) {
    const tab_contents = document.querySelectorAll(".tab-content");
    const tab_buttons = document.querySelectorAll(".show-tab");
    tab_contents.forEach(tab_content => tab_content.classList.remove('active'));
    tab_buttons.forEach(tab_button => tab_button.classList.remove('active'));

    document.getElementById(`tab-link-${index}`).classList.add('active');
    tab_buttons[index].classList.add('active');
}
document.addEventListener('DOMContentLoaded', () => {
    showContent(0);
});
const counts = document.querySelectorAll(".counter-main");
const speed = 65;
counts.forEach((counter) => {
    function upData() {
        const target = Number(counter.getAttribute('data-target'));
        const count = Number(counter.innerText);
        const inc = target / speed;
        if (count < target) {
            counter.innerText = Math.floor(inc + count);
            setTimeout(upData, 1);
        }
        else {
            counter.innerText = target;
        }
    }
    upData();
});
//function hello() {
//    const showMenu = (toggleId, navId) => {
//        const toggle = document.getElementById(toggleId),
//            nav = document.getElementById(navId)

//        toggle.addEventListener('click', () => {
//            // Add show-menu class to nav menu
//            nav.classList.toggle('show-menu');
//            // alert("1");


//            // Add show-icon to show and hide the menu icon
//            toggle.classList.toggle('show-icon');
//        });
//    }

//    showMenu('nav_toggle_burger_', 'nav_show_mobile');
//}

document.addEventListener('DOMContentLoaded', function () {
    const jahaElements = document.querySelectorAll('.jaha');

    jahaElements.forEach(element => {
        element.addEventListener('click', function () {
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
// $('#carousel-5').owlCarousel({
//     loop: true, 
//     autoplay: true,
//     autoplayTimeout: 2500,
//     autoplaySpeed: 3000,
//     autoplayHoverPause: true,
//     responsive:{
//         0:{
//             items:1,
//             nav:false
//         },
//         600:{
//             items:1,
//             nav:false
//         },
//         1000:{
//             items:4,
//         }
//     }
// });


// $(document).ready(function () {
//     var owl = $('#carousel-6');
//     owl.owlCarousel({
//         loop: true,
//         autoplay: true,
//         autoplayTimeout: 2500,
//         autoplaySpeed: 3000,
//         autoplayHoverPause: true, 
//         rtl: true, 

//     });

// });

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


function hello() {
    var e = document.getElementById('e');
    if (e.style.display !== 'block') {
        e.style.display = 'block';
    } else {
        e.style.display = 'none';
    }
}
function hello1() {
    var e1 = document.getElementById('e1');
    if (e1.style.display !== 'block') {
        e1.style.display = 'block';
    } else {
        e1.style.display = 'none';
    }
}
function hello2() {
    var e2 = document.getElementById('e2');
    if (e2.style.display !== 'block') {
        e2.style.display = 'block';
    } else {
        e2.style.display = 'none';
    }
}

function hello3() {
    var e3 = document.getElementById('e3');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}

function hello4() {
    var e3 = document.getElementById('e4');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}


function hello5() {
    var e3 = document.getElementById('e5');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}

function hello6() {
    var e3 = document.getElementById('e6');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}
function hello7() {
    var e3 = document.getElementById('e7');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}
function hello8() {
    var e3 = document.getElementById('e8');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}

function mainul() {
    var e3 = document.getElementById('maindropul');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}

function mainul2() {
    var e3 = document.getElementById('maindropul2');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}

function mainu0() {
    var e3 = document.getElementById('maindropul0');
    if (e3.style.display !== 'block') {
        e3.style.display = 'block';
    } else {
        e3.style.display = 'none';
    }
}
 