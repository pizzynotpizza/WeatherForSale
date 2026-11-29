using UnityEngine; // ใช้ MonoBehaviour, Debug, Application
using UnityEngine.SceneManagement; // ใช้โหลด scene
using UnityEngine.UI; // ใช้ Button และ Text
using WeatherForSale.Obby; // ใช้ ObbyLevelManager และ ShardPickup
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ ShopSession และ MapCatalog
using WeatherForSale.Suction; // ใช้ SuctionStage และ SuctionStrings

namespace WeatherForSale.Core // กลุ่มโค้ดหลักของเกม
{
    /// <summary>
    /// พาผู้เล่นผ่านหนึ่งรอบของแผนที่: ด่าน obby (หนึ่ง scene ต่อแผนที่ตั้งแต่ story 004) มินิเกมดูดที่ท้ายด่าน
    /// (<see cref="SuctionStage"/>) แล้วกลับร้านพร้อมขวด ยอดรวมของรอบเก็บใน <see cref="ShopSession"/> ไม่มี singleton
    /// ถ้าเปิด scene ตรงจาก Editor จะเริ่มรอบบนแผนที่ของ scene นี้ (หรือ <see cref="GameLoopConfig.fallbackMapId"/>)
    /// จบด่านสุดท้ายแล้วเริ่มดูดทันที เวลาดูดไม่จำกัดแต่ถูกบวกเข้าเวลารวม Game Over ใช้ปุ่ม Restart เดิม
    /// (<see cref="ObbyLevelManager.RestartLevel"/>) ที่โหลดด่านเดิมและเก็บรอบไว้ (story-003 ข้อ 1, 8, 9)
    /// </summary>
    public sealed class GameLoopController : MonoBehaviour // ตัวคุมลูปของหนึ่งแผนที่
    {
        [SerializeField] private GameLoopConfig config; // ค่าตั้งลูปเกม
        [SerializeField] private ShopSession session; // ข้อมูลรอบที่ส่งต่อข้าม scene
        [SerializeField] private MapCatalog catalog; // รายการแผนที่
        [SerializeField] private SuctionStrings strings; // ข้อความของมินิเกมดูด
        [SerializeField, Tooltip("Saved progress (story 005): deaths, the Shard and the cleared map's stars are recorded here.")] // คำอธิบายใน Inspector
        private ProgressService progress; // ระบบบันทึกความคืบหน้า
        [SerializeField, Tooltip("Story or Freeplay (story 006/007): Freeplay runs return to Level Select; Story runs add to the day totals.")] // คำอธิบายใน Inspector
        private WeatherForSale.Story.GameModeState modeState; // โหมดเนื้อเรื่องหรือเล่นอิสระ

        [Header("Obby level")] // หัวข้อใน Inspector
        [SerializeField] private ObbyLevelManager level; // ตัวคุมด่าน obby
        [SerializeField, Tooltip("1-based obby level number of this scene; 0 = not an obby level.")] // คำอธิบายใน Inspector
        private int levelIndex; // เลขด่านของ scene นี้
        [SerializeField, Tooltip("Map id of this scene, used only when the scene is played without a shop run.")] // คำอธิบายใน Inspector
        private string sceneMapId = ""; // แผนที่ของ scene นี้ ใช้ตอนเปิดตรง
        [SerializeField, Tooltip("Button on the Level Complete panel that continues the run.")] // คำอธิบายใน Inspector
        private Button nextButton; // ปุ่มไปด่านต่อไป
        [SerializeField] private Text nextButtonLabel; // ข้อความบนปุ่มไปต่อ
        [SerializeField, Tooltip("In-place suction started when the map's last level is completed (level 2 scenes only).")] // คำอธิบายใน Inspector
        private SuctionStage suctionStage; // ฉากดูดอากาศท้ายด่าน

        [Header("Loading back to the shop (Story)")] // หัวข้อ: หน้าโหลดตอนกลับร้าน
        [SerializeField, Tooltip("Loading screen like the map warp (Sam running), shown after Stage Complete > Next while the Shop loads (Story only).")] // คำอธิบายใน Inspector
        private WeatherForSale.UI.LoadingScreen returnLoading; // หน้าโหลดกลับร้าน
        [SerializeField, Tooltip("Text under Sam.")] // คำอธิบายใน Inspector
        private string returnLoadingLabel = "Returning to the shop..."; // ข้อความใต้แซม

        private ShardPickup[] shards; // เศษคริสตัลทั้งหมดใน scene
        private bool levelResultRecorded; // บันทึกผลด่านแล้วหรือยัง
        private bool suctionRunning; // กำลังเล่นมินิเกมดูดอยู่ไหม
        private bool loading; // กำลังโหลด scene อยู่ไหม
        private int recordedDeaths; // จำนวนการตายที่บันทึกไปแล้ว

        /// <summary>ข้อมูลรอบที่ใช้ร่วมกันข้าม scene</summary>
        public ShopSession Session => session; // อ่าน session

