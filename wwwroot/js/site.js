// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

$(document).ready(function () {

    //
    console.log("The DOM is fully loaded.");

    //variable creation
    var $myElement = $('#myElement');
    var $myButton = $('#myButton');


    $('#myButton').on('click', function () {
        alert("Button clicked!");
    });


});
