document.addEventListener('DOMContentLoaded', function () {
    // Theme toggle persistence
    const html = document.documentElement;
    const themeToggle = document.getElementById('adminThemeToggle');
    const themeIcon = document.getElementById('adminThemeIcon');

    function applyTheme(theme) {
        html.setAttribute('data-theme', theme);
        localStorage.setItem('eduhub-admin-theme', theme);
        if (themeIcon) {
            themeIcon.className = theme === 'dark' ? 'bi bi-sun-fill text-warning' : 'bi bi-moon-stars-fill';
        }
    }

    const savedTheme = localStorage.getItem('eduhub-admin-theme') || 'light';
    applyTheme(savedTheme);

    if (themeToggle) {
        themeToggle.addEventListener('click', function () {
            const current = html.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
            applyTheme(current === 'dark' ? 'light' : 'dark');
        });
    }

    // Mobile sidebar drawer
    const sidebar = document.getElementById('adminSidebar');
    const backdrop = document.getElementById('adminBackdrop');
    const openBtn = document.getElementById('openSidebarBtn');
    const closeBtn = document.getElementById('closeSidebarBtn');

    function setSidebar(open) {
        if (!sidebar || !backdrop) return;
        sidebar.classList.toggle('open', open);
        backdrop.classList.toggle('show', open);
    }

    if (openBtn) openBtn.addEventListener('click', () => setSidebar(true));
    if (closeBtn) closeBtn.addEventListener('click', () => setSidebar(false));
    if (backdrop) backdrop.addEventListener('click', () => setSidebar(false));
});
