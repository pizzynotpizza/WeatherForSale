using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// trigger เส้นชัยของด่าน เรียก <see cref="Reached"/> เมื่อผู้เล่นเข้ามา;
    /// <see cref="ObbyLevelManager"/> ตัดสินว่ายังนับไหม (เวลายังไม่หมด). Implements: story-001 criterion 4.
    /// </summary>
    [RequireComponent(typeof(Collider))] // บังคับให้มี Collider
    public sealed class FinishTrigger : MonoBehaviour // คลาสเส้นชัย
    {
        /// <summary>เกิดขึ้นเมื่อผู้เล่นเข้าเส้นชัย</summary>
        public event Action Reached; // แจ้งว่าถึงเส้นชัย

        private void OnTriggerEnter(Collider other) // มีอะไรเข้ามาใน trigger
        {
            if (other.GetComponentInParent<PlayerController>() == null) return; // ไม่ใช่ผู้เล่นก็ข้าม
            Reached?.Invoke(); // แจ้งว่าผู้เล่นถึงเส้นชัย
        }
    }
}
