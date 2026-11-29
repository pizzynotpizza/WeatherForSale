using UnityEngine; // ใช้ MonoBehaviour, RectTransform, Random
using UnityEngine.EventSystems; // ใช้ EventTrigger สำหรับปุ่มแตะ
using UnityEngine.InputSystem; // ใช้คีย์บอร์ดและจอสัมผัส
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Core; // ใช้ GameLoopController
using WeatherForSale.Shop; // ใช้ MapEntry และ ShopSession
using WeatherForSale.UI; // ใช้หน้าจอ Weather Collected และ Complete

namespace WeatherForSale.Suction // กลุ่มโค้ดของมินิเกมดูดอากาศ
{
    /// <summary>ช่วงของมินิเกมดูด</summary>
    public enum SuctionPhase // สถานะของมินิเกม
    {
        /// <summary>ยังไม่เริ่ม (ยังเล่นด่าน obby อยู่)</summary>
        Idle, // ยังไม่เริ่ม
        /// <summary>กำลังเติมเกจ</summary>
        Collecting, // กำลังดูด
        /// <summary>เกจเต็ม หน้า Weather Collected ขึ้นอยู่</summary>
        Collected, // ดูดเสร็จ
        /// <summary>หน้า Complete (ดาว เวลา เศษคริสตัล) ขึ้นอยู่</summary>
        Complete, // แสดงผลจบด่าน
        /// <summary>กด Next แล้ว กำลังโหลดร้าน</summary>
        Leaving, // กำลังกลับร้าน
    }

    /// <summary>
    /// Quick Time Event ของการดูด (ส่วน UI และการกด ส่วน 3D อยู่ที่ <see cref="SuctionStage"/>)
    /// PC: แสดงปุ่มสุ่มหนึ่งปุ่มจาก <see cref="SuctionConfig.keys"/> กดถูกเท่านั้นที่เพิ่มเกจ
    /// จอสัมผัส: ปุ่มแตะอยู่ตำแหน่งสุ่มในขอบปลอดภัย แตะแล้วเพิ่มเกจ (คลิกเมาส์ได้ด้วย) ทุกครั้งที่เกจถึงช่วงใหม่
    /// จะสุ่มปุ่มใหม่ (ไม่ซ้ำติดกัน) หรือย้ายปุ่มแตะ เกจเต็มแล้วขึ้น Weather Collected ต่อด้วยหน้า Complete
    /// และ Next กลับร้านผ่าน <see cref="GameLoopController"/> ลำดับสถานะ: Idle -> Collecting (<see cref="Begin"/>)
    /// -> Collected (เกจเต็ม) -> Complete (Continue) -> Leaving (Next) (story-003 ข้อ 2-8)
    /// </summary>
    public sealed class SuctionMinigame : MonoBehaviour // ตัวคุมมินิเกมดูดส่วน UI
    {
        [SerializeField] private SuctionConfig config; // ค่าตั้งมินิเกม
        [SerializeField] private SuctionStrings strings; // ข้อความของมินิเกม
        [SerializeField] private GameLoopController loop; // ตัวคุมลูปเกม

        [SerializeField, Tooltip("Root of the suction HUD (prompt, gauge, tap area); hidden until Begin.")] // คำอธิบายใน Inspector
        private GameObject hudRoot; // ตัวแม่ของ HUD การดูด

