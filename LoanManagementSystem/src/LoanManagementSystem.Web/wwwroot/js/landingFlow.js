export function initLandingFlow() {
    const pageRoot = document.querySelector(".landing-page");
    const progressBar = document.querySelector("[data-landing-scroll-progress]");

    const updatePageProgress = () => {
        if (!pageRoot || !progressBar) return;
        const rect = pageRoot.getBoundingClientRect();
        const viewport = window.innerHeight || document.documentElement.clientHeight;
        const total = Math.max(1, rect.height - viewport);
        const traveled = Math.min(total, Math.max(0, -rect.top));
        const pct = (traveled / total) * 100;
        progressBar.style.width = `${pct}%`;
    };

    updatePageProgress();
    window.addEventListener("scroll", updatePageProgress, { passive: true });

    const section = document.querySelector(".journey-flow");
    if (!section) return;

    const cards = Array.from(section.querySelectorAll("[data-journey-card]"));
    const dots = Array.from(section.querySelectorAll("[data-journey-dot]"));
    const progress = section.querySelector("[data-journey-progress]");

    if (!cards.length || !dots.length) return;

    const setActive = (index) => {
        cards.forEach((card, i) => {
            card.classList.toggle("is-active", i === index);
        });

        dots.forEach((dot, i) => {
            dot.classList.toggle("is-active", i <= index);
        });

        if (progress) {
            const pct = cards.length > 1 ? (index / (cards.length - 1)) * 100 : 100;
            progress.style.height = `${pct}%`;
        }
    };

    setActive(0);

    const observer = new IntersectionObserver(
        (entries) => {
            let nextIndex = -1;
            let bestRatio = 0;

            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                const idx = Number(entry.target.getAttribute("data-journey-card"));
                if (entry.intersectionRatio >= bestRatio) {
                    bestRatio = entry.intersectionRatio;
                    nextIndex = idx;
                }
            });

            if (nextIndex >= 0) {
                setActive(nextIndex);
            }
        },
        {
            root: null,
            threshold: [0.2, 0.45, 0.7],
            rootMargin: "-22% 0px -40% 0px"
        }
    );

    cards.forEach((card) => observer.observe(card));
}
