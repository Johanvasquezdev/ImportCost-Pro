// app-shell.js - Vanilla JS para Sidebar + Dark Mode

(function () {
    const body = document.getElementById('app-body');
    const sidebar = document.getElementById('sidebar');
    const overlay = document.getElementById('sidebar-overlay');
    const mobileBtn = document.getElementById('mobile-menu-btn');
    const closeBtn = document.getElementById('sidebar-close-btn');
    const themeBtn = document.getElementById('theme-toggle');

    // ---- DARK MODE INIT ----
    function applyTheme(theme) {
        if (theme === 'dark') {
            body.classList.add('dark');
            if (themeBtn) themeBtn.innerHTML = '<i class="bi bi-moon-stars-fill"></i>';
        } else {
            body.classList.remove('dark');
            if (themeBtn) themeBtn.innerHTML = '<i class="bi bi-sun-fill"></i>';
        }
        localStorage.setItem('theme', theme);
    }

    // Check saved theme or system preference
    var saved = localStorage.getItem('theme');
    if (saved) {
        applyTheme(saved);
    } else if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
        applyTheme('dark');
    } else {
        applyTheme('light');
    }

    // Toggle dark mode
    if (themeBtn) {
        themeBtn.addEventListener('click', function () {
            var isDark = body.classList.contains('dark');
            applyTheme(isDark ? 'light' : 'dark');
        });
    }

    // ---- SIDEBAR MOBILE TOGGLE ----
    function openSidebar() {
        if (!sidebar) return;
        sidebar.classList.add('is-open');
        overlay.classList.add('is-visible');
        document.body.style.overflow = 'hidden';
    }

    function closeSidebar() {
        if (!sidebar) return;
        sidebar.classList.remove('is-open');
        overlay.classList.remove('is-visible');
        document.body.style.overflow = '';
    }

    if (mobileBtn) mobileBtn.addEventListener('click', openSidebar);
    if (closeBtn) closeBtn.addEventListener('click', closeSidebar);
    if (overlay) overlay.addEventListener('click', closeSidebar);

    // Close sidebar on resize to desktop
    window.addEventListener('resize', function () {
        if (window.innerWidth >= 768) {
            closeSidebar();
        }
    });

    // ---- SIDEBAR COLLAPSE TOGGLE ----
    const collapseBtn = document.getElementById('sidebar-collapse-btn');
    
    function setSidebarCollapsed(collapsed) {
        if (collapsed) {
            body.classList.add('sidebar-collapsed');
            if (collapseBtn) collapseBtn.innerHTML = '<i class="bi bi-chevron-double-right"></i>';
        } else {
            body.classList.remove('sidebar-collapsed');
            if (collapseBtn) collapseBtn.innerHTML = '<i class="bi bi-chevron-double-left"></i>';
        }
        localStorage.setItem('sidebar-collapsed', collapsed ? 'true' : 'false');
    }

    var savedCollapse = localStorage.getItem('sidebar-collapsed');
    if (savedCollapse === 'true') {
        setSidebarCollapsed(true);
    } else {
        setSidebarCollapsed(false);
    }

    if (collapseBtn) {
        collapseBtn.addEventListener('click', function () {
            var isCollapsed = body.classList.contains('sidebar-collapsed');
            setSidebarCollapsed(!isCollapsed);
        });
    }
})();
