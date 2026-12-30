mergeInto(LibraryManager.library, {
  JourneyDustFxShow: function (kindPtr) {
    var kind = UTF8ToString(kindPtr);
    if (window.JourneyDustFX && typeof window.JourneyDustFX.show === "function") {
      window.JourneyDustFX.show(kind);
    }
  },
  JourneyDustFxHide: function () {
    if (window.JourneyDustFX && typeof window.JourneyDustFX.hide === "function") {
      window.JourneyDustFX.hide();
    }
  },
  JourneyDustFxShake: function (strength) {
    if (window.JourneyDustFX && typeof window.JourneyDustFX.shake === "function") {
      window.JourneyDustFX.shake(strength);
    }
  },
  JourneyDustFxReload: function () {
    window.location.reload();
  }
});
