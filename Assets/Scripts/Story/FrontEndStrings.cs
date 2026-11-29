using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// ข้อความที่ผู้เล่นเห็นในหน้า Title, เลือกโหมด, Option, เลือกด่าน, คัตซีน และ Story Complete
    /// (ภาษาอังกฤษ แก้ใน asset ไม่ใช่ในโค้ด)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Front End Strings", fileName = "FrontEndStrings")] // เมนูสร้าง asset
    public sealed class FrontEndStrings : ScriptableObject // ชุดข้อความหน้าเมนู
    {
        [Header("Mode Select")] // หัวข้อ: หน้าเลือกโหมด
        public string modeTitle = "Choose a mode"; // หัวข้อหน้าเลือกโหมด
        public string storyModeLabel = "Story Mode"; // ปุ่มโหมดเนื้อเรื่อง
        public string stageModeLabel = "Stage"; // ปุ่มโหมดเลือกด่าน
        public string stageLockedText = "Unlocks after you clear Story Mode"; // ข้อความตอนโหมดด่านยังล็อก

        [Header("Option")] // หัวข้อ: หน้าตั้งค่า
        public string optionTitle = "Options"; // หัวข้อหน้าตั้งค่า
        public string volumeAllLabel = "All"; // ป้ายเสียงรวม
        public string volumeMusicLabel = "Music"; // ป้ายเสียงเพลง
        public string volumeSfxLabel = "SFX"; // ป้ายเสียงเอฟเฟกต์
        public string backLabel = "Back"; // ปุ่มย้อนกลับ
        public string quitLabel = "Quit"; // ปุ่มออกเกม
        public string resetLabel = "Reset Data"; // ปุ่มล้างข้อมูลเกมทั้งหมด
        public string resetConfirmTitle = "Reset all data?"; // หัวข้อ Popup ยืนยัน
        [TextArea(2, 4)] public string resetConfirmBody = "Stars, Shards, endings and achievements will be erased. This cannot be undone."; // ข้อความเตือนใน Popup
        public string resetYesLabel = "Reset"; // ปุ่มยืนยันล้าง
        public string resetNoLabel = "Cancel"; // ปุ่มยกเลิก

        [Header("Level Select")] // หัวข้อ: หน้าเลือกด่าน
        public string levelSelectTitle = "Choose a stage"; // หัวข้อหน้าเลือกด่าน
        public string secretLockedLabel = "???"; // ชื่อบอสลับตอนยังล็อก
        public string secretUnlockedLabel = "Secret Boss"; // ชื่อบอสลับตอนปลดล็อก
        public string secretLockedHint = "Get the Secret Ending to unlock"; // คำใบ้ปลดล็อกบอสลับ
        public string startLabel = "Start"; // ปุ่มเริ่ม
        public string shardLabel = "Shard"; // ป้าย Shard
        [Tooltip("Star time line: {0} = stars, {1} = time limit m:ss.")] // คำอธิบายใน Inspector
        public string starTimeFormat = "{0}  under {1}"; // รูปแบบบรรทัดดาวกับเวลา
        public string anyFinishText = "any finish"; // ข้อความ "จบแบบไหนก็ได้"

        [Header("Shop, end of the Story day")] // หัวข้อ: ร้านตอนจบวัน
        public string uncleName = "Uncle John"; // ชื่อลุง
        [TextArea(2, 3)] // ช่องพิมพ์หลายบรรทัด
        public string[] uncleReturnLines = // บทพูดของลุงตอนกลับมา
        {
            "I'm back, Sam! The whole way home, people kept stopping me to talk about my amazing nephew.", // บทพูดที่ 1
            "Four customers, four perfect bottles of weather, all in one day? Sam... you're a natural!", // บทพูดที่ 2
        };

        [Header("Cutscene")] // หัวข้อ: คัตซีน
        public string skipLabel = "Skip"; // ปุ่มข้าม
        public string continueHint = "Tap to continue"; // คำใบ้แตะเพื่อไปต่อ
        public string normalEndingCard = "Normal Ending"; // ป้ายฉากจบปกติ
        public string secretEndingCard = "Secret Ending"; // ป้ายฉากจบลับ

        [Header("Story Complete")] // หัวข้อ: หน้าจบเนื้อเรื่อง
        public string storyCompleteTitle = "Story Complete!"; // หัวข้อหน้าจบเนื้อเรื่อง
        public string starsLabel = "Stars"; // ป้ายดาว
        public string timeLabel = "Time"; // ป้ายเวลา
        public string secretStarsLabel = "Secret Stars"; // ป้ายดาวลับ
        [Tooltip("Title of the Tempest details panel on Level Select.")] public string secretBossTitle = "Tempest"; // หัวข้อแผงบอส Tempest
        public string menuLabel = "Menu"; // ปุ่มเมนู
    }
}
