using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ ScriptableObject, Sprite, Color

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>จุดหมายหนึ่งแห่งบนแผนที่ที่เคาน์เตอร์</summary>
    [Serializable] // ให้ Unity บันทึกค่าได้
    public sealed class MapEntry // ข้อมูลแผนที่หนึ่งแผ่น
    {
        [Tooltip("Stable id referenced by CustomerData.correctMapId, e.g. \"rainforest\".")] // คำอธิบายใน Inspector
        public string id = ""; // id ของแผนที่ที่ลูกค้าอ้างถึง

        [Tooltip("English name on the map button and the Loading screen.")] // คำอธิบายใน Inspector
        public string displayName = ""; // ชื่อแผนที่ที่แสดงให้ผู้เล่น

        [Tooltip("Obby scene of this map, e.g. \"Obby_Rainforest\" (both levels merged into one course, story 004).")] // คำอธิบายใน Inspector
        public string sceneName = ""; // ชื่อ scene ด่านของแผนที่นี้

        [Tooltip("2D bottle art animated on the Loading screen.")] // คำอธิบายใน Inspector
        public Sprite bottleSprite; // รูปขวดในหน้าโหลด

        [Tooltip("Map art used on the map-select button.")] // คำอธิบายใน Inspector
        public Sprite thumbnail; // รูปบนปุ่มเลือกแผนที่

        [Tooltip("The map's weather colour: the map name and Loading text on the Loading screen use it.")] // คำอธิบายใน Inspector
        public Color themeColour = Color.white; // สีประจำอากาศของแผนที่
    }

    /// <summary>
    /// แผนที่สี่แผ่นที่ผู้เล่นเลือกได้ที่เคาน์เตอร์ และค่าปรับของหน้าโหลด (story-002 ข้อ 3-5)
    /// </summary>
    [CreateAssetMenu(fileName = "MapCatalog", menuName = "Weather For Sale/Shop/Map Catalog")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class MapCatalog : ScriptableObject // รายการแผนที่ทั้งหมด
    {
        [Tooltip("Maps in button order.")] // คำอธิบายใน Inspector
        public MapEntry[] maps = Array.Empty<MapEntry>(); // แผนที่เรียงตามปุ่ม

        [Tooltip("The Loading screen stays up at least this long, seconds, even if the scene loads faster.")] // คำอธิบายใน Inspector
        [Min(0f)] public float minLoadingSeconds = 1.5f; // หน้าโหลดค้างอย่างน้อยกี่วินาที

        /// <summary>จำนวนแผนที่</summary>
        public int Count => maps?.Length ?? 0; // นับแผนที่ ถ้าไม่มีเป็น 0

        /// <summary>คืนแผนที่ที่มี <paramref name="id"/> หรือ null ถ้าไม่มี</summary>
        public MapEntry Find(string id) // ค้นหาแผนที่จาก id
        {
            if (maps == null || string.IsNullOrEmpty(id)) return null; // ไม่มีข้อมูลให้ค้น
            foreach (MapEntry entry in maps) // ไล่ดูทุกแผนที่
            {
                if (entry != null && entry.id == id) return entry; // เจอแผนที่ที่ id ตรง
            }
            return null; // ไม่เจอ
        }
    }
}
