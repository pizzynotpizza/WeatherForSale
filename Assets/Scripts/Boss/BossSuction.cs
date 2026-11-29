using UnityEngine; // API หลักของ Unity
using UnityEngine.EventSystems; // ใช้ EventTrigger รับการแตะ
using UnityEngine.InputSystem; // ใช้คีย์บอร์ดและจอสัมผัส
using UnityEngine.UI; // ใช้ Image และ Text
using WeatherForSale.Obby; // ใช้ PlayerController
using WeatherForSale.Suction; // ใช้ระบบเกจดูดของแมพ

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// การดูดในฉากบอส: ขวดม่วงดูดบอสที่เหนื่อยขณะผู้เล่นกดปุ่มที่โชว์รัวๆ (PC) หรือแตะปุ่ม (จอสัมผัส).
    /// ใช้ <see cref="SuctionGauge"/> เดียวกับการดูดในแมพ. Sam ค้างท่าดูด และเกจลดลงเรื่อยๆ
    /// ผู้เล่นจึงมีเวลา <see cref="BossConfig.suctionSeconds"/> ให้เต็ม. Implements: story-008 criterion 6.
    /// </summary>
    public sealed class BossSuction : MonoBehaviour // ระบบดูดบอส
    {
        [SerializeField] private BossConfig config; // ค่าตั้งของการสู้บอส
        [SerializeField, Tooltip("The map suction settings: its keys, gauge size, speed, steps and decay are used here too, so the boss suction plays like the normal one.")] private SuctionConfig suctionConfig; // ค่าตั้งการดูดของแมพ
        [SerializeField, Tooltip("Root of the suction HUD; shown only while collecting.")] private GameObject root; // HUD การดูดทั้งหมด
        [SerializeField, Tooltip("Fill bar (Image type Filled, horizontal); follows the gauge 0..1.")] private Image gaugeFill; // แถบเกจ
        [SerializeField] private Text titleText; // หัวข้อ HUD
        [SerializeField, Tooltip("PC: key cap and the \"Press F!\" text.")] private GameObject keyPromptRoot; // กลุ่มบอกปุ่มบน PC
        [SerializeField] private Text keyCapText; // ตัวอักษรบนปุ่ม
        [SerializeField] private Text promptText; // ข้อความบอกให้กด
        [SerializeField, Tooltip("Touch: the button to tap.")] private RectTransform tapButton; // ปุ่มแตะบนมือถือ
        [SerializeField] private Text tapLabel; // ข้อความบนปุ่มแตะ

        [Header("Sam's pose")] // หัวข้อใน Inspector: ท่าของ Sam
        [SerializeField, Tooltip("The suction stage that poses Sam with the bottle (same pose as the map suction).")] private SuctionStage pose; // ตัวจัดท่าถือขวด
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField, Tooltip("What is drawn into the bottle (the boss).")] private Transform target; // สิ่งที่ถูกดูด (บอส)

        private SuctionGauge gauge; // เกจของรอบนี้
        private float sinceChange; // เวลาตั้งแต่เปลี่ยนปุ่มล่าสุด
        private bool boostPending; // รอบถัดไปจะบูสต์
        private bool boosted; // รอบนี้บูสต์อยู่
        private Key currentKey = Key.None; // ปุ่มที่ต้องกดตอนนี้
        private bool touchMode; // เล่นด้วยจอสัมผัสหรือไม่

        /// <summary>True เมื่อการดูดรอบนี้ (หรือรอบหน้า) ได้บูสต์จากคริสตัล.</summary>
        public bool Boosted => boosted; // อ่านสถานะบูสต์

        /// <summary>เวลาที่ผู้เล่นมีในการดูดรอบนี้ (นานขึ้นเมื่อบูสต์).</summary>
        public float WindowSeconds => config.suctionSeconds + (boosted ? config.boostExtraSeconds : 0f); // เวลาดูดรวมโบนัส

        /// <summary>ตั้งให้การดูดครั้งหน้าบูสต์ (เก็บคริสตัลแล้ว).</summary>
        public void Boost() { boostPending = true; WeatherForSale.Audio.GameAudio.PlayUpgrade(); } // จองบูสต์ไว้รอบหน้า

        /// <summary>True ขณะที่ผู้เล่นเติมเกจได้.</summary>
        public bool IsActive { get; private set; } // กำลังดูดอยู่หรือไม่

        /// <summary>ปุ่มที่โชว์บน PC (Key.None ในโหมดสัมผัสหรือก่อน Begin ครั้งแรก).</summary>
        public Key CurrentKey => currentKey; // อ่านปุ่มปัจจุบัน

        /// <summary>ตรวจว่าปุ่มนี้เป็นอินพุตแตะดูดของบอสหรือไม่.</summary>
        public bool OwnsTapButton(Button button) => tapButton != null && tapButton.GetComponent<Button>() == button; // ตัดเสียงคลิกออกจากปุ่มดูด

        /// <summary>True เมื่อเกจเต็ม.</summary>
        public bool IsFull => gauge != null && gauge.IsFull; // เกจเต็มแล้วหรือยัง

        /// <summary>ค่าเกจ 0..1 (0 ก่อน <see cref="Begin"/> ครั้งแรก).</summary>
        public float Fill => gauge != null ? gauge.Normalized : 0f; // ค่าเกจแบบ 0..1

        private void Awake() // ตั้งปุ่มแตะและซ่อน HUD
        {
            if (tapButton != null) // มีปุ่มแตะ
            {
                EventTrigger trigger = tapButton.GetComponent<EventTrigger>(); // ใช้ตอนกดลง ไม่ใช่คลิก เพื่อให้แตะรัวนับได้
                if (trigger == null) trigger = tapButton.gameObject.AddComponent<EventTrigger>(); // ไม่มีก็เพิ่มใหม่
                var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown }; // เหตุการณ์กดลง
                entry.callback.AddListener(OnTapPointerDown); // ผูกฟังก์ชันตอนแตะ
                trigger.triggers.Add(entry); // ลงทะเบียนเหตุการณ์
            }
            if (root != null) root.SetActive(false); // ซ่อน HUD ตอนเริ่ม
        }

        /// <summary>เริ่มเกจว่างใหม่และโชว์ข้อความบอกปุ่ม.</summary>
        public void Begin() // เริ่มการดูดรอบใหม่
        {
            boosted = boostPending; // ใช้บูสต์ที่จองไว้
            boostPending = false; // ล้างการจอง
            gauge = new SuctionGauge(suctionConfig.gaugeMax, suctionConfig.stepSize, boosted ? 0f : suctionConfig.decayPerSecond * config.suctionDecayMultiplier); // สร้างเกจ (บูสต์ไม่ลด)
            sinceChange = 0f; // รีเซ็ตตัวจับเวลาเปลี่ยนปุ่ม
            gauge.StepReached += OnStepReached; // ฟังเมื่อถึงขั้นของเกจ
            IsActive = true; // เปิดรับการกด
            touchMode = WeatherForSale.UI.DeviceKind.IsTouchDevice; // มือถือ/iPad ใช้โหมดแตะ PC ใช้คีย์บอร์ด
            if (root != null) root.SetActive(true); // โชว์ HUD
            if (titleText != null) titleText.text = boosted ? config.boostedTitle : config.collectingTitle; // ตั้งหัวข้อ
            if (tapLabel != null) tapLabel.text = config.tapLabel; // ตั้งข้อความปุ่มแตะ
            if (keyPromptRoot != null) keyPromptRoot.SetActive(!touchMode); // โชว์ปุ่มคีย์บอร์ดบน PC
            if (tapButton != null) tapButton.gameObject.SetActive(touchMode); // โชว์ปุ่มแตะบนมือถือ
            if (!touchMode) DrawKey(); // สุ่มปุ่มแรก
            Refresh(); // อัปเดตแถบเกจ

            if (player != null) // Sam ยืนนิ่งหันหาบอสและดึงด้วยขวด
            {
                player.SetVirtualMove(Vector2.zero); // หยุดการเดิน
                player.ControlEnabled = false; // ปิดการควบคุม
            }
            if (pose != null && target != null) pose.BeginFacing(target, config.suctionStreakColor, config.suctionStreakRadius, config.bottleColour); // เริ่มท่าดูดหันหาบอส
        }

        /// <summary>ตำแหน่งปากขวดที่ถือ: บอสถูกดูดเข้าตรงนี้.</summary>
        public Vector3 BottleMouth => pose != null && pose.IsRunning ? pose.BottleMouth : transform.position; // จุดปากขวด

        /// <summary>
        /// ซ่อน HUD และหยุดรับ input. ถ้า <paramref name="keepPose"/> Sam ค้างท่าดูดถือขวด (ดูดครั้งสุดท้าย);
        /// เรียก <see cref="ReleasePose"/> ทีหลัง.
        /// </summary>
        public void End(bool keepPose = false) // จบการดูด
        {
            IsActive = false; // ปิดรับการกด
            if (gauge != null) gauge.StepReached -= OnStepReached; // เลิกฟังขั้นเกจ
            if (root != null) root.SetActive(false); // ซ่อน HUD
            if (!keepPose) ReleasePose(); // คืนท่าปกติถ้าไม่ต้องค้าง
        }

        /// <summary>เก็บขวดและคืนการควบคุม Sam ให้ผู้เล่น.</summary>
        public void ReleasePose() // ปล่อยท่าดูด
        {
            if (pose != null) pose.End(); // จบท่าถือขวด
            if (player != null) player.ControlEnabled = true; // คืนการควบคุม
        }

        private void Update() // ทำงานทุกเฟรม
        {
            if (!IsActive || gauge == null) return; // ไม่ได้ดูด ข้าม

            if (!touchMode && Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) // แตะจอครั้งแรก สลับเป็นโหมดแตะ
            {
                touchMode = true; // เปลี่ยนเป็นโหมดแตะ
                if (keyPromptRoot != null) keyPromptRoot.SetActive(false); // ซ่อนปุ่มคีย์บอร์ด
                if (tapButton != null) tapButton.gameObject.SetActive(true); // โชว์ปุ่มแตะ
            }

            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดปัจจุบัน
            if (!touchMode && keyboard != null && currentKey != Key.None && keyboard[currentKey].wasPressedThisFrame) Pull(); // กดถูกปุ่ม เติมเกจ
            gauge.Tick(Time.deltaTime); // ให้เกจลดตามเวลา
            sinceChange += Time.deltaTime; // นับเวลาตั้งแต่เปลี่ยนปุ่ม
            if (!touchMode && suctionConfig.changeEverySeconds > 0f && sinceChange >= suctionConfig.changeEverySeconds) DrawKey(); // ถึงเวลาเปลี่ยนปุ่ม
            Refresh(); // อัปเดตแถบเกจ
        }

        private void OnTapPointerDown(BaseEventData _) // เมื่อแตะปุ่มบนจอ
        {
            if (!IsActive || !touchMode || gauge == null) return; // ไม่ได้อยู่โหมดแตะ ข้าม
            Pull(); // เติมเกจ
            Refresh(); // อัปเดตแถบเกจทันที
        }

        private void Pull() // เติมเกจหนึ่งครั้งและให้ Sam กระตุกขวด
        {
            gauge.Add(suctionConfig.amountPerPress * config.suctionGainMultiplier * (boosted ? config.boostGainMultiplier : 1f)); // เพิ่มค่าเกจ (บูสต์เพิ่มมากขึ้น)
            if (pose != null) pose.NotifyPull(); // เล่นท่าดึง
        }

        private void OnStepReached(int step) // เมื่อเกจถึงขั้นใหม่
        {
            if (!touchMode) DrawKey(); // เปลี่ยนปุ่มบน PC
        }

        /// <summary>สุ่มปุ่มใหม่จากรายการของแมพ ไม่ซ้ำปุ่มเดิมติดกัน.</summary>
        private void DrawKey() // สุ่มปุ่มที่ต้องกด
        {
            sinceChange = 0f; // รีเซ็ตตัวจับเวลา
            Key[] keys = suctionConfig.keys; // รายการปุ่มที่ใช้ได้
            if (keys == null || keys.Length == 0) currentKey = Key.Space; // ไม่มีรายการ ใช้ Space
            else if (keys.Length == 1) currentKey = keys[0]; // มีปุ่มเดียว ใช้ปุ่มนั้น
            else // มีหลายปุ่ม สุ่มไม่ซ้ำ
            {
                Key next; // ปุ่มที่สุ่มได้
                int guard = 0; // กันวนไม่จบ
                do { next = keys[Random.Range(0, keys.Length)]; } while ((next == currentKey || next == Key.None) && ++guard < 16); // สุ่มจนได้ปุ่มใหม่
                currentKey = next; // ใช้ปุ่มใหม่
            }
            if (keyCapText != null) keyCapText.text = KeyLabel(currentKey); // แสดงชื่อปุ่ม
            if (promptText != null) promptText.text = string.Format(config.promptFormat, KeyLabel(currentKey)); // แสดงข้อความ "กด X!"
        }

        private static string KeyLabel(Key key) => key == Key.Space ? "SPACE" : key.ToString(); // ชื่อปุ่มที่โชว์

        private void Refresh() // อัปเดตแถบเกจ
        {
            if (gaugeFill != null) gaugeFill.fillAmount = Mathf.Clamp01(Fill); // ตั้งความยาวแถบ
        }
    }
}