        [Header("Gauge")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Fill bar; its right anchor follows the gauge (0..1).")] private RectTransform gaugeFill; // แถบเติมของเกจ
        [SerializeField] private Text gaugePercentText; // ตัวเลขเปอร์เซ็นต์ของเกจ

        [Header("Prompt")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("PC only: the key cap and \"Press W!\" together; moved around the screen like the tap button.")] private GameObject keyPromptRoot; // กลุ่มปุ่มคีย์บอร์ดที่ย้ายไปมา
        [SerializeField] private Text keyCapText; // ตัวอักษรบนปุ่มคีย์
        [SerializeField, Tooltip("Big prompt \"Press W!\" at the lower left; PC only.")] private Text promptText; // ข้อความ Press W! มุมซ้ายล่าง
        [SerializeField, Tooltip("\"Collect the Weather!\" at the top centre while collecting.")] private Text titleText; // หัวข้อด้านบน

        [Header("Touch tap button")] // หัวข้อใน Inspector
        [SerializeField] private RectTransform tapButton; // ปุ่มแตะ
        [SerializeField] private Text tapButtonLabel; // ข้อความบนปุ่มแตะ

        [Header("Keep the prompt off Sam")] // หัวข้อใน Inspector
        [SerializeField, Tooltip("Sam (his root, at his feet): the key prompt and tap button never cover him on screen.")] // คำอธิบายใน Inspector
        private Transform avoidTarget; // ตัวแซมที่ปุ่มต้องไม่บัง
        [SerializeField, Tooltip("The camera that shows Sam during the suction.")] // คำอธิบายใน Inspector
        private Camera avoidCamera; // กล้องที่ถ่ายแซมตอนดูด

        [Header("Follow-up screens")] // หัวข้อใน Inspector
        [SerializeField] private WeatherCollectedScreen collectedScreen; // หน้าดูดอากาศสำเร็จ
        [SerializeField] private StageCompletePanel completePanel; // หน้าจบด่าน

        private SuctionGauge gauge; // เกจการดูด
        private Key currentKey = Key.None; // ปุ่มที่ต้องกดตอนนี้
        private bool touchMode; // ใช้ปุ่มแตะอยู่ไหม
        private float collectSeconds; // เวลาที่ใช้ดูด
        private float sinceChange; // เวลาตั้งแต่เปลี่ยนปุ่มครั้งล่าสุด
        private int shownPercent = -1; // เปอร์เซ็นต์ที่แสดงอยู่
        private MapEntry map; // แผนที่ของรอบนี้

        /// <summary>ช่วงปัจจุบัน</summary>
        public SuctionPhase Phase { get; private set; } = SuctionPhase.Idle; // สถานะตอนนี้

        /// <summary>เกจ (อ่านได้ มีแค่คลาสนี้ที่เพิ่มค่า)</summary>
        public SuctionGauge Gauge => gauge; // อ่านเกจ

        /// <summary>ปุ่มที่แสดงบน PC (Key.None ตอนใช้ปุ่มแตะหรือก่อน Begin)</summary>
        public Key CurrentKey => currentKey; // อ่านปุ่มปัจจุบัน

        private void Awake() // ตอนเริ่ม
        {
            gauge = new SuctionGauge(config.gaugeMax, config.stepSize, config.decayPerSecond); // สร้างเกจตามค่าตั้ง
            gauge.StepReached += OnStepReached; // ฟังการถึงช่วงใหม่
            gauge.Filled += OnFilled; // ฟังเกจเต็ม

            if (tapButton != null) // มีปุ่มแตะ
            {
                EventTrigger trigger = tapButton.GetComponent<EventTrigger>(); // ใช้ตอนกดลง (ไม่ใช่คลิก) แตะเร็วๆ จึงนับครบ
                if (trigger == null) trigger = tapButton.gameObject.AddComponent<EventTrigger>(); // ไม่มีก็เพิ่ม
                var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown }; // เหตุการณ์กดลง
                entry.callback.AddListener(OnTapPointerDown); // กดลงแล้วเพิ่มเกจ
                trigger.triggers.Add(entry); // ใส่เข้า trigger
            }
            if (collectedScreen != null) collectedScreen.ContinueRequested += OnContinue; // ฟังปุ่ม Continue
            if (completePanel != null) completePanel.NextRequested += OnNext; // ฟังปุ่ม Next
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (gauge != null) // มีเกจ
            {
                gauge.StepReached -= OnStepReached; // เลิกฟังช่วงใหม่
                gauge.Filled -= OnFilled; // เลิกฟังเกจเต็ม
            }
            if (collectedScreen != null) collectedScreen.ContinueRequested -= OnContinue; // เลิกฟัง Continue
            if (completePanel != null) completePanel.NextRequested -= OnNext; // เลิกฟัง Next
        }

        private void Start() // ตั้งข้อความและซ่อนหน้าจอตอนเริ่ม
        {
            if (titleText != null) titleText.text = strings.collectTitle; // ใส่หัวข้อ
            if (tapButtonLabel != null) tapButtonLabel.text = strings.tapButtonLabel; // ใส่ข้อความปุ่มแตะ
            if (Phase == SuctionPhase.Idle && hudRoot != null) hudRoot.SetActive(false); // ซ่อน HUD จนกว่าจะเริ่ม
            if (collectedScreen != null && !collectedScreen.IsShowing) collectedScreen.Hide(); // ซ่อนหน้าดูดสำเร็จ
            if (completePanel != null && !completePanel.IsShowing) completePanel.Hide(); // ซ่อนหน้าจบด่าน
        }

