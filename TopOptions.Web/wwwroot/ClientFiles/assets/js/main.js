function CopyContentEvents() {

    /*------------- #h-modal btns --------------*/

    $(".h-modal").on("click", function () {

        let current_modal = $(this).attr("data-modal");
        $("." + current_modal).modal('show');

    });
    $(".toggle-modal-btn").click(function () {

        var this_modal = $(this).closest('.custom-modal');
        $(this_modal).modal('hide');

    });
    /*------------- #active_toggle_items--------------*/

    $('.active_toggle_item').on('click', function () {

        let item = $(this),
            itemParent = $(this).closest(".active_toggle_items"),
            items = $('.active_toggle_item');

        if (itemParent.hasClass("only_active_item")) {

            itemParent.find(items).not(item).removeClass("active");
            item.toggleClass("active");

        } else if (item.hasClass("active_added_item")) {

            item.addClass("active");
        } else {

            item.toggleClass("active");
        }

    });
    $(function () {

        var language = $('html').attr('lang');


        $(".panel-item .accordion_header").click(function () {

            let $parent = $(this).closest(".panel-item"),
                $body = $(this).closest(".panel-item").find(".accordion_body"),
                $text = $(this).find(".text");

            $(this).closest(".one-panel").find(".accordion_body").not($body).slideUp(300).parent().removeClass('active');

            if ($parent.hasClass("active")) {

                $parent.removeClass("active ");
                $body.slideUp(300);
                if (language != 'en') {

                    $text.text("أظهر التفاصيل")
                } else {

                    $text.text("show more")
                }


            } else {

                $parent.toggleClass("active");
                $body.slideToggle(300);
                if (language != 'en') {

                    $text.text("إخفاء التفاصيل");
                } else {

                    $text.text("hide");
                }

            }


        });


    });

}
/*------------- #active_toggle_items--------------*/
$('.active_toggle_item').on('click', function () {

    let item = $(this),
        itemParent = $(this).closest(".active_toggle_items"),
        items = $('.active_toggle_item');

    if (itemParent.hasClass("only_active_item")) {

        itemParent.find(items).not(item).removeClass("active");
        item.toggleClass("active");

    } else if (item.hasClass("active_added_item")) {

        item.addClass("active");
    } else {

        item.toggleClass("active");
    }

});

/*------------- #General --------------*/
/*------------- #h-modal btns --------------*/

$(".h-modal").on("click", function () {

    let current_modal = $(this).attr("data-modal");
    $("." + current_modal).modal('show');

});
$(".toggle-modal-btn").click(function () {

    var this_modal = $(this).closest('.custom-modal');
    $(this_modal).modal('hide');

});
var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
  return new bootstrap.Tooltip(tooltipTriggerEl)
});


$('a[href="#"]:not(.normal-link)').click(function ($) {
        $.preventDefault();
    });


/*------------- #matchHeight --------------*/

$('.links-cols-area .items-rows .item-wrap .item-link').matchHeight({
    
    byRow: false
});
$('.exclusive-coupons-area .coupon-box-wrap .box-item').matchHeight({
    
    byRow: false
});
$('.categories-links-area .items-rows .item-wrap .item-link').matchHeight({
    
    byRow: false
});




/*------------- #navbar functions--------------*/


$("#navToggler").click(function () {

         $("#header").addClass("mobilePanelOpen");
         $("body").attr("id", "noScroll");
        
});
$("#mobileClose , .mobile-menu-overlay").click(function () {

         $("#header").removeClass("mobilePanelOpen");
         $("body").removeAttr("id"); 
});

/*** can use overlay css for search - panel ***/
$(".tool-link.nav-search-btn").click(function(){
        
        $("#header .mobile-menu-overlay").addClass("searchPanelOpen");
        
});
$("#closeSearchpopup , .mobile-menu-overlay").click(function(){
        
        $("#header .mobile-menu-overlay").removeClass("searchPanelOpen");
        $("#header .nav-search").removeClass("active");
});
/*** can use overlay css for search - panel ***/
    
