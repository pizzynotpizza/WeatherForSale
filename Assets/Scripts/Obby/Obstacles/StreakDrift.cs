using UnityEngine; // ใช้คลาสของ Unity

namespace WeatherForSale.Obby // กลุ่มโค้ดของด่าน Obby
{
    /// <summary>
    /// เลื่อนลูก ๆ (เส้นขาวบาง) ไปตามทิศ local แล้ววนกลับ ให้ดูเหมือนมีลมผ่าน. ซ่อน/แสดงได้ด้วย
    /// <see cref="SetVisible"/>; <see cref="WindGust"/> แสดงเฉพาะตอนลมพัด. Implements: story-004 Valley.
    /// </summary>
    public sealed class StreakDrift : MonoBehaviour // เส้นลมที่ไหล
    {
        [SerializeField, Tooltip("Local direction the streaks travel.")] // ทิศเส้นลม
        private Vector3 localDirection = Vector3.right; // ทิศที่เส้นลมไหล

        [SerializeField, Min(0f), Tooltip("Travel speed, metres per second.")] // ความเร็ว
        private float speed = 12f; // ความเร็วเส้นลม

        [SerializeField, Min(0.1f), Tooltip("Length of the loop, metres: a streak that travels this far wraps back to the start.")] // ความยาวรอบ
        private float loopLength = 12f; // ระยะก่อนวนกลับ

        private Transform[] items; // เส้นลมแต่ละเส้น
        private Vector3[] homes; // ตำแหน่งเริ่มของแต่ละเส้น
        private float[] offsets; // ระยะเหลื่อมของแต่ละเส้น
        private Renderer[] renderers; // Renderer ทั้งหมดที่ใช้ซ่อน/แสดง
        private bool visible = true; // ตอนนี้แสดงอยู่ไหม

        /// <summary>แสดงหรือซ่อนเส้นลมทั้งหมด</summary>
        public void SetVisible(bool value) // ตั้งการมองเห็น
        {
            if (visible == value) return; // ค่าเดิมก็ข้าม
            visible = value; // จำค่าใหม่
            if (renderers == null) return; // ยังไม่ได้ Awake ก็ข้าม
            foreach (Renderer r in renderers) // วนทุก Renderer
            {
                if (r != null) r.enabled = value; // เปิด/ปิดการแสดงผล
            }
        }

        private void Awake() // ตั้งค่าตอนเริ่ม
        {
            int count = transform.childCount; // จำนวนเส้นลม
            items = new Transform[count]; // เตรียมอาร์เรย์
            homes = new Vector3[count]; // เตรียมอาร์เรย์ตำแหน่ง
            offsets = new float[count]; // เตรียมอาร์เรย์ระยะเหลื่อม
            for (int i = 0; i < count; i++) // วนลูกทุกตัว
            {
                items[i] = transform.GetChild(i); // เก็บลูก
                homes[i] = items[i].localPosition; // จำตำแหน่งเริ่ม
                offsets[i] = loopLength * i / Mathf.Max(1, count); // กระจายระยะให้เท่ากัน
            }
            renderers = GetComponentsInChildren<Renderer>(true); // เก็บ Renderer ทั้งหมด
        }

        private void Update() // ทุกเฟรม
        {
            if (!visible) return; // ซ่อนอยู่ก็ไม่ต้องขยับ
            Vector3 dir = localDirection.normalized; // ทิศแบบความยาว 1
            float travelled = Time.time * speed; // ระยะที่ไหลไปแล้ว
            for (int i = 0; i < items.Length; i++) // วนทุกเส้น
            {
                float d = Mathf.Repeat(travelled + offsets[i], loopLength) - loopLength * 0.5f; // ตำแหน่งในรอบ (วนกลับ)
                items[i].localPosition = homes[i] + dir * d; // ย้ายเส้นลม
            }
        }
    }
}