        /// <summary>แผนที่ของรอบนี้ หรือ null ถ้าไม่มีในรายการ</summary>
        public MapEntry CurrentMap => catalog != null && session != null ? catalog.Find(session.ChosenMapId) : null; // หาแผนที่ปัจจุบัน

        private void Awake() // ตอนเริ่ม
        {
            if (session == null) // ไม่ได้ใส่ session
            {
                Debug.LogError("[GameLoopController] No ShopSession assigned; the run cannot be tracked."); // แจ้งข้อผิดพลาด
                return; // ทำต่อไม่ได้
            }

            if (!session.HasActiveRun) // เปิด scene ตรงโดยไม่ผ่านร้าน
            {
                string mapId = !string.IsNullOrEmpty(sceneMapId) ? sceneMapId : (config != null ? config.fallbackMapId : null); // ใช้แผนที่ของ scene หรือแผนที่สำรอง
                session.RecordDeparture(session.CustomerIndex, mapId); // เริ่มรอบใหม่
                Debug.Log("[GameLoopController] No shop run in progress (scene played directly); starting a run on map '" + mapId + "'."); // แจ้งว่าเริ่มรอบเอง
            }
            session.SetRunLevel(levelIndex); // บันทึกว่าอยู่ด่านไหน
        }

        private void OnEnable() // เริ่มฟังเหตุการณ์
        {
            if (level != null) // มีตัวคุมด่าน
            {
                level.StateChanged += OnLevelStateChanged; // ฟังการเปลี่ยนสถานะด่าน
                level.DeathCountChanged += OnDeathCountChanged; // ฟังจำนวนการตาย
            }
            if (nextButton != null) nextButton.onClick.AddListener(AdvanceAfterLevel); // ผูกปุ่มไปต่อ
        }

        private void OnDisable() // เลิกฟังเหตุการณ์
        {
            if (level != null) // มีตัวคุมด่าน
            {
                level.StateChanged -= OnLevelStateChanged; // เลิกฟังสถานะด่าน
                level.DeathCountChanged -= OnDeathCountChanged; // เลิกฟังการตาย
            }
            if (nextButton != null) nextButton.onClick.RemoveListener(AdvanceAfterLevel); // เลิกผูกปุ่มไปต่อ
        }

        private void Start() // หลัง Awake ทุกตัว
        {
            if (nextButtonLabel != null && strings != null) nextButtonLabel.text = strings.levelNextLabel; // ใส่ข้อความปุ่มไปต่อ
            shards = FindObjectsByType<ShardPickup>(FindObjectsSortMode.None); // หาเศษคริสตัลที่ซ่อนในแผนที่
            foreach (ShardPickup shard in shards) shard.Collected += OnShardCollected; // ฟังการเก็บเศษ
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (shards == null) return; // ยังไม่ได้หาเศษ
            foreach (ShardPickup shard in shards) // ไล่ทุกเศษ
            {
                if (shard != null) shard.Collected -= OnShardCollected; // เลิกฟังการเก็บ
            }
        }

        private void OnShardCollected(ShardPickup shard) // เมื่อเก็บเศษคริสตัล
        {
            if (session != null) session.MarkShardCollected(); // บันทึกในรอบนี้
            if (progress != null && session != null) progress.RecordShard(session.ChosenMapId); // บันทึกลงเซฟ
            if (modeState != null && session != null) modeState.AddRunShard(session.ChosenMapId); // นับ Shard ของรอบ Story นี้ (ใช้เลือกฉากจบ)
        }

        private void OnDeathCountChanged(int deathCount) // บันทึกการตายทันทีที่เกิด (สำหรับความสำเร็จตาย 10 ครั้ง)
        {
            int added = deathCount - recordedDeaths; // จำนวนที่เพิ่มขึ้น
            recordedDeaths = deathCount; // จำยอดล่าสุด
            if (added > 0 && progress != null) progress.RecordDeaths(added); // บันทึกลงเซฟ
        }

        /// <summary>มินิเกมดูดเรียกตอนแสดงหน้า Complete: บันทึกแผนที่ที่ผ่านและ <paramref name="stars"/> (เก็บค่าที่ดีที่สุด)</summary>
        public void RecordMapCleared(int stars) // บันทึกการผ่านแผนที่
        {
            if (progress != null && session != null) progress.RecordMapCleared(session.ChosenMapId, stars); // บันทึกดาวลงเซฟ
            if (modeState != null && session != null) modeState.AddMapResult(stars, session.RunSeconds); // บวกผลเข้ายอดของวัน
        }

