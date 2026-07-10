$(function () {
    $('#featuredflight').owlCarousel({
        items: 3,
        loop: true,
        margin: 30,
        nav: true,
        navText: ["<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'><path d='M11.67 3.87L9.9 2.1 0 12l9.9 9.9 1.77-1.77L3.54 12z'/><path fill='none' d='M0 0h24v24H0z'/></svg>", "<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24'><path d='M5.88 4.12L13.76 12l-7.88 7.88L8 22l10-10L8 2z'/><path fill='none' d='M0 0h24v24H0z'/></svg>"],
        responsiveClass: true,
        responsive: {
            0: {
                items: 1
            },
            480: {
                items: 1
            },
            768: {
                items: 2,
                margin: 15,

            },
            1024: {
                items: 2,
                margin: 60,
            },
            1200: {
                items: 3
            }
        }
    });
});


//Flight Date Picker


function returndate() {
    $("#flightreturndate").caleran({
        //startDate: $("#departdate_hidden").val(),
        singleDate: true,
        showHeader: false,
        showFooter: false,
        startEmpty: true,
        minDate: $("#departdate_hidden").val(),
        enableMonthSwitcher: false,
        enableYearSwitcher: false,
        format: "DD MMM, ddd",
        enableKeyboard: false,
        autoCloseOnSelect: true,
        showOn: ["bottom" | "center"], autoAlign: false,
        oneCalendarWidth: [320], calendarCount: 1,
        prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
        nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
        onbeforeshow: function (instance) {
            //$("#flightreturndate").val("");
        },

        onafterselect: function (instance, start, end) {
            $("#roundtrip").prop("checked", true);
        }
    });

}

$("#flightreturndate").on("click", function () {
    var triptype = parseInt($('input:radio[name=triptype]:checked').val());
    if (triptype = 1) {
        //$("#flightreturndate").data("caleran").reDrawCalendars();
        returndate();
    }
});



$("#flightdepartdate").caleran({
    singleDate: true,
    showHeader: false,
    showFooter: false,
    startEmpty: false,
    minDate: moment(),
    enableMonthSwitcher: false,
    enableYearSwitcher: false,
    format: "DD MMM, ddd",
    enableKeyboard: false,
    autoCloseOnSelect: true,
    showOn: ["bottom" | "left"], autoAlign: false,
    oneCalendarWidth: [320], calendarCount: 1,
    prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
    nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
    onafterselect: function (instance, start, end) {
        $("#departdate_hidden").val($("#flightdepartdate").val());
        var isChecked = $('#roundtrip').prop('checked');
        if (!isChecked) {
            return false;
        }

        else {
            returndate();
        }


    }
});



$(window).on('load', function () {
    $("#departdate_hidden").val($("#flightdepartdate").val());
    $("#multicityhiddendate1").val($("#multicitydate1").val());
    $("#multicityhiddendate2").val($("#multicitydate2").val());
    $("#multicityhiddendate3").val($("#multicitydate3").val());
    $("#multicityhiddendate4").val($("#multicitydate4").val());
});
//MultiCity  DatePicker

function multicitydate4() {
    $("#multicitydate4").caleran({
        singleDate: true,
        showHeader: false,
        showFooter: false,
        startEmpty: false,
        startdate: $("#multicityhiddendate3").val(),
        minDate: $("#multicityhiddendate3").val(),
        enableMonthSwitcher: false,
        enableYearSwitcher: false,
        format: "DD MMM, ddd",
        enableKeyboard: false,
        autoCloseOnSelect: true,
        showOn: ["bottom" | "left"], autoAlign: false,
        oneCalendarWidth: [320], calendarCount: 1,
        prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
        nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
        onafterselect: function (instance, start, end) {
            $("#multicityhiddendate4").val($("#multicitydate4").val());
        }
    });
};

function multicitydate3() {
    $("#multicitydate3").caleran({
        singleDate: true,
        showHeader: false,
        showFooter: false,
        startEmpty: false,
        startdate: $("#multicityhiddendate2").val(),
        minDate: $("#multicityhiddendate2").val(),
        enableMonthSwitcher: false,
        enableYearSwitcher: false,
        format: "DD MMM, ddd",
        enableKeyboard: false,
        autoCloseOnSelect: true,
        showOn: ["bottom" | "left"], autoAlign: false,
        oneCalendarWidth: [320], calendarCount: 1,
        prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
        nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
        onafterselect: function (instance, start, end) {
            $("#multicityhiddendate3").val($("#multicitydate3").val());
            multicitydate4();
        }
    });
};

function multicitydate2() {
    $("#multicitydate2").caleran({
        singleDate: true,
        showHeader: false,
        showFooter: false,
        startEmpty: false,
        startdate: $("#multicityhiddendate1").val(),
        minDate: $("#multicityhiddendate1").val(),
        enableMonthSwitcher: false,
        enableYearSwitcher: false,
        format: "DD MMM, ddd",
        enableKeyboard: false,
        autoCloseOnSelect: true,
        showOn: ["bottom" | "left"], autoAlign: false,
        oneCalendarWidth: [320], calendarCount: 1,
        prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
        nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
        onafterselect: function (instance, start, end) {
            $("#multicityhiddendate2").val($("#multicitydate2").val());
            multicitydate3();
        }
    });
};