$(".h-menu").click(function () {
         
         var current_dropdown = $(this).attr("data-target");

         if ($(this).hasClass('show')) {

             $(this).removeClass("show");
             $("." + current_dropdown).removeClass("show");
             
         }
         else {

             $(".h-menu").removeClass("show");
             $(this).addClass("show");

             $(".dropdown-list").removeClass("show");
             $("." + current_dropdown).addClass("show");

         }
         

     });
      
$(document).click(function (e) {

         if (!(($(e.target).closest('.dropdown-list').length > 0) ||

                 ($(e.target).closest('.h-menu').length > 0))) {

                    $(".h-menu").removeClass("show");
                    $(".dropdown-list").removeClass("show");
         }
             
     });

/*------------- #swiper --------------*/

$(".boxes-slider").each(function(index, element){
    var $this = $(this);
    $this.addClass("instance-" + index);
    $this.parent().find(".swiper-btn-prev").addClass("btn-prev-" + index);
    $this.parent().find(".swiper-btn-next").addClass("btn-next-" + index);
    function responsive_items(){
        
                if($this.hasClass('responsive-col-2')){

                    return 2;
                    
                }else if($this.hasClass('view__auto__mode')){

                    return "auto";
                }else{
                    
                    return 1;
                }
      };
    function free_mode(){
        
            if (window.matchMedia('(max-width: 575.98px)').matches){
                
                 if($this.hasClass('free__mode')){

                    return true ;
                    
                }else{
                    
                     return false ;
                }
                
            }
           
      };
  
    var swiper = new Swiper(".instance-" + index, {
        
        slidesPerView: 1,
        spaceBetween: 24,
        grabCursor: true,
        scrollbar: {
              el: ".swiper-scrollbar",
              hide: true,
            },
        a11y: false,
        freeMode: free_mode(),
        breakpoints: {
       
          0:{
            
            slidesPerView: responsive_items(),
            spaceBetween: 16,
          },
          576: {
            slidesPerView: 2,
           
          },
          768: {
            slidesPerView: 2,
            
            
          },
          992: {
            slidesPerView: 3,
            
          },
            
          1200: {
    
           slidesPerView: 4,
          }
            
         
        },
        navigation: {
          nextEl: ".btn-next-" + index ,
          prevEl: ".btn-prev-" + index ,
        },

    });
    
});



/*------------- #tabs functions --------------*/

$(function () {
    
    
	$(".tabs-content-area .tab-btn").click(function(){
          
        let current_tab = $(this).attr("data-target"),
            tabs_area =  $(this).closest('.tabs-content-area');
        
        $(this).parent().find('.tab-btn').removeClass("active");
        $(this).addClass("active");
        tabs_area.find('.tab-content').hide().removeClass("active");
    
        if($(this).hasClass("hide-items-tab")){
            
            tabs_area.find("."+current_tab+"_none").hide();
        }else{
            
            tabs_area.find(".hide_item").fadeIn();
        }
        
        $("."+current_tab).fadeIn();

     
        
    });
});

/*------------- #accordion   --------------*/



/*------------- #panel-responsive-items --------------*/

$(function(){
    
    $(".panel-responsive-btn").click(function(){
        
        let current_item = $(this).attr("data-target");
        if($(this).hasClass("panel-responsive-open")){
            
            $(".panel-responsive-item."+current_item).addClass("active");
            $("body").attr("id", "noScroll");
            
        }else{
            
            $(".panel-responsive-item."+current_item).removeClass("active");
            $("body").removeAttr("id"); 
        }
        
    });
    
    
});


/*------------- #copied__viewbox--------------*/
function CopyEvents() {
    var resultContainer = document.querySelectorAll(".copied__item");
    resultContainer.forEach(items => {

        items.addEventListener("click", () => {

            var textarea = document.createElement("textarea");
            textarea.readOnly = true;
            var element = items.innerText;
            textarea.value = element;
            document.body.appendChild(textarea);
            textarea.select();
            document.execCommand("copy");
            textarea.remove();


        });
    });

    $('.copied__viewbox').on('click', function () {

        let copiedBox = $(this),
            confirmCopied = $(this).find('.confirm__copied');

        copiedBox.addClass("copied__done");
        confirmCopied.addClass('active');
        copiedBox.closest(".box-item").addClass("active");
        setTimeout(function () {
            copiedBox.removeClass("copied__done");
            confirmCopied.removeClass('active');
            copiedBox.closest(".box-item").removeClass("active");
        }, 1500);

    });
}

