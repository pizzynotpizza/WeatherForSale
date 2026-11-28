using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ ScriptableObject, Color, Vector3
using UnityEngine.InputSystem; // ใช้ Key ของคีย์บอร์ด

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>มินิเกมดูดจะแสดงปุ่มแบบไหน</summary>
    public enum SuctionInputMode // โหมดการกดของมินิเกม
    {
        /// <summary>ปุ่มแตะถ้ามีจอสัมผัส ไม่อย่างนั้นใช้ปุ่มคีย์บอร์ด แตะจอระหว่างแสดงปุ่มคีย์บอร์ดจะสลับเป็นปุ่มแตะ</summary>
        Auto, // เลือกเองอัตโนมัติ
        /// <summary>ปุ่มคีย์บอร์ดแบบสุ่มเสมอ (PC)</summary>
        Keyboard, // คีย์บอร์ดเสมอ
        /// <summary>ปุ่มแตะเสมอ (มือถือ และคลิกด้วยเมาส์ได้ตอนทดสอบบน PC)</summary>
        Touch, // ปุ่มแตะเสมอ
    }

    /// <summary>สีและเกณฑ์ดาวของฉากดูดและหน้า Complete แยกตามแผนที่</summary>
    [Serializable] // ให้ Unity บันทึกค่าได้
    public sealed class SuctionMapSettings // ค่าตั้งต่อแผนที่
    {
        [Tooltip("MapCatalog id, e.g. \"rainforest\".")] // คำอธิบายใน Inspector
        public string mapId = ""; // id ของแผนที่

        [Tooltip("Colour of the translucent weather orb (alpha = see-through amount).")] // คำอธิบายใน Inspector
        public Color orbColor = new Color(0.35f, 0.80f, 0.75f, 0.55f); // สีลูกบอลอากาศโปร่งแสง

        [Tooltip("Colour of the suction streaks flowing into the bottle.")] // คำอธิบายใน Inspector
        public Color streakColor = new Color(0.75f, 1.00f, 0.95f, 0.85f); // สีเส้นที่ไหลเข้าขวด

        [Tooltip("Total run time (the whole merged obby course + suction), seconds, at or under which the player earns 3 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float threeStarSeconds = 120f; // เวลาไม่เกินนี้ได้ 3 ดาว

        [Tooltip("At or under this many seconds: 2 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float twoStarSeconds = 180f; // เวลาไม่เกินนี้ได้ 2 ดาว

        [Tooltip("At or under this many seconds: 1 star. Slower runs earn 0 stars.")] // คำอธิบายใน Inspector
        [Min(0f)] public float oneStarSeconds = 270f; // เวลาไม่เกินนี้ได้ 1 ดาว
    }

    /// <summary>
    /// ค่าที่นักออกแบบปรับได้ของมินิเกมดูด (Quick Time Event) และฉากดูดท้ายด่าน: ปริมาณเกจ การลด ช่วงสุ่มใหม่ ปุ่ม PC
    /// ขนาดปุ่มแตะและขอบปลอดภัย ตำแหน่งกล้อง/ขวด/ลูกบอล เส้นดูด และดาวต่อแผนที่
    /// ค่าที่เขียนว่า "spot-local" อยู่ในพิกัดของ SuctionSpot ที่แซมยืน: +X = ขวาของแซม, +Y = ขึ้น, +Z = ทิศที่แซมหัน (story-003 ข้อ 2-7)
    /// </summary>
    [CreateAssetMenu(fileName = "SuctionConfig", menuName = "Weather For Sale/Suction/Suction Config")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class SuctionConfig : ScriptableObject // ไฟล์ตั้งค่ามินิเกมดูด
    {
        [Header("Gauge")] // หัวข้อใน Inspector
        [Tooltip("Gauge top. Reaching it collects the weather.")] // คำอธิบายใน Inspector
        [Min(1f)] public float gaugeMax = 100f; // ค่าเต็มของเกจ

        [Tooltip("Gauge added by one correct key press or tap.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float amountPerPress = 3.5f; // เกจที่เพิ่มต่อการกดถูกหนึ่งครั้ง

        [Tooltip("Gauge lost per second while not full. 0 = no decay.")] // คำอธิบายใน Inspector
        [Min(0f)] public float decayPerSecond = 7f; // เกจที่ลดต่อวินาที

        [Tooltip("A new key is drawn and the prompt moves each time the gauge reaches another multiple of this (10 = every 10%).")] // คำอธิบายใน Inspector
        [Min(0f)] public float stepSize = 10f; // ทุกกี่หน่วยจะสุ่มปุ่มใหม่

        [Tooltip("The key and its position (or the tap button's position) also change after this many seconds without a change. 0 = only on gauge steps.")] // คำอธิบายใน Inspector
        [Min(0f)] public float changeEverySeconds = 1.5f; // เปลี่ยนปุ่มเองเมื่อค้างนานเกินนี้

        [Header("PC keys")] // หัวข้อใน Inspector
        [Tooltip("Keys the prompt is drawn from (physical key positions). Only the shown key adds gauge; the same key is never drawn twice in a row. W/A/S/D are also the movement keys, but movement is frozen during suction, so they do not clash.")] // คำอธิบายใน Inspector
        public Key[] keys = { Key.W, Key.A, Key.S, Key.D }; // ปุ่มที่สุ่มให้กด

        [Header("Touch")] // หัวข้อใน Inspector
        public SuctionInputMode inputMode = SuctionInputMode.Auto; // โหมดการกด

        [Tooltip("Tap button size in canvas units (reference 1920x1080).")] // คำอธิบายใน Inspector
        [Min(80f)] public float tapButtonSize = 240f; // ขนาดปุ่มแตะ

        [Tooltip("Gap kept between the moving prompt (tap button or key) and the left/right screen edges, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginSides = 100f; // ระยะห่างจากขอบซ้ายขวา

        [Tooltip("Gap kept below the top edge (keeps the button clear of the title and gauge at the top), canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginTop = 280f; // ระยะห่างจากขอบบน

        [Tooltip("Gap kept above the bottom edge, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float safeMarginBottom = 140f; // ระยะห่างจากขอบล่าง

        [Tooltip("A new tap position is at least this far from the old one when possible, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float minJumpDistance = 300f; // ระยะย้ายปุ่มอย่างน้อย

        [Tooltip("Gap kept between the moving prompt and Sam on screen, canvas units.")] // คำอธิบายใน Inspector
        [Min(0f)] public float promptAvoidPadding = 30f; // ระยะห่างปุ่มจากตัวแซม

        [Tooltip("Sam's height used for his on-screen box (with the bottle held up), metres.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float avoidTargetHeight = 1.6f; // ความสูงของกรอบตัวแซม

        [Tooltip("Width of Sam's on-screen box as a fraction of its height (wide stance and the bottle out in front).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float avoidWidthFraction = 0.7f; // ความกว้างกรอบเทียบกับความสูง

        [Header("Screens")] // หัวข้อใน Inspector
        [Tooltip("Seconds before the Continue / Next buttons accept input, so rapid tapping does not skip the screens.")] // คำอธิบายใน Inspector
        [Min(0f)] public float panelInputDelaySeconds = 0.8f; // หน่วงก่อนกดปุ่มไปต่อได้

        [Header("Stage camera (spot-local)")] // หัวข้อใน Inspector
        [Tooltip("Camera position: in front of Sam, a little low and to his right.")] // คำอธิบายใน Inspector
        public Vector3 cameraLocalPosition = new Vector3(1.25f, 0.95f, 3.0f); // ตำแหน่งกล้องหน้าแซม

        [Tooltip("Point the camera looks at. Shifted to the camera's right of Sam so Sam sits left of centre and the orb fits on the right.")] // คำอธิบายใน Inspector
        public Vector3 cameraLookLocal = new Vector3(-0.1f, 1.05f, 0.2f); // จุดที่กล้องมอง

        [Tooltip("Seconds the camera takes to swing from the follow view to the front view.")] // คำอธิบายใน Inspector
        [Min(0f)] public float cameraMoveSeconds = 0.8f; // เวลาที่กล้องหมุนมาด้านหน้า

        [Header("Bottle (held in both hands, pointed at the orb)")] // หัวข้อใน Inspector
        [Tooltip("How far out from Sam's chest, toward the orb, the bottle is held, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bottleHoldDistance = 0.42f; // ระยะขวดจากหน้าอก

        [Tooltip("How far below the chest bone the bottle is held, metres.")] // คำอธิบายใน Inspector
        public float bottleHoldDrop = 0.04f; // ขวดต่ำกว่าหน้าอกเท่าไร

        [Tooltip("0 = bottle upright, 1 = its mouth points straight at the orb.")] // คำอธิบายใน Inspector
        [Range(0f, 1f)] public float bottleTiltToOrb = 0.6f; // ความเอียงปากขวดเข้าหาลูกบอล

        [Tooltip("Where along the bottle (from its pivot, along its axis) the hands grip, metres.")] // คำอธิบายใน Inspector
        public float bottleGripHeight = 0.1f; // ตำแหน่งที่มือจับบนขวด

        [Tooltip("Half the gap between the two hands on the bottle, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float bottleGripHalfWidth = 0.09f; // ครึ่งระยะห่างระหว่างสองมือ

        [Tooltip("Extra bottle rotation after the tilt, degrees.")] // คำอธิบายใน Inspector
        public Vector3 bottleLocalEuler = Vector3.zero; // หมุนขวดเพิ่ม

        [Tooltip("Bottle scale (the prefab is real size, about 0.2 m).")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float bottleScale = 1.7f; // ขนาดขวด

        [Header("Sam's pulling pose (added on top of his idle animation)")] // หัวข้อใน Inspector
        [Tooltip("Upper body leans back, away from the orb, degrees.")] // คำอธิบายใน Inspector
        public float poseLeanBackDegrees = 12f; // เอนตัวไปข้างหลัง

        [Tooltip("Upper body leans sideways away from the orb, degrees.")] // คำอธิบายใน Inspector
        public float poseLeanSideDegrees = 10f; // เอนตัวไปด้านข้าง

        [Tooltip("Each leg swings outward this much (wide stance), degrees.")] // คำอธิบายใน Inspector
        public float poseLegSpreadDegrees = 14f; // กางขาออก

        [Tooltip("Front leg forward, back leg back (braced stance), degrees.")] // คำอธิบายใน Inspector
        public float poseLegStrideDegrees = 30f; // ขาหน้าไปหน้า ขาหลังไปหลัง

        [Tooltip("Strain shake of the upper body, degrees.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseShakeDegrees = 1.6f; // ตัวสั่นเพราะออกแรง

        [Tooltip("Strain shake speed, cycles per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseShakeHz = 9f; // ความเร็วการสั่น

        [Tooltip("Tug-of-war heave: extra lean back and forth, degrees either way.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseHeaveDegrees = 16f; // โยกตัวแบบชักเย่อ

        [Tooltip("Heaves per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseHeaveHz = 1.1f; // ความถี่การโยก

        [Tooltip("Extra lean back on each counted press or tap (a yank), degrees; it fades out.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseYankDegrees = 10f; // กระตุกตัวไปหลังทุกครั้งที่กดถูก

        [Tooltip("How fast a yank fades, per second (higher = snappier).")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float poseYankFade = 7f; // ความเร็วที่การกระตุกจางหาย

        [Tooltip("The bottle is pulled toward Sam by this much at full lean, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseBottlePull = 0.08f; // ขวดถูกดึงเข้าหาตัว

        [Tooltip("Share of the lean done by rocking the whole body about the ankles (feet stay planted); the rest bends the spine. 0..1.")] // คำอธิบายใน Inspector
        [Range(0f, 1f)] public float poseBodyShare = 0.65f; // สัดส่วนการเอนทั้งตัวเทียบกับการงอหลัง

        [Tooltip("Most the hips may drop so the legs reach the planted feet, metres. Past this the feet slide in toward the body instead, so Sam stands with knees a little bent rather than sinking into the ground.")] // คำอธิบายใน Inspector
        [Min(0f)] public float poseMaxHipSink = 0.06f; // สะโพกลดลงได้มากสุด

        [Tooltip("Seconds to blend from the idle pose into the pull.")] // คำอธิบายใน Inspector
        [Min(0.01f)] public float poseBlendSeconds = 0.35f; // เวลาผสมท่ายืนเข้าท่าดึง

        [Header("Weather before the suction")] // หัวข้อใน Inspector
        [Tooltip("Show the weather floating at its place from the start of the level, so the player sees the goal.")] // คำอธิบายใน Inspector
        public bool orbVisibleBeforeSuction = true; // แสดงลูกบอลอากาศตั้งแต่เริ่มด่าน

        [Tooltip("Up-and-down float of the waiting weather, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbIdleBob = 0.18f; // ระยะลอยขึ้นลงของลูกบอล

        [Tooltip("Floats per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbIdleBobHz = 0.45f; // ความถี่การลอย

        [Header("Weather orb (spot-local)")] // หัวข้อใน Inspector
        [Tooltip("Orb centre: in front of Sam and to the camera's right.")] // คำอธิบายใน Inspector
        public Vector3 orbLocalPosition = new Vector3(0f, 1.5f, 2.6f); // ตำแหน่งลูกบอลอากาศ

        [Tooltip("Orb diameter at an empty gauge, metres.")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbStartDiameter = 1.3f; // ขนาดลูกบอลตอนเกจว่าง

        [Tooltip("Orb diameter at a full gauge, metres (it is hidden once full).")] // คำอธิบายใน Inspector
        [Min(0f)] public float orbEndDiameter = 0.1f; // ขนาดลูกบอลตอนเกจเต็ม

        [Header("Suction streaks")] // หัวข้อใน Inspector
        [Tooltip("Radius around the bottle that the surrounding streaks start from, metres.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float streakSurroundRadius = 2.4f; // รัศมีที่เส้นรอบๆ เริ่มต้น

        [Tooltip("Surrounding streaks per second.")] // คำอธิบายใน Inspector
        [Min(0f)] public float streakSurroundRate = 22f; // จำนวนเส้นรอบๆ ต่อวินาที

        [Tooltip("Streaks per second leaving the orb toward the bottle.")] // คำอธิบายใน Inspector
        [Min(0f)] public float streakOrbRate = 28f; // จำนวนเส้นจากลูกบอลต่อวินาที

        [Tooltip("Speed streaks fly toward the bottle, metres per second.")] // คำอธิบายใน Inspector
        [Min(0.1f)] public float streakSpeed = 4.5f; // ความเร็วเส้นที่พุ่งเข้าขวด

        [Tooltip("Streak width, metres.")] // คำอธิบายใน Inspector
        [Min(0.001f)] public float streakWidth = 0.03f; // ความกว้างเส้น

        [Tooltip("Most streaks alive at once per emitter (keep low for WebGL on mobile).")] // คำอธิบายใน Inspector
        [Min(1)] public int streakMaxParticles = 60; // จำนวนเส้นสูงสุดพร้อมกัน

        [Header("Maps")] // หัวข้อใน Inspector
        [Tooltip("Used for a map missing from the list below.")] // คำอธิบายใน Inspector
        public SuctionMapSettings defaultMap = new SuctionMapSettings(); // ค่าตั้งสำรองของแผนที่

        public SuctionMapSettings[] maps = Array.Empty<SuctionMapSettings>(); // ค่าตั้งของแต่ละแผนที่

        /// <summary>ค่าตั้งของ <paramref name="mapId"/> หรือ <see cref="defaultMap"/> ถ้าไม่มี</summary>
        public SuctionMapSettings ForMap(string mapId) // หาค่าตั้งของแผนที่
        {
            if (maps != null && !string.IsNullOrEmpty(mapId)) // มีรายการและ id
            {
                foreach (SuctionMapSettings settings in maps) // ไล่ทุกแผนที่
                {
                    if (settings != null && settings.mapId == mapId) return settings; // เจอแผนที่ที่ตรง
                }
            }
            return defaultMap ?? new SuctionMapSettings(); // ไม่เจอใช้ค่าสำรอง
        }

        /// <summary>จำนวนดาว (0-3) ของรอบที่ใช้ <paramref name="totalSeconds"/> บน <paramref name="mapId"/></summary>
        public int StarsFor(string mapId, float totalSeconds) => CountStars(ForMap(mapId), totalSeconds); // คิดดาวจากเวลาและแผนที่

        /// <summary>จำนวนดาว (0-3) ของ <paramref name="totalSeconds"/> เทียบกับ <paramref name="settings"/> ยิ่งเร็วยิ่งดี</summary>
        public static int CountStars(SuctionMapSettings settings, float totalSeconds) // นับดาวตามเกณฑ์เวลา
        {
            if (settings == null) return 0; // ไม่มีเกณฑ์ ได้ 0 ดาว
            if (totalSeconds <= settings.threeStarSeconds) return 3; // เร็วมาก 3 ดาว
            if (totalSeconds <= settings.twoStarSeconds) return 2; // เร็ว 2 ดาว
            if (totalSeconds <= settings.oneStarSeconds) return 1; // พอใช้ 1 ดาว
            return 0; // ช้าเกินไป 0 ดาว
        }
    }
}
