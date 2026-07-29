document.addEventListener('DOMContentLoaded', function() {
    var sidebar = document.querySelector('.sidebar');
    var toggleBtn = document.querySelector('.sidebar-toggle');

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener('click', function() {
            sidebar.classList.toggle('open');
        });
    }

    document.querySelectorAll('.nav-link').forEach(function(link) {
        if (link.pathname === window.location.pathname) {
            link.classList.add('active');
        }
    });
});
