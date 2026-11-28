using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>ตัวช่วยเล็ก ๆ ที่สคริปต์สิ่งกีดขวางใช้ร่วมกัน</summary>
    internal static class ObstacleUtility // คลาสตัวช่วย
    {
        /// <summary>
        /// ใส่ Rigidbody แบบ kinematic ให้สิ่งกีดขวางที่ขยับ เพื่อให้ Unity ขยับ collider ได้ถูก
        /// แทนการสร้างโครงชนแบบ static ใหม่ทุกเฟรม
        /// </summary>
        internal static void EnsureKinematicBody(GameObject target) // ใส่ Rigidbody kinematic
        {
            if (!target.TryGetComponent(out Rigidbody body)) body = target.AddComponent<Rigidbody>(); // ไม่มีก็เพิ่มใหม่
            body.isKinematic = true; // ไม่ให้ฟิสิกส์ผลัก
            body.useGravity = false; // ไม่ตกตามแรงโน้มถ่วง
        }
    }
}
