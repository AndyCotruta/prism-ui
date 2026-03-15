/**
 * Theme initialization and management for Prism UI docs.
 * ES module with exported functions for Blazor JS interop.
 */

const STORAGE_KEY_MODE = 'prism-theme-mode';
const STORAGE_KEY_COLOR = 'prism-seed-color';
const DEFAULT_SEED_COLOR = '#6750a4';

/**
 * Reads the current theme preferences from localStorage.
 * @returns {{ mode: string, seedColor: string }}
 */
export function getThemePreferences() {
    const mode = localStorage.getItem(STORAGE_KEY_MODE) || getSystemMode();
    const seedColor = localStorage.getItem(STORAGE_KEY_COLOR) || DEFAULT_SEED_COLOR;
    return { mode, seedColor };
}

/**
 * Sets the theme mode (light/dark) on the document and persists to localStorage.
 * @param {string} mode - 'light' or 'dark'
 */
export function setThemeMode(mode) {
    document.documentElement.setAttribute('data-theme', mode);
    localStorage.setItem(STORAGE_KEY_MODE, mode);
}

/**
 * Sets the seed color CSS variable and persists to localStorage.
 * @param {string} hex - CSS color value, e.g. '#6750a4'
 */
export function setSeedColor(hex) {
    document.documentElement.style.setProperty('--seed-color', hex);
    localStorage.setItem(STORAGE_KEY_COLOR, hex);
}

/**
 * Watches for system theme changes (prefers-color-scheme) and calls back to .NET.
 * Only triggers if the user hasn't explicitly set a preference.
 * @param {object} dotNetRef - A .NET object reference with an InvokeMethodAsync method
 */
export function watchSystemTheme(dotNetRef) {
    const mql = window.matchMedia('(prefers-color-scheme: dark)');

    const handler = (e) => {
        // Only auto-switch if user hasn't set an explicit preference
        const explicit = localStorage.getItem(STORAGE_KEY_MODE);
        if (!explicit) {
            const newMode = e.matches ? 'dark' : 'light';
            document.documentElement.setAttribute('data-theme', newMode);
            if (dotNetRef) {
                dotNetRef.invokeMethodAsync('OnSystemThemeChanged', newMode);
            }
        }
    };

    mql.addEventListener('change', handler);

    // Return a cleanup function reference (can be called from dispose)
    return { remove: () => mql.removeEventListener('change', handler) };
}

/**
 * Returns the current system color-scheme preference.
 * @returns {string} 'dark' or 'light'
 */
function getSystemMode() {
    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
}