        /// <summary>หลังผ่านด่านที่ไม่ใช่ด่านสุดท้าย: โหลดด่านถัดไป ใช้ได้เฉพาะตอนด่านจบแล้ว ผูกกับปุ่ม Next</summary>
        public void AdvanceAfterLevel() // ไปด่านถัดไป
        {
            if (level == null || level.State != ObbyLevelState.Completed || config == null) return; // ด่านยังไม่จบ
            if (IsLastLevel) return; // ด่านสุดท้ายให้มินิเกมดูดทำต่อ

            MapEntry map = CurrentMap; // แผนที่ปัจจุบัน
            if (map == null) // ไม่มีในรายการ
            {
                Debug.LogWarning("[GameLoopController] Map '" + (session != null ? session.ChosenMapId : "?") // เตือนว่าหาแผนที่ไม่เจอ
                                 + "' is not in the MapCatalog; cannot find its next level."); // ต่อข้อความเตือน
                return; // ไปต่อไม่ได้
            }
            LoadScene(config.LevelSceneName(map.displayName, levelIndex + 1)); // โหลดด่านถัดไป
        }

        /// <summary>จบรอบ: บันทึกว่าได้ขวดกลับมาแล้วโหลดร้าน ซึ่ง ShopFlowController.ResumeFromSession จะวางขวดบนเคาน์เตอร์</summary>
        public void ReturnToShop() // กลับร้าน
        {
            if (session == null || config == null) return; // ข้อมูลไม่ครบ
            session.SetRunLevel(0); // ออกจากด่านแล้ว
            if (modeState != null && modeState.IsFreeplay) // โหมดเล่นอิสระ ไม่มีลูกค้ารอรับขวด
            {
                session.ResetSession(); // ล้างรอบ
                LoadScene(modeState.levelSelectScene); // กลับหน้าเลือกด่าน
                return; // จบ
            }
            session.ReturnWithBottle(); // บันทึกว่ามีขวดกลับมา
            if (returnLoading != null && !loading && Application.CanStreamedLevelBeLoaded(config.shopSceneName)) // มีหน้าโหลด
            {
                loading = true; // กันโหลดซ้ำ
                returnLoading.BeginScene(config.shopSceneName, returnLoadingLabel, catalog != null ? catalog.minLoadingSeconds : 5f); // แซมวิ่ง "Returning to the shop..." แล้วเปิดร้าน
            }
            else LoadScene(config.shopSceneName); // ไม่มีหน้าโหลด: โหลดร้านตรงๆ
        }

        /// <summary>มินิเกมดูดเรียกเมื่อขวดเต็ม: บวกเวลาที่ใช้ดูดเข้ารอบ (เวลาด่านบวกไปแล้วตอนผ่านด่าน)</summary>
        public void SuctionCollected(float suctionSeconds) // ดูดเสร็จ
        {
            if (!suctionRunning) return; // ไม่ได้ดูดอยู่
            suctionRunning = false; // จบการดูด
            if (session != null) session.AddRunSeconds(suctionSeconds); // บวกเวลาดูด
        }

        private void OnLevelStateChanged(ObbyLevelState state) // เมื่อสถานะด่านเปลี่ยน
        {
            if (state == ObbyLevelState.Playing || levelResultRecorded || session == null) return; // ยังเล่นอยู่หรือบันทึกไปแล้ว
            levelResultRecorded = true; // บันทึกครั้งเดียว

            session.AddRunDeaths(level.DeathCount); // นับการตายทุกครั้งที่ลอง
            if (state != ObbyLevelState.Completed) return; // ไม่ผ่านด่าน ไม่นับเวลา
            if (level.Timer != null) session.AddRunSeconds(level.Timer.Duration - level.Timer.Remaining); // บวกเวลาของรอบที่ผ่าน

            if (IsLastLevel && suctionStage != null) // ด่านสุดท้ายและมีฉากดูด
            {
                suctionRunning = true; // เริ่มดูด ไม่จำกัดเวลา
                suctionStage.Begin(session.ChosenMapId); // เริ่มมินิเกมดูดของแผนที่นี้
                return; // จบ
            }

            if (IsLastLevel) // ด่านสุดท้ายแต่ไม่มีฉากดูด
            {
                Debug.LogWarning("[GameLoopController] Last level completed but no SuctionStage is assigned; rebuild the scene with ObbyTestSceneBuilder.BuildMaps()."); // เตือนให้สร้าง scene ใหม่
            }
        }

        private bool IsLastLevel => suctionStage != null || (config != null && levelIndex >= Mathf.Max(1, config.levelsPerMap)); // scene ที่มีฉากดูดคือด่านสุดท้ายเสมอ

        private void LoadScene(string sceneName) // โหลด scene แบบกันซ้ำ
        {
            if (loading) return; // กำลังโหลดอยู่แล้ว
            if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName)) // ไม่มี scene ใน Build Settings
            {
                Debug.LogWarning("[GameLoopController] Scene '" + sceneName // เตือนว่าไม่มี scene
                                 + "' is not in Build Settings (File > Build Profiles > Scene List)."); // ต่อข้อความเตือน
                return; // โหลดไม่ได้
            }
            loading = true; // กันโหลดซ้ำ
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single); // เริ่มโหลด scene
        }
    }
}
