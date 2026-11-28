using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ลูกตุ้มจังหวะไม่สม่ำเสมอสำหรับสะพานแขวนที่ต้องอ่านจังหวะ: มุม = A(t) * sin(phase(t)),
    /// A(t) = base + variation * sin(2 pi t / amplitudePeriod), phase(t) = 2 pi t / period + wobble * sin(2 pi t / wobblePeriod).
    /// phase เดินหน้าเสมอ (จำกัด wobble) จึงแกว่งถึงสุดทั้งสองข้างทุกครั้ง. ใช้แบบเดียวกับ <see cref="PendulumSwing"/>.
    /// ใช้เวลาจริงจึงไม่ขึ้นกับ frame rate. Implements: story-004 Valley 2.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class IrregularSwing : MonoBehaviour // ลูกตุ้มจังหวะไม่แน่นอน
    {
        /// <summary>wobble สูงสุดเป็นสัดส่วนของค่าที่จะทำให้ phase หยุด (กันแกว่งถอยหลัง)</summary>
        private const float MaxWobbleFraction = 0.9f; // จำกัด wobble ที่ 90%

        [SerializeField, Tooltip("Local axis the swing rotates around. (1,0,0) swings front-to-back along local Z.")] // แกนแกว่ง
        private Vector3 swingAxis = Vector3.right; // แกนหมุน

        [SerializeField, Range(0f, 80f), Tooltip("Middle amplitude, degrees.")] // มุมกลาง
        private float baseAmplitudeDegrees = 14f; // มุมแกว่งเฉลี่ย

        [SerializeField, Range(0f, 40f), Tooltip("How far the amplitude drifts above and below the middle, degrees.")] // มุมที่แปรผัน
        private float amplitudeVariationDegrees = 4f; // มุมที่เพิ่ม/ลดจากค่ากลาง

        [SerializeField, Min(0.1f), Tooltip("Seconds for the amplitude to drift up, down and back.")] // คาบของมุม
        private float amplitudePeriodSeconds = 9.7f; // เวลาที่มุมขึ้นลงครบรอบ

        [SerializeField, Min(0.1f), Tooltip("Average seconds for one full swing (there and back).")] // คาบแกว่ง
        private float periodSeconds = 4f; // วินาทีต่อการแกว่งไป-กลับ

        [SerializeField, Min(0f), Tooltip("How much each swing speeds up / slows down, radians of phase. Capped so the swing never stops or reverses.")] // ความไม่สม่ำเสมอ
        private float wobbleRadians = 0.5f; // เร่ง/ชะลอการแกว่ง

        [SerializeField, Min(0.1f), Tooltip("Seconds for the speed-up / slow-down cycle.")] // คาบของ wobble
        private float wobblePeriodSeconds = 6.1f; // เวลารอบเร่ง/ชะลอ

        [SerializeField, Tooltip("Time offset, seconds.")] // เลื่อนเวลา
        private float phaseSeconds; // เลื่อนเฟส

        [SerializeField, Tooltip("Child kept at its starting world rotation while the rope swings (a standable deck). Optional.")] // พื้นที่ไม่ให้เอียง
        private Transform keepUpright; // พื้นสะพานที่ตั้งตรงเสมอ

        private Quaternion baseLocalRotation; // มุมเริ่มต้น
        private Quaternion uprightWorldRotation = Quaternion.identity; // มุมโลกของพื้นตอนเริ่ม

        /// <summary>มุมแกว่งกว้างสุด (base + variation)</summary>
        public float MaxAmplitudeDegrees => baseAmplitudeDegrees + Mathf.Abs(amplitudeVariationDegrees); // มุมกว้างสุด

        /// <summary>มุมแกว่งแคบสุด (base - variation, ไม่ต่ำกว่า 0)</summary>
        public float MinAmplitudeDegrees => Mathf.Max(0f, baseAmplitudeDegrees - Mathf.Abs(amplitudeVariationDegrees)); // มุมแคบสุด

        /// <summary>มุมแกว่ง (องศา) ณ เวลา <paramref name="time"/> (บวกเฟสให้แล้ว)</summary>
        public float AngleAt(float time) // คำนวณมุม ณ เวลาที่กำหนด
        {
            float t = time + phaseSeconds; // เวลาหลังเลื่อนเฟส
            float amplitude = baseAmplitudeDegrees + amplitudeVariationDegrees * Mathf.Sin(t * 2f * Mathf.PI / amplitudePeriodSeconds); // มุมสูงสุดตอนนี้
            float wobble = Mathf.Min(wobbleRadians, MaxWobbleFraction * wobblePeriodSeconds / periodSeconds); // จำกัด wobble ให้ phase เดินหน้าเสมอ
            float phase = t * 2f * Mathf.PI / periodSeconds + wobble * Mathf.Sin(t * 2f * Mathf.PI / wobblePeriodSeconds); // เฟสที่เร่ง/ชะลอ
            return amplitude * Mathf.Sin(phase); // มุมแกว่งตอนนี้
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            baseLocalRotation = transform.localRotation; // จำมุมเริ่ม
            if (keepUpright != null) uprightWorldRotation = keepUpright.rotation; // จำมุมพื้น
        }

        private void Update() // ทุกเฟรม
        {
            transform.localRotation = baseLocalRotation * Quaternion.AngleAxis(AngleAt(Time.time), swingAxis.normalized); // หมุนตามมุม
            if (keepUpright != null) keepUpright.rotation = uprightWorldRotation; // คืนพื้นให้ตั้งตรง
        }
    }
}
