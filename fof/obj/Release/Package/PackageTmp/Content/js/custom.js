

// jQuery.noConflict()(function ($) {


//                 $(function() {
//                     $("#cabin_class").change(function() {
//                         $("#cabinseat").text($('option:selected', this).text() );
//                     });
//                 });

//             });

//jQuery.noConflict()(function ($) {
//    $(function () {
//        var dates = $("#DepDate,#RetDate").datepicker({
//            defaultDate: "+0w",
//            changeMonth: true,
//            changeYear: true,
//            numberOfMonths: 2,
//            minDate: 3,
//            maxDate: 330,
//            dateFormat: "dd/mm/yy",

//            onSelect: function (selectedDate) {
//                var option = this.id == "DepDate" ? "minDate" : "maxDate",
//                    instance = $(this).data("datepicker"),
//                    date = $.datepicker.parseDate(instance.settings.dateFormat || $.datepicker._defaults.dateFormat, selectedDate, instance.settings);
//                dates.not(this).datepicker("option", option, date);
//                let de1 = document.getElementById('DepDate').value;
//                document.getElementById('deptvale').innerHTML = de1;
//                let name1 = document.getElementById('RetDate').value;
//                document.getElementById('retvale').innerHTML = name1;
//            },
//            onClose: function () {
//                if (($("#RetDate").val().length < 1) & ($("#DepDate").val().length > 1)) {
//                    $("#RetDate").focus();
//                }
//            },
           
            
//        });
//    });
//});

jQuery.noConflict()(function ($) {
        $(function () {
            $("#txtFromDate").keyup(function() {
                var inputChecker = document.getElementById("txtFromDate");
            //blank spaces will be trimmed before text from the input field
            if ($.trim(inputChecker.value) == "") {
                document.getElementById("deptvale").innerHTML = ""; 
                inputChecker.value = "";
            } else {
                document.getElementById("deptvale").innerHTML = "Input right date";
            }
            });
        });
        $(function () {
            $("#txtToDate").keyup(function() {
                var inputChecker = document.getElementById("txtToDate");
            //blank spaces will be trimmed before text from the input field
            if ($.trim(inputChecker.value) == "") {
                document.getElementById("retvale").innerHTML = ""; 
                inputChecker.value = "";
            } else {
                document.getElementById("retvale").innerHTML = "Input right date";
            }
            });
        });
        });


jQuery.noConflict()(function ($) {
    window.addEventListener('scroll', 
      function(){
          let navbar = document.getElementById('menu-bar');

         
          if (window.pageYOffset >= 5){
            navbar.classList.add('sticky');
        }
    
        else{
            navbar.classList.remove('sticky');
        }
    
    });
});

//jQuery.noConflict()(function ($) {
//    var yourNavigation = $("#menu-bar");
//    stickyDiv = "sticky";
//    yourHeader = $('.headerbanner').height();

//    $(window).scroll(function () {
//        if ($(this).scrollTop() > yourHeader) {
//            yourNavigation.addClass(stickyDiv);
//        } else {
//            yourNavigation.removeClass(stickyDiv);
//        }
//    });
//});





//jQuery.noConflict()(function ($) {
//    if ($(window).innerWidth() > 1240) {
//        $(document).ready(function () {

//            $('.bxslider').bxSlider({
//                slideWidth: 400,
//                minSlides: 4,
//                maxSlides: 4,
//                moveSlides: 1,
//                slideMargin: 20,
//                controls: true,
//                pager: false,
//                speed: 500,
//                responsive: true,
//                auto: true
//            });
//        });
//    }
//    else if ($(window).innerWidth() >= 840 && $(window).innerWidth() <= 1239) {
//        $(document).ready(function () {

//            $('.bxslider').bxSlider({
//                slideWidth: 306,
//                minSlides: 3,
//                maxSlides: 3,
//                moveSlides: 1,
//                slideMargin: 5,
//                controls: true,
//                pager: false,
//                speed: 500,
//                responsive: true,
//                auto: true
//            });
//        });
//    }
//    else if ($(window).innerWidth() >= 601 && $(window).innerWidth() <= 839) {
//        $(document).ready(function () {

