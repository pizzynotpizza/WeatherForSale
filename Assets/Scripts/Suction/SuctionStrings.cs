using UnityEngine; // ใช้ ScriptableObject และ Mathf

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>
    /// ข้อความภาษาอังกฤษทั้งหมดของมินิเกมดูดอากาศ หน้า Weather Collected หน้า Complete และปุ่ม Next ตอนจบด่าน obby
    /// โค้ดจึงไม่มีข้อความ UI ฝังอยู่ (story-003)
    /// </summary>
    [CreateAssetMenu(fileName = "SuctionStrings", menuName = "Weather For Sale/Suction/Strings")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class SuctionStrings : ScriptableObject // ไฟล์ข้อความของมินิเกมดูด
    {
        [Header("Obby level complete")] // หัวข้อใน Inspector
        [Tooltip("Button on the Level Complete panel that continues the run.")] // คำอธิบายใน Inspector
        public string levelNextLabel = "Next"; // ป้ายปุ่มไปต่อตอนจบด่าน

        [Header("Suction minigame")] // หัวข้อใน Inspector
        [Tooltip("Gauge value. {0} = whole percent 0-100.")] // คำอธิบายใน Inspector
        public string gaugePercentFormat = "{0}%"; // รูปแบบตัวเลขเปอร์เซ็นต์บนเกจ
        [Tooltip("Big prompt at the lower left on PC only. {0} = the key.")] // คำอธิบายใน Inspector
        public string keyPromptFormat = "Press {0}!"; // ข้อความบอกปุ่มที่ต้องกดบน PC
        [Tooltip("Title at the top centre while collecting (PC and touch).")] // คำอธิบายใน Inspector
        public string collectTitle = "Collect the Weather!"; // หัวข้อตอนกำลังดูด
        [Tooltip("Label on the touch tap button.")] // คำอธิบายใน Inspector
        public string tapButtonLabel = "TAP!"; // ป้ายปุ่มแตะบนจอสัมผัส

        [Header("Weather Collected")] // หัวข้อใน Inspector
        public string weatherCollectedTitle = "Weather Collected!"; // หัวข้อเมื่อดูดสำเร็จ
        public string continueLabel = "Continue"; // ป้ายปุ่มไปต่อ

        [Header("Complete")] // หัวข้อใน Inspector
        public string stageCompleteTitle = "Stage Complete!"; // หัวข้อจบด่าน
        public string timeLabel = "Time"; // ป้ายเวลา
        [Tooltip("Total time. {0} = minutes, {1} = seconds.")] // คำอธิบายใน Inspector
        public string timeValueFormat = "{0:00}:{1:00}"; // รูปแบบเวลา นาที:วินาที
        public string keyItemLabel = "Shard"; // ป้ายของสำคัญ (เศษคริสตัล)
        [Tooltip("{0} = shards collected this run (0 or 1).")] // คำอธิบายใน Inspector
        public string keyItemValueFormat = "{0}/1"; // รูปแบบจำนวนเศษที่เก็บได้
        public string nextLabel = "Next"; // ป้ายปุ่มไปต่อ

        /// <summary>แปลง <paramref name="totalSeconds"/> เป็น mm:ss (ปัดลง)</summary>
        public string FormatTime(float totalSeconds) // จัดรูปแบบเวลา
        {
            int whole = Mathf.Max(0, Mathf.FloorToInt(totalSeconds)); // วินาทีเต็ม ไม่ติดลบ
            return string.Format(timeValueFormat, whole / 60, whole % 60); // แยกเป็นนาทีและวินาที
        }
    }
}
