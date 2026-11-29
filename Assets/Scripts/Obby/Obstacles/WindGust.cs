using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// โซน (trigger) ที่ลมพัดด้านข้างเป็นจังหวะ: พัด <c>onSeconds</c>, หยุด <c>offSeconds</c> วนไป.
    /// ขณะพัดและผู้เล่นอยู่ข้างใน จะถูกผลักด้วย <see cref="PlayerController.AddExternalVelocity"/>.
    /// <see cref="StreakDrift"/> แสดงเส้นลมเฉพาะตอนพัด. ใช้เวลาจริงจึงจังหวะเหมือนกันทุกรอบ. Implements: story-004 Valley 1.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class WindGust : MonoBehaviour // ลมกระโชก
    {
        [SerializeField, Tooltip("Wind velocity applied to the player while it blows, world space, metres per second. The player's run speed is 6.")] // ความเร็วลม
        private Vector3 windVelocity = new Vector3(3.8f, 0f, 0f); // แรงลมที่ผลักผู้เล่น

        [SerializeField, Min(0.05f), Tooltip("Seconds the gust blows.")] // เวลาพัด
        private float onSeconds = 1.4f; // วินาทีที่ลมพัด

        [SerializeField, Min(0f), Tooltip("Seconds of calm between gusts.")] // เวลาสงบ
        private float offSeconds = 1.8f; // วินาทีที่ลมหยุด

        [SerializeField, Tooltip("Time offset of the rhythm, seconds.")] // เลื่อนจังหวะ
        private float phaseSeconds; // เลื่อนเวลา

        [SerializeField, Tooltip("Wind streaks shown only while the gust blows (optional).")] // เส้นลม
        private StreakDrift streaks; // เส้นลมที่แสดงตอนพัด

        private PlayerController playerInside; // ผู้เล่นที่อยู่ในโซน
        private bool lastActive; // สถานะลมเฟรมก่อน

        /// <summary>true ขณะลมกำลังพัด</summary>
        public bool IsBlowing => Mathf.Repeat(Time.time + phaseSeconds, onSeconds + offSeconds) < onSeconds; // อยู่ในช่วงพัดของรอบไหม

        private void Awake() => lastActive = !IsBlowing; // บังคับให้ Update แรกตั้งการแสดงเส้นลม

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            PlayerController player = other.GetComponentInParent<PlayerController>(); // หาผู้เล่น
            if (player != null) playerInside = player; // จำผู้เล่น
        }

        private void OnTriggerExit(Collider other) // มีอะไรออกไป
        {
            if (other.GetComponentInParent<PlayerController>() != null) playerInside = null; // ผู้เล่นออกแล้ว
        }

        private void Update() // ทุกเฟรม
        {
            bool active = IsBlowing; // ตอนนี้ลมพัดไหม
            if (active != lastActive) // สถานะเปลี่ยน
            {
                lastActive = active; // จำสถานะใหม่
                if (streaks != null) streaks.SetVisible(active); // แสดง/ซ่อนเส้นลม
                if (active) WeatherForSale.Audio.GameAudio.PlayNear("WindGust", transform.position, 22f); // เสียงลมกระโชกเมื่ออยู่ใกล้
            }
            if (active && playerInside != null) playerInside.AddExternalVelocity(windVelocity); // ผลักผู้เล่น
        }
    }
}
