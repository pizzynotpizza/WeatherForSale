using UnityEngine; // ใช้ MonoBehaviour และ GUI

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ตัวเลข fps เล็กๆ สำหรับทดสอบบนเครื่องจริง สร้างเองตอนเริ่มเกม และโชว์เฉพาะเมื่อ URL ของเว็บบิลด์มีคำว่า
    /// <c>fps</c> (เช่น <c>index.html?fps</c>) Editor และผู้เล่นทั่วไปจึงไม่เห็น โชว์ fps เฉลี่ย เฟรมที่ช้าที่สุด
    /// และ fps ต่ำสุดที่เคยเจอ (story-001 ข้อ 7)
    /// </summary>
    public sealed class FpsOverlay : MonoBehaviour // ตัวโชว์ fps
    {
        private const float WindowSeconds = 1f; // เฉลี่ยทุก 1 วินาที

        private GUIStyle style; // รูปแบบตัวหนังสือ
        private float windowTime; // เวลาสะสมในช่วงนี้
        private int windowFrames; // จำนวนเฟรมในช่วงนี้
        private float windowWorst; // เฟรมช้าสุดในช่วงนี้
        private float shownFps; // fps ที่โชว์
        private float shownWorstMs; // มิลลิวินาทีเฟรมช้าสุดที่โชว์
        private float lowestFps = float.MaxValue; // fps ต่ำสุดที่เคยเจอ

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] // เรียกเองหลังโหลดฉากแรก
        private static void Create() // สร้างตัวโชว์ fps
        {
            bool wanted = !Application.isEditor // ไม่ใช่ใน Editor
                          && !string.IsNullOrEmpty(Application.absoluteURL) && Application.absoluteURL.Contains("fps"); // และ URL มี ?fps
            if (!wanted) return; // ไม่ได้ขอก็ไม่สร้าง
            var go = new GameObject("FpsOverlay"); // วัตถุใหม่
            DontDestroyOnLoad(go); // อยู่ข้ามฉาก
            go.AddComponent<FpsOverlay>(); // เพิ่มสคริปต์นี้
        }

        private void Update() // เรียกทุกเฟรม
        {
            float dt = Time.unscaledDeltaTime; // เวลาเฟรมนี้ (ไม่สนการหยุดเกม)
            windowTime += dt; // สะสมเวลา
            windowFrames++; // นับเฟรม
            if (dt > windowWorst) windowWorst = dt; // จำเฟรมช้าสุด
            if (windowTime < WindowSeconds) return; // ยังไม่ครบช่วงก็รอ

            shownFps = windowFrames / windowTime; // คำนวณ fps เฉลี่ย
            shownWorstMs = windowWorst * 1000f; // แปลงเป็นมิลลิวินาที
            if (Time.unscaledTime > 3f && shownFps < lowestFps) lowestFps = shownFps; // จำ fps ต่ำสุด (ข้ามช่วงเริ่มเกม)
            windowTime = 0f; // เริ่มช่วงใหม่
            windowFrames = 0; // ล้างตัวนับเฟรม
            windowWorst = 0f; // ล้างเฟรมช้าสุด
        }

        private void OnGUI() // วาด GUI
        {
            style ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold }; // สร้างรูปแบบตัวหนา ครั้งแรก
            style.fontSize = Mathf.Max(16, Screen.height / 36); // ขนาดตัวอักษรตามจอ
            string low = lowestFps == float.MaxValue ? "-" : lowestFps.ToString("0"); // ข้อความ fps ต่ำสุด
            string text = shownFps.ToString("0") + " fps  worst " + shownWorstMs.ToString("0") + " ms  low " + low; // ข้อความที่จะโชว์
            var rect = new Rect(Screen.width * 0.5f - Screen.width * 0.25f, Screen.height - style.fontSize * 2f, Screen.width * 0.5f, style.fontSize * 1.8f); // กรอบล่างกลางจอ
            style.normal.textColor = Color.black; // สีเงาดำ
            GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height), text, style); // วาดเงา
            style.normal.textColor = shownFps < 30f ? new Color(1f, 0.35f, 0.3f) : Color.white; // ต่ำกว่า 30 fps เป็นสีแดง
            GUI.Label(rect, text, style); // วาดตัวหนังสือจริง
        }
    }
}
