// localStorage bridge for LocalStorageProgressStore (story-005).
// Every call is wrapped in try/catch: private browsing or blocked storage must never stop the game.
mergeInto(LibraryManager.library, {
  WFS_LocalStorageGet: function (keyPtr) {
    var value = null;
    try {
      value = window.localStorage.getItem(UTF8ToString(keyPtr));
    } catch (e) {
      value = null;
    }
    if (value === null) return 0;
    var size = lengthBytesUTF8(value) + 1;
    var buffer = _malloc(size);
    stringToUTF8(value, buffer, size);
    return buffer;
  },

  // Quit in a browser: a tab cannot close itself, so the game page is replaced by a thank-you note.
  WFS_QuitPage: function () {
    try {
      var canvas = document.querySelector('#unity-canvas');
      if (canvas) canvas.style.display = 'none';
      var note = document.createElement('div');
      note.style.cssText = 'position:fixed;inset:0;display:flex;align-items:center;justify-content:center;flex-direction:column;background:#1e2433;color:#fff;font:bold 28px sans-serif;text-align:center;z-index:9999';
      note.innerHTML = 'Thanks for playing Weather For Sale!<div style="font-size:18px;font-weight:normal;margin-top:12px">Refresh the page to play again.</div>';
      document.body.appendChild(note);
    } catch (e) {}
  },

  WFS_LocalStorageSet: function (keyPtr, valuePtr) {
    try {
      window.localStorage.setItem(UTF8ToString(keyPtr), UTF8ToString(valuePtr));
      return 1;
    } catch (e) {
      return 0;
    }
  }
});
