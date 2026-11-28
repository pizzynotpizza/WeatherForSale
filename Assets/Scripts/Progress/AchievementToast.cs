using System.Collections.Generic; // ใช้ Queue
using UnityEngine; // ใช้ MonoBehaviour และ GameObject
using UnityEngine.UI; // ใช้ Canvas UI (Text, Image)

namespace WeatherForSale.Progress // กลุ่มโค้ดระบบเซฟความคืบหน้า
{
    /// <summary>
    /// ป้าย "Achievement Unlocked!" บนจอ สร้างด้วยโค้ดโดย <see cref="ProgressService"/> ตอนปลดล็อกครั้งแรก
    /// และอยู่ข้ามฉาก ป้ายจะต่อคิวแสดงทีละอัน ใช้เวลาจริง (ทำงานตอนหยุดเกมได้) (story-005 ข้อ 6)
    /// </summary>
    public sealed class AchievementToast : MonoBehaviour // ป้ายแจ้งเตือน achievement
    {
        private readonly Queue<(string title, string name)> pending = new Queue<(string, string)>(); // คิวป้ายที่รอแสดง
        private GameObject panel; // กรอบป้าย
        private Text titleText; // ข้อความหัวป้าย
        private Text nameText; // ชื่อ achievement
        private float seconds = 3f; // แสดงป้ายละกี่วินาที
        private float hideAt; // เวลาที่ต้องซ่อนป้าย

        /// <summary>true ขณะมีป้ายแสดงอยู่บนจอ</summary>
        public bool IsShowing => panel != null && panel.activeSelf; // ป้ายกำลังแสดงอยู่ไหม

        /// <summary>สร้าง canvas ของป้าย (อยู่ข้ามฉาก)</summary>
        public static AchievementToast Create(float showSeconds) // สร้างป้ายใหม่
        {
            var root = new GameObject("AchievementToast"); // วัตถุหลักของป้าย
            DontDestroyOnLoad(root); // ไม่ให้หายตอนเปลี่ยนฉาก

            var canvas = root.AddComponent<Canvas>(); // เพิ่ม Canvas
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; // วาดทับบนจอ
            canvas.sortingOrder = 500; // ให้อยู่บนสุดเหนือ UI อื่น
            var scaler = root.AddComponent<CanvasScaler>(); // ตัวย่อขยาย UI ตามจอ
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // ขยายตามขนาดจอ
            scaler.referenceResolution = new Vector2(1920f, 1080f); // ความละเอียดอ้างอิง
            scaler.matchWidthOrHeight = 0.5f; // เฉลี่ยกว้างกับสูง

            var toast = root.AddComponent<AchievementToast>(); // เพิ่มสคริปต์ป้าย
            toast.seconds = Mathf.Max(0.5f, showSeconds); // ตั้งเวลาแสดง อย่างน้อยครึ่งวินาที
            toast.Build(root.transform); // สร้างกรอบและตัวหนังสือ
            return toast; // ส่งป้ายกลับไป
        }

        /// <summary>ต่อคิวป้าย ถ้าไม่มีป้ายบนจอจะแสดงทันที</summary>
        public void Enqueue(string title, string achievementName) // เพิ่มป้ายเข้าคิว
        {
            pending.Enqueue((title, achievementName)); // ใส่ป้ายในคิว
            if (!IsShowing) ShowNext(); // ว่างอยู่ก็แสดงเลย
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (IsShowing && Time.unscaledTime >= hideAt) ShowNext(); // หมดเวลาแล้วไปป้ายถัดไป
        }

        private void ShowNext() // แสดงป้ายถัดไปในคิว
        {
            if (pending.Count == 0) // คิวว่าง
            {
                panel.SetActive(false); // ซ่อนป้าย
                return; // จบ
            }
            (string title, string name) = pending.Dequeue(); // ดึงป้ายถัดไปออกจากคิว
            titleText.text = title; // ใส่หัวป้าย
            nameText.text = name; // ใส่ชื่อ achievement
            panel.SetActive(true); // แสดงป้าย
            hideAt = Time.unscaledTime + seconds; // ตั้งเวลาซ่อน
        }

        private void Build(Transform parent) // สร้างหน้าตาป้าย
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); // ฟอนต์ในตัวของ Unity

            panel = new GameObject("Panel", typeof(RectTransform), typeof(Image)); // กรอบพื้นหลังป้าย
            panel.transform.SetParent(parent, false); // ใส่ไว้ใต้ canvas
            var rect = (RectTransform)panel.transform; // ตำแหน่งกรอบ
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f); // ยึดมุมขวาล่าง (ด้านบนมีตัวจับเวลา)
            rect.pivot = new Vector2(1f, 0f); // จุดหมุนที่มุมขวาล่าง
            rect.anchoredPosition = new Vector2(-40f, 40f); // เว้นห่างขอบจอ
            rect.sizeDelta = new Vector2(560f, 120f); // ขนาดกรอบ
            var image = panel.GetComponent<Image>(); // รูปพื้นหลัง
            image.color = new Color(0.16f, 0.1f, 0.06f, 0.9f); // สีน้ำตาลเข้มโปร่งนิดๆ
            image.raycastTarget = false; // ไม่บังการคลิก

            titleText = CreateText(rect, font, 30, new Color(1f, 0.84f, 0.35f), new Vector2(0f, 0.5f), new Vector2(1f, 1f)); // หัวป้ายสีทองครึ่งบน
            nameText = CreateText(rect, font, 40, Color.white, new Vector2(0f, 0f), new Vector2(1f, 0.55f)); // ชื่อสีขาวครึ่งล่าง
            panel.SetActive(false); // เริ่มต้นซ่อนไว้
        }

        private static Text CreateText(RectTransform parent, Font font, int size, Color color, Vector2 anchorMin, Vector2 anchorMax) // สร้างตัวหนังสือหนึ่งบรรทัด
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text)); // วัตถุตัวหนังสือ
            go.transform.SetParent(parent, false); // ใส่ไว้ในกรอบ
            var rect = (RectTransform)go.transform; // ตำแหน่งตัวหนังสือ
            rect.anchorMin = anchorMin; // มุมล่างซ้ายของพื้นที่
            rect.anchorMax = anchorMax; // มุมบนขวาของพื้นที่
            rect.offsetMin = new Vector2(20f, 6f); // เว้นขอบซ้ายล่าง
            rect.offsetMax = new Vector2(-20f, -6f); // เว้นขอบขวาบน
            var text = go.GetComponent<Text>(); // ตัว Text
            text.font = font; // ตั้งฟอนต์
            text.fontSize = size; // ตั้งขนาดตัวอักษร
            text.color = color; // ตั้งสี
            text.alignment = TextAnchor.MiddleCenter; // จัดกึ่งกลาง
            text.raycastTarget = false; // ไม่บังการคลิก
            return text; // ส่งตัวหนังสือกลับ
        }
    }
}
