using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ท่อนไม้กลิ้ง: แท่นอยู่กับที่แต่ผิวไหล ผลักคนขี่ไปมาตาม <c>driveDirection</c> (ความเร็วเป็นคลื่น sine).
    /// โมเดลทรงกระบอกหมุนตาม; ผู้เล่นต้องเดินสวนเพื่ออยู่ด้านบน. collider เป็นกล่องแบนด้านบน
    /// มีแค่ <c>rollVisual</c> ที่หมุน. Implements: story-004 Rainforest 2.
    /// </summary>
    public sealed class RollingSurface : RideableSurface // ท่อนไม้กลิ้ง
    {
        [SerializeField, Tooltip("Local direction the top of the log moves when the speed is positive. Must be perpendicular to the roll axis.")] // ทิศที่ผิวเคลื่อน
        private Vector3 driveDirection = Vector3.forward; // ทิศผิวด้านบนไหล

        [SerializeField, Min(0f), Tooltip("Peak speed of the surface, metres per second (the player's own run speed is 6).")] // ความเร็วสูงสุด
        private float peakSurfaceSpeed = 2.5f; // ความเร็วผิวสูงสุด

        [SerializeField, Min(0.1f), Tooltip("Seconds for the surface to go one way and back.")] // คาบ
        private float periodSeconds = 4f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the cycle, seconds.")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Tooltip("Visual rolled around rollAxis to match the surface speed. Optional.")] // โมเดลที่หมุน
        private Transform rollVisual; // โมเดลท่อนไม้

        [SerializeField, Tooltip("Local axis the visual rolls around. With driveDirection = +Z this should be +X (top of the log moves toward +Z for positive angles).")] // แกนหมุนโมเดล
        private Vector3 rollAxis = Vector3.right; // แกนที่โมเดลกลิ้ง

        [SerializeField, Min(0.05f), Tooltip("Radius of the rolling visual, metres (sets how fast it appears to spin).")] // รัศมีโมเดล
        private float rollRadius = 0.9f; // รัศมีท่อนไม้

        private Quaternion baseVisualRotation = Quaternion.identity; // มุมเริ่มของโมเดล

        /// <inheritdoc />
        public override Vector3 SurfaceVelocity => transform.TransformDirection(driveDirection).normalized * CurrentSpeed; // ความเร็วผิวในโลก

        private float Omega => 2f * Mathf.PI / periodSeconds; // ความถี่เชิงมุม

        private float CurrentSpeed => peakSurfaceSpeed * Mathf.Sin((Time.time + phaseSeconds) * Omega); // ความเร็วผิวตอนนี้

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            if (rollVisual != null) baseVisualRotation = rollVisual.localRotation; // จำมุมโมเดล
        }

        private void Update() // ทุกเฟรม
        {
            if (rollVisual == null) return; // ไม่มีโมเดลก็ข้าม
            float angleRadians = -peakSurfaceSpeed / (rollRadius * Omega) * Mathf.Cos((Time.time + phaseSeconds) * Omega); // อินทิกรัลความเร็ว/รัศมี จึงไม่หลุดจังหวะ
            rollVisual.localRotation = baseVisualRotation * Quaternion.AngleAxis(angleRadians * Mathf.Rad2Deg, rollAxis.normalized); // หมุนโมเดลตาม
        }
    }
}
