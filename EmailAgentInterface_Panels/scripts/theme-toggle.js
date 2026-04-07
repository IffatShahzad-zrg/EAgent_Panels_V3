////document.addEventListener('DOMContentLoaded', function () {
////    const toggleBtn = document.getElementById('nightModeToggle');
////    if (!toggleBtn) return;

////    const html = document.documentElement;

////    // Apply saved theme on load
////    const savedTheme = localStorage.getItem('nightMode');
////    if (savedTheme === 'true') {
////        html.setAttribute('data-theme', 'dark');
////    } else {
////        html.setAttribute('data-theme', 'light');
////    }

////    // Toggle theme on click
////    toggleBtn.addEventListener('click', function () {
////        const isDark = html.getAttribute('data-theme') === 'dark';
////        html.setAttribute('data-theme', isDark ? 'light' : 'dark');
////        localStorage.setItem('nightMode', (!isDark).toString());
////    });
////});



document.addEventListener('DOMContentLoaded', function () {
    const toggleBtn = document.getElementById('nightModeToggle');
    const html = document.documentElement;

    // Get saved theme
    const savedTheme = localStorage.getItem('nightMode');

    // Apply theme AND sync checkbox
    if (savedTheme === 'true') {
        html.setAttribute('data-theme', 'dark');
       
        toggleBtn.checked = true;
    } else {
        html.setAttribute('data-theme', 'light');
        
        toggleBtn.checked = false; 
    }

    // Toggle theme when checkbox changes
    toggleBtn.addEventListener('change', function () {
        if (toggleBtn.checked) {
            html.setAttribute('data-theme', 'dark');
            
            localStorage.setItem('nightMode', 'true');
        } else {
            html.setAttribute('data-theme', 'light');
            
            localStorage.setItem('nightMode', 'false');
        }
    });
});


