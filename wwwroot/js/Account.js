(function () {
    const root = document.documentElement;
    const saved = localStorage.getItem("eduhub-theme");
    if (saved) root.setAttribute("data-theme", saved);

    document.getElementById("themeToggle")?.addEventListener("click", () => {
        const next = root.getAttribute("data-theme") === "dark" ? "light" : "dark";
        root.setAttribute("data-theme", next);
        localStorage.setItem("eduhub-theme", next);
    });

    document.querySelectorAll(".toggle").forEach((btn) => {
        btn.addEventListener("click", () => {
            const input = btn.parentElement.querySelector("input");
            const show = input.type === "password";
            input.type = show ? "text" : "password";
            btn.querySelector("i").className = show ? "fa-regular fa-eye-slash" : "fa-regular fa-eye";
        });
    });
})();