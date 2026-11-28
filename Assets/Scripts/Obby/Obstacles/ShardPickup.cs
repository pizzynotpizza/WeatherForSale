using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// Shard สีม่วงที่ซ่อนอยู่ในทางลับของด่าน. แตะแล้วนับว่าเก็บ ซ่อนตัว และเรียก <see cref="Collected"/>.
    /// GameLoopController บันทึกลง ShopSession ของรอบนั้น. Implements: story-004 (หนึ่ง Shard ต่อแผนที่).
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class ShardPickup : MonoBehaviour // ของสะสม Shard
    {
        [SerializeField, Tooltip("Which map this shard belongs to (map id, for example rainforest). Used by story 006.")] // แผนที่ของ shard
        private string mapId = ""; // id แผนที่

        [SerializeField, Tooltip("Visual that spins and bobs; hidden when collected. Optional.")] // โมเดลที่หมุน
        private Transform visual; // โมเดล shard

        [SerializeField, Min(0f), Tooltip("Spin speed, degrees per second.")] // ความเร็วหมุน
        private float spinDegreesPerSecond = 90f; // องศาต่อวินาที

        [SerializeField, Min(0f), Tooltip("Peak bobbing height, metres.")] // ความสูงลอยขึ้นลง
        private float bobHeight = 0.15f; // ระยะลอยขึ้นลง

        [SerializeField, Min(0.1f), Tooltip("Seconds for one bob cycle.")] // คาบการลอย
        private float bobPeriodSeconds = 2f; // วินาทีต่อรอบลอย

        private Vector3 visualHomeLocalPosition; // ตำแหน่งเริ่มของโมเดล

        /// <summary>เกิดครั้งเดียวเมื่อผู้เล่นแตะ shard</summary>
        public event Action<ShardPickup> Collected; // แจ้งว่าเก็บแล้ว

        /// <summary>true หลังผู้เล่นแตะในรอบนี้</summary>
        public bool IsCollected { get; private set; } // เก็บแล้วหรือยัง

        /// <summary>id แผนที่ของ shard นี้</summary>
        public string MapId => mapId; // ส่ง id แผนที่ออกไป

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            if (visual != null) visualHomeLocalPosition = visual.localPosition; // จำตำแหน่งโมเดล
        }

        private void Update() // ทุกเฟรม
        {
            if (IsCollected || visual == null) return; // เก็บแล้วหรือไม่มีโมเดลก็ข้าม
            visual.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.Self); // หมุนโมเดล
            float bob = Mathf.Sin(Time.time * (2f * Mathf.PI / bobPeriodSeconds)) * bobHeight; // ระยะลอยตอนนี้
            visual.localPosition = visualHomeLocalPosition + new Vector3(0f, bob, 0f); // ขยับขึ้นลง
        }

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามา
        {
            if (IsCollected || other.GetComponentInParent<PlayerController>() == null) return; // เก็บแล้วหรือไม่ใช่ผู้เล่นก็ข้าม
            IsCollected = true; // บันทึกว่าเก็บแล้ว
            if (visual != null) visual.gameObject.SetActive(false); // ซ่อนโมเดล
            GetComponent<Collider>().enabled = false; // ปิด trigger
            Collected?.Invoke(this); // แจ้งว่าเก็บได้
        }
    }
}
