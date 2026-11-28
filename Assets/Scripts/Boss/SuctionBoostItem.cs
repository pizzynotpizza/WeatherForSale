using System; // ใช้ Action สำหรับ event
using UnityEngine; // API หลักของ Unity
using WeatherForSale.Obby; // ใช้ PlayerController

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// คริสตัลพายุที่บอสดรอปในเฟสหลังหลังดูดสำเร็จ. ลอย หมุน เรืองแสง; Sam เดินชนเพื่อเก็บ
    /// แล้วการดูดครั้งถัดไปง่ายขึ้น (แรงขึ้น นานขึ้น เกจไม่ลด).
    /// </summary>
    [RequireComponent(typeof(SphereCollider))] // ต้องมี SphereCollider เสมอ
    public sealed class SuctionBoostItem : MonoBehaviour // ไอเทมคริสตัลบูสต์การดูด
    {
        [SerializeField, Min(0f), Tooltip("Spin speed, degrees per second.")] private float spinDegreesPerSecond = 90f; // ความเร็วหมุน (องศา/วินาที)
        [SerializeField, Min(0f), Tooltip("Height of the bob, metres.")] private float bobHeight = 0.35f; // ระยะลอยขึ้นลง
        [SerializeField, Min(0.1f), Tooltip("Radius within which Sam picks it up, metres.")] private float pickupRadius = 1.8f; // รัศมีที่เก็บได้

        private Vector3 basePosition; // ตำแหน่งตั้งต้นสำหรับลอยขึ้นลง
        private bool taken; // เก็บไปแล้วหรือยัง

        /// <summary>เรียกครั้งเดียวเมื่อผู้เล่นเก็บคริสตัล.</summary>
        public event Action Collected; // แจ้งเมื่อถูกเก็บ

        private void Awake() // ตั้งค่า collider ตอนสร้าง
        {
            var sphere = GetComponent<SphereCollider>(); // หยิบ collider ทรงกลม
            sphere.isTrigger = true; // ให้เป็น trigger ไม่ชนจริง
            sphere.radius = pickupRadius / Mathf.Max(0.01f, transform.lossyScale.x); // ปรับรัศมีตามสเกลของวัตถุ
        }

        private void Start() => basePosition = transform.position; // จำตำแหน่งเริ่มต้น

        private void Update() // ทำงานทุกเฟรม
        {
            transform.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.World); // หมุนรอบแกนตั้ง
            transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * bobHeight); // ลอยขึ้นลงแบบคลื่น sine
        }

        private void OnTriggerEnter(Collider other) // มีอะไรชนเข้ามา
        {
            if (taken || other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นหรือเก็บแล้ว ข้าม
            taken = true; // จำว่าเก็บแล้ว
            Collected?.Invoke(); // แจ้งว่าถูกเก็บ
            Destroy(gameObject); // ลบคริสตัลออกจากฉาก
        }
    }
}