//            $('.bxslider').bxSlider({
//                slideWidth: 280,
//                minSlides: 2,
//                maxSlides: 2,
//                moveSlides: 1,
//                slideMargin: 5,
//                controls: true,
//                pager: false,
//                speed: 500,
//                responsive: true,
//                auto: true
//            });
//        });
//    }
//    else if ($(window).innerWidth() >= 310 && $(window).innerWidth() <= 600) {
//        $(document).ready(function () {

//            $('.bxslider').bxSlider({

//                minSlides: 1,

//                moveSlides: 1,

//                controls: true,
//                pager: false,
//                speed: 500,
//                responsive: true,
//                auto: true
//            });
//        });
//    }
//});//




jQuery.noConflict()(function ($) {

    $(".icon-bar").click(function (e) {
        $(".navmenu").animate({ width: "250px", left: "0px" });

    });



    $(document).ready(function () {
        $("#slidecut").click(function () {
            $(".navmenu").animate({ width: "250px", left: "-250px" });

        });
    });
});


 
jQuery.noConflict()(function ($) {
    $(document).on('click', '.btnpen', handleClick)

    function handleClick() {

        // Grab the id from the button
        const id = $(this).data('id');

        // Remove all the `show` classes from the details elements
        $('.tripwayhead').removeClass('show');

        // And then add that class back on to the details element
        // that corresponds to the id
        $(`.tripwayhead[data-id=${id}]`).addClass('show');
    }
});

jQuery.noConflict()(function ($) {
    $(document).click(function (e) {
        if (!$(e.target).hasClass("btnpen") && $(e.target).parents(".tripwayhead").length === 0) {
            $(".tripwayhead").removeClass('show');
        }
    });
});


jQuery.noConflict()(function ($) {
    let oneway = document.getElementById("lioo");
    let retunway = document.getElementById("retunway");

    $("#lioo").click(function () {
        $("#liro").text("One Way");
        $('.tripwayhead').removeClass('show');
    });
    $("#retunway").click(function () {
        $("#liro").text("Round Trip");
        $('.tripwayhead').removeClass('show');
    });



});



//function oneway() {


//    document.getElementById("returnDiv").style.display = "none";
//    document.getElementById('RetDate').innerHTML = '';



//}


//function return_type() {
//    document.getElementById("returnDiv").style.display = "";
//    var start = document.getElementById("DepDate").innerHTML;
//    document.getElementById("RetDate").innerHTML = start;

//}

//jQuery.noConflict()(function ($) {
//    $(document).ready(function () {
//        var Cabin = document.getElementById("dllclass");

//        if ('.Cabin' == 'Premium Economy') {

//            $('.Com').removeClass('active');
//            $('.Premium').addClass('active');
//            $('#dllclass').text('Premium Economy');

//        }
//        if ('.Cabin' == 'Business') {
//            $('.Com').removeClass('active');
//            $('.Business').addClass('active');
//            $('#dllclass').text('Business');

//        }
//        if ('.Cabin' == 'First Class') {
//            $('.Com').removeClass('active');
//            $('.First').addClass('active');
//            $('#dllclass').text('First Class');

//        }



//    });
//});



















jQuery.noConflict()(function ($) {
    let oneway = document.getElementById("lioo");
    let retunway = document.getElementById("retunway");
    
    $("#lioo").click(function(){
        $("#liro").text("One Way");
        $('.tripwayhead').removeClass('show');
    });
    $("#retunway").click(function(){
        $("#liro").text("Round Trip");
        $('.tripwayhead').removeClass('show');
    });

   

});

jQuery.noConflict()(function ($) {
    let Economy = document.getElementById("Economy");
    let Premiumeconomy = document.getElementById("Premiumeconomy");
    let Businessclass = document.getElementById("Businessclass");
    let Firstclass = document.getElementById("Firstclass");
    
    $("#Economy").click(function(){
        $("#dpdnClass").text("Economy");
        $('.tripwayhead').removeClass('show');
    });
    $("#Premiumeconomy").click(function(){
        $("#cabinseat").text("Premium Economy");
        $('.tripwayhead').removeClass('show');
    });

    $("#Businessclass").click(function(){
        $("#dpdnClass").text("Business Class");
        $('.tripwayhead').removeClass('show');
    });
    $("#Firstclass").click(function(){
        $("#dpdnClass").text("First Class");
        $('.tripwayhead').removeClass('show');
    });   
});

