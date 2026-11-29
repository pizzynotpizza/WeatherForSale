using System; // ใช้ NonSerialized
using UnityEngine; // ใช้ ScriptableObject และ Mathf
#if UNITY_EDITOR
using UnityEditor; // ใช้ฟังการเข้า Play Mode ใน Editor
#endif

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ตัวกลางที่อยู่รอดข้ามการเปลี่ยน scene: ลูกค้าคนไหน เลือกแผนที่ไหน กลับมาพร้อมขวดหรือยัง
    /// อ้างผ่าน field ใน Inspector (ไม่ใช่ singleton) ค่าระหว่างเล่นไม่ถูกบันทึกลงไฟล์ และรีเซ็ตเมื่อเริ่มเล่น (story-002)
    /// </summary>
    [CreateAssetMenu(fileName = "ShopSession", menuName = "Weather For Sale/Shop/Shop Session")] // ให้สร้าง asset นี้จากเมนูได้
    public sealed class ShopSession : ScriptableObject // ข้อมูลรอบการเล่นที่ส่งต่อระหว่าง scene
    {
        [NonSerialized] private int customerIndex; // ลำดับลูกค้าที่กำลังบริการ
        [NonSerialized] private string chosenMapId; // แผนที่ที่เลือกไว้
        [NonSerialized] private bool returnedWithBottle; // กลับมาพร้อมขวดแล้วหรือยัง

        [NonSerialized] private int runLevelIndex; // ด่านที่กำลังเล่นในรอบนี้ (รีเซ็ตทุกครั้งที่ออกจากร้าน)
        [NonSerialized] private float runSeconds; // เวลาที่ใช้ไปในรอบนี้
        [NonSerialized] private int runDeaths; // จำนวนครั้งที่ตายในรอบนี้
        [NonSerialized] private bool runShardCollected; // เก็บเศษคริสตัลสีม่วงแล้วหรือยัง
        [NonSerialized] private CustomerData[] dailyCustomers; // ลูกค้าสุ่มของวันนี้ เก็บข้ามฉาก

        /// <summary>ด่าน obby ที่กำลังเล่น (1 หรือ 2) เป็น 0 เมื่ออยู่นอกด่าน</summary>
        public int RunLevelIndex => runLevelIndex; // อ่านด่านปัจจุบัน

        /// <summary>วินาทีที่ใช้ไปในรอบนี้ (ด่านที่ผ่านแล้วรวมมินิเกมดูด)</summary>
        public float RunSeconds => runSeconds; // อ่านเวลารวม

        /// <summary>จำนวนครั้งที่ตกหรือตายในรอบนี้ทุกด่าน</summary>
        public int RunDeaths => runDeaths; // อ่านจำนวนการตาย

        /// <summary>true เมื่อเก็บเศษคริสตัลของรอบนี้แล้ว (story 004)</summary>
        public bool RunShardCollected => runShardCollected; // อ่านว่าเก็บเศษแล้วไหม

        /// <summary>true เมื่อเลือกแผนที่แล้วแต่ยังไม่ได้ส่งขวด</summary>
        public bool HasActiveRun => !string.IsNullOrEmpty(chosenMapId); // มีรอบที่กำลังเล่นอยู่ไหม

        /// <summary>ลำดับใน CustomerRoster ของลูกค้าที่กำลังบริการ</summary>
        public int CustomerIndex => customerIndex; // อ่านลำดับลูกค้า
        public CustomerData GetDailyCustomer(int index, CustomerRoster fallback) => dailyCustomers != null ? (index >= 0 && index < dailyCustomers.Length ? dailyCustomers[index] : null) : fallback != null ? fallback.Get(index) : null; // ลูกค้าคนที่ index ของวันนี้

        /// <summary>id ของแผนที่ที่เลือกให้ลูกค้าคนนี้ หรือ null ถ้ายังไม่เลือก</summary>
        public string ChosenMapId => chosenMapId; // อ่านแผนที่ที่เลือก

        /// <summary>true หลังกลับจากแผนที่พร้อมขวดที่เต็ม</summary>
        public bool ReturnedWithBottle => returnedWithBottle; // อ่านว่ากลับมาพร้อมขวดไหม

        private void OnEnable() // ตอน asset ถูกโหลด
        {
            hideFlags |= HideFlags.DontUnloadUnusedAsset; // กันไม่ให้ถูก unload ตอนเข้า scene ที่ไม่อ้างถึง เช่นด่าน obby
            ResetSession(); // เริ่มต้นค่าใหม่
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // กันผูกซ้ำ
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged; // ฟังการเข้า Play Mode
#endif
        }

        private void OnDisable() // ตอน asset ถูกปิด
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged; // เลิกฟังการเข้า Play Mode
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange change) // รองรับการเข้า Play Mode แบบไม่ reload domain
        {
            if (change == PlayModeStateChange.ExitingEditMode) ResetSession(); // กำลังจะเริ่มเล่น รีเซ็ตค่า
        }
