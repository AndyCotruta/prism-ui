// Auto-initializes scroll animations on page load.
// Loaded as a regular script (not module) so it works on SSR pages.
import('./scroll-animations.js').then(m => m.initScrollAnimations());
