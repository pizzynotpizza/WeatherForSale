using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// แท่นที่ค่อย ๆ จมขณะผู้เล่นยืน และลอยกลับเมื่อออก. ยืนนานไปจะจมลงทรายดูด (kill slab) แล้วเกิดใหม่.
    /// ต้องมี <see cref="RideableSurface"/> บนวัตถุเดียวกัน. Implements: story-004 Desert 2.
    /// </summary>
    [RequireComponent(typeof(RideableSurface))] // ต้องมีพื้นที่ขี่ได้
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class SinkingPlatform : MonoBehaviour // แท่นจม
    {
        [SerializeField, Min(0f), Tooltip("Sinking speed while the player stands on it, metres per second.")] // ความเร็วจม
        private float sinkSpeed = 0.7f; // จมเร็วแค่ไหน

        [SerializeField, Min(0f), Tooltip("Rising speed after the player leaves, metres per second.")] // ความเร็วลอยกลับ
        private float riseSpeed = 0.9f; // ลอยกลับเร็วแค่ไหน

        [SerializeField, Min(0f), Tooltip("Deepest it can sink below its start position, metres. Make it deeper than the platform's height above the surface.")] // ความลึกสูงสุด
        private float maxDepth = 4f; // จมได้ลึกสุด

        private RideableSurface surface; // พื้นที่ผู้เล่นยืน
        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น
        private float depth; // จมไปแล้วกี่เมตร

        /// <summary>ระยะที่จมลงจากตำแหน่งเริ่ม (เมตร)</summary>
        public float Depth => depth; // ความลึกตอนนี้

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            surface = GetComponent<RideableSurface>(); // เก็บพื้นผิว
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            float dt = Time.deltaTime; // เวลาของเฟรมนี้
            if (surface.HasRider) depth = Mathf.Min(maxDepth, depth + sinkSpeed * dt); // มีคนยืนก็จมลง
            else depth = Mathf.Max(0f, depth - riseSpeed * dt); // ไม่มีคนก็ลอยกลับ
            transform.localPosition = homeLocalPosition + Vector3.down * depth; // ย้ายตามความลึก
        }
    }
}