CopyEvents();
    
  

 
$(".display_toggle_item").click(function(){
      
    let item = $(this),
        itemWrapper = $(this).closest(".toggle_item_wrapper"),
        itemParent = $(this).closest(".display_toggle_items"),
        itemsParent = $('.display_toggle_items');
    
    itemWrapper.find(itemsParent).not(itemParent).addClass("hide-item");    
    if(!item.hasClass("hide-item")){
                
        $(this).addClass("hide-item");
        itemParent.find(".hide-item").not($(this)).removeClass("hide-item");
                
    }else{
        
        $(this).removeClass("hide-item");
        itemParent.find(".hide-item").not($(this)).addClass("hide-item");
    }
    
});

/*------------- #checkOverflown--------------*/

$(function(){
    $('.scroll-list').each(function(){

        let item =$(this),
            scroll_width = $(this)[0].scrollWidth,
            client_width = $(this)[0].clientWidth;


        if(scroll_width > client_width){

            item.addClass("scrolled")
            
        }else{

            item.removeClass("scrolled");
            
        }
    });
});

/*------------- #loading-btn function  --------------*/

$('.loading-btn ').each(function(){
    
    var btn = $(this);
    btn.on("click" , function(){
        
        btn.addClass('active');
        setTimeout(function() {
          btn.removeClass('active')
        }, 1000);

    });
    
});

/*------------- #scroll-top btn   --------------*/

$(window).scroll(function() {
          
        if ($(this).scrollTop() > 200) {
            $('.scrollup').addClass("show")
        } else {
            $('.scrollup').removeClass("show");
            $('.scrollup').removeClass("active")

        }
    });

$('.scrollup').click(function(e){

    e.preventDefault(); 
    
    $(this).addClass('active');
    $('html,body').animate({

        scrollTop:0},1200);
});

/*------------- #show and hide password   --------------*/
   
$('.password-field .eye-icon').on('click' , function(){
       
        
       var password_input = $(this).parent().find("input");
         
       if(password_input.attr('type') === 'password'){
           
           password_input.attr('type' , 'text');
           $(this).addClass('hide');
           
       }else{
           
           password_input.attr('type' , 'password');
           $(this).removeClass('hide');
       }
          
          
    });

/*------------- #check flex-wrap  --------------*/

var wrappers = $('.flex__wrap'); 

if (wrappers.length) { 
        $(window)
            .on('resize', function() {
                wrappers.each(function() {
                    var prnt = $(this),
                        chldrn = prnt.children(':not(:first-child)'), 
                        frst = prnt.children().first();

                    chldrn.each(function(i, e) { $(e).toggleClass('flex-wrapped', $(e).offset().top != frst.offset().top); }); //element has wrapped
                    prnt.toggleClass('flex-wrapping', !!prnt.find('.flex-wrapped').length); 
                    frst.toggleClass('flex-wrapped', !!!chldrn.filter(':not(.flex-wrapped)').length); 
               });
            })
            .trigger('resize'); 
}


/*------------- 

***Notes***

It is preferable to repeat these functions through the backend Dev ,
Where these functions were made through Front End for the purpose of display and clarification only

--------------*/

// action 2 when clicking on any coupon-btn        
$(".activate-coupon").click(function(){
            
    $(this).addClass("hide-item");
    $(this).parent().find(".hide-item").not($(this)).removeClass("hide-item");
                
});

// action 2 when clicking on feedback btns  in coupon__modal 
$("#couponModal .code-feedback-wrap .action-item ").click(function(){
    
    let parent = $(this).closest(".code-feedback-wrap");
    
    parent.find(".q-wrap").hide();
    if($(this).hasClass("like-item")){
        
        parent.find(".feedback-text.yes").show();
    }else{
        
        parent.find(".feedback-text.no").show();
    }
    
}); 
