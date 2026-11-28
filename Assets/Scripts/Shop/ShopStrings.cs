using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ข้อความภาษาอังกฤษทั้งหมดบนหน้าจอร้าน โค้ดจึงไม่มีข้อความ UI ฝังอยู่ เกมเป็นภาษาอังกฤษอย่างเดียว
    /// ประโยคของลูกค้าอยู่ใน <see cref="CustomerData"/> (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopStrings", menuName = "Weather For Sale/Shop/Strings")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopStrings : ScriptableObject // ไฟล์ข้อความของร้าน
    {
        [Header("Dialog")] // หัวข้อใน Inspector
        [Tooltip("Speaker prefix. {0} = customer name. Rich text allowed.")] // คำอธิบายใน Inspector
        public string dialogSpeakerFormat = "<b>{0}:</b> "; // รูปแบบชื่อผู้พูดหน้าประโยค

        [Header("Prompts")] // หัวข้อใน Inspector
        [Tooltip("Shown while waiting for the player to open the map.")] // คำอธิบายใน Inspector
        public string idlePrompt = "Tap the map board to choose where to go"; // ข้อความชวนให้กดกระดานแผนที่
        [Tooltip("Shown while the bottle waits on the counter.")] // คำอธิบายใน Inspector
        public string deliverPrompt = "Tap the bottle to hand it over"; // ข้อความชวนให้กดส่งขวด

        [Header("Map panel")] // หัวข้อใน Inspector
        public string mapPanelTitle = "Choose a map"; // หัวข้อหน้าต่างเลือกแผนที่

        [Header("Loading")] // หัวข้อใน Inspector
        public string loadingLabel = "Loading…"; // ข้อความหน้าโหลด

        [Header("Pause")] // หัวข้อใน Inspector
        public string pauseTitle = "Paused"; // หัวข้อเมนูหยุดเกม
        public string volumeAllLabel = "All"; // ป้ายเสียงรวม
        public string volumeMusicLabel = "Music"; // ป้ายเสียงเพลง
        public string volumeSfxLabel = "SFX"; // ป้ายเสียงเอฟเฟกต์
        public string backLabel = "Back"; // ป้ายปุ่มกลับ
        public string menuLabel = "Menu"; // ป้ายปุ่มไปเมนูหลัก

        [Header("Achievement book")] // หัวข้อใน Inspector
        public string achievementsTitle = "Achievements"; // หัวข้อสมุดความสำเร็จ
        public string achievementDie10 = "Die 10 times"; // ความสำเร็จ ตาย 10 ครั้ง
        public string achievementStars12 = "Earn 12 stars"; // ความสำเร็จ เก็บ 12 ดาว
        public string achievementNormalEnding = "Normal Ending"; // ความสำเร็จ ฉากจบปกติ
        public string achievementTrueEnding = "True Ending"; // ความสำเร็จ ฉากจบจริง

        [Header("End of day (placeholder until story 006)")] // หัวข้อใน Inspector
        public string endOfDayTitle = "End of day"; // หัวข้อจบวัน
        public string endOfDayBody = "Every customer has been served."; // ข้อความจบวัน

        /// <summary>ข้อความของความสำเร็จ <paramref name="id"/></summary>
        public string AchievementLabel(AchievementId id) // หาข้อความตามชนิดความสำเร็จ
        {
            switch (id) // เลือกตามชนิด
            {
                case AchievementId.Die10Times: return achievementDie10; // ตาย 10 ครั้ง
                case AchievementId.Earn12Stars: return achievementStars12; // เก็บ 12 ดาว
                case AchievementId.NormalEnding: return achievementNormalEnding; // ฉากจบปกติ
                default: return achievementTrueEnding; // ที่เหลือคือฉากจบจริง
            }
        }
    }
}
