using UnityEngine; // ใช้ MonoBehaviour, GameObject, CanvasGroup
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.UI; // ใช้ LoadingScreen และ PauseMenu
using WeatherForSale.Audio; // ใช้ระบบเสียง GameAudio

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>ช่วงที่ร้านกำลังอยู่</summary>
    public enum ShopState // สถานะของร้าน
    {
        /// <summary>ลูกค้ากำลังเลื่อนเข้ามาที่เคาน์เตอร์</summary>
        Arriving, // ลูกค้ากำลังมา
        /// <summary>กล่องข้อความกำลังพิมพ์ปัญหาหรือคำใบ้</summary>
        Talking, // ลูกค้ากำลังพูด
        /// <summary>รอผู้เล่นกดกระดานแผนที่</summary>
        Idle, // รอผู้เล่น
        /// <summary>หน้าต่างเลือกแผนที่เปิดอยู่</summary>
        MapOpen, // เปิดแผนที่อยู่
        /// <summary>หน้าโหลดขึ้น กำลังโหลด scene แผนที่</summary>
        Loading, // กำลังโหลด
        /// <summary>กลับมาพร้อมขวด: ขวดบนเคาน์เตอร์ แล้วกระโดดและขอบคุณ</summary>
        Delivering, // กำลังส่งขวด
        /// <summary>ลูกค้าที่ได้ของแล้วกำลังเลื่อนออก</summary>
        Leaving, // ลูกค้ากำลังจากไป
        /// <summary>บริการลูกค้าครบทุกคนแล้ว</summary>
        EndOfDay, // จบวัน
    }

    /// <summary>
    /// คุมร้านมุมมองบุคคลที่หนึ่ง: ลูกค้ามาเล่าปัญหา ผู้เล่นกดกระดานแผนที่ เลือกผิดได้คำใบ้ถัดไป เลือกถูกขึ้นหน้าโหลดแล้วไปแผนที่
    /// กลับมาพร้อมขวด (<see cref="ShopSession.ReturnedWithBottle"/>) ก็ส่งให้ลูกค้าก่อนคนถัดไปมา หลังลูกค้าคนสุดท้ายจะจบวัน
    /// การเปลี่ยนสถานะทำได้ตาม <see cref="Allowed"/> เท่านั้น มีแค่ <see cref="ResumeFromSession"/> ที่กระโดดไป
    /// Arriving, Delivering หรือ EndOfDay ได้จากทุกสถานะ (story-002)
    /// </summary>
    public sealed class ShopFlowController : MonoBehaviour // ตัวคุมลำดับเหตุการณ์ในร้าน
    {
        private static readonly ShopState[,] Allowed = // ตารางการเปลี่ยนสถานะที่อนุญาต (จาก, ไป)
        {
            { ShopState.Arriving, ShopState.Talking }, // มาถึงแล้วเริ่มพูด
            { ShopState.Talking, ShopState.Idle }, // พูดจบแล้วรอ
            { ShopState.Talking, ShopState.MapOpen }, // ผู้เล่นใจร้อนกดแผนที่ระหว่างพูด
            { ShopState.Idle, ShopState.MapOpen }, // กดเปิดแผนที่
            { ShopState.MapOpen, ShopState.Idle }, // ปิดแผนที่โดยไม่เลือก
            { ShopState.MapOpen, ShopState.Talking }, // เลือกผิด ได้คำใบ้ถัดไป
            { ShopState.MapOpen, ShopState.Loading }, // เลือกถูก ไปโหลด
            { ShopState.Loading, ShopState.Idle }, // scene ไม่มีใน Build Settings
            { ShopState.Delivering, ShopState.Leaving }, // ส่งขวดแล้วลูกค้าออก
            { ShopState.Leaving, ShopState.Arriving }, // ลูกค้าคนต่อไปมา
            { ShopState.Leaving, ShopState.EndOfDay }, // ไม่มีลูกค้าแล้ว จบวัน
        };

        [Header("Data")] // หัวข้อใน Inspector
        [SerializeField] private CustomerRoster roster; // รายชื่อลูกค้าของวัน
        [SerializeField] private MapCatalog catalog; // รายการแผนที่
        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่น
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน

        [Header("Scene")] // หัวข้อใน Inspector
        [SerializeField] private CustomerController customers; // ตัวคุมลูกค้า
        [SerializeField] private ShopPointerInput pointer; // ตัวรับการคลิกของบนเคาน์เตอร์
        [SerializeField, Tooltip("Filled bottle on the counter; hidden until the player returns with one.")] // คำอธิบายใน Inspector
        private GameObject bottleOnCounter; // ขวดบนเคาน์เตอร์

        [Header("UI")] // หัวข้อใน Inspector
        [SerializeField] private DialogBox dialog; // กล่องข้อความ
        [SerializeField] private MapSelectPanel mapPanel; // หน้าต่างเลือกแผนที่
        [SerializeField] private LoadingScreen loadingScreen; // หน้าโหลด
        [SerializeField] private AchievementBookPanel achievementBook; // สมุดความสำเร็จ
        [SerializeField, Tooltip("Saved progress (story 005): the Achievement book reads its unlocks.")] // คำอธิบายใน Inspector
        private WeatherForSale.Progress.ProgressService progress; // ระบบเซฟความคืบหน้า
        [SerializeField] private PauseMenu pauseMenu; // เมนูหยุดเกม
        [SerializeField, Tooltip("Short instruction shown at the top (open the map / hand over the bottle).")] // คำอธิบายใน Inspector
        private Text promptText; // ข้อความแนะนำด้านบน
        [SerializeField] private GameObject endOfDayPanel; // หน้าต่างจบวันสำรอง
        [SerializeField] private Text endOfDayTitle; // หัวข้อจบวัน
        [SerializeField] private Text endOfDayBody; // ข้อความจบวัน

        private readonly HintSystem hints = new HintSystem(); // ระบบคำใบ้
        private bool handedOver; // ส่งขวดแล้วหรือยัง
        private bool hopDone; // ลูกค้ากระโดดเสร็จหรือยัง
        private bool thanksDone; // ผู้เล่นอ่านคำขอบคุณแล้วหรือยัง
        private CanvasGroup dialogGroup, promptGroup; // ใช้ซ่อนกล่องข้อความและข้อความแนะนำ

        /// <summary>ยิงเมื่อบริการลูกค้าครบทุกคนในวัน (ขึ้นจบวัน)</summary>
        public event System.Action DayEnded; // เหตุการณ์จบวัน

        /// <summary>ช่วงปัจจุบัน</summary>
        public ShopState State { get; private set; } = ShopState.Arriving; // สถานะตอนนี้

        /// <summary>ลูกค้าที่กำลังบริการ หรือ null หลังคนสุดท้าย</summary>
        public CustomerData CurrentCustomer => session != null ? session.GetDailyCustomer(session.CustomerIndex, roster) : null; // ลูกค้าปัจจุบัน

        /// <summary>ระดับคำใบ้ปัจจุบัน (-1 ก่อนเลือกผิดครั้งแรก)</summary>
        public int HintLevel => hints.Level; // ระดับคำใบ้

        private void OnEnable() // เริ่มฟังเหตุการณ์ทั้งหมด
        {
            if (customers != null) // มีตัวคุมลูกค้า
            {
                customers.Arrived += OnCustomerArrived; // ลูกค้ามาถึง
                customers.HopFinished += OnHopFinished; // ลูกค้ากระโดดเสร็จ
                customers.Left += OnCustomerLeft; // ลูกค้าจากไป
            }
            if (pointer != null) pointer.Clicked += OnPropClicked; // คลิกของบนเคาน์เตอร์
            if (dialog != null) // มีกล่องข้อความ
            {
                dialog.LineCompleted += OnLineCompleted; // พิมพ์ประโยคจบ
                dialog.Advanced += OnDialogAdvanced; // ผู้เล่นกดไปต่อ
            }
            if (mapPanel != null) // มีหน้าต่างแผนที่
            {
                mapPanel.MapChosen += OnMapChosen; // เลือกแผนที่
                mapPanel.CloseRequested += OnMapPanelClosed; // ปิดหน้าต่างแผนที่
            }
            if (loadingScreen != null) loadingScreen.LoadFailed += OnLoadFailed; // โหลดไม่สำเร็จ
        }

        private void OnDisable() // เลิกฟังเหตุการณ์ทั้งหมด
        {
            if (customers != null) // มีตัวคุมลูกค้า
            {
                customers.Arrived -= OnCustomerArrived; // เลิกฟังลูกค้ามาถึง
                customers.HopFinished -= OnHopFinished; // เลิกฟังการกระโดด
                customers.Left -= OnCustomerLeft; // เลิกฟังลูกค้าจากไป
            }
            if (pointer != null) pointer.Clicked -= OnPropClicked; // เลิกฟังการคลิก
            if (dialog != null) // มีกล่องข้อความ
            {
                dialog.LineCompleted -= OnLineCompleted; // เลิกฟังพิมพ์จบ
                dialog.Advanced -= OnDialogAdvanced; // เลิกฟังการกดไปต่อ
            }
            if (mapPanel != null) // มีหน้าต่างแผนที่
            {
                mapPanel.MapChosen -= OnMapChosen; // เลิกฟังการเลือกแผนที่
                mapPanel.CloseRequested -= OnMapPanelClosed; // เลิกฟังการปิดแผนที่
            }
            if (loadingScreen != null) loadingScreen.LoadFailed -= OnLoadFailed; // เลิกฟังโหลดล้มเหลว
        }

        private void Start() // ตอนเริ่ม scene
        {
            if (endOfDayTitle != null) endOfDayTitle.text = strings.endOfDayTitle; // ใส่หัวข้อจบวัน
            if (endOfDayBody != null) endOfDayBody.text = strings.endOfDayBody; // ใส่ข้อความจบวัน
            if (achievementBook != null && progress != null) achievementBook.SetSource(progress); // ให้สมุดอ่านข้อมูลจากเซฟ
            if (session != null) session.PrepareCustomerDay(roster, 4); // สุ่มลูกค้า 4 คนแบบไม่ซ้ำให้มาครบทุกคนหนึ่งครั้งต่อวัน
            ResumeFromSession(); // สร้างร้านตามข้อมูลรอบ
        }

        private void Update() // อัปเดตว่าอะไรกดได้ทุกเฟรม
        {
            bool modal = (pauseMenu != null && pauseMenu.IsOpen) // เมนูหยุดเปิดอยู่
                         || (achievementBook != null && achievementBook.IsOpen) // หรือสมุดเปิดอยู่
                         || (mapPanel != null && mapPanel.IsOpen) // หรือแผนที่เปิดอยู่
                         || State == ShopState.Loading; // หรือกำลังโหลด
            if (dialog != null) dialog.InputBlocked = modal; // บล็อก Space ตอนมีหน้าต่างทับ
            SetHidden(ref dialogGroup, dialog != null ? dialog.gameObject : null, modal); // ซ่อนกล่องข้อความใต้หน้าต่าง
            SetHidden(ref promptGroup, promptText != null ? promptText.gameObject : null, modal); // ซ่อนข้อความแนะนำใต้หน้าต่าง

            if (pointer == null) return; // ไม่มีตัวรับคลิก
            pointer.SetEnabled(ShopClickTarget.MapBoard, !modal && (State == ShopState.Idle || State == ShopState.Talking)); // กดแผนที่ได้ตอนรอหรือพูด
            pointer.SetEnabled(ShopClickTarget.Bottle, !modal && State == ShopState.Delivering && !handedOver); // กดขวดได้ตอนรอส่ง
            pointer.SetEnabled(ShopClickTarget.AchievementBook, !modal && State != ShopState.MapOpen); // กดสมุดได้เมื่อไม่มีหน้าต่างอื่น
        }

        /// <summary>
        /// สร้างร้านใหม่จาก <see cref="ShopSession"/>: จบวันถ้าบริการครบ วางขวดถ้ากลับมาพร้อมขวด
        /// ไม่อย่างนั้นลูกค้าคนปัจจุบันเดินเข้ามา เรียกตอนเริ่ม scene และปุ่ม F9
        /// </summary>
        public void ResumeFromSession() // เริ่มร้านตามข้อมูลรอบ
        {
            if (mapPanel != null) mapPanel.Close(); // ปิดแผนที่
            if (loadingScreen != null) loadingScreen.Hide(); // ซ่อนหน้าโหลด
            if (endOfDayPanel != null) endOfDayPanel.SetActive(false); // ซ่อนหน้าจบวัน
            if (bottleOnCounter != null) bottleOnCounter.SetActive(false); // ซ่อนขวด
            if (dialog != null) dialog.Hide(); // ซ่อนกล่องข้อความ
            SetPrompt(null); // ล้างข้อความแนะนำ
            handedOver = hopDone = thanksDone = false; // รีเซ็ตขั้นตอนส่งขวด

            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            if (customer == null) // ไม่มีลูกค้าแล้ว
            {
                customers.Clear(); // ล้างลูกค้า
                ForceState(ShopState.EndOfDay); // ไปจบวัน
                ShowEndOfDay(); // แสดงจบวัน
                return; // จบ
            }

            hints.Begin(customer.HintTiers); // เตรียมคำใบ้ของลูกค้าคนนี้
            if (session.ReturnedWithBottle) // กลับมาพร้อมขวด
            {
                customers.PlaceAtCounter(customer); // วางลูกค้าที่เคาน์เตอร์
                ForceState(ShopState.Delivering); // ไปช่วงส่งขวด
                if (bottleOnCounter != null) bottleOnCounter.SetActive(true); // แสดงขวด
                SetPrompt(strings.deliverPrompt); // บอกให้กดขวด
                return; // จบ
            }

            ForceState(ShopState.Arriving); // ช่วงลูกค้ากำลังมา
            customers.Arrive(customer); // ให้ลูกค้าเดินเข้ามา
        }

        /// <summary>เหมือนกดกระดานแผนที่ (ใช้กับเครื่องมือและภาพหน้าจอ)</summary>
        public void OpenMapPanel() // เปิดหน้าต่างแผนที่
        {
            if (State != ShopState.Idle && State != ShopState.Talking) return; // เปิดได้แค่ตอนรอหรือพูด
            if (dialog != null) dialog.CompleteLine(); // แสดงประโยคให้จบก่อน
            if (!TrySetState(ShopState.MapOpen)) return; // เปลี่ยนสถานะไม่ได้
            SetPrompt(null); // ล้างข้อความแนะนำ
            mapPanel.Open(); // เปิดหน้าต่าง
        }

        /// <summary>เหมือนกดแผนที่ <paramref name="mapId"/> ในหน้าต่างที่เปิดอยู่</summary>
        public void ChooseMap(string mapId) // เลือกแผนที่จาก id
        {
            if (State != ShopState.MapOpen) OpenMapPanel(); // ยังไม่เปิดก็เปิดก่อน
            MapEntry entry = catalog != null ? catalog.Find(mapId) : null; // หาแผนที่
            if (entry != null) OnMapChosen(entry); // เจอแล้วเลือกเลย
        }

        /// <summary>เหมือนคลิกขวดบนเคาน์เตอร์</summary>
        public void HandOverBottle() // ส่งขวดให้ลูกค้า
        {
            if (State != ShopState.Delivering || handedOver) return; // ไม่ใช่ช่วงส่งหรือส่งไปแล้ว
            GameAudio.PlaySale();
            handedOver = true; // จำว่าส่งแล้ว
            if (bottleOnCounter != null) bottleOnCounter.SetActive(false); // ซ่อนขวด
            SetPrompt(null); // ล้างข้อความแนะนำ
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            dialog.Show(customer.displayName, customer.thankYouLine, true); // ลูกค้าพูดขอบคุณ
            // Transaction sound is emitted when the bottle is handed over.
            customers.Hop(); // ลูกค้ากระโดดดีใจ
        }

        /// <summary>เปิดสมุดความสำเร็จ (เหมือนคลิกบนเคาน์เตอร์)</summary>
        public void OpenAchievementBook() { if (achievementBook != null) achievementBook.Open(); } // เปิดสมุด

        private void OnPropClicked(ShopClickTarget target) // เมื่อคลิกของบนเคาน์เตอร์
        {
            switch (target) // เลือกตามของที่คลิก
            {
                case ShopClickTarget.MapBoard: OpenMapPanel(); break; // กระดานแผนที่
                case ShopClickTarget.Bottle: HandOverBottle(); break; // ขวด
                case ShopClickTarget.AchievementBook: OpenAchievementBook(); break; // สมุด
            }
        }

        private void OnCustomerArrived() // ลูกค้ามาถึงเคาน์เตอร์
        {
            if (State != ShopState.Arriving) return; // ไม่ใช่ช่วงรอลูกค้า
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            if (!TrySetState(ShopState.Talking)) return; // เปลี่ยนเป็นพูดไม่ได้
            dialog.Show(customer.displayName, customer.problemLine, false); // เล่าปัญหา
        }

        private void OnLineCompleted() // ประโยคพิมพ์จบ
        {
            if (State == ShopState.Talking && TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // ไปรอและบอกให้กดแผนที่
        }

        private void OnMapChosen(MapEntry map) // ผู้เล่นเลือกแผนที่
        {
            if (State != ShopState.MapOpen || map == null) return; // หน้าต่างไม่ได้เปิดหรือแผนที่ว่าง
            CustomerData customer = CurrentCustomer; // ลูกค้าปัจจุบัน
            mapPanel.Close(); // ปิดหน้าต่าง

            if (map.id == customer.correctMapId) // เลือกถูก
            {
                GameAudio.PlayConfirm(); // เสียงยืนยัน
                if (!TrySetState(ShopState.Loading)) return; // เปลี่ยนเป็นโหลดไม่ได้
                session.RecordDeparture(session.CustomerIndex, map.id); // บันทึกการออกเดินทาง
                loadingScreen.Begin(map, catalog.minLoadingSeconds); // เริ่มหน้าโหลด
                return; // จบ
            }

            if (!TrySetState(ShopState.Talking)) return; // เลือกผิด กลับไปพูด
            string hint = hints.RegisterWrongChoice(); // ขอคำใบ้ถัดไป
            GameAudio.PlayError(); // เสียงเลือกผิด
            dialog.Show(customer.displayName, hint ?? customer.problemLine, false); // พูดคำใบ้ หรือปัญหาเดิมถ้าไม่มีคำใบ้
        }

        private void OnMapPanelClosed() // ผู้เล่นปิดหน้าต่างแผนที่
        {
            if (State != ShopState.MapOpen) return; // ไม่ได้เปิดอยู่
            mapPanel.Close(); // ปิดหน้าต่าง
            if (TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // กลับไปรอ
        }

        private void OnLoadFailed(MapEntry map) // โหลด scene ไม่สำเร็จ
        {
            if (State == ShopState.Loading && TrySetState(ShopState.Idle)) SetPrompt(strings.idlePrompt); // กลับไปรอ
        }

        private void OnDialogAdvanced() // ผู้เล่นอ่านคำขอบคุณจบ
        {
            if (State != ShopState.Delivering || !handedOver) return; // ไม่ใช่ช่วงส่งขวด
            thanksDone = true; // จำว่าอ่านจบ
            TryLeave(); // ลองให้ลูกค้าออก
        }

        private void OnHopFinished() // ลูกค้ากระโดดเสร็จ
        {
            if (State != ShopState.Delivering || !handedOver) return; // ไม่ใช่ช่วงส่งขวด
            hopDone = true; // จำว่ากระโดดเสร็จ
            TryLeave(); // ลองให้ลูกค้าออก
        }

        private void TryLeave() // ให้ลูกค้าออกเมื่อทั้งกระโดดและขอบคุณเสร็จ
        {
            if (!hopDone || !thanksDone) return; // ยังไม่ครบสองอย่าง
            if (!TrySetState(ShopState.Leaving)) return; // เปลี่ยนสถานะไม่ได้
            dialog.Hide(); // ซ่อนกล่องข้อความ
            session.CompleteDelivery(); // บันทึกว่าส่งขวดแล้ว
            customers.Leave(); // ลูกค้าเดินออก
        }

        private void OnCustomerLeft() // ลูกค้าออกไปแล้ว
        {
            if (State != ShopState.Leaving) return; // ไม่ใช่ช่วงลูกค้าออก
            handedOver = hopDone = thanksDone = false; // รีเซ็ตขั้นตอนส่งขวด
            CustomerData next = CurrentCustomer; // ลูกค้าคนถัดไป
            if (next == null) // ไม่มีแล้ว
            {
                if (TrySetState(ShopState.EndOfDay)) ShowEndOfDay(); // จบวัน
                return; // จบ
            }
            if (!TrySetState(ShopState.Arriving)) return; // เปลี่ยนสถานะไม่ได้
            hints.Begin(next.HintTiers); // เตรียมคำใบ้ของคนใหม่
            customers.Arrive(next); // ให้ลูกค้าใหม่เดินเข้ามา
        }

        private void ShowEndOfDay() // แสดงจบวัน
        {
            if (dialog != null) dialog.Hide(); // ซ่อนกล่องข้อความ
            SetPrompt(null); // ล้างข้อความแนะนำ
            if (DayEnded != null) DayEnded.Invoke(); // โหมดเนื้อเรื่องรับช่วงจบวันต่อ
            else if (endOfDayPanel != null) endOfDayPanel.SetActive(true); // ไม่มีใครฟัง ใช้หน้าต่างสำรอง
        }

        private static void SetHidden(ref CanvasGroup group, GameObject target, bool hidden) // ซ่อนหรือแสดงด้วยความโปร่งใส
        {
            if (target == null) return; // ไม่มีวัตถุ
            if (group == null && !target.TryGetComponent(out group)) group = target.AddComponent<CanvasGroup>(); // หาหรือเพิ่ม CanvasGroup ครั้งเดียว
            float alpha = hidden ? 0f : 1f; // ซ่อน = โปร่งใส
            if (!Mathf.Approximately(group.alpha, alpha)) group.alpha = alpha; // เขียนค่าเฉพาะเมื่อเปลี่ยน ลดการทำเครื่องหมาย Canvas ซ้ำ
        }

        private void SetPrompt(string text) // ตั้งข้อความแนะนำด้านบน
        {
            if (promptText == null) return; // ไม่มีช่องข้อความ
            bool show = !string.IsNullOrEmpty(text); // มีข้อความให้แสดงไหม
            promptText.gameObject.SetActive(show); // แสดงหรือซ่อน
            if (show) promptText.text = text; // ใส่ข้อความ
        }

        private bool TrySetState(ShopState next) // เปลี่ยนสถานะถ้าตารางอนุญาต
        {
            if (!IsAllowed(State, next)) // ไม่อนุญาต
            {
                Debug.LogWarning("[ShopFlowController] Ignored transition " + State + " -> " + next + "."); // เตือนว่าข้ามการเปลี่ยน
                return false; // ไม่เปลี่ยน
            }
            State = next; // เปลี่ยนสถานะ
            return true; // สำเร็จ
        }

        private void ForceState(ShopState next) => State = next; // บังคับเปลี่ยนสถานะโดยไม่เช็คตาราง

        /// <summary>true เมื่อตารางอนุญาตให้เปลี่ยนจาก <paramref name="from"/> ไป <paramref name="to"/></summary>
        public static bool IsAllowed(ShopState from, ShopState to) // เช็คตารางการเปลี่ยนสถานะ
        {
            for (int i = 0; i < Allowed.GetLength(0); i++) // ไล่ทุกแถวในตาราง
            {
                if (Allowed[i, 0] == from && Allowed[i, 1] == to) return true; // เจอคู่ที่ตรง
            }
            return false; // ไม่มีในตาราง
        }
    }
}
