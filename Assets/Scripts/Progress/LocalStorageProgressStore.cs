#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices; // ใช้ DllImport เรียก JavaScript
#endif
using UnityEngine; // ใช้ PlayerPrefs และ Debug

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บเซฟของ WebGL: <c>localStorage</c> ของเบราว์เซอร์ ผ่าน Assets/Plugins/WebGL/LocalStorage.jslib
    /// เกม itch.io ใช้ origin เดียวกัน คีย์จึงขึ้นต้นด้วย "weatherforsale." และเซฟอยู่รอดแม้อัปโหลดบิลด์ใหม่
    /// นอก WebGL (Editor, เทสต์) จะใช้ PlayerPrefs แทน (story-005 ข้อ 2 และ 3)
    /// </summary>
    public sealed class LocalStorageProgressStore : IProgressStore // ที่เก็บเซฟแบบ localStorage
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern string WFS_LocalStorageGet(string key); // อ่านค่าจาก localStorage
        [DllImport("__Internal")] private static extern int WFS_LocalStorageSet(string key, string value); // เขียนค่าลง localStorage
#endif

        private readonly string key; // ชื่อคีย์ที่ใช้เก็บ

        /// <summary>สร้างที่เก็บที่เก็บ JSON ไว้ใต้ <paramref name="key"/></summary>
        public LocalStorageProgressStore(string key) => this.key = key; // จำชื่อคีย์

        /// <inheritdoc />
        public string Load() // โหลดเซฟ
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return WFS_LocalStorageGet(key); // อ่านจากเบราว์เซอร์
#else
            return PlayerPrefs.GetString(key, null); // อ่านจาก PlayerPrefs แทน
#endif
        }

        /// <inheritdoc />
        public void Save(string json) // บันทึกเซฟ
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (WFS_LocalStorageSet(key, json) == 0) // เขียนไม่สำเร็จ
                Debug.LogWarning("[LocalStorageProgressStore] localStorage is unavailable; progress was not saved."); // เตือนว่าเซฟไม่ได้
#else
            PlayerPrefs.SetString(key, json); // เขียนลง PlayerPrefs
            PlayerPrefs.Save(); // บันทึกลงดิสก์ทันที
#endif
        }
    }
}