$("#multicitydate1").caleran({
    singleDate: true,
    showHeader: false,
    showFooter: false,
    startEmpty: false,
    minDate: moment(),
    enableMonthSwitcher: false,
    enableYearSwitcher: false,
    format: "DD MMM, ddd",
    enableKeyboard: false,
    autoCloseOnSelect: true,
    showOn: ["bottom" | "left"], autoAlign: false,
    oneCalendarWidth: [320], calendarCount: 1,
    prevMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M13.7 19.7L6.6 12l7.1-7.7c.6-.6 1.7-.2 1.7.7v14c0 .9-1.1 1.4-1.7.7z'></path></svg>"],
    nextMonthIcon: ["<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24' width='24' height='24' class='bpk-calendar-nav_bpk-calendar-nav__icon__39Xh1' style='width: 1.5rem; height: 1.5rem;'><path d='M9.9 19.7L17 12 9.9 4.4c-.7-.7-1.7-.2-1.7.7v14c0 .8 1 1.3 1.7.6z'></path></svg>"],
    onafterselect: function (instance, start, end) {
        $("#multicityhiddendate1").val($("#multicitydate1").val());

        multicitydate2();
    }
});


$(function () {
    $('input:radio[name="triptype"]').change(function () {


        if (this.checked && this.value == '1') {
            $("#flightreturndate").val("");
            $("#flightreturndate").data("caleran").clearInput();

            $("#flightreturndate").on("click", function () {
                $("#flightreturndate").data("caleran").reDrawCalendars();
                returndate();
            });
            $("#searchboexs").removeClass("multicityactive");
        }

        else if (this.checked && this.value == '2') {
            returndate();
            $("#searchboexs").removeClass("multicityactive");
        }

        else if (this.checked && this.value == '3') {
            multicitydate2();
            multicitydate3();
            multicitydate4();

            $("#searchboexs").addClass("multicityactive");
        }

    });
});

$("#addflight").on("click", function () {
    var rowcount = $("#searchboexs").attr("data-multicity");
    if (rowcount == 2) {
        $("#multicityrow3").show();
        $("#searchboexs").attr("data-multicity", 3);
        $("#multicityrow2 .removemulticity").hide();
    }
    if (rowcount == 3) {
        $("#multicityrow4").show();
        $("#multicityrow3 .removemulticity").hide();
        $("#addflight").addClass("inactive");
    }

});

$(".removemulticity").on("click", function () {
    var rowcount = $("#searchboexs").attr("data-multicity");
    if (rowcount == 3) {
        $("#multicityrow4").hide();
        $("#searchboexs").attr("data-multicity", 2);
        $("#multicityrow3 .removemulticity").show();
        $("#addflight").removeClass("inactive");
        return
    }
    else if (rowcount == 2) {
        $("#multicityrow3").hide();
        $("#multicityrow2 .removemulticity").show();
    }
});

$("#removeflight2").on("click", function () {
    $("#searchboexs").removeClass("multicityactive");
    $("#oneway").prop("checked", true);
})

function closepaxdropdown() {
    $("#paxselect").find(".dropdown-menu").removeClass('show');
}


$("input:radio[name='airlineclass']").change(function () {

    var airlineclass = $(this).val();

    $("#airline_class_dropdown span").html(airlineclass);
    $("#airline_class_select").find(".dropdown-menu").removeClass("show");


});

$(function () {

    $.ajax({
        url: "airport.xml",
        dataType: "xml",

        success: function (xmlResponse) {

            // Highlight the selected text
            $.extend($.ui.autocomplete.prototype, {
                _renderItem: function (ul, item) {
                    var term = this.element.val(),
                    regex = new RegExp('(' + term + ')', 'gi');
                    html = item.label.replace(regex, "<b>$&</b>");
                    return $("<li></li>")
                        .data("item.autocomplete", item)
                        .append($("<a></a>").html(html))
                        .appendTo(ul);
                }
            });

            // Finds all the elements named "code" then return the specific elements
            var data = $("Airport", xmlResponse).map(function () {

                return {
                    label: ("<span class='airportname'>" + $.trim($("ct", this).text())) + " - " + $("ac", this).text() + "</span>" + " <small class='_right'>" + " <span class='countrycode'>" + $("cn", this).text() + "</span>" + "<span class='flag-icon flag-icon-" + $("cc", this).text().toLowerCase() + "'></span>" + "</small> ",
                    value: ($.trim($("ct", this).text())) + " - (" + $("ac", this).text() + ")",
                    cc: $("cc", this).text(),
                    ct: $("cn", this).text()
                };





            }).get();

            $("#flightdepartcity").autocomplete({
                source: data,
                minLength: 3,
                select: function (event, ui) {
                    $("#airport1").val(ui.item.value);
                },
                appendTo: $("#departairportappend")
            });

            $("#flightreturncity").autocomplete({
                source: data,
                minLength: 3,
                select: function (event, ui) {
                    $("#airport1").val(ui.item.value);
                },
                appendTo: $("#returnairportappend")
            });

        } //function
    }); //ajax
});   //window
