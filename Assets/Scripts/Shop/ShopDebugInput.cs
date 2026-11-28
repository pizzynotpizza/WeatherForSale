using UnityEngine; // ใช้ MonoBehaviour
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine.InputSystem; // ใช้อ่านคีย์บอร์ด
#endif

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ปุ่มลัดสำหรับทดสอบ: กด F9 เพื่อจำลองว่ากลับจากแผนที่พร้อมขวดที่เต็มแล้ว
    /// (<see cref="ShopSession.ReturnWithBottle"/> แล้ว <see cref="ShopFlowController.ResumeFromSession"/>)
    /// ทำงานเฉพาะใน Editor และ development build (story-002 ข้อ 7)
    /// </summary>
    public sealed class ShopDebugInput : MonoBehaviour // คอมโพเนนต์ช่วยทดสอบในร้าน
    {
        [SerializeField] private ShopSession session; // ข้อมูลการเล่นรอบนี้
        [SerializeField] private ShopFlowController flow; // ตัวควบคุมลำดับในร้าน

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update() // เช็คปุ่มทุกเฟรม
        {
            Keyboard keyboard = Keyboard.current; // คีย์บอร์ดที่ต่ออยู่
            if (keyboard != null && keyboard.f9Key.wasPressedThisFrame) SimulateReturnWithBottle(); // กด F9 แล้วจำลองการกลับมาพร้อมขวด
        }

        /// <summary>ตั้งว่ากลับมาพร้อมขวดแล้วสร้างร้านใหม่จากข้อมูลนั้น</summary>
        public void SimulateReturnWithBottle() // จำลองการกลับมาพร้อมขวด
        {
            if (session == null || flow == null) return; // ไม่มีข้อมูลอ้างอิงก็ไม่ทำ
            if (flow.State == ShopState.Loading) return; // กำลังโหลด scene อยู่ ยกเลิกไม่ได้ จึงข้ามไป
            session.ReturnWithBottle(); // บันทึกว่ากลับมาพร้อมขวด
            flow.ResumeFromSession(); // ให้ร้านเดินต่อจากข้อมูลนั้น
        }
#endif
    }
}