        /// <summary>เริ่มดูด: แสดง HUD และปุ่มแรก ไม่ทำอะไรถ้าไม่ได้อยู่ช่วง Idle</summary>
        public void Begin() // เริ่มมินิเกม
        {
            if (Phase != SuctionPhase.Idle) return; // เริ่มไปแล้ว
            Phase = SuctionPhase.Collecting; // เข้าสู่ช่วงดูด
            map = loop != null ? loop.CurrentMap : null; // จำแผนที่ของรอบนี้
            collectSeconds = 0f; // เริ่มนับเวลาดูด

            if (hudRoot != null) hudRoot.SetActive(true); // แสดง HUD
            switch (config.inputMode) // เลือกโหมดการกด
            {
                case SuctionInputMode.Touch: touchMode = true; break; // ปุ่มแตะเสมอ
                case SuctionInputMode.Keyboard: touchMode = false; break; // คีย์บอร์ดเสมอ
                default: touchMode = WeatherForSale.UI.DeviceKind.IsTouchDevice; break; // มือถือ/iPad ใช้ปุ่มแตะ PC ใช้คีย์บอร์ด
            }
            ApplyMode(); // ตั้ง UI ตามโหมด
            RefreshGauge(true); // วาดเกจครั้งแรก
        }

        private void Update() // ทำงานทุกเฟรมตอนดูด
        {
            if (Phase != SuctionPhase.Collecting) return; // ไม่ได้ดูดอยู่

            collectSeconds += Time.deltaTime; // นับเวลาดูด
            sinceChange += Time.deltaTime; // นับเวลาตั้งแต่เปลี่ยนปุ่ม
            if (config.changeEverySeconds > 0f && sinceChange >= config.changeEverySeconds) ChangePrompt(); // ค้างนานไปก็เปลี่ยนปุ่ม

            if (!touchMode) // โหมดคีย์บอร์ด
            {
                if (config.inputMode == SuctionInputMode.Auto && Touchscreen.current != null // โหมดอัตโนมัติและมีจอสัมผัส
                    && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) // และเพิ่งแตะจอ
                {
                    touchMode = true; // สลับเป็นปุ่มแตะ
                    ApplyMode(); // ตั้ง UI ใหม่
                }
                else // ยังใช้คีย์บอร์ด
                {
                    Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
                    if (keyboard != null && currentKey != Key.None && keyboard[currentKey].wasPressedThisFrame) // กดปุ่มที่ถูก
                    {
                        gauge.Add(config.amountPerPress); // เพิ่มเกจ
                        WeatherForSale.Audio.GameAudio.PlaySuckPress(); // เสียงวิ้งทุกครั้งที่กดถูก
                    }
                }
            }

            if (Phase == SuctionPhase.Collecting) // ยังดูดอยู่ (เกจอาจเพิ่งเต็ม)
            {
                gauge.Tick(Time.deltaTime); // ลดเกจตามเวลา
                KeepPromptOffSam(); // ย้ายปุ่มถ้าไปบังแซม
            }
            RefreshGauge(false); // วาดเกจ
        }

        private void OnTapPointerDown(BaseEventData _) // แตะปุ่มแตะ
        {
            if (Phase != SuctionPhase.Collecting || !touchMode) return; // ไม่ได้ดูดหรือไม่ใช่โหมดแตะ
            gauge.Add(config.amountPerPress); // เพิ่มเกจ
            WeatherForSale.Audio.GameAudio.PlaySuckPress(); // เสียงวิ้งทุกครั้งที่แตะ
            RefreshGauge(false); // วาดเกจ
        }

        private void OnStepReached(int step) { WeatherForSale.Audio.GameAudio.PlayCollect(); ChangePrompt(); } // ถึงช่วงใหม่แล้วเปลี่ยนปุ่ม

        /// <summary>PC: ปุ่มใหม่และที่ใหม่ จอสัมผัส: ย้ายปุ่มแตะไปที่ใหม่</summary>
        private void ChangePrompt() // เปลี่ยนปุ่มที่ต้องกด
        {
            sinceChange = 0f; // เริ่มนับใหม่
            if (touchMode) // โหมดแตะ
            {
                MoveTapButton(); // ย้ายปุ่มแตะ
            }
            else // โหมดคีย์บอร์ด
            {
                DrawKey(); // สุ่มปุ่มใหม่
                MoveKeyPrompt(); // ย้ายปุ่มคีย์
            }
        }

