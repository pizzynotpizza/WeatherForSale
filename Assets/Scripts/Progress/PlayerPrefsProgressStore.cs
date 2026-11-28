using UnityEngine; // ใช้ PlayerPrefs

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บเซฟสำหรับ Editor และแพลตฟอร์มที่ไม่ใช่ WebGL (บน WebGL PlayerPrefs ผูกกับ URL
    /// ซึ่ง itch.io เปลี่ยนทุกครั้งที่อัปโหลด) (story-005 ข้อ 4)
    /// </summary>
    public sealed class PlayerPrefsProgressStore : IProgressStore // ที่เก็บเซฟแบบ PlayerPrefs
    {
        private readonly string key; // ชื่อคีย์ที่ใช้เก็บ

        /// <summary>สร้างที่เก็บที่เก็บ JSON ไว้ใต้ <paramref name="key"/></summary>
        public PlayerPrefsProgressStore(string key) => this.key = key; // จำชื่อคีย์

        /// <inheritdoc />
        public string Load() => PlayerPrefs.GetString(key, null); // อ่านเซฟจาก PlayerPrefs

        /// <inheritdoc />
        public void Save(string json) // บันทึกเซฟ
        {
            PlayerPrefs.SetString(key, json); // เขียนลง PlayerPrefs
            PlayerPrefs.Save(); // บันทึกลงดิสก์ทันที
        }
    }
}
