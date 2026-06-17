document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("[data-search-input]").forEach((input) => {
    const panel = input.closest("[data-search-target]");
    if (!panel) return;

    const targetSelector = panel.getAttribute("data-search-target");
    if (!targetSelector) return;

    input.addEventListener("input", () => {
      const query = input.value.trim().toLowerCase();
      document.querySelectorAll(targetSelector).forEach((item) => {
        const text = item.getAttribute("data-search") ?? item.textContent.toLowerCase();
        item.style.display = text.includes(query) ? "" : "none";
      });
    });
  });
});
