using UnityEngine; // ใช้ Application และ SystemInfo
using UnityEngine.InputSystem; // ใช้ Touchscreen

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// บอกว่าเครื่องนี้เป็นมือถือหรือแท็บเล็ต (ควรโชว์จอยสติ๊กและปุ่มกระโดด) หรือเป็น PC (ซ่อน)
    /// PC ที่มีจอสัมผัสยังนับเป็น PC; iPad รุ่นใหม่บอกเบราว์เซอร์ว่าเป็น Mac จึงดูว่า "Mac ที่มีจอสัมผัส" = iPad
    /// </summary>
    public static class DeviceKind // ตัวเช็กชนิดเครื่อง
    {
        /// <summary>true บนมือถือ แท็บเล็ต และ iPad; false บน PC และ Mac (รวม PC จอสัมผัส)</summary>
        public static bool IsTouchDevice // เป็นเครื่องจอสัมผัสแบบพกพาไหม
        {
            get // คำนวณตอนอ่าน
            {
                if (Application.isMobilePlatform) return true; // มือถือ / แท็บเล็ต Android / iPhone
                if (Touchscreen.current == null) return false; // ไม่มีจอสัมผัส = PC
                return SystemInfo.operatingSystem.Contains("Mac"); // Mac ไม่มีจอสัมผัส จึงเป็น iPad ที่แจ้งตัวเป็น Mac
            }
        }
    }
}
