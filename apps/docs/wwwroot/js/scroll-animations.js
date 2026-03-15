/**
 * Scroll-based animation system for Prism UI docs.
 * Uses IntersectionObserver to trigger CSS animations when elements scroll into view.
 * ES module — import and call initScrollAnimations() after DOM is ready.
 */

/** Map of data-animate values to their corresponding CSS class names */
const ANIMATION_CLASSES = {
    'fade-up': 'animate-fade-up',
    'fade-in': 'animate-fade-in',
    'slide-left': 'animate-slide-left',
    'slide-right': 'animate-slide-right',
};

/**
 * Initializes scroll-triggered animations for all elements with `data-animate`.
 *
 * Supported attributes:
 *   - data-animate="fade-up|fade-in|slide-left|slide-right"
 *   - data-animate-delay="<ms>" — optional delay before animation starts
 *
 * Elements start with opacity: 0 (set in CSS via [data-animate] selector)
 * and receive the animation class when they enter the viewport.
 */
export function initScrollAnimations() {
    const elements = document.querySelectorAll('[data-animate]');
    if (elements.length === 0) return;

    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;

                const el = entry.target;
                const animationType = el.getAttribute('data-animate');
                const delay = el.getAttribute('data-animate-delay');
                const cssClass = ANIMATION_CLASSES[animationType];

                if (!cssClass) return;

                if (delay) {
                    el.style.animationDelay = `${delay}ms`;
                }

                el.classList.add(cssClass);
                el.classList.add('animate-in');

                // Stop observing after animation is triggered
                observer.unobserve(el);
            });
        },
        {
            threshold: 0.1,
        }
    );

    elements.forEach((el) => observer.observe(el));

    // Return the observer so it can be disconnected if needed
    return observer;
}

/**
 * Disconnects the observer and resets all animated elements.
 * Useful when navigating between pages in a SPA.
 * @param {IntersectionObserver} observer
 */
export function destroyScrollAnimations(observer) {
    if (observer) {
        observer.disconnect();
    }

    document.querySelectorAll('[data-animate]').forEach((el) => {
        Object.values(ANIMATION_CLASSES).forEach((cls) => el.classList.remove(cls));
        el.classList.remove('animate-in');
        el.style.animationDelay = '';
    });
}
