using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger ที่นับว่าตก (ลาวา, เหว) เรียก <see cref="PlayerEntered"/> เมื่อผู้เล่นแตะ;
    /// <see cref="ObbyLevelManager"/> จะให้เกิดใหม่. Implements: story-001 criterion 2.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class KillVolume : MonoBehaviour // คลาสพื้นที่ตาย
    {
        /// <summary>เกิดขึ้นเมื่อผู้เล่นเข้าพื้นที่</summary>
        public event Action<KillVolume> PlayerEntered; // ส่งพื้นที่ที่ผู้เล่นแตะให้แยกชนกับตก

        public bool IsFallSurface => name.Contains("_KillVolume") || name == "RiverKill"; // แผ่นเหว น้ำ หรือทรายด้านล่างของด่าน

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null) return; // ไม่ใช่ผู้เล่นก็ข้าม
            PlayerEntered?.Invoke(this); // แจ้งให้ผู้เล่นเกิดใหม่
        }
    }
}
