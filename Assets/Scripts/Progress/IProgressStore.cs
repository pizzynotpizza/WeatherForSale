namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ที่เก็บ JSON ความคืบหน้า WebGL ใช้ <see cref="LocalStorageProgressStore"/>
    /// Editor และแพลตฟอร์มอื่นใช้ <see cref="PlayerPrefsProgressStore"/> (story-005 ข้อ 2 และ 4)
    /// </summary>
    public interface IProgressStore // ที่เก็บเซฟ
    {
        /// <summary>JSON ที่เซฟไว้ หรือ null/ว่างถ้ายังไม่มีหรือใช้ที่เก็บไม่ได้</summary>
        string Load(); // โหลดเซฟ

        /// <summary>เขียน <paramref name="json"/> ห้าม throw ถ้าใช้ที่เก็บไม่ได้</summary>
        void Save(string json); // บันทึกเซฟ
    }
}
