// Document-level shortcuts: Escape closes modals, 1-6 pick a partition.
window.appKeyboard = {
    register(dotNetRef) {
        if (this.listener) document.removeEventListener('keydown', this.listener);
        this.listener = e => {
            if (e.ctrlKey || e.metaKey || e.altKey || e.repeat) return;
            const typing = e.target instanceof Element && e.target.closest('input:not([type=checkbox]), textarea, select');
            if (e.key === 'Escape' || (!typing && /^[1-6]$/.test(e.key))) {
                dotNetRef.invokeMethodAsync('HandleKey', e.key);
            }
        };
        document.addEventListener('keydown', this.listener);
    }
};

// Stage carousel. Scrolls only the track, never the page.
window.appCarousel = {
    page(track, direction) {
        track.scrollBy({ left: direction * track.clientWidth * 0.8, behavior: 'smooth' });
    },
    reveal(track, cardId) {
        const card = document.getElementById(cardId);
        if (card) track.scrollLeft = card.offsetLeft - (track.clientWidth - card.offsetWidth) / 2;
    }
};

window.appMotion = {
    reduced: () => window.matchMedia('(prefers-reduced-motion: reduce)').matches
};
