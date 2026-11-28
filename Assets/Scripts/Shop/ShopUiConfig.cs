using UnityEngine; // ใช้ ScriptableObject และ Color

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ค่าเวลาและการเคลื่อนไหวในร้านที่นักออกแบบปรับได้: ลูกค้าเลื่อน/โยก/กระโดด, ตัวพิมพ์ทีละตัว,
    /// เอฟเฟกต์ชี้ของที่กดได้, ขวดในหน้าโหลด และชื่อ scene หน้าแรก (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopUiConfig", menuName = "Weather For Sale/Shop/UI Config")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopUiConfig : ScriptableObject // ไฟล์ตั้งค่า UI ของร้าน
    {
        [Header("Customer motion")] // หัวข้อใน Inspector
        [Tooltip("Seconds a customer takes to slide in to the counter.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float slideInSeconds = 1.2f; // เวลาลูกค้าเลื่อนเข้าเคาน์เตอร์

        [Tooltip("Seconds a customer takes to slide away after being served.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float slideOutSeconds = 1.2f; // เวลาลูกค้าเลื่อนออกหลังได้ขวด

        [Tooltip("Total seconds of the happy hop when the bottle is handed over.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float hopSeconds = 0.6f; // เวลารวมของท่ากระโดดดีใจ

        [Tooltip("Number of hops inside hopSeconds.")] // คำอธิบายใน Inspector
        [Min(1)] public int hopCount = 2; // จำนวนครั้งที่กระโดด

        [Tooltip("Peak height of each hop, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float hopHeight = 0.18f; // ความสูงของการกระโดด

        [Tooltip("Gentle idle bob height, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bobAmplitude = 0.015f; // ความสูงการโยกตัวตอนยืนรอ

        [Tooltip("Idle bob cycles per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bobFrequency = 0.6f; // ความถี่การโยกตัว

        [Tooltip("Small up/down waddle while sliding, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float slideWaddleHeight = 0.04f; // ความสูงการเดินเตาะแตะตอนเลื่อน

        [Tooltip("Waddle steps per second while sliding.")] // คำอธิบายใน Inspector
        [Min(0f)] public float slideWaddleFrequency = 3f; // จำนวนก้าวเตาะแตะต่อวินาที

        [Header("Dialog")] // หัวข้อใน Inspector
        [Tooltip("Seconds per character of the typewriter effect.")] // คำอธิบายใน Inspector
        [Min(0f)] public float typewriterSecondsPerChar = 0.03f; // เวลาต่อหนึ่งตัวอักษรตอนพิมพ์ข้อความ

        [Header("Clickable props")] // หัวข้อใน Inspector
        [Tooltip("Scale multiplier of a hovered/pressed clickable prop (map board, bottle, book).")] // คำอธิบายใน Inspector
        [Min(1f)] public float hoverScale = 1.06f; // ขยายของเมื่อชี้หรือกด

        [Tooltip("Colour multiplier applied to a hovered clickable prop.")] // คำอธิบายใน Inspector
        public Color hoverTint = new Color(1.25f, 1.18f, 1.0f, 1f); // สีที่คูณเพิ่มตอนชี้ของ

        [Tooltip("How fast the hover scale eases in and out, per second.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float hoverEaseSpeed = 10f; // ความเร็วการขยาย/หดตอนชี้

        [Header("Loading screen")] // หัวข้อใน Inspector
        [Tooltip("Sam's running animation speed on the Loading screen (1 = normal run).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float loadingRunSpeed = 1f; // ความเร็วท่าวิ่งของแซมในหน้าโหลด

        [Header("Scenes")] // หัวข้อใน Inspector
        [Tooltip("Title scene loaded by the Pause menu's Menu button. Does not exist until story 006; the button stays greyed out while the scene is not in Build Settings.")] // คำอธิบายใน Inspector
        public string titleSceneName = "Title"; // ชื่อ scene หน้าแรก
    }
}
