# ระบบหลักของรอบเล่น (`Assets/Scripts/Core`)

> คุมลูปหนึ่งแมพ: ออกจากร้าน → ด่าน obby → ดูดอากาศ → สรุปผล → กลับร้าน และเปลี่ยนเวลาของวันตามลูกค้าที่เล่นอยู่

**ไฟล์ในโฟลเดอร์นี้:** 3 script · 315 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [GameLoopConfig.cs](#gameloopconfigcs) | ชื่อ scene และกติกาของลูป ร้าน -> obby -> ดูดอากาศ -> ร้าน (story-003) | `LevelSceneName` | `shopSceneName`, `levelSceneFormat`, `fallbackMapId` | 26 |
| [GameLoopController.cs](#gameloopcontrollercs) | พาผู้เล่นผ่านหนึ่งรอบของแผนที่: ด่าน obby (หนึ่ง scene ต่อแผนที่ตั้งแต่ story 004) มินิเกมดูดที่ท้ายด่าน (`SuctionStage`) แล้วกลับร้านพร้อมขวด ยอดรวมของรอบเก็บใน `ShopSession` ไม่มี singleton ถ้าเปิด scene ตรงจาก Editor จะเริ่มรอบบนแผนที่ของ scene นี้ (หรือ `G | `RecordMapCleared`, `AdvanceAfterLevel`, `ReturnToShop`, `SuctionCollected` | `config`, `session`, `catalog`, `strings`, `progress`, `modeState`, `level`, `levelIndex` … | 214 |
| [StoryTimeOfDay.cs](#storytimeofdaycs) | เวลาของวันในด่าน obby ตามลูกค้าที่กำลังรับงาน (โหมด Story): ลูกค้าคนแรก = เช้า, คนที่สอง = กลางวัน, คนที่สาม = บ่าย, คนที่สี่ = เย็น (อิงจาก CGI เปิดเรื่องถึงฉากจบ) ทุกครั้งที่ผ่านด่าน เวลาก็เดินต่อ ปรับสีแดด มุมแดด สีท้องฟ้าของกล้อง หมอก และแสงรอบตัว โดยผสมกั | `Apply` | `name`, `tint`, `sunColour`, `sunIntensityScale`, `sunPitch`, `session`, `modeState`, `sun` … | 75 |

## รายละเอียดแต่ละ script

### GameLoopConfig.cs

- **class `GameLoopConfig`** — ชื่อ scene และกติกาของลูป ร้าน -> obby -> ดูดอากาศ -> ร้าน (story-003)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `shopSceneName` | `string` | `"Shop"` | ชื่อ scene ร้านค้าที่กลับไปหลังจบด่าน |
| `levelSceneFormat` | `string` | `"Obby_{0}_{1}"` | รูปแบบชื่อ scene ของแต่ละด่าน |
| `fallbackMapId` | `string` | `"rainforest"` | แผนที่สำรองเมื่อเปิด scene ตรงๆ โดยไม่ผ่านร้าน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `LevelSceneName` | public | ชื่อ scene ของด่านที่ `levelIndex` (เริ่มที่ 1) ของแผนที่ `mapDisplayName` |

### GameLoopController.cs

- **class `GameLoopController`** — พาผู้เล่นผ่านหนึ่งรอบของแผนที่: ด่าน obby (หนึ่ง scene ต่อแผนที่ตั้งแต่ story 004) มินิเกมดูดที่ท้ายด่าน (`SuctionStage`) แล้วกลับร้านพร้อมขวด ยอดรวมของรอบเก็บใน `ShopSession` ไม่มี singleton ถ้าเปิด scene ตรงจาก Editor จะเริ่มรอบบนแผนที่ของ scene นี้ (หรือ `GameLoopConfig.fallbackMapId`) จบด่านสุดท้ายแล้วเริ่มดูดทันที เวลาดูดไม่จำกัดแต่ถูกบวกเข้าเวลารวม Game Over ใช้ปุ่ม Restart เดิม (`ObbyLevelManager.RestartLevel`) ที่โหลดด่านเดิมและเก็บรอบไว้ (story-003 ข้อ 1, 8, 9)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `config` | `GameLoopConfig` | - | ค่าตั้งลูปเกม |
| `session` | `ShopSession` | - | ข้อมูลรอบที่ส่งต่อข้าม scene |
| `catalog` | `MapCatalog` | - | รายการแผนที่ |
| `strings` | `SuctionStrings` | - | ข้อความของมินิเกมดูด |
| `progress` | `ProgressService` | - | ระบบบันทึกความคืบหน้า |
| `modeState` | `WeatherForSale.Story.GameModeState` | - | โหมดเนื้อเรื่องหรือเล่นอิสระ |
| `level` | `ObbyLevelManager` | - | ตัวคุมด่าน obby |
| `levelIndex` | `int` | - | เลขด่านของ scene นี้ |
| `sceneMapId` | `string` | `""` | แผนที่ของ scene นี้ ใช้ตอนเปิดตรง |
| `nextButton` | `Button` | - | ปุ่มไปด่านต่อไป |
| `nextButtonLabel` | `Text` | - | ข้อความบนปุ่มไปต่อ |
| `suctionStage` | `SuctionStage` | - | ฉากดูดอากาศท้ายด่าน |
| `returnLoading` | `WeatherForSale.UI.LoadingScreen` | - | หน้าโหลดกลับร้าน |
| `returnLoadingLabel` | `string` | `"Returning to the shop..."` | ข้อความใต้แซม |
| `Session` | `ShopSession` | `> session` | อ่าน session |
| `CurrentMap` | `MapEntry` | `> catalog != null && session != null ? c` | หาแผนที่ปัจจุบัน |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Awake` | private | ตอนเริ่ม |
| `OnEnable` | private | เริ่มฟังเหตุการณ์ |
| `OnDisable` | private | เลิกฟังเหตุการณ์ |
| `Start` | private | หลัง Awake ทุกตัว |
| `OnDestroy` | private | ตอนถูกทำลาย |
| `OnShardCollected` | private | เมื่อเก็บเศษคริสตัล |
| `OnDeathCountChanged` | private | บันทึกการตายทันทีที่เกิด (สำหรับความสำเร็จตาย 10 ครั้ง) |
| `RecordMapCleared` | public | มินิเกมดูดเรียกตอนแสดงหน้า Complete: บันทึกแผนที่ที่ผ่านและ `stars` (เก็บค่าที่ดีที่สุด) |
| `AdvanceAfterLevel` | public | หลังผ่านด่านที่ไม่ใช่ด่านสุดท้าย: โหลดด่านถัดไป ใช้ได้เฉพาะตอนด่านจบแล้ว ผูกกับปุ่ม Next |
| `ReturnToShop` | public | จบรอบ: บันทึกว่าได้ขวดกลับมาแล้วโหลดร้าน ซึ่ง ShopFlowController.ResumeFromSession จะวางขวดบนเคาน์เตอร์ |
| `SuctionCollected` | public | มินิเกมดูดเรียกเมื่อขวดเต็ม: บวกเวลาที่ใช้ดูดเข้ารอบ (เวลาด่านบวกไปแล้วตอนผ่านด่าน) |
| `OnLevelStateChanged` | private | เมื่อสถานะด่านเปลี่ยน |
| `LoadScene` | private | โหลด scene แบบกันซ้ำ |

**เงื่อนไขที่ใช้ในการทำงาน**

- ไม่ได้ใส่ session
- เปิด scene ตรงโดยไม่ผ่านร้าน
- มีตัวคุมด่าน
- ผูกปุ่มไปต่อ
- เลิกผูกปุ่มไปต่อ
- ใส่ข้อความปุ่มไปต่อ
- ยังไม่ได้หาเศษ
- เลิกฟังการเก็บ
- บันทึกในรอบนี้
- บันทึกลงเซฟ
- นับ Shard ของรอบ Story นี้ (ใช้เลือกฉากจบ)
- บันทึกดาวลงเซฟ
- บวกผลเข้ายอดของวัน
- ด่านยังไม่จบ
- ด่านสุดท้ายให้มินิเกมดูดทำต่อ
- ไม่มีในรายการ
- ข้อมูลไม่ครบ
- โหมดเล่นอิสระ ไม่มีลูกค้ารอรับขวด
- มีหน้าโหลด
- ไม่ได้ดูดอยู่
- บวกเวลาดูด
- ยังเล่นอยู่หรือบันทึกไปแล้ว
- ไม่ผ่านด่าน ไม่นับเวลา
- บวกเวลาของรอบที่ผ่าน
- ด่านสุดท้ายและมีฉากดูด
- … และอีก 3 เงื่อนไข (ดูในโค้ดด้านล่าง)

### StoryTimeOfDay.cs

- **class `StoryTimeOfDay`** — เวลาของวันในด่าน obby ตามลูกค้าที่กำลังรับงาน (โหมด Story): ลูกค้าคนแรก = เช้า, คนที่สอง = กลางวัน, คนที่สาม = บ่าย, คนที่สี่ = เย็น (อิงจาก CGI เปิดเรื่องถึงฉากจบ) ทุกครั้งที่ผ่านด่าน เวลาก็เดินต่อ ปรับสีแดด มุมแดด สีท้องฟ้าของกล้อง หมอก และแสงรอบตัว โดยผสมกับสีเดิมของแต่ละแมพ โหมด Freeplay ใช้สีเดิมของแมพ (กลางวัน)
- **struct `Phase`** — ค่าของหนึ่งช่วงเวลา

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `name` | `string` | - | ชื่อช่วงเวลา |
| `tint` | `Color` | - | สีของช่วงเวลา |
| `sunColour` | `Color` | - | สีแดด |
| `sunIntensityScale` | `float` | - | ความสว่างแดด |
| `sunPitch` | `float` | - | มุมแดด |
| `session` | `ShopSession` | - | รู้ว่ากำลังทำงานให้ลูกค้าคนที่เท่าไร |
| `modeState` | `GameModeState` | - | รู้ว่าเป็น Story หรือ Freeplay |
| `sun` | `Light` | - | แสงแดดของฉาก |
| `viewCamera` | `Camera` | - | กล้องที่ใช้สีพื้นหลังเป็นท้องฟ้า |
| `keepSkyColour` | `bool` | - | ล็อกสีท้องฟ้าไว้ทั้งวันไหม |
| `fixedSkyColour` | `Color` | `new Color(0.60f, 0.65f, 0.70f)` | สีท้องฟ้าที่ล็อกไว้ (ฟ้าหม่นเทา ฝนตก) |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | private | ตอนเริ่มฉาก |
| `Apply` | public | ใช้ช่วงเวลาที่ `index` (เกินช่วงสุดท้ายจะใช้ช่วงสุดท้าย) |

**เงื่อนไขที่ใช้ในการทำงาน**

- Freeplay ใช้สีเดิมของแมพ
- ไม่มีข้อมูล ไม่ต้องทำอะไร
- สีท้องฟ้า
- ไม่มีแดด จบตรงนี้

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>GameLoopConfig.cs</b> (26 บรรทัด)</summary>

```csharp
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
```

</details>

<details>
<summary><b>GameLoopController.cs</b> (214 บรรทัด)</summary>

```csharp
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
```

</details>

<details>
<summary><b>StoryTimeOfDay.cs</b> (75 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour, Light, Camera, RenderSettings
using WeatherForSale.Shop; // ใช้ ShopSession (ลำดับลูกค้า)
using WeatherForSale.Story; // ใช้ GameModeState (Story หรือ Freeplay)

namespace WeatherForSale.Core // กลุ่มโค้ดหลักของเกม
{
    /// <summary>
    /// เวลาของวันในด่าน obby ตามลูกค้าที่กำลังรับงาน (โหมด Story): ลูกค้าคนแรก = เช้า, คนที่สอง = กลางวัน,
    /// คนที่สาม = บ่าย, คนที่สี่ = เย็น (อิงจาก CGI เปิดเรื่องถึงฉากจบ) ทุกครั้งที่ผ่านด่าน เวลาก็เดินต่อ
    /// ปรับสีแดด มุมแดด สีท้องฟ้าของกล้อง หมอก และแสงรอบตัว โดยผสมกับสีเดิมของแต่ละแมพ
    /// โหมด Freeplay ใช้สีเดิมของแมพ (กลางวัน)
    /// </summary>
    public sealed class StoryTimeOfDay : MonoBehaviour // ตัวคุมเวลาของวันในด่าน
    {
        /// <summary>ค่าของหนึ่งช่วงเวลา</summary>
        [System.Serializable] // ให้ Inspector แก้ค่าแต่ละช่วงได้
        public struct Phase // ค่าของช่วงเวลาหนึ่ง
        {
            /// <summary>ชื่อช่วงเวลา (ไว้ดูใน Inspector)</summary>
            public string name; // ชื่อช่วงเวลา
            /// <summary>สีที่ผสมเข้าท้องฟ้า หมอก และแสงรอบตัว</summary>
            public Color tint; // สีของช่วงเวลา
            /// <summary>ผสมสีมากแค่ไหน (0 = สีเดิมของแมพ)</summary>
            [Range(0f, 1f)] public float tintAmount; // ความแรงของสี
            /// <summary>ตัวคูณสีแดด</summary>
            public Color sunColour; // สีแดด
            /// <summary>ตัวคูณความสว่างแดด</summary>
            public float sunIntensityScale; // ความสว่างแดด
            /// <summary>มุมก้มของแดด (องศา น้อย = แดดต่ำ เงายาว)</summary>
            public float sunPitch; // มุมแดด
        }

        [SerializeField] private ShopSession session; // รู้ว่ากำลังทำงานให้ลูกค้าคนที่เท่าไร
        [SerializeField] private GameModeState modeState; // รู้ว่าเป็น Story หรือ Freeplay
        [SerializeField] private Light sun; // แสงแดดของฉาก
        [SerializeField] private Camera viewCamera; // กล้องที่ใช้สีพื้นหลังเป็นท้องฟ้า
        [SerializeField, Tooltip("Keep this sky and fog colour all day (e.g. the rainforest's grey rainy sky); only the sun and ambient light change.")] private bool keepSkyColour; // ล็อกสีท้องฟ้าไว้ทั้งวันไหม
        [SerializeField] private Color fixedSkyColour = new Color(0.60f, 0.65f, 0.70f); // สีท้องฟ้าที่ล็อกไว้ (ฟ้าหม่นเทา ฝนตก)

        [SerializeField, Tooltip("One phase per customer: morning, noon, afternoon, evening.")] // คำอธิบายใน Inspector
        private Phase[] phases = // ช่วงเวลาทั้งสี่
        {
            new Phase { name = "Morning", tint = new Color(1.00f, 0.78f, 0.62f), tintAmount = 0.6f, sunColour = new Color(1.00f, 0.88f, 0.76f), sunIntensityScale = 0.9f, sunPitch = 22f }, // เช้า แดดอ่อนสีพีช
            new Phase { name = "Noon", tint = new Color(0.45f, 0.72f, 1.00f), tintAmount = 0.3f, sunColour = Color.white, sunIntensityScale = 1f, sunPitch = 55f }, // กลางวัน ฟ้าใสสีฟ้า
            new Phase { name = "Afternoon", tint = new Color(1.00f, 0.80f, 0.45f), tintAmount = 0.55f, sunColour = new Color(1.00f, 0.90f, 0.66f), sunIntensityScale = 0.95f, sunPitch = 35f }, // บ่าย แดดสีทอง
            new Phase { name = "Evening", tint = new Color(0.96f, 0.50f, 0.40f), tintAmount = 0.75f, sunColour = new Color(1.00f, 0.66f, 0.46f), sunIntensityScale = 0.78f, sunPitch = 14f }, // เย็น ฟ้าส้มชมพู
        };

        /// <summary>ช่วงเวลาที่ใช้อยู่ (-1 = สีเดิมของแมพ)</summary>
        public int PhaseIndex { get; private set; } = -1; // ช่วงเวลาปัจจุบัน

        private void Start() // ตอนเริ่มฉาก
        {
            if (modeState != null && modeState.IsFreeplay) return; // Freeplay ใช้สีเดิมของแมพ
            if (session == null || phases == null || phases.Length == 0) return; // ไม่มีข้อมูล ไม่ต้องทำอะไร
            Apply(session.CustomerIndex); // ใช้ช่วงเวลาตามลูกค้าคนปัจจุบัน
        }

        /// <summary>ใช้ช่วงเวลาที่ <paramref name="index"/> (เกินช่วงสุดท้ายจะใช้ช่วงสุดท้าย)</summary>
        public void Apply(int index) // เปลี่ยนเวลาของวัน
        {
            PhaseIndex = Mathf.Clamp(index, 0, phases.Length - 1); // ไม่ให้เกินช่วงที่มี
            Phase p = phases[PhaseIndex]; // ค่าของช่วงนี้
            Color sky = keepSkyColour ? fixedSkyColour : Color.Lerp(RenderSettings.fogColor, p.tint, p.tintAmount); // สีท้องฟ้าของช่วงนี้ (ล็อกไว้ก็ใช้สีเดิมตลอด)
            if (viewCamera != null) viewCamera.backgroundColor = keepSkyColour ? fixedSkyColour : Color.Lerp(viewCamera.backgroundColor, p.tint, p.tintAmount); // สีท้องฟ้า
            RenderSettings.fogColor = sky; // สีหมอกให้กลืนกับท้องฟ้า
            RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, p.tint, p.tintAmount * 0.6f); // ผสมแสงรอบตัวเบาๆ
            if (sun == null) return; // ไม่มีแดด จบตรงนี้
            sun.color *= p.sunColour; // ย้อมสีแดด
            sun.intensity *= p.sunIntensityScale; // ปรับความสว่างแดด
            Vector3 e = sun.transform.eulerAngles; // มุมแดดเดิม
            sun.transform.rotation = Quaternion.Euler(p.sunPitch, e.y, e.z); // ตั้งมุมก้มใหม่ ทิศเดิม
        }
    }
}
```

</details>

