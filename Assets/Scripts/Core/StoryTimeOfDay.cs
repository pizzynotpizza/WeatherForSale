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
