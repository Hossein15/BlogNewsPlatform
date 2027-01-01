document.addEventListener("click", function (event) {
    const trigger = event.target.closest("[data-confirm]");
    if (trigger && !window.confirm(trigger.getAttribute("data-confirm"))) {
        event.preventDefault();
    }
});

document.addEventListener("DOMContentLoaded", function () {
    const year = document.getElementById("admin-current-year");
    if (year) {
        year.textContent = String(new Date().getFullYear());
    }
});