#endif

        /// <summary>กลับไปเริ่มวัน: ลูกค้าคนแรก ไม่มีแผนที่ ไม่มีขวด</summary>
        public void ResetSession() // รีเซ็ตทั้งวัน
        {
            customerIndex = 0; // ลูกค้าคนแรก
            dailyCustomers = null; // สุ่มชุดใหม่เมื่อร้านเริ่มวันใหม่
            chosenMapId = null; // ยังไม่เลือกแผนที่
            returnedWithBottle = false; // ยังไม่มีขวด
            ResetRun(); // ล้างข้อมูลรอบ
        }

        public void PrepareCustomerDay(CustomerRoster roster, int count) // สุ่มลูกค้าของวันนี้ (ครั้งเดียวต่อรอบ)
        {
            if (dailyCustomers == null && roster != null) dailyCustomers = roster.PickRandom(count); // ยังไม่ได้สุ่มก็สุ่มจากรายชื่อ
        }

        /// <summary>บันทึกแผนที่ที่ถูกต้องก่อนโหลด scene แผนที่ และเริ่มรอบใหม่</summary>
        public void RecordDeparture(int customer, string mapId) // บันทึกการออกเดินทาง
        {
            customerIndex = Mathf.Max(0, customer); // ลำดับลูกค้า ไม่ติดลบ
            chosenMapId = mapId; // แผนที่ที่ไป
            returnedWithBottle = false; // ยังไม่มีขวด
            ResetRun(); // เริ่มรอบใหม่
        }

        /// <summary>บอกว่ากำลังเล่นด่าน obby ที่เท่าไร (เริ่มที่ 1) 0 = ไม่ได้อยู่ในด่าน</summary>
        public void SetRunLevel(int levelIndex) => runLevelIndex = Mathf.Max(0, levelIndex); // ตั้งด่านปัจจุบัน ไม่ติดลบ

        /// <summary>เพิ่มวินาทีที่ใช้เข้ายอดรวม (ค่าติดลบไม่นับ)</summary>
        public void AddRunSeconds(float seconds) { if (seconds > 0f) runSeconds += seconds; } // บวกเวลาเฉพาะค่าบวก

        /// <summary>เพิ่มจำนวนการตายเข้ายอดรวม (ค่าติดลบไม่นับ)</summary>
        public void AddRunDeaths(int deaths) { if (deaths > 0) runDeaths += deaths; } // บวกการตายเฉพาะค่าบวก

        /// <summary>บันทึกว่าเก็บเศษคริสตัลของรอบนี้แล้ว (GameLoopController เรียก)</summary>
        public void MarkShardCollected() => runShardCollected = true; // จำว่าเก็บเศษแล้ว

        private void ResetRun() // ล้างข้อมูลของรอบ
        {
            runLevelIndex = 0; // ยังไม่อยู่ในด่าน
            runSeconds = 0f; // เวลาเป็นศูนย์
            runDeaths = 0; // ยังไม่ตาย
            runShardCollected = false; // ยังไม่เก็บเศษ
        }

        /// <summary>เรียกเมื่อผู้เล่นจบแผนที่พร้อมขวดที่เต็ม ก่อนโหลด scene ร้าน แล้วร้านจะวางขวดบนเคาน์เตอร์</summary>
        public void ReturnWithBottle() => returnedWithBottle = true; // จำว่ากลับมาพร้อมขวด

        /// <summary>ส่งขวดแล้ว: ไปลูกค้าคนถัดไป</summary>
        public void CompleteDelivery() // จบการส่งขวด
        {
            returnedWithBottle = false; // ไม่มีขวดค้างแล้ว
            chosenMapId = null; // ล้างแผนที่ที่เลือก
            customerIndex++; // ไปลูกค้าคนต่อไป
        }
    }
}
