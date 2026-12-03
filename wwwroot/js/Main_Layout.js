

// ================= THEME =================

function applyTheme(theme) {
    const html = document.documentElement;

    html.setAttribute("data-theme", theme);

    const themeIcon = document.getElementById("themeIcon");
    const themeText = document.getElementById("themeText");

    if (themeIcon && themeText) {
        if (theme === "dark") {
            themeIcon.className = "bi bi-sun-fill text-warning";
            themeText.textContent = "Light";
        } else {
            themeIcon.className = "bi bi-moon-stars-fill text-primary";
            themeText.textContent = "Dark";
        }
    }

    localStorage.setItem("theme", theme);
}

function toggleTheme() {
    const currentTheme =
        document.documentElement.getAttribute("data-theme");

    applyTheme(currentTheme === "dark" ? "light" : "dark");
}



function toggleLanguage() {
    const html = document.documentElement;
    const currentLang = html.getAttribute("lang") || "en";

    const newLang = currentLang === "en" ? "ar" : "en";

    html.setAttribute("lang", newLang);
    html.setAttribute("dir", newLang === "ar" ? "rtl" : "ltr");

    const langText = document.getElementById("langText");

    if (langText) {
        langText.textContent = newLang === "ar" ? "English" : "العربية";
    }

    localStorage.setItem("language", newLang);
}


document.addEventListener("DOMContentLoaded", function () {

    const savedTheme = localStorage.getItem("theme") || "light";
    const savedLanguage = localStorage.getItem("language") || "en";

    applyTheme(savedTheme);

    document.documentElement.setAttribute("lang", savedLanguage);
    document.documentElement.setAttribute(
        "dir",
        savedLanguage === "ar" ? "rtl" : "ltr"
    );

    const langText = document.getElementById("langText");

    if (langText) {
        langText.textContent =
            savedLanguage === "ar" ? "English" : "العربية";
    }

    document.getElementById("btnToggleTheme")
        ?.addEventListener("click", toggleTheme);

    document.getElementById("btnToggleLang")
        ?.addEventListener("click", toggleLanguage);
});