// jQuery.noConflict()(function ($) {
               

//     $(function() {
//         $("#cabin_class").change(function() {
//             $("#cabinseat").text($('option:selected', this).text() );
//         });
//     });

// });





/*----search result page css-----*/

jQuery.noConflict()(function ($) {
$(document).ready(function(){
    $(".modify-nav").click(function(){
      $(".resultsearch").slideToggle("slow");
    });
  });
});

jQuery.noConflict()(function ($) {
	$( function() {
		$( "#slider-range" ).slider({
			range: true,
			min: 0,
			max: 500,
			values: [ 0, 500 ],
			slide: function( event, ui ) {
				$( "#amount" ).val( "£" + ui.values[ 0 ] + " - £" + ui.values[ 1 ] );
			}
		});
		$( "#amount" ).val( "£" + $( "#slider-range" ).slider( "values", 0 ) +" To "+
			"£" + $( "#slider-range" ).slider( "values", 1 ) );
	} );

});

// jQuery.noConflict()(function() {
//     jQuery('#slider-time').slider({
//         range: true,
//         min: 0,
//         max: 1440,
//         step: 15,
//         values: [ 0, 1440 ],
//         slide: function( event, ui ) {
//             var hours1 = Math.floor(ui.values[0] / 60);
//             var minutes1 = ui.values[0] - (hours1 * 60);

//             if(hours1.length < 10) hours1= '0' + hours;
//             if(minutes1.length < 10) minutes1 = '0' + minutes;

//             if(minutes1 == 0) minutes1 = '00';

//             var hours2 = Math.floor(ui.values[1] / 60);
//             var minutes2 = ui.values[1] - (hours2 * 60);

//             if(hours2.length < 10) hours2= '0' + hours;
//             if(minutes2.length < 10) minutes2 = '0' + minutes;

//             if(minutes2 == 0) minutes2 = '00';

//             jQuery('#amount-time').val(hours1+':'+minutes1+' - '+hours2+':'+minutes2 );
//         }
//     });
// });

jQuery.noConflict()(function($){
  $(".sortedmain").click(function () {
    if ($(this).hasClass("active")) {
      $(".sortedmain").removeClass("active");
    }
    else {
      $(".sortedmain").removeClass("active");
      $(this).addClass("active");
    }
  });
});

jQuery.noConflict()(function($){
$(document).ready(function () {

    $("#openfm").click(function () {
        $("#openfrm").slideToggle(800);
    });
     $("#openfm1").click(function () {
        $("#openfrm1").slideToggle(800);
    });
});
});

jQuery.noConflict()(function($){
    $(document).ready(function () {
    
        $(".openresultflightdt").click(function () {
            $(".flightreultdeatails").slideToggle(800);
        });
        
    });
    });

 


 



//    jQuery.noConflict()(function($){
//function sticky_relocate() {
//    var window_top = jQuery(window).scrollTop();
//    var footer_top = jQuery("#fotpadm1").offset().top;
//    var div_top = jQuery('#before-sticky-sidebar').offset().top + jQuery('#before-sticky-sidebar').height();
//    var div_height = jQuery("#sticky-sidebar").height();

//    var padding = 20;  // tweak here or get from margins etc

//    if (window_top + div_height > footer_top - padding)
//        jQuery('#sticky-sidebar').css({ top: (window_top + div_height - footer_top + padding) * -1 })
//    else if (window_top > div_top) {
//        jQuery('#sticky-sidebar').addClass('stick');
//        jQuery('#sticky-sidebar').css({ top: 0 });
//    } else {
//        jQuery('#sticky-sidebar').removeClass('stick');
//    }
//}

//jQuery(document).ready(function () {
//    jQuery(window).scroll(sticky_relocate);
//    sticky_relocate();
//});

//    });



   




