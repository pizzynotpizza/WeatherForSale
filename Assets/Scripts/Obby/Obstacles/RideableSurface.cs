using System; // ใช้ Action สำหรับ event
using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// ทำเครื่องหมายว่า collider นี้เป็นพื้นที่ขี่ได้. ขณะยืนอยู่ <see cref="PlayerController"/> จะพาผู้เล่นไปตาม
    /// การเคลื่อนที่/หมุนของ transform บวก <see cref="SurfaceVelocity"/>. สิ่งกีดขวางที่ตอบสนองต่อคนขี่
    /// ฟัง <see cref="RiderLanded"/> / <see cref="RiderLeft"/> หรือเช็ค <see cref="HasRider"/>. พื้นนิ่งธรรมดาไม่ต้องใช้.
    /// Implements: story-004 shared obstacle toolkit.
    /// </summary>
    public class RideableSurface : MonoBehaviour // พื้นที่ขี่ได้
    {
        /// <summary>ความเร็วลอยเพิ่ม (โลก, m/s) ให้คนขี่ นอกจากการพาตาม transform. ท่อนไม้กลิ้ง override ค่านี้</summary>
        public virtual Vector3 SurfaceVelocity => Vector3.zero; // ปกติไม่มีแรงลอย

        /// <summary>ตัวคูณความเร่งบนพื้น (1 = ปกติ, ต่ำกว่า 1 = ลื่น). พื้นน้ำแข็ง override ค่านี้</summary>
        public virtual float Traction => 1f; // ปกติยึดเกาะเต็มที่

        /// <summary>ผู้เล่นที่ยืนอยู่ตอนนี้ หรือ null</summary>
        public PlayerController Rider { get; private set; } // คนที่ยืนอยู่

        /// <summary>true ขณะผู้เล่นยืนอยู่บนพื้นนี้</summary>
        public bool HasRider => Rider != null; // มีคนยืนอยู่ไหม

        /// <summary>เกิดในเฟรมที่ผู้เล่นเริ่มยืนบนพื้นนี้</summary>
        public event Action<PlayerController> RiderLanded; // แจ้งว่ามีคนลงมา

        /// <summary>เกิดในเฟรมที่ผู้เล่นออกจากพื้นนี้ (กระโดด, ตก, เกิดใหม่)</summary>
        public event Action<PlayerController> RiderLeft; // แจ้งว่าคนออกไป

        /// <summary>เรียกโดย <see cref="PlayerController"/> เท่านั้น. ส่ง null เมื่อผู้เล่นออก</summary>
        internal void SetRider(PlayerController player) // ตั้งคนที่ยืนอยู่
        {
            if (player == Rider) return; // คนเดิมก็ไม่ต้องทำอะไร
            PlayerController previous = Rider; // จำคนเก่าไว้
            Rider = player; // ตั้งคนใหม่
            if (player != null) RiderLanded?.Invoke(player); // มีคนลงมา
            else RiderLeft?.Invoke(previous); // คนเก่าออกไป
        }
    }
}
