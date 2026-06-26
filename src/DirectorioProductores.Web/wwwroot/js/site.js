(function () {
  var header = document.getElementById("site-header");
  var toggle = header && header.querySelector(".site-header__hamburger");
  var menu = document.getElementById("site-header-mobile-menu");

  if (!header || !toggle || !menu) return;
  if (header.dataset.mobileMenuInit === "true") return;
  header.dataset.mobileMenuInit = "true";

  var menuLinks = menu.querySelectorAll("a");

  function isMobileMenuContext() {
    return window.matchMedia("(max-width: 992px)").matches;
  }

  function setMenuOpen(isOpen) {
    header.classList.toggle("site-header--menu-open", isOpen);
    toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
    toggle.setAttribute("aria-label", isOpen ? "Cerrar menú" : "Abrir menú");
  }

  function closeMenu() {
    setMenuOpen(false);
  }

  toggle.addEventListener("click", function () {
    if (!isMobileMenuContext()) return;
    setMenuOpen(!header.classList.contains("site-header--menu-open"));
  });

  menuLinks.forEach(function (link) {
    link.addEventListener("click", closeMenu);
  });

  document.addEventListener("keydown", function (e) {
    if (e.key === "Escape") closeMenu();
  });

  window.addEventListener("resize", function () {
    if (!isMobileMenuContext()) closeMenu();
  });
})();