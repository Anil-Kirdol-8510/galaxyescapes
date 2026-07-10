// JavaScript source code

$(".paxTypeWrapper  .dropdown-menu").click(function (event) {
    event.stopPropagation();
});


$("#paxselect").find(".dropdown-menu").click(function (event) {
    event.stopPropagation();
});

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})



$(function () {
    $(window).scroll(function () {
        var aTop = $('.header').height();
        var scroll = $(window).scrollTop();


        if (!$(".header").hasClass("nofixed") && (scroll >= aTop)) {
            $('.header').addClass("fixed");
        }

        else {
            $('.header').removeClass("fixed");
        }
    });
});

function menunav() {
       $("body").addClass("_mnavactive");
}

$('body').click(function (e) {
 
    if (e.target.id == "MobileNavinner" || e.target.id == "menutrigger" || e.target.id == "menutriggerspan" || e.target.id == "menutriggerspan1" || e.target.id == "menutriggerspan2" || e.target.id == "menutriggerspan3") {
       
       return false;
     
    }

    else {
        $("body").removeClass("_mnavactive");
    }
       
});


function showloginbox() {
    $("#forgetpassword").hide();
    $("#creataccount").hide();
    $("#signin").show();
    $("#loginmodal").modal({
    show: true,
    backdrop: 'static',
    keyboard: false
    });
}

function creataccount() {
    
    $("#signin").hide();
    $("#forgetpassword").hide();
    $("#creataccount").show();
    $("#loginmodal").modal({
        show: true,
    backdrop: 'static',
    keyboard: false
    });
}

function showlogin() {
    $("#forgetpassword").hide();
    $("#creataccount").hide();
    $("#signin").show();
}

function showcreataccount() {
    $("#forgetpassword").hide();
    $("#signin").hide();
    $("#creataccount").show();
  
}



function forgetpassword() {
    
    $("#signin").hide();
    $("#creataccount").hide();
    $("#forgetpassword").show();
    
}


$('.selectpicker').selectpicker();



	// filter area
	if ($(window).width() <= 950) { 
		$("#filter").addClass("filter-res-container");		 
	}
	$("#filterShowHide").click(function () {
            $("body").css({ height: "100%", width: "100%", overflow: "hidden", position: "fixed" });
            $("#bgOverlay").show();
            $("#filter").addClass("fopened");
        });
		$("#clear_filter").on("click", function () {
            $("#bgOverlay ").hide();
            $("body").css({ height: "100%", width: "100%", overflow: "", position: "" });
            $("#filter").removeClass("fopened");
        });
		// sorting area
		/*if ($(window).width() <= 768) { 
			$("#sorting").addClass("sorting-res-container");
		}
		$("#sortShowHide").click(function () {
            $("body").css({ height: "100%", width: "100%", overflow: "hidden", position: "fixed" });
            $("#bgOverlay").show();
            $("#sorting").addClass("fopened");
        });
		$("#clear_sorting").on("click", function () {
            $("#bgOverlay ").hide();
            $("body").css({ height: "100%", width: "100%", overflow: "", position: "" });
            $("#sorting").removeClass("fopened");
        });*/
			if ($(window).width() <= 768) { 
				$("#sorting").addClass("dropdown-section");
			}
			$("#sortShowHide").on("click", function() {
				$("#sorting").addClass("opened");				
			});
			$("#clear_sorting").on("click", function() {
				$("#sorting").removeClass("opened");				
			});
		
		//Inner Filter area
		if ($(window).width() < 950) {
			  vpwindow = $(window).height();
			  dvfilter = vpwindow - 111;
         	$("#filterinner").css("max-height", dvfilter + "px");
        }
		else{
			$("#filterinner").css("max-height", "100%");
		}	
		// Gallery carousel
		var owl = $("#hotel-gallery");
                owl.owlCarousel({
                autoPlay: false,
				nav: true,
				singleItem : true,
				items: 1,
                slideSpeed : 1000,
				paginationSpeed : 800,
				rewindSpeed : 1000,
				navText: [ '', '' ],
                navigation: true,
                touchDrag: false,
                mouseDrag: true,
                pagination: false,
				autoHeight : false,
				navContainerClass: 'owl-nav',
				navClass: [ 'owl-prev', 'owl-next' ],
				dots: false,
            });
			$(".owl-prev").addClass("fa fa-chevron-left");
			$(".owl-next").addClass("fa fa-chevron-right");
			
			$("#hd-button").on("click",function(){ 
				$("#hotel-details-area").slideToggle('400');
			});
			$("#fd-button").on("click",function(){ 
				$("#flight-details-area").slideToggle('400');
			});
			
			//filter toggle section
			$("#rating_filter").on("click",function(){
				$("#rating_details").slideToggle('slow', function (){
					if($("#rating_filter i").hasClass('fa-angle-up'))
					{
						$("#rating_filter i").removeClass('fa fa-angle-up').addClass('fa fa-angle-down');
					}
					else{
						$("#rating_filter i").removeClass('fa fa-angle-down').addClass('fa fa-angle-up');
					}				
				});
		 	});

			$("#search_filter").on("click",function(){
				$("#search_hotel").slideToggle('slow', function (){
					if($("#search_filter i").hasClass('fa-angle-up'))
					{
						$("#search_filter i").removeClass('fa fa-angle-up').addClass('fa fa-angle-down');
					}
					else{
						$("#search_filter i").removeClass('fa fa-angle-down').addClass('fa fa-angle-up');
					}				
				});
		 	});

			$("#price_filter").on("click",function(){
				$("#price_details").slideToggle('slow', function (){
					if($("#price_filter i").hasClass('fa-angle-up'))
					{
						$("#price_filter i").removeClass('fa fa-angle-up').addClass('fa fa-angle-down');
					}
					else{
						$("#price_filter i").removeClass('fa fa-angle-down').addClass('fa fa-angle-up');
					}				
				});
		 	});
			$("#areas_filter").on("click",function(){
				$("#areas_details").slideToggle('slow', function (){
					if($("#areas_filter i").hasClass('fa-angle-up'))
					{
						$("#areas_filter i").removeClass('fa fa-angle-up').addClass('fa fa-angle-down');
					}
					else{
						$("#areas_filter i").removeClass('fa fa-angle-down').addClass('fa fa-angle-up');
					}				
				});
		 	});
			
			// modify search engine
			$("#divModifySearch").on("click", function () {
                $("#divSearchEng").slideToggle('400');
            });
			
});

