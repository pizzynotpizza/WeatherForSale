using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ขยับ transform ไปมา (คลื่น sine) รอบตำแหน่งเริ่ม: ท่อนไม้ลอย, ลิฟต์, หินลอย. ใส่
    /// <see cref="RideableSurface"/> ด้วยเพื่อพาผู้เล่นไป. ใช้เวลาจริงจึงเหมือนกันทุกรอบ. Implements: story-004.
    /// </summary>
    [DefaultExecutionOrder(-50)] // ทำงานก่อนสคริปต์ทั่วไป
    public sealed class PlatformMover : MonoBehaviour // แท่นเคลื่อนที่
    {
        [SerializeField, Tooltip("Peak offset from the start position, in the parent's space, metres.")] // ระยะไกลสุด
        private Vector3 travel = new Vector3(0f, 0.1f, 0f); // ระยะเคลื่อนที่สูงสุด

        [SerializeField, Min(0.1f), Tooltip("Seconds for one full back-and-forth cycle.")] // คาบการเคลื่อน
        private float periodSeconds = 2.5f; // วินาทีต่อรอบไป-กลับ

        [SerializeField, Tooltip("Time offset of the cycle, seconds (to desynchronise neighbours).")] // เลื่อนเฟส
        private float phaseSeconds; // เลื่อนเวลาไม่ให้พร้อมกับตัวข้าง ๆ

        private Vector3 homeLocalPosition; // ตำแหน่งเริ่มต้น

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            ObstacleUtility.EnsureKinematicBody(gameObject); // ใส่ Rigidbody kinematic
            homeLocalPosition = transform.localPosition; // จำตำแหน่งเริ่ม
        }

        private void Update() // ทุกเฟรม
        {
            float wave = Mathf.Sin((Time.time + phaseSeconds) * (2f * Mathf.PI / periodSeconds)); // ค่าคลื่น -1 ถึง 1
            transform.localPosition = homeLocalPosition + travel * wave; // ย้ายตามคลื่น
        }
    }
}