        private void OnFilled() // เกจเต็ม
        {
            WeatherForSale.Audio.GameAudio.PlaySuckDone(); // เสียงวิ้งตอนดูดอากาศเข้าขวดสำเร็จ
            if (Phase != SuctionPhase.Collecting) return; // ไม่ได้ดูดอยู่
            Phase = SuctionPhase.Collected; // ดูดสำเร็จ
            RefreshGauge(true); // วาดเกจเต็ม
            if (keyPromptRoot != null) keyPromptRoot.SetActive(false); // ซ่อนปุ่มคีย์
            if (tapButton != null) tapButton.gameObject.SetActive(false); // ซ่อนปุ่มแตะ
            if (promptText != null) promptText.gameObject.SetActive(false); // ซ่อนข้อความกดปุ่ม
            if (titleText != null) titleText.gameObject.SetActive(false); // ซ่อนหัวข้อ

            if (loop != null) loop.SuctionCollected(collectSeconds); // ไม่จำกัดเวลาแต่บวกเวลาดูดเข้ายอดรวม (มีผลต่อดาว)

            if (collectedScreen != null) collectedScreen.Show(strings, map, config.panelInputDelaySeconds); // แสดงหน้าดูดสำเร็จ
            else OnContinue(); // ไม่มีหน้าจอก็ข้ามไปเลย
        }

        private void OnContinue() // กด Continue
        {
            if (Phase != SuctionPhase.Collected) return; // ไม่ใช่ช่วงดูดสำเร็จ
            Phase = SuctionPhase.Complete; // ไปหน้าจบด่าน
            if (collectedScreen != null) collectedScreen.Hide(); // ซ่อนหน้าดูดสำเร็จ

            ShopSession session = loop != null ? loop.Session : null; // ข้อมูลรอบ
            float total = session != null ? session.RunSeconds : collectSeconds; // เวลารวมของรอบ
            bool shard = session != null && session.RunShardCollected; // เก็บเศษคริสตัลไหม
            int stars = config.StarsFor(map != null ? map.id : null, total); // คิดดาว
            if (loop != null) loop.RecordMapCleared(stars); // บันทึกผล
            if (completePanel != null) completePanel.Show(strings, new StageResult(stars, total, shard), config.panelInputDelaySeconds); // แสดงหน้าจบด่าน
            else OnNext(); // ไม่มีหน้าจอก็ไปต่อเลย
        }

        private void OnNext() // กด Next
        {
            if (Phase != SuctionPhase.Complete) return; // ไม่ใช่ช่วงจบด่าน
            Phase = SuctionPhase.Leaving; // กำลังออก
            if (loop != null) loop.ReturnToShop(); // กลับร้าน
            else Debug.LogWarning("[SuctionMinigame] No GameLoopController assigned; cannot return to the shop."); // เตือนว่ากลับไม่ได้
        }

        private void ApplyMode() // ตั้ง UI ตามโหมดการกด
        {
            if (keyPromptRoot != null) keyPromptRoot.SetActive(!touchMode); // แสดงปุ่มคีย์ในโหมดคีย์บอร์ด
            if (tapButton != null) tapButton.gameObject.SetActive(touchMode); // แสดงปุ่มแตะในโหมดแตะ
            if (touchMode) // โหมดแตะ
            {
                currentKey = Key.None; // ไม่มีปุ่มคีย์
                if (tapButton != null) tapButton.sizeDelta = new Vector2(config.tapButtonSize, config.tapButtonSize); // ตั้งขนาดปุ่มแตะ
                MoveTapButton(); // วางปุ่มแตะ
            }
            else // โหมดคีย์บอร์ด
            {
                DrawKey(); // สุ่มปุ่ม
                MoveKeyPrompt(); // วางปุ่มคีย์
            }
            sinceChange = 0f; // เริ่มนับใหม่
            UpdatePromptText(); // อัปเดตข้อความ
        }

