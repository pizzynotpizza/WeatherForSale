using System; // ใช้ [Serializable] และ Array
using UnityEngine; // ใช้ ScriptableObject, Sprite
using WeatherForSale.Progress; // ใช้ EndingKind

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>ภาพนิ่งหนึ่งภาพของคัตซีน: พื้นหลัง รูปตัวละคร (ไม่บังคับ) และข้อความหนึ่งบรรทัด</summary>
    [Serializable] // ให้ Unity เซฟใน asset ได้
    public sealed class CutsceneSlide // สไลด์หนึ่งภาพของคัตซีน
    {
        [Tooltip("Background picture; when empty the background colour fills the screen.")] // คำอธิบายใน Inspector
        public Sprite background; // รูปพื้นหลัง
        public Color backgroundColor = new Color(0.55f, 0.75f, 0.95f); // สีพื้นหลังเมื่อไม่มีรูป
        [Tooltip("Character shown beside the text box (optional).")] // คำอธิบายใน Inspector
        public Sprite portrait; // รูปตัวละครข้างกล่องข้อความ
        [Tooltip("Show the portrait on the right instead of the left.")] // คำอธิบายใน Inspector
        public bool portraitRight; // วางรูปตัวละครทางขวา
        [Tooltip("Keep the portrait over the CGI picture: tick it when the speaker is not drawn in the picture.")] // คำอธิบายใน Inspector
        public bool portraitOverPicture; // โชว์รูปตัวละครทับภาพ CGI
        [Tooltip("Speaker name above the text; empty for narration.")] // คำอธิบายใน Inspector
        public string speaker = ""; // ชื่อคนพูด
        [TextArea(2, 4)] public string text = ""; // ข้อความของสไลด์
        [Tooltip("A white lightning flash when the slide appears.")] // คำอธิบายใน Inspector
        public bool flash; // แฟลชฟ้าแลบตอนขึ้นสไลด์
        [Tooltip("The picture shakes while the slide shows (storm, wind).")] // คำอธิบายใน Inspector
        public bool shake; // ภาพสั่นระหว่างแสดง
        [Tooltip("Text in large white letters on black, centred, with no text box (the Normal Ending message).")] // คำอธิบายใน Inspector
        public bool bigCentredText; // ตัวหนังสือใหญ่กลางจอดำ
    }

    /// <summary>สิ่งที่เกิดหลังสไลด์สุดท้าย</summary>
    public enum CutsceneNext // ไปไหนต่อหลังคัตซีน
    {
        /// <summary>โหลดร้าน (เริ่มหรือต่อวันในโหมด Story)</summary>
        Shop, // ไปร้าน
        /// <summary>โหลดสนามบอส Tempest</summary>
        Boss, // ไปสู้บอส
        /// <summary>กลับหน้า Title</summary>
        Title, // กลับหน้าแรก
        /// <summary>แสดงหน้า Story Complete (ดาว เวลา เมนู)</summary>
        CompleteScreen, // ไปหน้าจบเนื้อเรื่อง
    }

    /// <summary>
    /// คัตซีนในรูปข้อมูล: ภาพนิ่งพร้อมข้อความ สิ่งที่ต้องเซฟตอนจบ และที่ที่จะไปต่อ แก้ใน Inspector
    /// ฉาก Cutscene จะเล่นอันที่ <see cref="GameModeState.PendingCutscene"/> ระบุ (story-006 ข้อ 3, 6, 7)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Cutscene", fileName = "Cutscene")] // เมนูสร้าง asset
    public sealed class CutsceneData : ScriptableObject // ข้อมูลคัตซีนหนึ่งเรื่อง
    {
        public CutsceneId id; // รหัสคัตซีน
        public CutsceneSlide[] slides = Array.Empty<CutsceneSlide>(); // สไลด์ทั้งหมด
        [Tooltip("Ending saved to the player's progress when this cutscene finishes (or is skipped); None for others.")] // คำอธิบายใน Inspector
        public bool recordsEnding; // จบแล้วบันทึกฉากจบไหม
        public EndingKind ending = EndingKind.Normal; // ฉากจบที่จะบันทึก
        public CutsceneNext next = CutsceneNext.Shop; // ไปไหนต่อหลังจบ
    }
}
