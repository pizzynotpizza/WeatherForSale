mergeInto(LibraryManager.library, { // เพิ่มตัวตรวจชนิดอุปกรณ์ให้ Unity เรียกได้
  WfsIsMobileBrowser: function () { // คืน 1 สำหรับมือถือหรือแท็บเล็ต
    var ua = navigator.userAgent || ""; // อ่านชื่อเบราว์เซอร์
    return /Android|iPhone|iPad|iPod/i.test(ua) || (/Macintosh/i.test(ua) && navigator.maxTouchPoints > 1) ? 1 : 0; // รวม iPad ที่แจ้งตัวเป็น Mac
  }
});
