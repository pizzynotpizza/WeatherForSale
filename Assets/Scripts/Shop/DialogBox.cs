using System; // ใช้ Action
using UnityEngine; // ใช้ MonoBehaviour, Mathf, Time
using UnityEngine.EventSystems; // ใช้รับการคลิกบน UI
using UnityEngine.InputSystem; // ใช้อ่านคีย์บอร์ด
using UnityEngine.UI; // ใช้ Text

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// กล่องข้อความด้านล่างจอ แสดง "ชื่อ: ประโยค" แบบพิมพ์ทีละตัว คลิก แตะ หรือกด Space ครั้งแรกจะแสดงประโยคเต็ม
    /// ครั้งต่อไป (ถ้าประโยคนั้นรอผู้เล่น) จะยิง <see cref="Advanced"/> ชื่อผู้พูดขึ้นทันที เฉพาะประโยคที่พิมพ์ทีละตัว (story-002 ข้อ 2)
    /// </summary>
    public sealed class DialogBox : MonoBehaviour, IPointerClickHandler // กล่องข้อความที่รับคลิกได้
    {
        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI (ความเร็วพิมพ์)
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("The whole box; shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของกล่อง
        [SerializeField] private Text bodyText; // ข้อความในกล่อง
        [SerializeField, Tooltip("Small arrow shown when the player can continue.")] // คำอธิบายใน Inspector
        private GameObject continueIndicator; // ลูกศรบอกว่ากดไปต่อได้

        private string prefix = string.Empty; // ชื่อผู้พูดที่จัดรูปแบบแล้ว
        private string line = string.Empty; // ประโยคที่กำลังแสดง
        private int shownChars; // จำนวนตัวอักษรที่แสดงแล้ว
        private float charTimer; // เวลาที่ผ่านไปตั้งแต่เริ่มพิมพ์
        private bool waitForAdvance; // รอให้ผู้เล่นกดไปต่อไหม

        /// <summary>ยิงเมื่อประโยคปัจจุบันแสดงครบแล้ว</summary>
        public event Action LineCompleted; // เหตุการณ์พิมพ์จบ

        /// <summary>ยิงเมื่อผู้เล่นกดไปต่อหลังประโยคที่รอผู้เล่นแสดงครบ</summary>
        public event Action Advanced; // เหตุการณ์ไปประโยคถัดไป

        /// <summary>true ตอนยังพิมพ์ไม่จบ</summary>
        public bool IsTyping { get; private set; } // กำลังพิมพ์อยู่ไหม

        /// <summary>true ตอนกล่องแสดงอยู่</summary>
        public bool IsVisible => root != null && root.activeSelf; // กล่องแสดงอยู่ไหม

        /// <summary>เมื่อเป็น true จะไม่สนปุ่ม Space (เช่นมีเมนูเปิดทับอยู่)</summary>
        public bool InputBlocked { get; set; } // ปิดรับปุ่ม Space ชั่วคราว

        private void Awake() { if (continueIndicator != null) continueIndicator.SetActive(false); } // ซ่อนลูกศรตอนเริ่ม

        /// <summary>
        /// แสดง <paramref name="text"/> ที่พูดโดย <paramref name="speaker"/> ถ้า <paramref name="waitForPlayer"/> เป็น true
        /// จะมีลูกศรตอนจบ และคลิก/แตะ/Space ครั้งต่อไปจะยิง <see cref="Advanced"/>
        /// </summary>
        public void Show(string speaker, string text, bool waitForPlayer) // เริ่มแสดงประโยคใหม่
        {
            prefix = string.IsNullOrEmpty(speaker) ? string.Empty : string.Format(strings.dialogSpeakerFormat, speaker); // จัดชื่อผู้พูด
            line = text ?? string.Empty; // เก็บประโยค
            if (!string.IsNullOrEmpty(speaker)) WeatherForSale.Audio.GameAudio.PlayVoice(speaker); // เสียงพูดสั้นๆ ของตัวละคร
            waitForAdvance = waitForPlayer; // จำว่าต้องรอผู้เล่นไหม
            shownChars = 0; // เริ่มจากศูนย์ตัวอักษร
            charTimer = 0f; // รีเซ็ตเวลา
            IsTyping = true; // เริ่มพิมพ์
            if (root != null) root.SetActive(true); // แสดงกล่อง
            if (continueIndicator != null) continueIndicator.SetActive(false); // ซ่อนลูกศรระหว่างพิมพ์
            Refresh(); // วาดข้อความ
            if (config == null || config.typewriterSecondsPerChar <= 0f || line.Length == 0) CompleteLine(); // ไม่มีเอฟเฟกต์พิมพ์ก็แสดงเต็มเลย
        }

        /// <summary>ซ่อนกล่อง</summary>
        public void Hide() // ซ่อนกล่องข้อความ
        {
            IsTyping = false; // หยุดพิมพ์
            waitForAdvance = false; // ไม่รอผู้เล่นแล้ว
            if (root != null) root.SetActive(false); // ซ่อนกล่อง
        }

        /// <summary>แสดงประโยคที่เหลือทันที (ไม่ทำอะไรถ้าครบแล้ว)</summary>
        public void CompleteLine() // แสดงประโยคเต็ม
        {
            if (!IsTyping) return; // พิมพ์จบแล้ว
            IsTyping = false; // หยุดพิมพ์
            shownChars = line.Length; // แสดงทุกตัวอักษร
            Refresh(); // วาดข้อความ
            if (continueIndicator != null) continueIndicator.SetActive(waitForAdvance); // แสดงลูกศรถ้ารอผู้เล่น
            LineCompleted?.Invoke(); // แจ้งว่าพิมพ์จบ
        }

        /// <summary>เหมือนคลิกกล่อง: พิมพ์ให้จบ หรือไปต่อถ้ากำลังรอ</summary>
        public void Advance() // ผู้เล่นกดไปต่อ
        {
            if (!IsVisible) return; // กล่องไม่ได้แสดง
            WeatherForSale.Audio.GameAudio.PlayDialog(); // เสียงกดกล่องข้อความ
            if (IsTyping) // ยังพิมพ์ไม่จบ
            {
                CompleteLine(); // แสดงประโยคเต็มก่อน
                return; // จบรอบนี้
            }
            if (!waitForAdvance) return; // ประโยคนี้ไม่ต้องรอผู้เล่น
            waitForAdvance = false; // เลิกรอ
            if (continueIndicator != null) continueIndicator.SetActive(false); // ซ่อนลูกศร
            Advanced?.Invoke(); // แจ้งให้ไปประโยคต่อไป
        }

        /// <summary>คลิกหรือแตะบนกล่อง (ผ่าน Input System UI module)</summary>
        public void OnPointerClick(PointerEventData eventData) => Advance(); // คลิกกล่องเท่ากับกดไปต่อ

        private void Update() // ทำงานทุกเฟรม
        {
            if (!IsVisible) return; // กล่องไม่แสดงก็ไม่ทำ

            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
            if (!InputBlocked && keyboard != null && keyboard.spaceKey.wasPressedThisFrame) // กด Space และไม่ได้ถูกบล็อก
            {
                Advance(); // ไปต่อ
                return; // จบเฟรมนี้
            }

            if (!IsTyping) return; // พิมพ์จบแล้ว
            charTimer += Time.deltaTime; // นับเวลาเพิ่ม
            int target = Mathf.Min(line.Length, Mathf.FloorToInt(charTimer / config.typewriterSecondsPerChar)); // จำนวนตัวอักษรที่ควรแสดงตอนนี้
            if (target == shownChars) return; // ยังไม่ถึงตัวถัดไป
            if (target > 0 && !char.IsWhiteSpace(line[target - 1])) WeatherForSale.Audio.GameAudio.PlayTyping();
            shownChars = target; // อัปเดตจำนวนที่แสดง
            Refresh(); // วาดข้อความ
            if (shownChars >= line.Length) CompleteLine(); // ครบแล้วก็จบการพิมพ์
        }

        private void Refresh() // วาดข้อความในกล่อง
        {
            if (bodyText == null) return; // ไม่มีช่องข้อความ
            bodyText.text = shownChars >= line.Length ? prefix + line : prefix + line.Substring(0, shownChars); // ชื่อผู้พูดตามด้วยส่วนของประโยคที่แสดงแล้ว
        }
    }
}
