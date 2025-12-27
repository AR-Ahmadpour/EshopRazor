$(document).ready(function () {

    // Load cart count automatically
    $.get("/Cart?handler=Count", function (data) {
        $("#cart-count").text(data);
    });

});
