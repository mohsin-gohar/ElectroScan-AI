// Mobile nav handled via CSS toggle; placeholder for future enhancements.
document.addEventListener('DOMContentLoaded', function () {
    // Auto-dismiss alerts after 6s
    document.querySelectorAll('.alert').forEach(function (el) {
        setTimeout(function () { el.style.opacity = '0'; el.style.transition = 'opacity .5s'; }, 6000);
    });
});
