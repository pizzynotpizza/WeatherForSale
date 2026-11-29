using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>เส้นทางบินที่ <see cref="Hawk"/> บินซ้ำ</summary>
    public enum HawkPattern // รูปแบบการบินของเหยี่ยว
    {
        /// <summary>วงรีข้ามหุบเขา (x = sin, z = cos) เอียงตามรัศมี Y</summary>
        Loop = 0, // บินเป็นวง
        /// <summary>เลข 8 ข้ามหุบเขา (x = sin, z = sin 2x) ขึ้นลงตามรัศมี Y</summary>
        FigureEight = 1, // บินเลข 8
        /// <summary>โฉบเร็วข้ามทาง (สูง ต่ำกลาง สูงอีกฝั่ง) แล้วบินโค้งสูงกลับช้า ๆ</summary>
        Dive = 2, // โฉบลง
        /// <summary>บินไปมาข้ามหุบเขาพร้อมคลื่นเล็ก ๆ ใน Y และ Z</summary>
        Sweep = 3, // กวาดไปมา
    }

    /// <summary>
    /// เหยี่ยวอันตรายตอนร่อน: บินเส้นทางซ้ำรอบตำแหน่งเริ่ม (พิกัดของ parent) หันตามทิศบินและกระพือปีก
    /// (ปีกนิ่งตอนโฉบ). ใส่ trigger collider และ <see cref="KillVolume"/> บนวัตถุเดียวกัน. ใช้เวลาจริงจึง
    /// จังหวะเหมือนเดิมทุกรอบ. Implements: story-004 Valley 1 "Canyon glide".
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class Hawk : MonoBehaviour // เหยี่ยว
    {
        /// <summary>มองล่วงหน้ากี่วินาทีเพื่อหาทิศที่จะหัน</summary>
        private const float LookAheadSeconds = 0.05f; // เวลามองล่วงหน้า
        /// <summary>หันตัวเร็วสุด (องศา/วินาที) ไม่ให้หมุนกระตุก</summary>
        private const float TurnDegreesPerSecond = 360f; // ความเร็วหันสูงสุด

        [SerializeField, Tooltip("Path shape.")] // รูปเส้นทาง
        private HawkPattern pattern = HawkPattern.Loop; // รูปแบบการบิน

        [SerializeField, Tooltip("Path half-size in the parent's space, metres: x = across the canyon, y = up, z = along the canyon. For a Dive, y is the swoop depth and z the return arc (negative = back toward the player).")] // ขนาดเส้นทาง
        private Vector3 radii = new Vector3(4f, 1f, 2.5f); // รัศมีแต่ละแกน

        [SerializeField, Min(0.2f), Tooltip("Seconds for one full path.")] // คาบ
        private float periodSeconds = 4f; // วินาทีต่อรอบ

        [SerializeField, Tooltip("Time offset of the path, seconds (half a period = the opposite side).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Range(0.05f, 0.95f), Tooltip("Dive only: fraction of the period spent on the fast swoop.")] // สัดส่วนโฉบ
        private float diveFraction = 0.45f; // ช่วงเวลาที่โฉบ

        [SerializeField, Tooltip("Dive only: extra height of the return arc above the swoop's ends, metres (keep it above the glide ceiling).")] // ความสูงขากลับ
        private float returnLift = 6f; // บินกลับสูงกว่าเดิมกี่เมตร

        [SerializeField, Tooltip("Left wing pivot (flaps around its local Z). Optional.")] // ปีกซ้าย
        private Transform leftWing; // จุดหมุนปีกซ้าย

        [SerializeField, Tooltip("Right wing pivot (flaps around its local Z). Optional.")] // ปีกขวา
        private Transform rightWing; // จุดหมุนปีกขวา

        [SerializeField, Tooltip("Yaw correction when the imported bird mesh faces backward.")]
        private float modelYawOffset = 180f;

        [SerializeField, Range(0f, 80f), Tooltip("Wing flap angle each way, degrees.")] // มุมกระพือ
        private float flapDegrees = 28f; // กระพือกี่องศา

        [SerializeField, Min(0.05f), Tooltip("Seconds per wing beat.")] // คาบกระพือ
        private float flapPeriodSeconds = 0.5f; // วินาทีต่อการกระพือ

        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private Quaternion leftBase = Quaternion.identity; // มุมเริ่มปีกซ้าย
        private Quaternion rightBase = Quaternion.identity; // มุมเริ่มปีกขวา

        /// <summary>true ขณะเหยี่ยวแบบ Dive กำลังโฉบเร็ว</summary>
        public bool IsDiving => pattern == HawkPattern.Dive && Mathf.Repeat((Time.time + phaseSeconds) / periodSeconds, 1f) < diveFraction; // อยู่ในช่วงโฉบไหม

        /// <summary>ระยะจากตำแหน่งเริ่ม (พิกัด parent) ณ เวลา <paramref name="time"/> (รวมเฟสแล้ว). ฟังก์ชันบริสุทธิ์</summary>
        public Vector3 OffsetAt(float time) // คำนวณตำแหน่งบนเส้นทาง
        {
            float u = Mathf.Repeat(time / periodSeconds, 1f); // ความคืบหน้าในรอบ 0 ถึง 1
            float a = u * 2f * Mathf.PI; // มุมในรอบ
            switch (pattern) // ตามรูปแบบ
            {
                case HawkPattern.FigureEight: // เลข 8
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Cos(2f * a), radii.z * Mathf.Sin(2f * a)); // จุดบนเลข 8
                case HawkPattern.Dive: // โฉบ
                    return DiveOffset(u); // จุดบนเส้นทางโฉบ
                case HawkPattern.Sweep: // วงรีแบน (ไม่บินถอยหลังเส้นเดิม) ลงต่ำสองครั้งต่อรอบ
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Sin(2f * a), Mathf.Max(radii.z, 0.6f) * Mathf.Cos(a)); // จุดบนวงรีแบน
                default: // แบบวง (Loop)
                    return new Vector3(radii.x * Mathf.Sin(a), radii.y * Mathf.Sin(a), radii.z * Mathf.Cos(a)); // จุดบนวงรีเอียง
            }
        }

        private Vector3 DiveOffset(float u) // ตำแหน่งบนเส้นทางโฉบ
        {
            float d = Mathf.Clamp(diveFraction, 0.05f, 0.95f); // สัดส่วนโฉบในขอบเขต
            if (u < d) // ช่วงโฉบ: จาก -x สูง ลงกลาง ขึ้นไป +x สูง
            {
                float p = u / d; // ความคืบหน้าในช่วงโฉบ
                return new Vector3(-radii.x * Mathf.Cos(Mathf.PI * p), radii.y * Mathf.Cos(2f * Mathf.PI * p), 0f); // จุดบนการโฉบ
            }
            float q = (u - d) / (1f - d); // ความคืบหน้าขากลับ
            float s = Mathf.Sin(Mathf.PI * q); // โค้งขากลับ
            return new Vector3(radii.x * Mathf.Cos(Mathf.PI * q), radii.y + returnLift * s, radii.z * s); // บินโค้งสูงจาก +x กลับ -x
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
            if (leftWing != null) leftBase = leftWing.localRotation; // จำมุมปีกซ้าย
            if (rightWing != null) rightBase = rightWing.localRotation; // จำมุมปีกขวา
        }

        private void Update() // ทุกเฟรม
        {
            float t = Time.time + phaseSeconds; // เวลารวมเฟส
            Vector3 offset = OffsetAt(t); // ตำแหน่งตอนนี้
            Vector3 ahead = OffsetAt(t + LookAheadSeconds) - offset; // ทิศที่กำลังไป
            transform.localPosition = homeLocalPosition + offset; // ย้ายเหยี่ยว
            Vector3 flat = new Vector3(ahead.x, ahead.y * 0.5f, ahead.z); // ทิศหัน (เชิดแค่ครึ่งเดียว)
            if (flat.sqrMagnitude > 1e-8f) // มีทิศให้หัน
            {
                Quaternion want = Quaternion.LookRotation(flat, Vector3.up) * Quaternion.Euler(0f, modelYawOffset, 0f); // ชดเชยโมเดลที่หันด้านหลัง
                transform.localRotation = Quaternion.RotateTowards(transform.localRotation, want, TurnDegreesPerSecond * Time.deltaTime); // ค่อย ๆ หัน
            }

            float flap = IsDiving ? 0f : flapDegrees * Mathf.Sin(t * 2f * Mathf.PI / flapPeriodSeconds); // มุมกระพือ (ตอนโฉบปีกนิ่ง)
            if (leftWing != null) leftWing.localRotation = leftBase * Quaternion.Euler(0f, 0f, -flap); // หมุนปีกซ้าย
            if (rightWing != null) rightWing.localRotation = rightBase * Quaternion.Euler(0f, 0f, flap); // หมุนปีกขวา
        }
    }
}
