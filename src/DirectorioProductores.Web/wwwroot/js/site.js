(function () {
  var header = document.getElementById("site-header");

  if (!header) return;
  if (header.dataset.siteHeaderInit === "true") return;
  header.dataset.siteHeaderInit = "true";

  var menuToggle = header.querySelector(".site-header__hamburger");
  var menu = document.getElementById("site-header-mobile-menu");
  var menuLinks = menu ? menu.querySelectorAll("a") : [];
  var searchPanel = document.getElementById("site-header-search-panel");
  var searchToggles = header.querySelectorAll(".site-header__search-toggle");
  var searchInput =
    searchPanel && searchPanel.querySelector(".site-header__search-input");
  var searchClose =
    searchPanel && searchPanel.querySelector(".site-header__search-close");
  var searchForm =
    searchPanel && searchPanel.querySelector(".site-header__search-form");

  function isMobileMenuContext() {
    return window.matchMedia("(max-width: 992px)").matches;
  }

  function setMenuOpen(isOpen) {
    if (!menuToggle || !menu) return;

    if (isOpen) {
      setSearchOpen(false);
    }

    header.classList.toggle("site-header--menu-open", isOpen);
    menuToggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
    menuToggle.setAttribute(
      "aria-label",
      isOpen ? "Cerrar menú" : "Abrir menú",
    );
  }

  function closeMenu() {
    setMenuOpen(false);
  }

  function setSearchOpen(isOpen) {
    if (!searchPanel || !searchToggles.length) return;

    if (isOpen) {
      closeMenu();
    }

    header.classList.toggle("site-header--search-open", isOpen);
    searchPanel.setAttribute("aria-hidden", isOpen ? "false" : "true");

    searchToggles.forEach(function (toggle) {
      toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
      toggle.setAttribute(
        "aria-label",
        isOpen ? "Cerrar búsqueda" : "Abrir búsqueda",
      );
    });

    if (isOpen && searchInput) {
      window.requestAnimationFrame(function () {
        searchInput.focus();
        if (typeof searchInput.select === "function") {
          searchInput.select();
        }
      });
    }
  }

  function closeSearch() {
    setSearchOpen(false);
  }

  if (menuToggle && menu) {
    menuToggle.addEventListener("click", function () {
      if (!isMobileMenuContext()) return;
      setMenuOpen(!header.classList.contains("site-header--menu-open"));
    });

    menuLinks.forEach(function (link) {
      link.addEventListener("click", closeMenu);
    });
  }

  if (searchToggles.length && searchPanel) {
    searchToggles.forEach(function (toggle) {
      toggle.addEventListener("click", function () {
        setSearchOpen(!header.classList.contains("site-header--search-open"));
      });
    });
  }

  if (searchClose) {
    searchClose.addEventListener("click", closeSearch);
  }

  if (searchForm) {
    searchForm.addEventListener("submit", closeSearch);
  }

  document.addEventListener("keydown", function (e) {
    if (e.key === "Escape") {
      closeMenu();
      closeSearch();
    }
  });

  window.addEventListener("resize", function () {
    if (!isMobileMenuContext()) {
      closeMenu();
    }
  });
})();
