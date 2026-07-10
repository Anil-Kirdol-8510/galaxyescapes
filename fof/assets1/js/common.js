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