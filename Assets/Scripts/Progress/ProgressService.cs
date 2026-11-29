using System; // ใช้ Action, Exception, Array
using System.Collections.Generic; // ใช้ List
using UnityEngine; // ใช้ ScriptableObject, JsonUtility
using WeatherForSale.Shop; // ใช้ AchievementId และ IAchievementSource
#if UNITY_EDITOR
using UnityEditor; // ใช้ EditorApplication ตอนอยู่ใน Editor
#endif

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>ฉากจบที่ดูแล้ว (บันทึกโดย story 006)</summary>
    public enum EndingKind // ชนิดฉากจบ
    {
        /// <summary>ฉากจบปกติ</summary>
        Normal, // ฉากจบปกติ
        /// <summary>ฉากจบจริง</summary>
        True, // ฉากจบจริง
    }

    /// <summary>
    /// ความคืบหน้าที่เซฟข้ามการเล่น: Shard, ดาวดีที่สุด, ฉากจบ, achievement, จำนวนตาย, แมพที่ผ่าน, ธงบอสลับ
    /// อ้างผ่านช่อง serialized (ไม่ใช่ singleton) เลือกที่เก็บตามแพลตฟอร์ม หรือฉีดเองด้วย <see cref="UseStore"/>
    /// ทุกการ Record จะเซฟทันทีและโชว์ป้ายเมื่อปลดล็อก achievement ใหม่ เซฟเสียจะเริ่มใหม่โดยไม่ error (story-005)
    /// </summary>
    [CreateAssetMenu(fileName = "ProgressService", menuName = "Weather For Sale/Progress/Progress Service")] // เมนูสร้าง asset
    public sealed class ProgressService : ScriptableObject, IAchievementSource // ตัวจัดการเซฟความคืบหน้า
    {
        /// <summary>คีย์เก็บเซฟ ขึ้นต้น "weatherforsale." ไม่ให้ชนเกม itch.io อื่น</summary>
        public const string StorageKey = "weatherforsale.progress"; // ชื่อคีย์เซฟ

        [SerializeField] private AchievementRules rules = new AchievementRules(); // เกณฑ์ achievement

        [Header("Unlock notice")] // หัวข้อใน Inspector: ป้ายปลดล็อก
        [SerializeField] private string noticeTitle = "Achievement Unlocked!"; // ข้อความหัวป้าย
        [SerializeField, Tooltip("Names in book order: Die 10 times, Earn 12 stars, Normal Ending, True Ending.")] // คำอธิบายใน Inspector
        private string[] achievementNames = { "Die 10 times", "Earn 12 stars", "Normal Ending", "True Ending" }; // ชื่อ achievement ตามลำดับสมุด
        [SerializeField, Min(0.5f), Tooltip("Seconds each notice stays on screen.")] // คำอธิบายใน Inspector
        private float noticeSeconds = 3f; // ป้ายแสดงกี่วินาที

        [NonSerialized] private IProgressStore store; // ที่เก็บเซฟที่ใช้อยู่
        [NonSerialized] private ProgressData data; // ข้อมูลที่โหลดแล้ว
        [NonSerialized] private AchievementService achievements; // ตัวตรวจ achievement
        [NonSerialized] private AchievementToast toast; // ป้ายแจ้งเตือนบนจอ

        /// <summary>เรียกครั้งเดียวต่อ achievement ตอนปลดล็อก</summary>
        public event Action<AchievementId> AchievementUnlocked; // อีเวนต์ปลดล็อก achievement
        /// <summary>แจ้งทุกครั้งที่ปลดล็อก achievement ไม่ว่ามาจากตัวไหน (ระบบเสียงฟังอันนี้)</summary>
        public static event Action<AchievementId> AnyAchievementUnlocked; // อีเวนต์รวมสำหรับเสียง

        /// <summary>ข้อมูลความคืบหน้า (โหลดตอนเข้าถึงครั้งแรก)</summary>
        public ProgressData Data // ข้อมูลเซฟ
        {
            get // ตอนอ่าน
            {
                EnsureLoaded(); // โหลดก่อนถ้ายังไม่โหลด
                return data; // คืนข้อมูล
            }
        }

        private void OnEnable() // ตอน asset ถูกเปิดใช้
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // กันไม่ให้ Unity ปล่อย asset ทิ้ง
            ClearCache(); // ล้างข้อมูลค้าง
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
            if (change == PlayModeStateChange.ExitingEditMode) ClearCache(); // โหลดใหม่ทุกครั้งที่กด Play
        }
