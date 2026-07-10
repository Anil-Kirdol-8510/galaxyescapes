$(document).ready(function () {


    // Initialize the Date Range Picker
    $(function() {
        let startDate, endDate;

        $('#datepicker').daterangepicker({
            opens: 'center',
            autoApply: false, // Disable autoApply so the date range is not applied automatically
            locale: {
                format: 'MM/DD/YYYY',
                separator: ' to ',
            }
        }, function(start, end) {
            // Store the selected start and end date when a range is picked
            startDate = start;
            endDate = end;
            console.log("Selected range: " + start.format('YYYY-MM-DD') + " to " + end.format('YYYY-MM-DD'));
        });

        // Apply button click handler
        $('#applyButton').on('click', function() {
            if (startDate && endDate) {
                const formattedRange = startDate.format('MM/DD/YYYY') + ' to ' + endDate.format('MM/DD/YYYY');
                $('#datepicker').val(formattedRange); // Update the input field with the selected range
            } else {
                alert('Please select a date range first.');
            }
        });

        
    });





    // night dropdown jquery
    $(".hotel-search .search-b .common-dd.night-dd .radio-replace").click(function(){
      $(".hotel-search .search-b .common-dd.night-dd .radio-replace").removeClass("active");
      $(this).addClass("active");
        var labelValue = $(this).find("input[type=radio]").val(); 
        console.log(labelValue);
        $(".getvalue").val(labelValue + " Nights");  
        //$("#no_nights").val(labelValue);  
    });
    $("#no_nights").change(function(){
          $(".hotel-search .search-b .common-dd.night-dd .radio-replace").removeClass("active");
          var selectedValue = $(this).val(); 
          console.log(selectedValue);
         // $(".getvalue").val(selectedValue);  
          $(".getvalue").val(selectedValue + " Nights");  
    });

    $(".hotel-search .search-b .col.guest .ac_input").on("click", function(){
      $(".common-dd").removeClass("active");
      $(this).siblings(".common-dd").addClass("active");
    });
    $(".hotel-search .search-b .col.night .getvalue").on("click", function(){
      $(".common-dd").removeClass("active");
      $(this).siblings(".common-dd").addClass("active");
    });
    $("#spnroom").on("click", function(){
        $(".common-dd").removeClass("active");
        $(this).parent(".p-room").siblings(".common-dd").addClass("active");
      });

    $(".hotel-search .search-b .common-dd.night-dd .btn,.travelers-b .class-col .dont-btn,#updatepassenger,.hotel-search .search-b .common-dd .btn.cancelBtn").on("click", function(){
      $(".common-dd").removeClass("active");
    });

    $(".search-top").on("click", function(){
      $('html, body').animate({
            scrollTop: $(".hotel-search .search-b").offset().top -100
        }, 1000);
    });

    //* room add script//
    let roomCount = 1; // Default room count
    const maxRooms = 3; // Maximum number of rooms allowed
    const minRooms = 1; // Minimum number of rooms allowed

  // Update room visibility
  function updateRoomVisibility() {
    $(".room-r").each(function (index) {
      if (index + 1 <= roomCount) {
        $(this).addClass("active");
      } else {
        $(this).removeClass("active");
      }
    });
  }

  // Increment button functionality
  $("#increment-room").on("click", function () {
    if (roomCount < maxRooms) {
      roomCount++;
      $("#room-count").val(roomCount);
      updateRoomVisibility();
      updateButtonStates();
    } 
  });

  // Decrement button functionality
  $("#decrement-room").on("click", function () {
    if (roomCount > minRooms) {
      roomCount--;
      $("#room-count").val(roomCount);
      updateRoomVisibility();
      updateButtonStates();
    } 
  });

  function updateButtonStates() {
    if (roomCount >= maxRooms) {
        $("#increment-room").addClass("disable");
    } else {
        $("#increment-room").removeClass("disable");
    }

    if (roomCount <= minRooms) {
        $("#decrement-room").addClass("disable");
    } else {
        $("#decrement-room").removeClass("disable");
    }
}

  // Initial state
  updateRoomVisibility();
//* room add script//


    function roomchange() {
          $('#spnroom').text($('#roomno').val());
      }

    // Event handler for the Add buttons
    $('.add-btn').click(function () {
        var inputField = $(this).siblings('.value-input');
        var value = parseInt(inputField.val()) || 0;
        inputField.val(value + 1);
        if (value >= 0) {
            $(this).siblings("input").removeAttr("disabled");
        }
    });

    // Event handler for the Minimize buttons
    $('.minimize-btn').click(function () {
        var inputField = $(this).siblings('.value-input');
        var value = parseInt(inputField.val()) || 0;
        if (value > 0) {
            inputField.val(value - 1);
        }
        
    });


    $(".travelers-b .class-col li").on("click", function () {
        $(".travelers-b .class-col li").removeClass("active");
        var curtxt = $(this).text();
        $(this).addClass("active");
        $(".hotel-content .inputb .p-room span").text(curtxt);
    });

    $(".hotel-content .inputb.main-search").on("click", function () {
        $(this).find(".dd-box").slideDown();
    });
    $(".travelers-b .class-col .dont-btn").on("click", function (event) {
        event.stopPropagation();
        $(".dd-box").slideUp();
    });

    $("#datepicker").on("click", function(){
        $(".common-dd").removeClass("active");
    });

    $(".search-tab li a").on("click", function () {
        $(".search_widget").removeClass("active");
        $(".search-tab li a").removeClass("active");
        var cursttrs = $(this).attr("data-type");
        $(cursttrs).addClass("active");
        $(this).addClass("active");
    });

    function toggleChildDivs(containerSelector, inputSelector) {
        // Get the value of the input element
        var value = $(inputSelector).val();
    
        // Remove "active" class from all child-age elements
        $(`${containerSelector} .child-age`).removeClass("active");
    
        // Toggle classes based on the input value
        for (var i = 0; i < value; i++) {
            $(`${containerSelector} .child-age`).eq(i).addClass("active");
        }
    }
    
    // Event listeners for a specific instance
    $("#btnchildadd").on("click", function () {
        toggleChildDivs("#firstroom", "#childs");
        if ($("#childs").val() >= 4) {
            $("#btnchildadd").attr("disable", "");
            $("#btnchildadd").addClass("disable");
            $("#childs").val("4");
        }
    });
    
    $("#btnchildmin").on("click", function () {
        toggleChildDivs("#firstroom", "#childs");
        if ($("#childs").val() < 4) {
            $("#btnchildadd").removeAttr("disable", "");
            $("#btnchildadd").removeClass("disable");
        }
    });

    $("#btnchildadd1").on("click", function () {
        toggleChildDivs("#secondroom", "#childs1");
        if ($("#childs1").val() >= 4) {
            $("#btnchildadd1").attr("disable", "");
            $("#btnchildadd1").addClass("disable");
            $("#childs1").val("4");
        }
    });
    
    $("#btnchildmin1").on("click", function () {
        toggleChildDivs("#secondroom", "#childs1");
        if ($("#childs1").val() < 4) {
            $("#btnchildadd1").removeAttr("disable", "");
            $("#btnchildadd1").removeClass("disable");
        }
    });

    $("#btnchildadd2").on("click", function () {
        toggleChildDivs("#thirdroom", "#childs2");
        if ($("#childs2").val() >= 4) {
            $("#btnchildadd2").attr("disable", "");
            $("#btnchildadd2").addClass("disable");
            $("#childs2").val("4");
        }
    });
    
    $("#btnchildmin2").on("click", function () {
        toggleChildDivs("#thirdroom", "#childs2");
        if ($("#childs2").val() < 4) {
            $("#btnchildadd2").removeAttr("disable", "");
            $("#btnchildadd2").removeClass("disable");
        }
    });

    $("#roomno").change(function(){
          $(".hotel-search .search-b .common-dd.night-dd .radio-replace").removeClass("active");
          var selectedValue = $(this).val(); 
          if($(this).val() == "1"){
            $("#spnroom").text(selectedValue + " Room"); 
          }else{
            $("#spnroom").text(selectedValue + " Rooms"); 
          }
          
    });

    $("#updatepassenger").on("click", function(){
        var total = 0;
        
        $('.room-r.active .value-input').each(function () {
            total += parseInt($(this).val()) || 0;
        });
        $('#totalpassenger').val(total + " Passenger");

        let roomtl = $("#room-count").val();
        
        if ($("#room-count").val() === "1"){
            $("#spnroom").text(roomtl + " Room"); 
        }else{
            $("#spnroom").text(roomtl + " Rooms"); 
        }
    });

    $(".click-top").on("click", function(){
        var curdtatp = $(this).attr("data-type");
        if($(this).attr("data-type") == "#location-map"){
            $("#location-map").show();
        } else if($(this).attr("data-type") == "#hotelMoreAmenities"){
            $(".hotel-d-detail-p").addClass("active");
            $(".hotel-d-detail-p .description-readmore").text("Hide about this hotel");
        }
        $('html, body').animate({
              scrollTop: $(curdtatp).offset().top -100
          }, 1000);
      });

      $(".map-box .common-close").on("click", function(){
        $(this).closest(".map-box").slideUp();
      });


});