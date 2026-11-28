using UnityEngine; // ใช้ ScriptableObject
#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorApplication ตอนอยู่ใน Editor
#endif

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>รอบการเล่นนี้เริ่มจากหน้า Title แบบไหน</summary>
    public enum PlayMode // โหมดการเล่น
    {
        /// <summary>โหมด Story: มีคัตซีน ลูกค้าสี่คน และฉากจบ</summary>
        Story, // โหมดเนื้อเรื่อง
        /// <summary>โหมด Stage (Freeplay): เลือกแมพเดียว (หรือบอสลับ) จากหน้าเลือกด่าน ไม่มีคัตซีน</summary>
        Freeplay, // โหมดเล่นอิสระ
    }

    /// <summary>คัตซีนที่ฉาก Cutscene จะเล่นต่อไป</summary>
    public enum CutsceneId // รหัสคัตซีน
    {
        /// <summary>แซมตื่น แต่งตัว เดินไปร้าน และเจอโน้ตของลุงจอห์น</summary>
        Opening, // คัตซีนเปิดเรื่อง
        /// <summary>ขายลูกค้าครบสี่คนแต่ Shard ไม่ครบ</summary>
        NormalEnding, // ฉากจบปกติ
        /// <summary>Shard ครบสี่: Tempest โผล่มาและ Shard กลายเป็นขวดสีม่วง</summary>
        TrueIntro, // เปิดทางฉากจบจริง
        /// <summary>หลังผนึก Tempest: ฟ้าใส สายรุ้ง แล้วไปหน้า Complete</summary>
        TrueEnding, // ฉากจบจริง
    }

    /// <summary>
    /// สถานะรอบการเล่นข้ามฉาก: Story หรือ Freeplay, คัตซีนถัดไป และยอดรวมของวันสำหรับหน้า Story Complete
    /// เป็น asset ที่ฉากต่างๆ อ้างถึง (ไม่ใช่ singleton) เหมือน ShopSession (story-006, story-007)
    /// </summary>
    [CreateAssetMenu(menuName = "Weather For Sale/Game Mode State", fileName = "GameModeState")] // เมนูสร้าง asset
    public sealed class GameModeState : ScriptableObject // สถานะโหมดเกม
    {
        [Header("Scene names (Build Settings)")] // หัวข้อ: ชื่อฉาก
        public string titleScene = "Title"; // ชื่อฉากหน้าแรก
        public string cutsceneScene = "Cutscene"; // ชื่อฉากคัตซีน
        public string shopScene = "Shop"; // ชื่อฉากร้าน
        public string levelSelectScene = "LevelSelect"; // ชื่อฉากเลือกด่าน
        public string bossScene = "Boss_Tempest"; // ชื่อฉากบอส

        [System.NonSerialized] private PlayMode mode = PlayMode.Story; // โหมดตอนนี้
        [System.NonSerialized] private CutsceneId pendingCutscene = CutsceneId.Opening; // คัตซีนที่รอเล่น
        [System.NonSerialized] private int dayStars; // ดาวรวมของวัน
        [System.NonSerialized] private float daySeconds; // เวลารวมของวัน
        [System.NonSerialized] private int secretStars; // ดาวลับจากบอส
        [System.NonSerialized] private readonly System.Collections.Generic.HashSet<string> runShards = new System.Collections.Generic.HashSet<string>(); // แมพที่เก็บ Shard ได้ในรอบ Story นี้

        /// <summary>Story หรือ Freeplay</summary>
        public PlayMode Mode => mode; // โหมดตอนนี้

        /// <summary>true ในโหมด Stage (Freeplay)</summary>
        public bool IsFreeplay => mode == PlayMode.Freeplay; // อยู่โหมดอิสระไหม

        /// <summary>คัตซีนที่ฉาก Cutscene จะเล่น</summary>
        public CutsceneId PendingCutscene => pendingCutscene; // คัตซีนที่รอเล่น

        /// <summary>ดาวที่ได้ตลอดวันในโหมด Story (0-12)</summary>
        public int DayStars => dayStars; // ดาวรวมของวัน

        /// <summary>วินาทีที่ใช้ตลอดวัน (ทุกแมพ obby และการดูด)</summary>
        public float DaySeconds => daySeconds; // เวลารวมของวัน

        /// <summary>ดาวลับ (0-3) จากการสู้ Tempest รอบนี้</summary>
        public int SecretStars => secretStars; // ดาวลับรอบนี้

        /// <summary>จำดาวลับจากการชนะ Tempest รอบนี้ (ไว้โชว์หน้า Story Complete)</summary>
        public void SetSecretStars(int stars) => secretStars = Mathf.Clamp(stars, 0, 3); // เก็บดาวลับ 0-3

        /// <summary>จำนวน Shard ที่เก็บได้ในรอบ Story นี้ (เริ่มใหม่เป็น 0 ทุกครั้งที่กด Start)</summary>
        public int RunShardCount => runShards.Count; // นับ Shard ของรอบนี้

        /// <summary>จำว่าเก็บ Shard ของแมพ <paramref name="mapId"/> ได้ในรอบนี้ (Freeplay ไม่นับ)</summary>
        public void AddRunShard(string mapId) { if (mode == PlayMode.Story && !string.IsNullOrEmpty(mapId)) runShards.Add(mapId); } // เพิ่ม Shard ของรอบ

        private void OnEnable() // ตอน asset ถูกเปิดใช้
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // เก็บสถานะไว้แม้ฉากที่โหลดไม่ได้อ้างถึง
            ResetDay(); // ล้างยอดของวัน
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // ถอดก่อนกันผูกซ้ำ
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged; // ฟังตอนกด Play
#endif
        }

        private void OnDisable() // ตอน asset ถูกปิด
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // เลิกฟังตอนกด Play
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange change) // เมื่อสถานะ Play เปลี่ยน
        {
            if (change == PlayModeStateChange.ExitingEditMode) BeginStory(); // กด Play ใหม่ก็รีเซ็ตเป็น Story
        }