        private void DrawKey() // สุ่มปุ่มคีย์บอร์ดใหม่
        {
            Key[] keys = config.keys; // ปุ่มที่สุ่มได้
            if (keys == null || keys.Length == 0) // ไม่มีปุ่มให้สุ่ม
            {
                Debug.LogWarning("[SuctionMinigame] SuctionConfig has no keys; using Space."); // เตือนและใช้ Space
                currentKey = Key.Space; // ใช้ Space แทน
            }
            else if (keys.Length == 1) // มีปุ่มเดียว
            {
                currentKey = keys[0]; // ใช้ปุ่มนั้น
            }
            else // มีหลายปุ่ม
            {
                Key next; // ปุ่มที่สุ่มได้
                int guard = 0; // กันวนไม่จบ
                do // สุ่มจนได้ปุ่มที่ไม่ซ้ำกับครั้งก่อน
                {
                    next = keys[Random.Range(0, keys.Length)]; // สุ่มหนึ่งปุ่ม
                } while ((next == currentKey || next == Key.None) && ++guard < 16); // ซ้ำหรือว่างก็สุ่มใหม่ ไม่เกิน 16 ครั้ง
                currentKey = next; // ใช้ปุ่มใหม่
            }
            if (keyCapText != null) keyCapText.text = currentKey.ToString(); // แสดงชื่อปุ่ม
            UpdatePromptText(); // อัปเดตข้อความ
        }

        private void UpdatePromptText() // อัปเดตข้อความ Press X!
        {
            if (promptText == null) return; // ไม่มีช่องข้อความ
            promptText.gameObject.SetActive(!touchMode); // โหมดแตะไม่ต้องมีข้อความมุมซ้ายล่าง
            if (!touchMode) promptText.text = string.Format(strings.keyPromptFormat, currentKey.ToString()); // ใส่ชื่อปุ่มในข้อความ
        }

        private void MoveTapButton() { if (tapButton != null) MoveWithinMargins(tapButton); } // ย้ายปุ่มแตะ

        private void MoveKeyPrompt() { if (keyPromptRoot != null) MoveWithinMargins(keyPromptRoot.transform as RectTransform); } // ย้ายปุ่มคีย์

        /// <summary>วาง <paramref name="target"/> ที่ตำแหน่งสุ่มในขอบปลอดภัย ห่างจากที่เดิมอย่างน้อย minJumpDistance ถ้าทำได้</summary>
        private void MoveWithinMargins(RectTransform target) // ย้ายปุ่มไปที่สุ่ม
        {
            if (target == null) return; // ไม่มีปุ่ม
            var area = target.parent as RectTransform; // พื้นที่ของตัวแม่
            if (area == null) return; // ไม่มีพื้นที่

            Rect rect = area.rect; // ขนาดพื้นที่
            Vector2 half = target.rect.size * 0.5f; // ครึ่งขนาดปุ่ม
            float xMin = rect.xMin + config.safeMarginSides + half.x; // ขอบซ้ายที่วางได้
            float xMax = rect.xMax - config.safeMarginSides - half.x; // ขอบขวาที่วางได้
            float yMin = rect.yMin + config.safeMarginBottom + half.y; // ขอบล่างที่วางได้
            float yMax = rect.yMax - config.safeMarginTop - half.y; // ขอบบนที่วางได้
            if (xMin > xMax) xMin = xMax = rect.center.x; // จอเล็กเกินไป ใช้กึ่งกลางแนวนอน
            if (yMin > yMax) yMin = yMax = rect.center.y; // จอเล็กเกินไป ใช้กึ่งกลางแนวตั้ง

            Vector2 centre = rect.center; // จุดกึ่งกลางพื้นที่
            Vector2 old = target.anchoredPosition + centre; // ตำแหน่งเดิม
            bool hasZone = AvoidZone(area, out Rect zone); // กรอบตัวแซมบนจอ
            Vector2 pick = old, fallback = old; // ตำแหน่งที่เลือกและตำแหน่งสำรอง
            bool found = false, fallbackClear = false; // เจอที่ดีหรือยัง และมีที่สำรองที่ไม่บังหรือยัง
            for (int attempt = 0; attempt < 24; attempt++) // ลองสุ่มไม่เกิน 24 ครั้ง
            {
                pick = new Vector2(Random.Range(xMin, xMax), Random.Range(yMin, yMax)); // สุ่มตำแหน่ง
                bool clear = !hasZone || !new Rect(pick - half, half * 2f).Overlaps(zone); // ไม่บังแซม
                if (!clear) continue; // บังแซม ลองใหม่
                if (!fallbackClear) { fallback = pick; fallbackClear = true; } // จำที่แรกที่ไม่บังไว้สำรอง
                if ((pick - old).sqrMagnitude >= config.minJumpDistance * config.minJumpDistance) { found = true; break; } // ห่างพอแล้ว ใช้ที่นี้
            }
            if (!found) pick = fallbackClear ? fallback : pick; // ไม่เจอที่ไกลพอ ใช้ที่สำรอง
            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f); // ยึดกึ่งกลาง
            target.anchoredPosition = pick - centre; // วางปุ่ม
        }

