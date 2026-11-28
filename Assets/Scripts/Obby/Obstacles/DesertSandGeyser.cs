using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// น้ำพุทราย: แท่นเหนือทรายดูดที่พ่นเป็นจังหวะตายตัว (ใช้เวลาจริง). แต่ละรอบ: สงบ → เตือน (สั่นและมีฝุ่นทรายพอง)
    /// → พ่น (เสาทรายพุ่งขึ้น ใครยืนอยู่จะถูกดีดด้วย <c>launchVelocity</c>). เป็นทางเดียวขึ้นขอบที่สูงเกินกระโดด.
    /// ต้องมี <see cref="RideableSurface"/>. Implements: story-004 Desert 1. ลำดับ: Dormant -> Warning -> Erupting -> Dormant.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class DesertSandGeyser : MonoBehaviour // น้ำพุทราย
    {
        /// <summary>ช่วงในรอบของน้ำพุ</summary>
        public enum GeyserPhase { Dormant, Warning, Erupting } // สงบ, เตือน, พ่น

        [Header("Rhythm")] // หมวดจังหวะ
        [SerializeField, Min(0.1f), Tooltip("Seconds of one full cycle (dormant + warning + eruption). Raised to warning + eruption if shorter.")] // คาบทั้งรอบ
        private float periodSeconds = 3f; // วินาทีต่อรอบ
        [SerializeField, Min(0f), Tooltip("Seconds of rumbling before each eruption.")] // เวลาเตือน
        private float warningSeconds = 0.9f; // สั่นเตือนกี่วินาที
        [SerializeField, Min(0.05f), Tooltip("Seconds the eruption lasts; a rider standing on the pad at any moment of it is launched.")] // เวลาพ่น
        private float eruptSeconds = 0.6f; // พ่นกี่วินาที
        [SerializeField, Tooltip("Time offset of the cycle, seconds (to stagger neighbouring geysers).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาไม่ให้พร้อมกัน

        [Header("Launch")] // หมวดการดีด
        [SerializeField, Tooltip("Velocity given to the rider, world space, metres per second. Y sets the height: apex = y^2 / (2 * gravity).")] // ความเร็วดีด
        private Vector3 launchVelocity = new Vector3(0f, 14f, 0f); // ดีดผู้เล่นขึ้น
        [SerializeField, Min(0f), Tooltip("Seconds after a launch during which the geyser does not launch again.")] // เวลาพัก
        private float launchCooldownSeconds = 0.3f; // พักก่อนดีดซ้ำ

        [Header("Visuals (optional)")] // หมวดภาพ
        [SerializeField, Tooltip("Sand column, pivot at the vent; its Y scale grows from 0 to its built scale while erupting.")] // เสาทราย
        private Transform column; // โมเดลเสาทราย
        [SerializeField, Min(0.01f), Tooltip("Seconds the column takes to shoot up (and to fall back at the end).")] // เวลาพุ่ง
        private float columnRiseSeconds = 0.12f; // เวลาเสาพุ่งขึ้น/ยุบลง
        [SerializeField, Tooltip("Sand puff over the vent, shown and swelling during the warning, full size while erupting.")] // ฝุ่นเตือน
        private Transform warningPuff; // ฝุ่นทรายเหนือช่อง
        [SerializeField, Tooltip("Visual shaken during the warning and the eruption (the pad's body; not the collider).")] // ภาพที่สั่น
        private Transform rumbleVisual; // ตัวแท่นที่สั่น
        [SerializeField, Min(0f), Tooltip("Peak rumble offset of the visual, metres.")] // ระยะสั่น
        private float rumbleAmplitude = 0.05f; // สั่นกว้างสุด
        [SerializeField, Min(0f), Tooltip("Rumble speed, radians per second.")] // ความเร็วสั่น
        private float rumbleFrequency = 40f; // ความถี่การสั่น

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Renderer[] columnRenderers; // Renderer ของเสาทราย
        private Renderer[] puffRenderers; // Renderer ของฝุ่น
        private Vector3 columnBaseScale = Vector3.one; // สเกลเดิมของเสา
        private Vector3 puffBaseScale = Vector3.one; // สเกลเดิมของฝุ่น
        private Vector3 rumbleHome; // ตำแหน่งเดิมของตัวที่สั่น
        private bool columnShown = true; // เสาแสดงอยู่ไหม
        private bool puffShown = true; // ฝุ่นแสดงอยู่ไหม
        private float nextLaunchTime; // เวลาที่ดีดได้อีก

        /// <summary>ช่วงของน้ำพุในเฟรมนี้</summary>
        public GeyserPhase Phase { get; private set; } // สถานะปัจจุบัน

        /// <summary>
        /// ช่วงของรอบน้ำพุ ณ เวลาที่กำหนด และความคืบหน้าในช่วงนั้น (0 - 1). ลำดับ: สงบ, เตือน, พ่น.
        /// เป็นฟังก์ชันบริสุทธิ์ ทดสอบได้โดยไม่ต้องมีฉาก.
        /// </summary>
        public static GeyserPhase PhaseAt(float time, float periodSeconds, float warningSeconds, float eruptSeconds, float phaseSeconds, // คำนวณช่วงจากเวลา
            out float progress) // ความคืบหน้าในช่วง
        {
            float erupt = Mathf.Max(0.01f, eruptSeconds); // เวลาพ่น (กันศูนย์)
            float warning = Mathf.Max(0f, warningSeconds); // เวลาเตือน
            float period = Mathf.Max(periodSeconds, warning + erupt); // คาบต้องพอสำหรับเตือนและพ่น
            float t = Mathf.Repeat(time + phaseSeconds, period); // เวลาในรอบ
            float dormant = period - warning - erupt; // เวลาสงบ
            if (t < dormant) // อยู่ในช่วงสงบ
            {
                progress = dormant > 0f ? t / dormant : 1f; // ความคืบหน้าช่วงสงบ
                return GeyserPhase.Dormant; // สงบ
            }
            if (t < dormant + warning) // อยู่ในช่วงเตือน
            {
                progress = warning > 0f ? (t - dormant) / warning : 1f; // ความคืบหน้าช่วงเตือน
                return GeyserPhase.Warning; // เตือน
            }
            progress = Mathf.Clamp01((t - dormant - warning) / erupt); // ความคืบหน้าช่วงพ่น
            return GeyserPhase.Erupting; // พ่น
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            if (column != null) // มีเสาทราย
            {
                columnBaseScale = column.localScale; // จำสเกลเสา
                columnRenderers = column.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer เสา
            }
            if (warningPuff != null) // มีฝุ่น
            {
                puffBaseScale = warningPuff.localScale; // จำสเกลฝุ่น
                puffRenderers = warningPuff.GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ฝุ่น
            }
            if (rumbleVisual != null) rumbleHome = rumbleVisual.localPosition; // จำตำแหน่งตัวที่สั่น
            SetShown(columnRenderers, ref columnShown, false); // ซ่อนเสาตอนเริ่ม
            SetShown(puffRenderers, ref puffShown, false); // ซ่อนฝุ่นตอนเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            Phase = PhaseAt(Time.time, periodSeconds, warningSeconds, eruptSeconds, phaseSeconds, out float progress); // หาช่วงตอนนี้

            if (rumbleVisual != null) // สั่นตัวแท่น
            {
                float strength = Phase == GeyserPhase.Warning ? progress : Phase == GeyserPhase.Erupting ? 1f : 0f; // แรงสั่นตามช่วง
                float w = Time.time * rumbleFrequency; // เฟสการสั่น
                rumbleVisual.localPosition = rumbleHome + new Vector3(Mathf.Sin(w), 0f, Mathf.Cos(w * 1.3f)) * (rumbleAmplitude * strength); // ขยับตัวแท่น
            }

            if (warningPuff != null) // ฝุ่นเตือน
            {
                bool show = Phase != GeyserPhase.Dormant; // แสดงเมื่อไม่สงบ
                SetShown(puffRenderers, ref puffShown, show); // แสดง/ซ่อนฝุ่น
                if (show) warningPuff.localScale = puffBaseScale * (Phase == GeyserPhase.Warning ? Mathf.Lerp(0.35f, 1f, progress) : 1f); // ฝุ่นพองขึ้นตอนเตือน
            }

            if (column != null) // เสาทราย
            {
                float k = 0f; // สัดส่วนความสูงเสา
                if (Phase == GeyserPhase.Erupting) // กำลังพ่น
                {
                    float erupt = Mathf.Max(0.01f, eruptSeconds); // เวลาพ่น
                    float elapsed = progress * erupt; // เวลาที่พ่นไปแล้ว
                    k = Mathf.Clamp01(Mathf.Min(elapsed, erupt - elapsed) / columnRiseSeconds); // พุ่งขึ้นตอนต้น ยุบตอนท้าย
                }
                SetShown(columnRenderers, ref columnShown, k > 0.001f); // แสดงเสาเมื่อสูงพอ
                column.localScale = new Vector3(columnBaseScale.x, columnBaseScale.y * Mathf.Max(k, 0.001f), columnBaseScale.z); // ปรับความสูงเสา
            }

            if (Phase == GeyserPhase.Erupting && surface.HasRider && Time.time >= nextLaunchTime) // พ่นอยู่และมีคนยืน
            {
                nextLaunchTime = Time.time + launchCooldownSeconds; // ตั้งเวลาพัก
                surface.Rider.Launch(launchVelocity); // ดีดผู้เล่นขึ้น
            }
        }

        private static void SetShown(Renderer[] renderers, ref bool shown, bool on) // แสดง/ซ่อนกลุ่ม Renderer
        {
            if (shown == on) return; // ค่าเดิมก็ข้าม
            shown = on; // จำค่าใหม่
            if (renderers == null) return; // ไม่มี Renderer ก็จบ
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = on; // เปิด/ปิดการแสดงผล
            }
        }
    }
}
