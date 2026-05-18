// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", function () {
    const autoAlerts = document.querySelectorAll(".alert");

    autoAlerts.forEach(function (alertElement) {
        setTimeout(function () {
            if (bootstrap && bootstrap.Alert) {
                const alertInstance = bootstrap.Alert.getOrCreateInstance(alertElement);
                alertInstance.close();
            }
        }, 4000);
    });
});
