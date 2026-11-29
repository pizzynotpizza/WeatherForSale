using System; // ใช้ Array.Empty
using UnityEngine; // ใช้ ScriptableObject

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// รายชื่อลูกค้าเรียงตามลำดับที่มาในหนึ่งวัน ตัวที่ 0 มาก่อน (story-002 ข้อ 2 และ 7)
    /// </summary>
    [CreateAssetMenu(fileName = "CustomerRoster", menuName = "Weather For Sale/Shop/Customer Roster")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class CustomerRoster : ScriptableObject // ไฟล์รายชื่อลูกค้าของวัน
    {
        [Tooltip("Customers in arrival order.")] // คำอธิบายใน Inspector
        public CustomerData[] customers = Array.Empty<CustomerData>(); // ลูกค้าเรียงตามลำดับที่มา

        /// <summary>จำนวนลูกค้าในวันนั้น</summary>
        public int Count => customers?.Length ?? 0; // นับลูกค้า ถ้าไม่มีรายการให้เป็น 0

        /// <summary>คืนลูกค้าที่ตำแหน่ง <paramref name="index"/> หรือ null ถ้าเกินช่วง</summary>
        public CustomerData Get(int index) => customers == null || index < 0 || index >= customers.Length ? null : customers[index]; // หยิบลูกค้าตามลำดับแบบปลอดภัย

        /// <summary>เลือกจำนวนลูกค้าสุ่มแบบไม่ซ้ำสำหรับหนึ่งวัน</summary>
        public CustomerData[] PickRandom(int count) // สุ่มลูกค้าไม่ซ้ำ count คน
        {
            int available = Count; // จำนวนลูกค้าทั้งหมด
            int take = Mathf.Min(Mathf.Max(0, count), available); // จำนวนที่จะสุ่ม (ไม่เกินที่มี)
            var pool = new CustomerData[available]; // สำเนารายชื่อไว้สลับ
            if (available > 0) Array.Copy(customers, pool, available); // คัดลอกรายชื่อ
            for (int i = 0; i < take; i++) // สลับแบบ Fisher-Yates
            {
                int j = UnityEngine.Random.Range(i, available); // ตำแหน่งสุ่ม
                (pool[i], pool[j]) = (pool[j], pool[i]); // สลับสองช่อง
            }
            var result = new CustomerData[take]; // ผลลัพธ์
            Array.Copy(pool, result, take); // เอาเฉพาะ take คนแรก
            return result; // ส่งผลลัพธ์
        }
    }
}
