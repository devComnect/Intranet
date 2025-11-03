$(document).ready(function() {
    $('#botaoLogin').click(function() {
        $('#loginContainer').load('/Account/LoginPartial');
    });
});
