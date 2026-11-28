using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// จุดเช็คพอยต์ (trigger) ผู้เล่นแตะแล้วจะกลายเป็นจุดเกิดใหม่ (ดู <see cref="ObbyLevelManager"/>).
    /// ต้องมี trigger collider บน GameObject เดียวกัน. Implements: story-001 criterion 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class Checkpoint : MonoBehaviour // คลาสเช็คพอยต์
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // id สีหลักของ shader

        [SerializeField, Tooltip("Where the player reappears. Defaults to this transform; its Y rotation is the facing.")] // จุดที่ผู้เล่นเกิดใหม่
        private Transform respawnPoint; // ตำแหน่งเกิดใหม่ (ว่างได้)

        [SerializeField, Tooltip("Renderer tinted to show whether the checkpoint has been reached (optional).")] // ตัวที่จะย้อมสี
        private Renderer tintRenderer; // Renderer ที่เปลี่ยนสีตามสถานะ

        [SerializeField, Tooltip("Tint before the checkpoint is reached.")] // สีก่อนแตะ
        private Color inactiveColor = new Color(1f, 0.85f, 0.2f); // สีเหลืองตอนยังไม่แตะ

        [SerializeField, Tooltip("Tint once the checkpoint is reached.")] // สีหลังแตะ
        private Color activeColor = new Color(0.2f, 0.9f, 0.4f); // สีเขียวเมื่อแตะแล้ว

        private MaterialPropertyBlock propertyBlock; // ใช้เปลี่ยนสีโดยไม่สร้าง material ใหม่

        /// <summary>เกิดขึ้นทุกครั้งที่ผู้เล่นแตะเช็คพอยต์นี้</summary>
        public event Action<Checkpoint> Touched; // แจ้งว่าผู้เล่นแตะแล้ว

        /// <summary>true เมื่อผู้เล่นเคยแตะอย่างน้อยหนึ่งครั้ง</summary>
        public bool IsActivated { get; private set; } // เคยแตะแล้วหรือยัง

        /// <summary>ตำแหน่งโลกที่ผู้เล่นเกิดใหม่ (ก่อนบวกความสูง)</summary>
        public Vector3 RespawnPosition => SpawnTransform.position; // ตำแหน่งเกิดใหม่

        /// <summary>มุมหัน (องศา) ของผู้เล่นตอนเกิดใหม่</summary>
        public float RespawnYaw => SpawnTransform.eulerAngles.y; // ทิศที่หันตอนเกิด

        private Transform SpawnTransform => respawnPoint != null ? respawnPoint : transform; // ใช้ respawnPoint ถ้ามี ไม่งั้นใช้ตัวเอง

        /// <summary>ตั้งเป็นเช็คพอยต์ปัจจุบันและอัปเดตสี</summary>
        public void SetCurrent(bool isCurrent) // ตั้งสถานะเช็คพอยต์ปัจจุบัน
        {
            if (isCurrent) IsActivated = true; // ถ้าเป็นจุดปัจจุบันให้นับว่าแตะแล้ว
            ApplyTint(IsActivated); // เปลี่ยนสีตามสถานะ
        }

        private void Awake() => ApplyTint(false); // เริ่มเกมด้วยสีที่ยังไม่แตะ

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            if (other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นก็ไม่สนใจ
            Touched?.Invoke(this); // แจ้งว่าผู้เล่นแตะ
        }

        private void ApplyTint(bool active) // ย้อมสีตามสถานะ
        {
            if (tintRenderer == null) return; // ไม่มี Renderer ก็ข้าม
            propertyBlock ??= new MaterialPropertyBlock(); // สร้าง property block ครั้งแรก
            tintRenderer.GetPropertyBlock(propertyBlock); // อ่านค่าปัจจุบัน
            propertyBlock.SetColor(BaseColorId, active ? activeColor : inactiveColor); // ใส่สีที่ต้องการ
            tintRenderer.SetPropertyBlock(propertyBlock); // ส่งสีกลับไปที่ Renderer
        }
    }
}
