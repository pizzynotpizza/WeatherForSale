using System; // ใช้ Serializable และ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour และ GameObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ขวดที่เต็มบนเคาน์เตอร์: มีโมเดลแยกตามอากาศ (ฝน ลม แดด หิมะ) แสดงเฉพาะโมเดลของแผนที่ที่เพิ่งเล่น
    /// (<see cref="ShopSession.ChosenMapId"/>) ส่วน collider ที่ใช้คลิกอยู่บนตัวแม่ จึงส่งขวดได้เหมือนกันทุกแบบ
    /// </summary>
    public sealed class CounterBottleVariants : MonoBehaviour // ตัวสลับโมเดลขวดบนเคาน์เตอร์
    {
        /// <summary>โมเดลขวดของแผนที่หนึ่ง</summary>
        [Serializable] // ให้ Unity บันทึกค่าได้
        public struct Variant // คู่ แผนที่ กับ โมเดล
        {
            [Tooltip("Map id, for example rainforest.")] public string mapId; // id ของแผนที่
            [Tooltip("The model shown for that map (a child of this object).")] public GameObject model; // โมเดลขวดของแผนที่นั้น
        }

        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่นเพื่อรู้แผนที่ที่เลือก
        [SerializeField] private Variant[] variants = Array.Empty<Variant>(); // รายการโมเดลขวดทั้งหมด
        [SerializeField, Tooltip("Shown when no entry matches the map (optional).")] private GameObject fallback; // โมเดลสำรองเมื่อไม่มีแผนที่ตรง

        private void OnEnable() => Show(session != null ? session.ChosenMapId : null); // ตอนขวดโผล่ ให้แสดงโมเดลของแผนที่ที่เล่น

        /// <summary>แสดงเฉพาะโมเดลของ <paramref name="mapId"/> (ถ้าไม่มีให้แสดงตัวสำรอง)</summary>
        public void Show(string mapId) // เลือกโมเดลที่จะแสดง
        {
            bool found = false; // เจอโมเดลที่ตรงหรือยัง
            foreach (Variant v in variants) // ไล่ดูทุกโมเดล
            {
                if (v.model == null) continue; // ข้ามช่องที่ไม่มีโมเดล
                bool match = !string.IsNullOrEmpty(mapId) && v.mapId == mapId; // แผนที่ตรงกันไหม
                v.model.SetActive(match); // เปิดเฉพาะตัวที่ตรง ปิดตัวอื่น
                found |= match; // จำว่าเจอแล้ว
            }
            if (fallback != null) fallback.SetActive(!found); // ไม่เจอเลยก็เปิดตัวสำรอง
        }
    }
}