#endif

        /// <summary>ใช้ <paramref name="progressStore"/> ต่อจากนี้และโหลดใหม่จากที่นั่น</summary>
        public void UseStore(IProgressStore progressStore) // เปลี่ยนที่เก็บเซฟ
        {
            store = progressStore; // ตั้งที่เก็บใหม่
            data = null; // บังคับโหลดใหม่
        }

        /// <inheritdoc />
        public bool IsUnlocked(AchievementId id) => AchievementService.IsUnlocked(Data, id); // เช็กว่าได้ achievement แล้วไหม

        /// <summary>เพิ่มจำนวนตาย (ตก) ในยอดรวม ค่าที่ไม่เป็นบวกจะถูกข้าม</summary>
        public void RecordDeaths(int count) // บันทึกจำนวนตาย
        {
            if (count <= 0) return; // ไม่มีการตายก็ไม่ทำอะไร
            Data.totalDeaths += count; // บวกจำนวนตาย
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกว่าเก็บ Shard สีม่วงของ <paramref name="mapId"/> แล้ว</summary>
        public void RecordShard(string mapId) // บันทึกการเก็บ Shard
        {
            if (string.IsNullOrEmpty(mapId) || Data.shardMaps.Contains(mapId)) return; // ไม่มีรหัสหรือเก็บแล้วก็ข้าม
            data.shardMaps.Add(mapId); // เพิ่มแมพที่เก็บ Shard
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกแมพที่ผ่าน: เพิ่มในรายการแมพที่ผ่าน และเก็บดาวที่ดีที่สุดระหว่าง <paramref name="stars"/> (0-3) กับของเดิม</summary>
        public void RecordMapCleared(string mapId, int stars) // บันทึกการผ่านแมพ
        {
            if (string.IsNullOrEmpty(mapId)) return; // ไม่มีรหัสแมพก็ข้าม
            stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาวไว้ 0-3
            if (!Data.unlockedMaps.Contains(mapId)) data.unlockedMaps.Add(mapId); // เพิ่มแมพที่ผ่านถ้ายังไม่มี
            MapStars entry = data.FindStars(mapId); // หาดาวเดิมของแมพ
            if (entry == null) data.bestStars.Add(new MapStars { mapId = mapId, stars = stars }); // ยังไม่มีก็เพิ่มใหม่
            else entry.stars = Mathf.Max(entry.stars, stars); // มีแล้วเก็บค่าที่มากกว่า
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>บันทึกว่าดู <paramref name="ending"/> แล้ว (story 006 เรียก)</summary>
        public void RecordEnding(EndingKind ending) // บันทึกฉากจบ
        {
            if (ending == EndingKind.True) Data.trueEndingSeen = true; // ดูฉากจบจริงแล้ว
            else Data.normalEndingSeen = true; // ดูฉากจบปกติแล้ว
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>เซฟดาวลับ (0-3) จากการชนะ Tempest เก็บผลที่ดีที่สุด</summary>
        public void RecordSecretStars(int stars) // บันทึกดาวลับ
        {
            stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาวไว้ 0-3
            if (stars <= Data.secretStars) return; // ไม่ดีกว่าเดิมก็ข้าม
            data.secretStars = stars; // เก็บดาวใหม่
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>ตั้งธงบอสลับ (story 007 เป็นคนตัดสินว่าเมื่อไร)</summary>
        public void SetSecretBossUnlocked(bool unlocked) // ตั้งธงบอสลับ
        {
            if (Data.secretBossUnlocked == unlocked) return; // ค่าเดิมก็ไม่ต้องเซฟ
            data.secretBossUnlocked = unlocked; // ตั้งค่าใหม่
            Commit(); // เซฟและตรวจ achievement
        }

        /// <summary>ล้างเซฟทั้งหมดให้เหมือนผู้เล่นใหม่ (ดาว Shard ฉากจบ achievement จำนวนตก การปลดล็อก) แล้วบันทึกทันที</summary>
        public void ResetAll() // ล้างข้อมูลเกมทั้งหมด
        {
            EnsureLoaded(); // ให้มีที่เก็บเซฟก่อน
            data = new ProgressData(); // ข้อมูลใหม่ว่างเปล่า
            try // ลองเซฟ
            {
                store.Save(JsonUtility.ToJson(data)); // เขียนทับเซฟเดิม
            }
            catch (Exception e) // เซฟไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not save the reset progress. " + e.Message); // เตือนว่าเซฟไม่ได้
            }
        }

        /// <summary>แปลง JSON ที่เซฟ ถ้า null ว่าง หรือเสีย จะได้ค่าเริ่มต้นใหม่ (ไม่ throw)</summary>
        public static ProgressData Parse(string json) // แปลงข้อความเซฟเป็นข้อมูล
        {
            if (string.IsNullOrWhiteSpace(json)) return new ProgressData(); // ไม่มีเซฟก็เริ่มใหม่
            try // ลองแปลง
            {
                ProgressData parsed = JsonUtility.FromJson<ProgressData>(json); // แปลง JSON
                if (parsed == null) return new ProgressData(); // แปลงไม่ได้ก็เริ่มใหม่
                parsed.FillMissing(); // เติมลิสต์ที่หาย
                return parsed; // คืนข้อมูลที่แปลงได้
            }
            catch (Exception e) // JSON เสีย
            {
                Debug.LogWarning("[ProgressService] Saved progress is damaged; starting fresh. " + e.Message); // เตือนว่าเซฟเสีย
                return new ProgressData(); // เริ่มใหม่
            }
        }

        private void EnsureLoaded() // โหลดเซฟถ้ายังไม่โหลด
        {
            if (data != null) return; // โหลดแล้วไม่ต้องทำซ้ำ
            store ??= CreateDefaultStore(); // ยังไม่มีที่เก็บก็สร้างตามแพลตฟอร์ม
            achievements = new AchievementService(rules); // สร้างตัวตรวจ achievement
            string json = null; // ข้อความเซฟ
            try // ลองอ่าน
            {
                json = store.Load(); // อ่านเซฟ
            }
            catch (Exception e) // อ่านไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not read saved progress; starting fresh. " + e.Message); // เตือนว่าอ่านไม่ได้
            }
            data = Parse(json); // แปลงเป็นข้อมูล
            data.version = ProgressData.CurrentVersion; // อัปเวอร์ชันเป็นปัจจุบัน
        }

        private void Commit() // ตรวจ achievement แล้วเซฟ
        {
            List<AchievementId> unlocked = achievements.Evaluate(data); // หา achievement ที่เพิ่งได้
            try // ลองเซฟ
            {
                store.Save(JsonUtility.ToJson(data)); // เขียนเซฟเป็น JSON
            }
            catch (Exception e) // เซฟไม่ได้
            {
                Debug.LogWarning("[ProgressService] Could not save progress. " + e.Message); // เตือนว่าเซฟไม่ได้
            }
            foreach (AchievementId id in unlocked) // ไล่ achievement ที่เพิ่งได้
            {
                AchievementUnlocked?.Invoke(id); // แจ้งอีเวนต์
                AnyAchievementUnlocked?.Invoke(id); // แจ้งระบบเสียง
                ShowNotice(id); // โชว์ป้ายบนจอ
            }
        }

        private void ShowNotice(AchievementId id) // โชว์ป้าย achievement
        {
            if (!Application.isPlaying) return; // ไม่ได้เล่นอยู่ก็ไม่โชว์
            if (toast == null) toast = AchievementToast.Create(noticeSeconds); // ยังไม่มีป้ายก็สร้าง
            int index = Array.IndexOf(AchievementService.All, id); // ลำดับในสมุด
            string name = achievementNames != null && index >= 0 && index < achievementNames.Length // มีชื่อตั้งไว้ไหม
                ? achievementNames[index] : id.ToString(); // ใช้ชื่อที่ตั้ง ไม่มีใช้ชื่อ enum
            toast.Enqueue(noticeTitle, name); // ต่อคิวป้าย
        }

        private void ClearCache() // ล้างข้อมูลที่จำไว้
        {
            store = null; // ลืมที่เก็บ
            data = null; // ลืมข้อมูล
            toast = null; // ลืมป้าย
        }

        private static IProgressStore CreateDefaultStore() // เลือกที่เก็บตามแพลตฟอร์ม
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new LocalStorageProgressStore(StorageKey); // WebGL ใช้ localStorage
#else
            return new PlayerPrefsProgressStore(StorageKey); // ที่อื่นใช้ PlayerPrefs
#endif
        }
    }
}
