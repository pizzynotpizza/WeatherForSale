using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ข้อมูลลูกค้าหนึ่งคน: ชื่อ โมเดล อากาศที่อยากได้ แผนที่ที่ขายอากาศนั้น และทุกประโยคที่พูด
    /// (ปัญหา คำใบ้สามระดับ คำขอบคุณ) เป็นข้อมูลล้วน ร้านไม่ฝังค่าเหล่านี้ในโค้ด
    /// </summary>
    [CreateAssetMenu(fileName = "Customer", menuName = "Weather For Sale/Shop/Customer")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class CustomerData : ScriptableObject // ไฟล์ข้อมูลลูกค้า
    {
        [Tooltip("Name shown in the Dialog box, e.g. \"Bob\".")] // คำอธิบายใน Inspector
        public string displayName = "Customer"; // ชื่อที่แสดงในกล่องข้อความ

        [Tooltip("Static (unrigged) model prefab with its pivot at the base centre, real-world scale.")] // คำอธิบายใน Inspector
        public GameObject prefab; // โมเดลของลูกค้า

        [Tooltip("The weather this customer wants (rain, wind, sun, snow). Informational; never shown as the map name.")] // คำอธิบายใน Inspector
        public string weatherWord = "rain"; // อากาศที่ลูกค้าต้องการ

        [Tooltip("Id of the MapCatalog entry that solves this customer's problem.")] // คำอธิบายใน Inspector
        public string correctMapId = "rainforest"; // แผนที่ที่ถูกต้องสำหรับลูกค้าคนนี้

        [Tooltip("First line the customer says on arrival. Must not name the map.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string problemLine = ""; // ประโยคแรกที่บอกปัญหา

        [Tooltip("Tier 1 hints (first wrong choices): about the problem, no place named. Keep at least 3.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsVague = new string[3]; // คำใบ้ระดับ 1 แบบกว้างๆ

        [Tooltip("Tier 2 hints (second wrong choice): about the kind of place. Keep at least 3.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsNarrow = new string[3]; // คำใบ้ระดับ 2 บอกประเภทสถานที่

        [Tooltip("Tier 3 hints (third wrong choice and later): details to spot on the map. Never the map or weather name. Keep at least 4.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string[] hintsClear = new string[4]; // คำใบ้ระดับ 3 แบบชัดเจน

        /// <summary>คำใบ้สามระดับเรียงจากกว้างไปชัด สำหรับ <see cref="HintSystem"/></summary>
        public string[][] HintTiers => new[] { hintsVague, hintsNarrow, hintsClear }; // รวมคำใบ้ทั้งสามระดับ

        [Tooltip("Line said when the bottle is handed over.")] // คำอธิบายใน Inspector
        [TextArea(2, 4)] public string thankYouLine = ""; // ประโยคขอบคุณตอนได้รับขวด
    }
}
