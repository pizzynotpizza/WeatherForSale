using System.Collections.Generic; // ใช้ Dictionary
using System.IO; // ใช้ Path อ่านชื่อไฟล์
using UnityEditor; // เครื่องมือของ Editor
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.EditorTools // เครื่องมือฝั่ง Editor
{
    /// <summary>
    /// Sets the import settings of the sliced UI sprite sheet (Assets/Art/UI/Sheet) and the other UI art:
    /// Sprite, no mip maps, uncompressed with bilinear filtering (block compression broke the small pieces' edges
    /// when scaled up), and 9-slice borders on the stretchable panels, buttons and bars.
    /// The pieces were cut from Docs/Reference/Weather for Sale UI Sprite Sheet.png.
    /// </summary>
    public static class UiSheetImporter // ตั้งค่านำเข้ารูป UI
    {
        private const string Folder = "Assets/Art/UI/Sheet"; // โฟลเดอร์ชีต UI
        private const string LogoPath = "Assets/Art/UI/WeatherForSale_Logo.png"; // โลโก้เกม

        // ขอบ 9-slice เป็น (ซ้าย, ล่าง, ขวา, บน) หน่วยพิกเซล
        private static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4> // ขอบของแต่ละรูป
        {
            // UI v2: ปุ่มไม้น้ำผึ้งและปุ่มเขียวใบไม้ กว้าง 760 px ล็อกแค่ปลายมน
            { "BtnWoodA", new Vector4(100, 0, 100, 0) }, { "BtnWoodB", new Vector4(100, 0, 100, 0) }, { "BtnGrey", new Vector4(44, 30, 44, 30) }, // ปุ่มไม้และปุ่มเทา
            { "BtnBlueA", new Vector4(100, 0, 100, 0) }, { "BtnBlueB", new Vector4(100, 0, 100, 0) }, { "BtnBlueGrey", new Vector4(44, 30, 44, 30) }, // ปุ่มเขียวและปุ่มเทา
            // แผ่นกระดาษ v2 1200 x 740: กรอบไม้ 78-82 px ด้านบนมีตรา 152 px
            { "PanelLarge", new Vector4(80, 75, 82, 152) }, { "PanelSmall", new Vector4(80, 75, 82, 152) }, // แผ่นป้ายใหญ่/เล็ก
            { "DialogFrame", new Vector4(54, 54, 54, 54) }, // กรอบกล่องข้อความแบบแรก (ผู้ใช้เลือก)
            { "AchievementRow", new Vector4(40, 28, 40, 28) }, { "CapsuleWood", new Vector4(38, 30, 38, 30) }, // แถวความสำเร็จ และแคปซูลไม้
            { "CapsuleSmall", new Vector4(30, 24, 30, 24) }, { "WoodBarLong", new Vector4(40, 24, 40, 24) }, // แคปซูลเล็ก และแถบไม้ยาว
            { "WoodBarSmall", new Vector4(30, 20, 30, 20) }, { "SliderTrack", new Vector4(30, 18, 30, 18) }, // แถบไม้สั้น และรางสไลเดอร์
            { "PlayerFrame", new Vector4(70, 30, 70, 30) }, { "PlayerFillGreen", new Vector4(30, 20, 30, 20) }, { "PlayerEmpty", new Vector4(30, 20, 30, 20) }, // แถบเลือดผู้เล่น
        };

        // ปุ่ม v2 วาดครึ่งขนาด: ปลายมน 100 px กินแค่ 50 หน่วยบนปุ่มสูง 100-120 หน่วย
        private static readonly Dictionary<string, float> PixelsPerUnit = new Dictionary<string, float> // พิกเซลต่อหน่วยที่ไม่ใช่ 100
        {
            { "BtnWoodA", 200f }, { "BtnWoodB", 200f }, { "BtnBlueA", 200f }, { "BtnBlueB", 200f }, // ปุ่ม v2 ทั้งสี่
        };

        /// <summary>Menu entry: (re)applies the import settings.</summary>
        [MenuItem("Weather For Sale/Apply UI Sheet Import Settings")] // เมนูใน Editor
        public static void Apply() // ตั้งค่านำเข้าทั้งหมด
        {
            ConfigureFolder(Folder, true); // ชีต UI (ใช้ขอบตามตาราง)
            Configure(LogoPath, Vector4.zero); // โลโก้
            ConfigureFolder("Assets/Art/UI/Boss", true); // รูป UI ของบอส (ใช้ขอบตามตาราง)
            Configure("Assets/Art/UI/Button_Start.png", Vector4.zero); // ปุ่มเริ่ม
            Configure("Assets/Art/UI/Button_Quit.png", Vector4.zero); // ปุ่มออก
            ConfigureFolder("Assets/Art/UI/Maps", false); // รูปแผนที่ (ไม่มีขอบ)
            ConfigureFolder("Assets/Art/UI/Bottles", false); // รูปขวด (ไม่มีขอบ)
            AssetDatabase.SaveAssets(); // บันทึก asset
            AssetDatabase.Refresh(); // รีเฟรชโปรเจกต์
        }

        private static void ConfigureFolder(string folder, bool useBorders) // ตั้งค่าทุกรูปในโฟลเดอร์
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder })) // วนทุกรูป
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); // ที่อยู่รูป
                Vector4 border = Vector4.zero; // ขอบเริ่มต้นไม่มี
                if (useBorders) Borders.TryGetValue(Path.GetFileNameWithoutExtension(path), out border); // หาขอบจากตาราง
                Configure(path, border); // ตั้งค่ารูปนี้
            }
        }

        private static void Configure(string path, Vector4 border) // ตั้งค่านำเข้ารูปเดียว
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter; // ตัวนำเข้ารูป
            if (importer == null) return; // ไม่ใช่รูปก็เลิก
            importer.textureType = TextureImporterType.Sprite; // เป็น Sprite
            importer.spriteImportMode = SpriteImportMode.Single; // Sprite เดี่ยว
            importer.alphaIsTransparency = true; // alpha เป็นความโปร่งใส
            importer.mipmapEnabled = false; // ปิด mipmap
            importer.maxTextureSize = 2048; // ขนาดสูงสุด
            importer.spritePixelsPerUnit = PixelsPerUnit.TryGetValue(Path.GetFileNameWithoutExtension(path), out float ppu) ? ppu : 100f; // พิกเซลต่อหน่วย
            importer.spriteBorder = border; // ขอบ 9-slice
            importer.textureCompression = TextureImporterCompression.Uncompressed; // ไม่บีบอัด
            importer.filterMode = FilterMode.Bilinear; // กรองแบบ bilinear
            importer.SaveAndReimport(); // นำเข้าใหม่
        }
    }
}
