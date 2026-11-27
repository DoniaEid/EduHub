
const $ = id => document.getElementById(id);
const NAMES = ["Basic info", "Content", "Pricing", "Publish"];
let cur = 1;


function drawSteps() {
    $("steps").innerHTML = NAMES.map((n, i) => {
        const k = i + 1;
        const c = k == cur ? "on" : k < cur ? "done" : "";

        return `
            <div class="s ${c}" data-k="${k}">
                <b>${k < cur ? "✓" : k}</b>${n}
            </div>
            ${k < 4 ? `<hr class="${k < cur ? "dn" : ""}">` : ""}`;
    }).join("");

    document.querySelectorAll(".s.done").forEach(s => {
        s.onclick = () => go(+s.dataset.k);
    });
}


function go(n) {
    cur = n;

    document.querySelectorAll(".pane[data-step]").forEach(p => {
        p.hidden = +p.dataset.step != n;
    });

    $("back").hidden = n == 1;
    $("next").innerHTML = n == 4 ? "Submit for review" : "Save & continue";

    drawSteps();
    window.scrollTo({ top: 0, behavior: "smooth" });
}


$("next").onclick = () => {
    if (cur < 4) go(cur + 1);
};

$("back").onclick = () => go(cur - 1);


go(1);
lucide.createIcons();