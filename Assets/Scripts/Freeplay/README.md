# โหมด Stage (เลือกด่าน) (`Assets/Scripts/Freeplay`)

> หน้าเลือกด่านหลังจบเรื่องครั้งแรก แสดงดาวของแต่ละแมพและช่องบอสลับ

**ไฟล์ในโฟลเดอร์นี้:** 1 script · 259 บรรทัด

## สารบัญ

1. [ตารางสรุป script](#ตารางสรุป-script)
2. [รายละเอียดแต่ละ script](#รายละเอียดแต่ละ-script)
3. [โค้ดทั้งหมด](#โค้ดทั้งหมด)

## ตารางสรุป script

| Script | ใช้ทำอะไรในเกม | ทำงานยังไง (ฟังก์ชันหลัก) | ค่าที่ตั้งได้ใน Inspector | บรรทัด |
|---|---|---|---|---|
| [LevelSelect.cs](#levelselectcs) | หน้าเลือกด่าน (Freeplay): สี่แมพรอบช่อง "???" ตรงกลาง แต่ละแมพโชว์ดาวดีที่สุด (0-3) กดแมพเปิดรายละเอียด (ชื่อ ดาว เวลาของแต่ละดาว Shard 0/1 ปุ่ม Start) Start เล่นแมพนั้นโดยไม่มีคัตซีนแล้วกลับมาที่นี่ ช่อง "???" (บอสลับ Tempest) ล็อกจนกว่าจะดูฉากจบจริง ธงถูกเซฟ | `Refresh` | `state`, `session`, `progress`, `catalog`, `suctionConfig`, `strings`, `starFull`, `starEmpty` … | 259 |

## รายละเอียดแต่ละ script

### LevelSelect.cs

- **class `LevelSelect`** — หน้าเลือกด่าน (Freeplay): สี่แมพรอบช่อง "???" ตรงกลาง แต่ละแมพโชว์ดาวดีที่สุด (0-3) กดแมพเปิดรายละเอียด (ชื่อ ดาว เวลาของแต่ละดาว Shard 0/1 ปุ่ม Start) Start เล่นแมพนั้นโดยไม่มีคัตซีนแล้วกลับมาที่นี่ ช่อง "???" (บอสลับ Tempest) ล็อกจนกว่าจะดูฉากจบจริง ธงถูกเซฟไว้จึงปลดล็อกถาวร (story-007 ข้อ 1, 2, 3, 5, 6)

**ค่าที่ตั้งได้ / ข้อมูลที่เก็บ**

| ชื่อ | ชนิด | ค่าเริ่มต้น | ความหมาย |
|---|---|---|---|
| `state` | `GameModeState` | - | สถานะโหมดเกม |
| `session` | `ShopSession` | - | ข้อมูลรอบร้าน |
| `progress` | `ProgressService` | - | ข้อมูลเซฟ |
| `catalog` | `MapCatalog` | - | รายการแมพ |
| `suctionConfig` | `SuctionConfig` | - | ค่าเวลาดาวของแต่ละแมพ |
| `strings` | `FrontEndStrings` | - | ข้อความในเกม |
| `starFull` | `Sprite` | - | รูปดาวเต็ม |
| `starEmpty` | `Sprite` | - | รูปดาวว่าง |
| `shardFull` | `Sprite` | - | รูป Shard ที่เก็บแล้ว |
| `shardEmpty` | `Sprite` | - | รูป Shard ที่ยังไม่เก็บ |
| `title` | `Text` | - | หัวข้อหน้า |
| `mapButtons` | `Button[]` | - | ปุ่มของแต่ละแมพ |
| `mapPictures` | `Image[]` | - | รูปของแต่ละแมพ |
| `mapNames` | `Text[]` | - | ชื่อของแต่ละแมพ |
| `mapStars` | `Image[]` | - | รูปดาวแมพละสามดวง |
| `secretButton` | `Button` | - | ปุ่มช่องบอสลับ |
| `secretLabel` | `Text` | - | ชื่อช่องบอสลับ |
| `secretLock` | `GameObject` | - | ป้ายแม่กุญแจ |
| `secretPicture` | `Image` | - | รูป Tempest ในช่อง |
| `lockedSilhouette` | `Color` | `Color.white` | สีรูปตอนยังล็อก |
| `secretHint` | `Text` | - | คำใบ้ตอนกดช่องที่ล็อก |
| `bossConfig` | `WeatherForSale.Boss.BossConfig` | - | ค่าเวลาดาวของบอส |
| `secretStarFull` | `Sprite` | - | รูปดาวลับเต็ม |
| `secretStarEmpty` | `Sprite` | - | รูปดาวลับว่าง |
| `secretContentDrop` | `float` | `55f` | เลื่อนดาวลงเท่าไรในแผงบอส |
| `hintSeconds` | `float` | `2.5f` | คำใบ้ค้างกี่วินาที |
| `backButton` | `Button` | - | ปุ่มย้อนกลับ |
| `detailRoot` | `GameObject` | - | แผงรายละเอียด |
| `detailName` | `Text` | - | ชื่อแมพในแผง |
| `detailStars` | `Image[]` | - | ดาวในแผง |
| `detailStarLines` | `Text[]` | - | บรรทัดเวลาของแต่ละดาว |
| `detailShardIcon` | `Image` | - | ไอคอน Shard |
| `detailShardText` | `Text` | - | ข้อความ Shard |
| `detailStart` | `Button` | - | ปุ่มเริ่มเล่น |
| `detailStartLabel` | `Text` | - | ข้อความปุ่มเริ่ม |
| `detailClose` | `Button` | - | ปุ่มปิดแผง |
| `SecretUnlocked` | `bool` | `> progress != null && progress.Data.secr` | ปลดล็อกบอสลับแล้วไหม |

**ฟังก์ชันและการทำงาน**

| ฟังก์ชัน | เข้าถึง | ทำอะไร |
|---|---|---|
| `Start` | private | ตอนเริ่มฉาก |
| `Map` | private | ดึงแมพตามลำดับ |
| `BestStars` | private | ดาวดีที่สุดของแมพ |
| `HasShard` | private | เก็บ Shard ของแมพแล้วไหม |
| `Refresh` | public | วาดดาวดีที่สุดของทุกแมพและช่องบอสลับใหม่จากข้อมูลเซฟ |
| `SetDetailStars` | private | ใส่รูปดาวในแผงรายละเอียด |
| `OpenSecretDetails` | private | ช่องบอสลับที่ปลดล็อกแล้ว: ใช้แผงเดิม โชว์ดาวลับและเวลาของ Tempest (ไม่มี Shard) |
| `ShowShardRow` | private | โชว์หรือซ่อนแถว Shard |
| `DetailRect` | private | ตำแหน่งชิ้นที่ k (ดาวก่อน แล้วบรรทัดเวลา) |
| `OpenDetails` | private | เปิดรายละเอียดแมพที่ i |
| `Clock` | private | แปลงวินาทีเป็น m:ss |
| `StartSelected` | private | กดปุ่มเริ่ม |
| `OnSecretSlotPressed` | private | กดช่องบอสลับ |
| `ShowLockedHint` | private | กดช่องที่ล็อก: โชว์วิธีปลดล็อกนาน `hintSeconds` วินาที |
| `Update` | private | เรียกทุกเฟรม |
| `Load` | private | โหลดฉาก |

**เงื่อนไขที่ใช้ในการทำงาน**

- เปิดตรงใน Editor ก็ตั้งเป็น Freeplay
- ซ่อนแผงรายละเอียด
- มีชุดข้อความ
- ใส่หัวข้อหน้า
- ใส่ข้อความปุ่มเริ่ม
- ใส่คำใบ้บอสลับ
- กดแล้วเปิดรายละเอียด
- ปุ่มบอสลับ
- ปุ่มย้อนกลับไปหน้าแรก
- ปุ่มปิดแผง
- ปุ่มเริ่มเล่น
- ใส่ชื่อแมพ
- มีรูปแมพ
- ดาวเต็มหรือว่าง
- โชว์แม่กุญแจถ้ายังล็อก
- สีรูปตามสถานะ
- เปิดแล้วซ่อนคำใบ้
- ชื่อช่องตามสถานะ
- ไม่มีแผงก็ข้าม
- ใส่ชื่อบอส
- มีข้อมูลเวลาบอส
- ไม่มีบรรทัดนี้ก็ข้าม
- ยังไม่เคยจำตำแหน่งเดิม
- ไม่มี Shard ก็เลื่อนลงมากลาง
- โชว์/ซ่อนไอคอน Shard
- … และอีก 14 เงื่อนไข (ดูในโค้ดด้านล่าง)

## โค้ดทั้งหมด

โค้ดเต็มของทุก script ในโฟลเดอร์นี้ ทุกบรรทัดมีคำอธิบายภาษาไทยท้ายบรรทัด (`// ...`)

<details>
<summary><b>LevelSelect.cs</b> (259 บรรทัด)</summary>

```csharp
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Button, Image, Text
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ ShopSession, MapCatalog, MapEntry
using WeatherForSale.Story; // ใช้ GameModeState, FrontEndStrings
using WeatherForSale.Suction; // ใช้ SuctionConfig

namespace WeatherForSale.Freeplay // กลุ่มโค้ดโหมดเล่นอิสระ
{
    /// <summary>
    /// หน้าเลือกด่าน (Freeplay): สี่แมพรอบช่อง "???" ตรงกลาง แต่ละแมพโชว์ดาวดีที่สุด (0-3)
    /// กดแมพเปิดรายละเอียด (ชื่อ ดาว เวลาของแต่ละดาว Shard 0/1 ปุ่ม Start) Start เล่นแมพนั้นโดยไม่มีคัตซีนแล้วกลับมาที่นี่
    /// ช่อง "???" (บอสลับ Tempest) ล็อกจนกว่าจะดูฉากจบจริง ธงถูกเซฟไว้จึงปลดล็อกถาวร (story-007 ข้อ 1, 2, 3, 5, 6)
    /// </summary>
    public sealed class LevelSelect : MonoBehaviour // หน้าเลือกด่าน
    {
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ShopSession session; // ข้อมูลรอบร้าน
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField] private MapCatalog catalog; // รายการแมพ
        [SerializeField] private SuctionConfig suctionConfig; // ค่าเวลาดาวของแต่ละแมพ
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม
        [SerializeField] private Sprite starFull; // รูปดาวเต็ม
        [SerializeField] private Sprite starEmpty; // รูปดาวว่าง
        [SerializeField] private Sprite shardFull; // รูป Shard ที่เก็บแล้ว
        [SerializeField] private Sprite shardEmpty; // รูป Shard ที่ยังไม่เก็บ

        [Header("Board")] // หัวข้อ: กระดานเลือกแมพ
        [SerializeField] private Text title; // หัวข้อหน้า
        [SerializeField, Tooltip("One button per map, in MapCatalog order.")] private Button[] mapButtons; // ปุ่มของแต่ละแมพ
        [SerializeField] private Image[] mapPictures; // รูปของแต่ละแมพ
        [SerializeField] private Text[] mapNames; // ชื่อของแต่ละแมพ
        [SerializeField, Tooltip("Three star images per map, map after map (map 1 stars 1-3, map 2 stars 1-3, ...).")] // คำอธิบายใน Inspector
        private Image[] mapStars; // รูปดาวแมพละสามดวง
        [SerializeField] private Button secretButton; // ปุ่มช่องบอสลับ
        [SerializeField] private Text secretLabel; // ชื่อช่องบอสลับ
        [SerializeField] private GameObject secretLock; // ป้ายแม่กุญแจ
        [SerializeField, Tooltip("Tempest's picture in the slot frame (full colour locked or not; the lock badge shows the state).")] // คำอธิบายใน Inspector
        private Image secretPicture; // รูป Tempest ในช่อง
        [SerializeField] private Color lockedSilhouette = Color.white; // สีรูปตอนยังล็อก
        [SerializeField, Tooltip("Shown for a moment when the locked secret slot is pressed.")] private Text secretHint; // คำใบ้ตอนกดช่องที่ล็อก
        [Header("Secret boss details")] // หัวข้อ: รายละเอียดบอสลับ
        [SerializeField, Tooltip("Tempest's star times (3 stars / 2 stars; any win is 1).")] private WeatherForSale.Boss.BossConfig bossConfig; // ค่าเวลาดาวของบอส
        [SerializeField] private Sprite secretStarFull; // รูปดาวลับเต็ม
        [SerializeField] private Sprite secretStarEmpty; // รูปดาวลับว่าง
        [SerializeField, Tooltip("How far the stars and time lines move down on Tempest's panel (no Shard row), so they sit in the middle.")] // คำอธิบายใน Inspector
        private float secretContentDrop = 55f; // เลื่อนดาวลงเท่าไรในแผงบอส

        private Vector2[] detailHomes; // ตำแหน่งเดิมของดาวและบรรทัดเวลา
        [SerializeField, Min(0.5f), Tooltip("Seconds the locked hint stays up after a press.")] private float hintSeconds = 2.5f; // คำใบ้ค้างกี่วินาที
        [SerializeField] private Button backButton; // ปุ่มย้อนกลับ

        [Header("Details")] // หัวข้อ: แผงรายละเอียด
        [SerializeField] private GameObject detailRoot; // แผงรายละเอียด
        [SerializeField] private Text detailName; // ชื่อแมพในแผง
        [SerializeField] private Image[] detailStars; // ดาวในแผง
        [SerializeField, Tooltip("One line per star count: 3, 2 and 1 star.")] private Text[] detailStarLines; // บรรทัดเวลาของแต่ละดาว
        [SerializeField] private Image detailShardIcon; // ไอคอน Shard
        [SerializeField] private Text detailShardText; // ข้อความ Shard
        [SerializeField] private Button detailStart; // ปุ่มเริ่มเล่น
        [SerializeField] private Text detailStartLabel; // ข้อความปุ่มเริ่ม
        [SerializeField] private Button detailClose; // ปุ่มปิดแผง

        private const int SecretSelected = -2; // รหัสว่าเลือกบอสลับอยู่
        private static readonly string[] StarMarks = { "★★★", "★★", "★" }; // สัญลักษณ์ดาว 3, 2, 1 ดวง

        private int selected = -1; // แมพที่เลือกอยู่
        private bool loading; // กำลังโหลดฉากอยู่ไหม
        private float hintLeft; // เวลาคำใบ้ที่เหลือ

        /// <summary>true เมื่อดูฉากจบจริงแล้ว (ช่องบอสลับเปิด)</summary>
        public bool SecretUnlocked => progress != null && progress.Data.secretBossUnlocked; // ปลดล็อกบอสลับแล้วไหม

        private void Start() // ตอนเริ่มฉาก
        {
            if (state != null && !state.IsFreeplay) state.BeginFreeplay(); // เปิดตรงใน Editor ก็ตั้งเป็น Freeplay
            if (detailRoot != null) detailRoot.SetActive(false); // ซ่อนแผงรายละเอียด
            if (strings != null) // มีชุดข้อความ
            {
                if (title != null) title.text = strings.levelSelectTitle; // ใส่หัวข้อหน้า
                if (detailStartLabel != null) detailStartLabel.text = strings.startLabel; // ใส่ข้อความปุ่มเริ่ม
                if (secretHint != null) secretHint.text = strings.secretLockedHint; // ใส่คำใบ้บอสลับ
            }

            for (int i = 0; mapButtons != null && i < mapButtons.Length; i++) // ไล่ปุ่มทุกแมพ
            {
                int map = i; // จำเลขแมพไว้ให้ lambda
                if (mapButtons[i] != null) mapButtons[i].onClick.AddListener(() => OpenDetails(map)); // กดแล้วเปิดรายละเอียด
            }
            if (secretButton != null) secretButton.onClick.AddListener(OnSecretSlotPressed); // ปุ่มบอสลับ
            if (backButton != null) backButton.onClick.AddListener(() => Load(state != null ? state.titleScene : "Title")); // ปุ่มย้อนกลับไปหน้าแรก
            if (detailClose != null) detailClose.onClick.AddListener(() => detailRoot.SetActive(false)); // ปุ่มปิดแผง
            if (detailStart != null) detailStart.onClick.AddListener(StartSelected); // ปุ่มเริ่มเล่น
            Refresh(); // วาดข้อมูลครั้งแรก
        }

        private MapEntry Map(int i) => catalog != null && catalog.maps != null && i >= 0 && i < catalog.maps.Length ? catalog.maps[i] : null; // ดึงแมพตามลำดับ

        private int BestStars(MapEntry map) => progress != null && map != null ? progress.Data.BestStars(map.id) : 0; // ดาวดีที่สุดของแมพ

        private bool HasShard(MapEntry map) => progress != null && map != null && progress.Data.shardMaps.Contains(map.id); // เก็บ Shard ของแมพแล้วไหม

        /// <summary>วาดดาวดีที่สุดของทุกแมพและช่องบอสลับใหม่จากข้อมูลเซฟ</summary>
        public void Refresh() // วาดกระดานใหม่
        {
            for (int i = 0; mapButtons != null && i < mapButtons.Length; i++) // ไล่ทุกแมพ
            {
                MapEntry map = Map(i); // ข้อมูลแมพ
                if (mapNames != null && i < mapNames.Length && mapNames[i] != null) mapNames[i].text = map != null ? map.displayName : ""; // ใส่ชื่อแมพ
                if (mapPictures != null && i < mapPictures.Length && mapPictures[i] != null && map != null && map.thumbnail != null) // มีรูปแมพ
                    mapPictures[i].sprite = map.thumbnail; // ใส่รูปแมพ
                int best = BestStars(map); // ดาวดีที่สุด
                for (int s = 0; s < 3; s++) // ไล่ดาวสามดวง
                {
                    int k = i * 3 + s; // ตำแหน่งดาวในอาร์เรย์
                    if (mapStars != null && k < mapStars.Length && mapStars[k] != null) mapStars[k].sprite = s < best ? starFull : starEmpty; // ดาวเต็มหรือว่าง
                }
            }

            bool open = SecretUnlocked; // บอสลับเปิดไหม
            if (secretLock != null) secretLock.SetActive(!open); // โชว์แม่กุญแจถ้ายังล็อก
            if (secretPicture != null) secretPicture.color = open ? Color.white : lockedSilhouette; // สีรูปตามสถานะ
            if (secretHint != null && open) secretHint.gameObject.SetActive(false); // เปิดแล้วซ่อนคำใบ้
            if (secretLabel != null && strings != null) secretLabel.text = open ? strings.secretUnlockedLabel : strings.secretLockedLabel; // ชื่อช่องตามสถานะ
        }

        private void SetDetailStars(int best, Sprite full, Sprite empty) // ใส่รูปดาวในแผงรายละเอียด
        {
            for (int s = 0; detailStars != null && s < detailStars.Length; s++) // ไล่ดาวในแผง
                if (detailStars[s] != null) detailStars[s].sprite = s < best ? full : empty; // ดาวเต็มหรือว่าง
        }

        /// <summary>ช่องบอสลับที่ปลดล็อกแล้ว: ใช้แผงเดิม โชว์ดาวลับและเวลาของ Tempest (ไม่มี Shard)</summary>
        private void OpenSecretDetails() // เปิดรายละเอียดบอสลับ
        {
            if (detailRoot == null) return; // ไม่มีแผงก็ข้าม
            selected = SecretSelected; // จดว่าเลือกบอสลับ
            if (detailName != null) detailName.text = strings != null ? strings.secretBossTitle : "Tempest"; // ใส่ชื่อบอส
            SetDetailStars(progress != null ? progress.Data.secretStars : 0, secretStarFull, secretStarEmpty); // ใส่ดาวลับ
            if (detailStarLines != null && bossConfig != null && strings != null) // มีข้อมูลเวลาบอส
            {
                for (int s = 0; s < detailStarLines.Length && s < 3; s++) // ไล่สามบรรทัด
                {
                    if (detailStarLines[s] == null) continue; // ไม่มีบรรทัดนี้ก็ข้าม
                    detailStarLines[s].text = s == 0 ? string.Format(strings.starTimeFormat, StarMarks[0], Clock(bossConfig.threeStarSeconds)) // บรรทัด 3 ดาว
                        : s == 1 ? string.Format(strings.starTimeFormat, StarMarks[1], Clock(bossConfig.twoStarSeconds)) // บรรทัด 2 ดาว
                        : StarMarks[2] + "  " + strings.anyFinishText; // บรรทัด 1 ดาว: ชนะแบบไหนก็ได้
                }
            }
            ShowShardRow(false); // ซ่อนแถว Shard
            detailRoot.SetActive(true); // โชว์แผง
        }

        private void ShowShardRow(bool show) // โชว์หรือซ่อนแถว Shard
        {
            int n = (detailStars != null ? detailStars.Length : 0) + (detailStarLines != null ? detailStarLines.Length : 0); // จำนวนชิ้นที่ต้องเลื่อน
            if (detailHomes == null || detailHomes.Length != n) // ยังไม่เคยจำตำแหน่งเดิม
            {
                detailHomes = new Vector2[n]; // สร้างที่จำตำแหน่ง
                for (int k = 0; k < n; k++) detailHomes[k] = DetailRect(k) != null ? DetailRect(k).anchoredPosition : Vector2.zero; // จำตำแหน่งเดิม
            }
            for (int k = 0; k < n; k++) // ไล่ทุกชิ้น
            {
                RectTransform rt = DetailRect(k); // ตำแหน่งชิ้นนี้
                if (rt != null) rt.anchoredPosition = detailHomes[k] + (show ? Vector2.zero : Vector2.down * secretContentDrop); // ไม่มี Shard ก็เลื่อนลงมากลาง
            }
            if (detailShardIcon != null) detailShardIcon.gameObject.SetActive(show); // โชว์/ซ่อนไอคอน Shard
            if (detailShardText != null) detailShardText.gameObject.SetActive(show); // โชว์/ซ่อนข้อความ Shard
        }

        private RectTransform DetailRect(int k) // ตำแหน่งชิ้นที่ k (ดาวก่อน แล้วบรรทัดเวลา)
        {
            int stars = detailStars != null ? detailStars.Length : 0; // จำนวนดาว
            Graphic g = k < stars ? detailStars[k] : detailStarLines[k - stars]; // เลือกดาวหรือบรรทัดเวลา
            return g != null ? g.rectTransform : null; // คืนตำแหน่ง
        }

        private void OpenDetails(int i) // เปิดรายละเอียดแมพที่ i
        {
            MapEntry map = Map(i); // ข้อมูลแมพ
            if (map == null || detailRoot == null) return; // ไม่มีแมพหรือแผงก็ข้าม
            selected = i; // จดแมพที่เลือก
            ShowShardRow(true); // โชว์แถว Shard
            if (detailName != null) detailName.text = map.displayName; // ใส่ชื่อแมพ
            SetDetailStars(BestStars(map), starFull, starEmpty); // ใส่ดาวดีที่สุด
            if (detailStarLines != null && suctionConfig != null && strings != null) // มีข้อมูลเวลาดาว
            {
                SuctionMapSettings look = suctionConfig.ForMap(map.id); // ค่าของแมพนี้
                float[] limits = look != null // มีค่าไหม
                    ? new[] { look.threeStarSeconds, look.twoStarSeconds, look.oneStarSeconds } // เวลาของ 3, 2, 1 ดาว
                    : new[] { 0f, 0f, 0f }; // ไม่มีค่าใช้ 0
                for (int s = 0; s < detailStarLines.Length && s < 3; s++) // ไล่สามบรรทัด
                {
                    if (detailStarLines[s] == null) continue; // ไม่มีบรรทัดนี้ก็ข้าม
                    detailStarLines[s].text = s == 2 && limits[s] >= 600f // 1 ดาวที่นานเกินเวลาแมพ
                        ? StarMarks[s] + "  " + strings.anyFinishText // เขียนว่าจบแบบไหนก็ได้
                        : string.Format(strings.starTimeFormat, StarMarks[s], Clock(limits[s])); // เขียนเวลาจำกัด
                }
            }
            bool shard = HasShard(map); // เก็บ Shard แล้วไหม
            if (detailShardIcon != null) detailShardIcon.sprite = shard ? shardFull : shardEmpty; // รูป Shard ตามสถานะ
            if (detailShardText != null) detailShardText.text = (strings != null ? strings.shardLabel : "Shard") + "  " + (shard ? 1 : 0) + "/1"; // ข้อความ Shard 0/1 หรือ 1/1
            detailRoot.SetActive(true); // โชว์แผง
        }

        private static string Clock(float seconds) // แปลงวินาทีเป็น m:ss
        {
            int s = Mathf.RoundToInt(seconds); // ปัดเป็นวินาทีเต็ม
            return (s / 60) + ":" + (s % 60).ToString("00"); // นาที:วินาที
        }

        private void StartSelected() // กดปุ่มเริ่ม
        {
            if (selected == SecretSelected) // เลือกบอสลับ
            {
                if (state != null) Load(state.bossScene); // ไปฉากบอส
                return; // จบ
            }
            MapEntry map = Map(selected); // แมพที่เลือก
            if (map == null || session == null) return; // ไม่มีข้อมูลก็ข้าม
            session.RecordDeparture(0, map.id); // จดว่าออกเดินทางไปแมพนี้
            Load(map.sceneName); // โหลดฉากแมพ
        }

        private void OnSecretSlotPressed() // กดช่องบอสลับ
        {
            if (!SecretUnlocked) ShowLockedHint(); // ยังล็อกโชว์คำใบ้
            else OpenSecretDetails(); // เปิดแล้วโชว์รายละเอียด
        }

        /// <summary>กดช่องที่ล็อก: โชว์วิธีปลดล็อกนาน <see cref="hintSeconds"/> วินาที</summary>
        private void ShowLockedHint() // โชว์คำใบ้ปลดล็อก
        {
            if (secretHint == null) return; // ไม่มีคำใบ้ก็ข้าม
            secretHint.gameObject.SetActive(true); // โชว์คำใบ้
            hintLeft = hintSeconds; // ตั้งเวลาซ่อน
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (hintLeft <= 0f) return; // ไม่มีคำใบ้ค้างก็ข้าม
            hintLeft -= Time.deltaTime; // นับถอยหลัง
            if (hintLeft <= 0f && secretHint != null) secretHint.gameObject.SetActive(false); // หมดเวลาซ่อนคำใบ้
        }

        private void Load(string scene) // โหลดฉาก
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (!Application.CanStreamedLevelBeLoaded(scene)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[LevelSelect] Scene '" + scene + "' is not in Build Settings."); // เตือน
                return; // ไม่โหลด
            }
            loading = true; // จดว่ากำลังโหลด
            SceneManager.LoadScene(scene); // โหลดฉาก
        }
    }
}
```

</details>

