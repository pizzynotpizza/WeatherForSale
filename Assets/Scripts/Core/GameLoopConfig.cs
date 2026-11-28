using UnityEngine; // ใช้ ScriptableObject และ attribute ของ Unity

namespace WeatherForSale.Core // กลุ่มโค้ดหลักของเกม
{
    /// <summary>
    /// ชื่อ scene และกติกาของลูป ร้าน -> obby -> ดูดอากาศ -> ร้าน (story-003)
    /// </summary>
    [CreateAssetMenu(fileName = "GameLoopConfig", menuName = "Weather For Sale/Game Loop Config")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class GameLoopConfig : ScriptableObject // ไฟล์ตั้งค่าของลูปเกม
    {
        [Tooltip("Shop scene loaded after the Complete screen's Next button.")] // คำอธิบายใน Inspector
        public string shopSceneName = "Shop"; // ชื่อ scene ร้านค้าที่กลับไปหลังจบด่าน

        [Tooltip("Obby scenes per map (1: since story 004 each map's two levels are one merged scene). Passing the last one starts the in-place suction.")] // คำอธิบายใน Inspector
        [Min(1)] public int levelsPerMap = 1; // จำนวน scene obby ต่อหนึ่งแผนที่

        [Tooltip("Obby scene name pattern. {0} = map display name (MapCatalog), {1} = level number (1-based).")] // คำอธิบายใน Inspector
        public string levelSceneFormat = "Obby_{0}_{1}"; // รูปแบบชื่อ scene ของแต่ละด่าน

        [Tooltip("Map used when a loop scene is played directly without a shop run and the scene has no map of its own (none of the current scenes; obby scenes carry their own map id).")] // คำอธิบายใน Inspector
        public string fallbackMapId = "rainforest"; // แผนที่สำรองเมื่อเปิด scene ตรงๆ โดยไม่ผ่านร้าน

        /// <summary>ชื่อ scene ของด่านที่ <paramref name="levelIndex"/> (เริ่มที่ 1) ของแผนที่ <paramref name="mapDisplayName"/></summary>
        public string LevelSceneName(string mapDisplayName, int levelIndex) => string.Format(levelSceneFormat, mapDisplayName, levelIndex); // ประกอบชื่อ scene จากชื่อแผนที่และเลขด่าน
    }
}
