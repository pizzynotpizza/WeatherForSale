namespace WeatherForSale.Shop // กลุ่มโค้ดร้านค้า (สมุด achievement อยู่ที่นี่)
{
    /// <summary>achievement ทั้งสี่ในสมุด (design/game-brief.md Features 7)</summary>
    public enum AchievementId // รหัส achievement
    {
        /// <summary>ตาย 10 ครั้ง</summary>
        Die10Times, // ตาย 10 ครั้ง
        /// <summary>เก็บดาวครบ 12 ดวง</summary>
        Earn12Stars, // เก็บดาวครบ 12 ดวง
        /// <summary>ดูฉากจบปกติ</summary>
        NormalEnding, // ดูฉากจบปกติ
        /// <summary>ดูฉากจบจริง</summary>
        TrueEnding, // ดูฉากจบจริง
    }

    /// <summary>
    /// ข้อมูล achievement แบบอ่านอย่างเดียวสำหรับสมุด achievement
    /// ทำโดย WeatherForSale.Progress.ProgressService (story 005)
    /// </summary>
    public interface IAchievementSource // แหล่งข้อมูล achievement
    {
        /// <summary>true เมื่อได้ <paramref name="id"/> แล้ว</summary>
        bool IsUnlocked(AchievementId id); // เช็กว่าได้ achievement นี้หรือยัง
    }
}
