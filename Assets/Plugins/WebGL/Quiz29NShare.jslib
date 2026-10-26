// Web share for ShareService.cs: Web Share API on mobile browsers, clipboard otherwise.
mergeInto(LibraryManager.library, {
  Quiz29N_ShareOrCopy: function (textPtr) {
    var text = UTF8ToString(textPtr);
    if (navigator.share) {
      navigator.share({ text: text }).catch(function () {});
    } else if (navigator.clipboard) {
      navigator.clipboard.writeText(text).catch(function () {});
    }
  }
});
