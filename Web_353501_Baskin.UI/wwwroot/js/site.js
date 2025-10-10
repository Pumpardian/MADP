$(document).ready(function () {
    $('.page-link').on('click', function (e) {
        e.preventDefault();
        var url = $(this).attr('href');
        $('#itemContainer').load(url + ' #itemContainer > *', function (response, status, xhr) {});
    });
});