// scroll
$("document").ready(function () {

$(".scroll").click(function (event) {
event.preventDefault();
var full_url = this.href;
var parts = full_url.split("#");
var trgt = parts[1];
var target_offset = $("#" + trgt).offset();
var target_top = target_offset.top - 50;
$('html, body').animate({
scrollTop: target_top
}, 500);
});


var toTop = $("<button class='gotoTop'>&uarr;</button>").appendTo("body");
$(window).scroll(function () {
if ($(window).scrollTop() > $(window).height()) {
toTop.fadeIn("fast");
} else {
toTop.fadeOut("fast");
}
});
toTop.click(function (e) {
e.preventDefault();
$("html, body").animate({
scrollTop: 0
}, 1000);
});

});
// scroll
// ==============================================================================================================================================


$(document).on("scroll", function () {
    var pageTop = $(document).scrollTop()
    var pageBottom = pageTop + $(window).height()
    var tags = $(".fadein")

    for (var i = 0; i < tags.length; i++) {
      var tag = tags[i]

      if ($(tag).offset().top < pageBottom) {
        $(tag).addClass("visible")
      } else {
        $(tag).removeClass("visible")
      }
    }
  })