// tooltip
	/*$(function () {
	  $('[data-toggle="tooltip"]').tooltip();
	  $('[data-toggle="tooltip"]').on('shown.bs.tooltip', function () {
			$('.tooltip').addClass('animated wobble');
		})
	});*/
	
//resize function

	$( window ).resize(function() {
		if ($(window).width() <= 950) { 
			$("#filter").addClass("filter-res-container");			
		}
		else{
			$("#filter").removeClass("filter-res-container");
		}
		if ($(window).width() < 950) {
          vpwindow = $(window).height();
          dvfilter = vpwindow - 111;
         	$("#filterinner").css("max-height", dvfilter + "px");
        }
		else{
			$("#filterinner").css("max-height", "100%");
		}	
		$("#filterShowHide").click(function () {
            $("body").css({ height: "100%", width: "100%", overflow: "hidden", position: "fixed" });
            $("#bgOverlay").show();
            $("#filter").addClass("fopened");
        });
		$("#clear_filter").on("click", function () {
            $("#bgOverlay ").hide();
            $("body").css({ height: "100%", width: "100%", overflow: "", position: "" });
            $("#filter").removeClass("fopened");
        });
		
		if ($(window).width() <= 768) { 
				$("#sorting").addClass("dropdown-section");
			}
			else{
				$("#sorting").removeClass("dropdown-section");
			}
			$("#sortShowHide").on("click", function() {
				$("#sorting").addClass("opened");				
			});
			$("#clear_sorting").on("click", function() {
				$("#sorting").removeClass("opened");				
			});
		
		/*if ($(window).width() <= 768) { 
			$("#sorting").addClass("sorting-res-container");
		}
		else{
			$("#sorting").removeClass("sorting-res-container");
			}
		$("#sortShowHide").click(function () {
            $("body").css({ height: "100%", width: "100%", overflow: "hidden", position: "fixed" });
            $("#bgOverlay").show();
            $("#sorting").addClass("fopened");
        });
		$("#clear_sorting").on("click", function () {
            $("#bgOverlay ").hide();
            $("body").css({ height: "100%", width: "100%", overflow: "", position: "" });
            $("#sorting").removeClass("fopened");
        });*/
	});
