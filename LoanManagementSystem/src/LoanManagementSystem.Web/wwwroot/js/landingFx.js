export function initLandingFx() {
    initParallax();
    initMagneticButtons();
    initCounters();
}

function initParallax() {
    const scope = document.querySelector(".landing-page");
    const items = Array.from(document.querySelectorAll("[data-parallax]"));
    if (!scope || !items.length) return;

    let rafId = null;
    let targetX = 0;
    let targetY = 0;

    const render = () => {
        items.forEach((el) => {
            const depth = Number(el.getAttribute("data-depth") || "12");
            const x = (targetX * depth).toFixed(2);
            const y = (targetY * depth).toFixed(2);
            el.style.transform = `translate3d(${x}px, ${y}px, 0)`;
        });
        rafId = null;
    };

    scope.addEventListener("mousemove", (e) => {
        const rect = scope.getBoundingClientRect();
        const px = ((e.clientX - rect.left) / rect.width - 0.5) * 2;
        const py = ((e.clientY - rect.top) / rect.height - 0.5) * 2;
        targetX = px;
        targetY = py;
        if (!rafId) rafId = requestAnimationFrame(render);
    });
}

function initMagneticButtons() {
    const buttons = Array.from(document.querySelectorAll(".landing-page .magnetic-btn"));
    buttons.forEach((btn) => {
        const strength = 10;
        btn.addEventListener("mousemove", (e) => {
            const rect = btn.getBoundingClientRect();
            const x = e.clientX - rect.left - rect.width / 2;
            const y = e.clientY - rect.top - rect.height / 2;
            btn.style.transform = `translate(${(x / rect.width) * strength}px, ${(y / rect.height) * strength}px)`;
        });
        btn.addEventListener("mouseleave", () => {
            btn.style.transform = "translate(0, 0)";
        });
    });
}

function initCounters() {
    const counters = Array.from(document.querySelectorAll("[data-counter]"));
    if (!counters.length) return;

    const runCounter = (el) => {
        if (el.dataset.done === "1") return;
        el.dataset.done = "1";

        const target = Number(el.getAttribute("data-target") || "0");
        const prefix = el.getAttribute("data-prefix") || "";
        const suffix = el.getAttribute("data-suffix") || "";
        const format = el.getAttribute("data-format") || "number";
        const duration = 1100;
        const start = performance.now();

        const step = (now) => {
            const p = Math.min(1, (now - start) / duration);
            const eased = 1 - Math.pow(1 - p, 3);
            const current = Math.floor(target * eased);

            let text = `${current}`;
            if (format === "compact") {
                if (current >= 1000) text = `${Math.round(current / 1000)}K`;
            }
            if (format === "percent1") {
                text = (current / 100).toFixed(2);
            }

            el.textContent = `${prefix}${text}${suffix}`;
            if (p < 1) requestAnimationFrame(step);
        };

        requestAnimationFrame(step);
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
            if (entry.isIntersecting) runCounter(entry.target);
        });
    }, { threshold: 0.4 });

    counters.forEach((el) => observer.observe(el));
}
