(function () {
  var slider = document.querySelector(".providers-hero-slider");
  if (!slider) return;
  
  if (slider.dataset.sliderInit === "true") return;
  slider.dataset.sliderInit = "true";

  var track = slider.querySelector(".providers-hero-slider__track");
  var viewport = slider.querySelector(".providers-hero-slider__viewport");
  var slides = Array.prototype.slice.call(
    track.querySelectorAll(".providers-hero-slider__slide:not(.providers-hero-slider__slide--clone)")
  );
  var radios = Array.prototype.slice.call(
    slider.querySelectorAll(".providers-hero-slider__control")
  );

  if (!track || !viewport || slides.length < 2 || radios.length !== slides.length) return;

  var realCount = slides.length;

  var cloneLast = slides[realCount - 1].cloneNode(true);
  var cloneFirst = slides[0].cloneNode(true);
  cloneLast.classList.add("providers-hero-slider__slide--clone");
  cloneFirst.classList.add("providers-hero-slider__slide--clone");
  cloneLast.setAttribute("aria-hidden", "true");
  cloneFirst.setAttribute("aria-hidden", "true");
  track.insertBefore(cloneLast, track.firstElementChild);
  track.appendChild(cloneFirst);

  slider.classList.add("providers-hero-slider--loop");

  var internalIndex = 1;
  var realIndex = 0;
  var animating = false;

  var AUTOPLAY_DELAY = 5000;
  var autoplayTimer = null;
  var autoplayPaused = false;

  function clearAutoplay() {
    if (autoplayTimer !== null) {
      clearTimeout(autoplayTimer);
      autoplayTimer = null;
    }
  }

  function scheduleAutoplay() {
    clearAutoplay();
    if (autoplayPaused) return;

    autoplayTimer = setTimeout(function tick() {
      if (autoplayPaused) return;

      if (animating) {
        autoplayTimer = setTimeout(tick, 100);
        return;
      }

      goNext();
      scheduleAutoplay();
    }, AUTOPLAY_DELAY);
  }

  function resetAutoplay() {
    scheduleAutoplay();
  }

  function setTransform(index, animate) {
    if (!animate) track.classList.add("is-snapping");
    track.style.transform = "translateX(" + (-index * 100) + "%)";
    if (!animate) {
      track.offsetHeight;
      track.classList.remove("is-snapping");
    }
  }

  function syncRealIndex(index) {
    realIndex = index;
    if (radios[index] && !radios[index].checked) {
      radios[index].checked = true;
    }
  }

  function goToReal(index, animate) {
    syncRealIndex(index);
    internalIndex = index + 1;
    setTransform(internalIndex, animate);
  }

  function goNext() {
    if (animating) return;
    animating = true;

    internalIndex += 1;
    setTransform(internalIndex, true);

    if (internalIndex === realCount + 1) {
      syncRealIndex(0);
    } else {
      syncRealIndex(internalIndex - 1);
    }
  }

  function goPrev() {
    if (animating) return;
    animating = true;

    internalIndex -= 1;
    setTransform(internalIndex, true);

    if (internalIndex === 0) {
      syncRealIndex(realCount - 1);
    } else {
      syncRealIndex(internalIndex - 1);
    }
  }

  track.addEventListener("transitionend", function (e) {
    if (e.target !== track || e.propertyName !== "transform") return;

    animating = false;

    if (internalIndex === 0) {
      internalIndex = realCount;
      setTransform(internalIndex, false);
      syncRealIndex(realCount - 1);
    } else if (internalIndex === realCount + 1) {
      internalIndex = 1;
      setTransform(internalIndex, false);
      syncRealIndex(0);
    }
  });

  goToReal(0, false);

  slider.addEventListener("click", function (e) {
    var arrow = e.target.closest(".providers-hero-slider__arrow");
    if (!arrow) return;

    e.preventDefault();

    if (arrow.classList.contains("providers-hero-slider__arrow--next")) {
      goNext();
    } else if (arrow.classList.contains("providers-hero-slider__arrow--prev")) {
      goPrev();
    }

    resetAutoplay();
  });

  radios.forEach(function (radio, index) {
    radio.addEventListener("change", function () {
      if (animating || index === realIndex) return;
      goToReal(index, true);
      resetAutoplay();
    });
  });

  var startX = 0;
  var startY = 0;
  var tracking = false;
  var threshold = 50;

  viewport.addEventListener(
    "touchstart",
    function (e) {
      if (e.touches.length !== 1) return;
      startX = e.touches[0].clientX;
      startY = e.touches[0].clientY;
      tracking = true;
    },
    { passive: true }
  );

  viewport.addEventListener(
    "touchend",
    function (e) {
      if (!tracking) return;
      tracking = false;

      var touch = e.changedTouches[0];
      var deltaX = touch.clientX - startX;
      var deltaY = touch.clientY - startY;

      if (Math.abs(deltaX) < threshold || Math.abs(deltaX) < Math.abs(deltaY)) {
        return;
      }

      if (deltaX < 0) goNext();
      else goPrev();

      resetAutoplay();
    },
    { passive: true }
  );
    slider.addEventListener("mouseenter", function () {
    autoplayPaused = true;
    clearAutoplay();
  });

  slider.addEventListener("mouseleave", function () {
    autoplayPaused = false;
    scheduleAutoplay();
  });

  scheduleAutoplay();
})();