#endif

        /// <summary>เริ่มโหมด Story: ล้างยอดของวัน และตั้งคัตซีนเปิดเรื่องเป็นอันถัดไป</summary>
        public void BeginStory() // เริ่มโหมดเนื้อเรื่อง
        {
            mode = PlayMode.Story; // ตั้งเป็นโหมด Story
            pendingCutscene = CutsceneId.Opening; // เล่นคัตซีนเปิดเรื่องก่อน
            ResetDay(); // ล้างยอดของวัน
        }

        /// <summary>เริ่มโหมด Stage (Freeplay)</summary>
        public void BeginFreeplay() // เริ่มโหมดอิสระ
        {
            mode = PlayMode.Freeplay; // ตั้งเป็นโหมดอิสระ
            ResetDay(); // ล้างยอดของวัน
        }

        /// <summary>ตั้งคัตซีนที่ฉาก Cutscene จะเล่นต่อไป</summary>
        public void SetCutscene(CutsceneId id) => pendingCutscene = id; // จำคัตซีนถัดไป

        /// <summary>บวกผลแมพที่ผ่านเข้ายอดของวัน (Freeplay ไม่นับ)</summary>
        public void AddMapResult(int stars, float seconds) // บันทึกผลแมพ
        {
            if (mode != PlayMode.Story) return; // ไม่ใช่ Story ไม่นับ
            dayStars += Mathf.Clamp(stars, 0, 3); // บวกดาว 0-3
            if (seconds > 0f) daySeconds += seconds; // บวกเวลาถ้ามากกว่า 0
        }

        private void ResetDay() // ล้างยอดของวัน
        {
            secretStars = 0; // ล้างดาวลับ
            runShards?.Clear(); // ล้าง Shard ของรอบ
            dayStars = 0; // ล้างดาว
            daySeconds = 0f; // ล้างเวลา
        }
    }
}
