/**
 * Material You ripple effect for interactive elements
 */

export function attachRipple(element) {
  if (!element) return;

  element.style.position = "relative";
  element.style.overflow = "hidden";

  const handleRipple = (event) => {
    const ripple = document.createElement("span");
    const rect = element.getBoundingClientRect();

    const size = Math.max(rect.width, rect.height);
    const x = event.clientX - rect.left - size / 2;
    const y = event.clientY - rect.top - size / 2;

    ripple.style.width = ripple.style.height = `${size}px`;
    ripple.style.left = `${x}px`;
    ripple.style.top = `${y}px`;
    ripple.className = "prism-ripple";

    // Remove old ripples
    const oldRipples = element.querySelectorAll(".prism-ripple");
    oldRipples.forEach((r) => r.remove());

    element.appendChild(ripple);

    // Remove ripple after animation
    setTimeout(() => ripple.remove(), 600);
  };

  element.addEventListener("click", handleRipple);

  // Return cleanup function
  return () => {
    element.removeEventListener("click", handleRipple);
  };
}

export function detachRipple(element) {
  if (!element) return;

  const ripples = element.querySelectorAll(".prism-ripple");
  ripples.forEach((r) => r.remove());
}
