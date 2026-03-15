/**
 * docs-toc.js — Dynamic Table of Contents for Prism UI docs pages.
 *
 * Scans the main content area for <section id="..."> elements, builds
 * anchor links in the right-side TOC rail, and uses IntersectionObserver
 * to highlight the currently visible section.
 *
 * ES module — called via JS interop from DocsLayout after navigation.
 */

/** CSS classes for the TOC link states */
const LINK_BASE = 'text-on-surface-variant hover:text-on-surface transition-colors duration-150 no-underline block py-0.5';
const LINK_ACTIVE = 'text-primary font-medium';
const LINK_INACTIVE = 'text-on-surface-variant';

/**
 * Initializes the dynamic TOC.
 * Finds all section[id] elements, reads their first heading, and populates
 * the TOC <ul> element. Sets up IntersectionObserver for active highlighting.
 *
 * @returns {IntersectionObserver | null} The observer (for cleanup).
 */
export function initDocsToc() {
    const tocList = document.querySelector('aside nav[aria-label="On this page"] ul');
    if (!tocList) return null;

    const mainContent = document.querySelector('main');
    if (!mainContent) return null;

    // Find all sections with IDs in the main content area
    const sections = Array.from(mainContent.querySelectorAll('section[id]'));
    if (sections.length === 0) return null;

    // Clear existing TOC items using safe DOM removal
    while (tocList.firstChild) {
        tocList.removeChild(tocList.firstChild);
    }

    const links = [];

    sections.forEach((section) => {
        const id = section.id;
        // Try to find a heading inside the section for the label
        const heading = section.querySelector('h2, h3, h4');
        const label = heading ? heading.textContent.trim() : formatId(id);

        const li = document.createElement('li');
        const a = document.createElement('a');
        a.href = '#' + id;
        a.className = LINK_BASE + ' ' + LINK_INACTIVE;
        // Use textContent (safe — no HTML parsing)
        a.textContent = label;

        // Smooth scroll on click
        a.addEventListener('click', (e) => {
            e.preventDefault();
            section.scrollIntoView({ behavior: 'smooth', block: 'start' });
            history.replaceState(null, '', '#' + id);
        });

        li.appendChild(a);
        tocList.appendChild(li);
        links.push({ section, link: a });
    });

    if (links.length === 0) return null;

    // Highlight the first link by default
    setActiveLink(links[0].link, links);

    // IntersectionObserver — track which section is in view
    const observer = new IntersectionObserver(
        (entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    const match = links.find((l) => l.section === entry.target);
                    if (match) {
                        setActiveLink(match.link, links);
                    }
                }
            });
        },
        {
            rootMargin: '-80px 0px -60% 0px',
            threshold: 0,
        }
    );

    sections.forEach((s) => observer.observe(s));

    return observer;
}

/**
 * Cleans up a previous TOC observer and resets the TOC.
 * @param {IntersectionObserver | null} observer
 */
export function destroyDocsToc(observer) {
    if (observer) {
        observer.disconnect();
    }
}

/**
 * Marks one link as active, removing active styling from all others.
 * @param {HTMLAnchorElement} activeLink
 * @param {{ section: Element, link: HTMLAnchorElement }[]} links
 */
function setActiveLink(activeLink, links) {
    links.forEach(({ link }) => {
        link.classList.remove(LINK_ACTIVE);
        link.classList.add(LINK_INACTIVE);
    });
    activeLink.classList.remove(LINK_INACTIVE);
    activeLink.classList.add(LINK_ACTIVE);
}

/**
 * Converts a kebab-case id to a readable label as a fallback.
 * @param {string} id
 * @returns {string}
 */
function formatId(id) {
    return id
        .split('-')
        .map((word) => word.charAt(0).toUpperCase() + word.slice(1))
        .join(' ');
}