        /// <summary>กรอบตัวแซมบนจอในหน่วยของ <paramref name="area"/> ขยายด้วย padding คืน false ถ้าไม่มีเป้า/กล้อง หรือแซมอยู่หลังกล้อง</summary>
        private bool AvoidZone(RectTransform area, out Rect zone) // คำนวณกรอบที่ปุ่มต้องไม่บัง
        {
            zone = default; // ค่าเริ่มต้น
            if (avoidTarget == null || avoidCamera == null || area == null) return false; // ข้อมูลไม่ครบ
            Vector3 feet = avoidCamera.WorldToScreenPoint(avoidTarget.position); // ตำแหน่งเท้าบนจอ
            Vector3 head = avoidCamera.WorldToScreenPoint(avoidTarget.position + Vector3.up * config.avoidTargetHeight); // ตำแหน่งหัวบนจอ
            if (feet.z <= 0f || head.z <= 0f) return false; // อยู่หลังกล้อง
            Canvas canvas = area.GetComponentInParent<Canvas>(); // canvas ของ UI
            Camera uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null; // กล้องของ canvas (ถ้ามี)
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, feet, uiCamera, out Vector2 a); // แปลงเท้าเป็นพิกัด UI
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, head, uiCamera, out Vector2 b); // แปลงหัวเป็นพิกัด UI
            float height = Mathf.Abs(b.y - a.y); // ความสูงของตัวบนจอ
            float halfWidth = height * config.avoidWidthFraction * 0.5f; // ครึ่งความกว้างของกรอบ
            float pad = config.promptAvoidPadding; // ระยะเผื่อ
            float cx = (a.x + b.x) * 0.5f; // จุดกึ่งกลางแนวนอน
            zone = Rect.MinMaxRect(cx - halfWidth - pad, Mathf.Min(a.y, b.y) - pad, cx + halfWidth + pad, Mathf.Max(a.y, b.y) + pad); // สร้างกรอบ
            return true; // มีกรอบ
        }

        /// <summary>กล้องหมุนและแซมโยก ถ้าปุ่มไปบังตัวเขาให้ย้ายออก</summary>
        private void KeepPromptOffSam() // ย้ายปุ่มที่บังแซม
        {
            RectTransform target = touchMode ? tapButton : (keyPromptRoot != null ? keyPromptRoot.transform as RectTransform : null); // ปุ่มที่แสดงอยู่
            if (target == null || !target.gameObject.activeInHierarchy) return; // ไม่มีปุ่มแสดงอยู่
            var area = target.parent as RectTransform; // พื้นที่ของตัวแม่
            if (!AvoidZone(area, out Rect zone)) return; // ไม่มีกรอบตัวแซม
            Vector2 half = target.rect.size * 0.5f; // ครึ่งขนาดปุ่ม
            Vector2 at = target.anchoredPosition + area.rect.center; // ตำแหน่งปุ่มตอนนี้
            if (new Rect(at - half, half * 2f).Overlaps(zone)) MoveWithinMargins(target); // บังอยู่ก็ย้าย
        }

        private void RefreshGauge(bool force) // วาดเกจและตัวเลข
        {
            float t = gauge.Normalized; // ค่าเกจ 0-1
            if (gaugeFill != null) // มีแถบเติม
            {
                Vector2 max = gaugeFill.anchorMax; // ขอบขวาของแถบ
                if (force || !Mathf.Approximately(max.x, t)) // ค่าเปลี่ยนหรือบังคับวาด
                {
                    max.x = t; // ตั้งความยาวตามเกจ
                    gaugeFill.anchorMax = max; // ใช้ค่าใหม่
                }
            }

            int percent = Mathf.Clamp(Mathf.FloorToInt(t * 100f), 0, 100); // เปอร์เซ็นต์เต็ม
            if (!force && percent == shownPercent) return; // ไม่เปลี่ยน ไม่ต้องสร้างข้อความใหม่
            shownPercent = percent; // จำค่าที่แสดง
            if (gaugePercentText != null) gaugePercentText.text = string.Format(strings.gaugePercentFormat, percent); // แสดงเปอร์เซ็นต์
        }
    }
}
