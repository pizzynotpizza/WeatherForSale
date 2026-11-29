using System; // ใช้ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour, GameObject, Color
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text และ Button

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// สมุดความสำเร็จที่เปิดจากเคาน์เตอร์ แสดงความสำเร็จสี่อย่าง ถ้าไม่มี <see cref="IAchievementSource"/>
    /// ทุกช่องจะล็อกและเป็นสีจาง (story-002 ข้อ 6)
    /// </summary>
    public sealed class AchievementBookPanel : MonoBehaviour // หน้าต่างสมุดความสำเร็จ
    {
        private static readonly AchievementId[] Order = // ลำดับความสำเร็จในสมุด
        {
            AchievementId.Die10Times, // ตาย 10 ครั้ง
            AchievementId.Earn12Stars, // เก็บ 12 ดาว
            AchievementId.NormalEnding, // ฉากจบปกติ
            AchievementId.TrueEnding, // ฉากจบจริง
        };

        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("Panel root (full-screen dim + book); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของหน้าต่าง
        [SerializeField] private Text titleText; // ข้อความหัวข้อ
        [SerializeField, Tooltip("Row labels in order: Die 10 times, Earn 12 stars, Normal Ending, True Ending.")] // คำอธิบายใน Inspector
        private Text[] rowLabels = Array.Empty<Text>(); // ป้ายชื่อของแต่ละแถว
        [SerializeField, Tooltip("Lock icon per row, shown while locked.")] // คำอธิบายใน Inspector
        private GameObject[] rowLocks = Array.Empty<GameObject>(); // ไอคอนแม่กุญแจของแต่ละแถว
        [SerializeField] private Button closeButton; // ปุ่มปิด
        [SerializeField, Tooltip("Optional component implementing IAchievementSource (story 005).")] // คำอธิบายใน Inspector
        private MonoBehaviour sourceBehaviour; // คอมโพเนนต์ที่ให้ข้อมูลความสำเร็จ
        [SerializeField] private Color unlockedColor = new Color(0.33f, 0.2f, 0.12f); // สีตัวอักษรเมื่อปลดล็อก
        [SerializeField] private Color lockedColor = new Color(0.33f, 0.2f, 0.12f, 0.55f); // สีจางเมื่อยังล็อก

        private IAchievementSource source; // แหล่งข้อมูลความสำเร็จที่ใช้จริง

        /// <summary>true ตอนสมุดเปิดอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // สมุดเปิดอยู่ไหม

        private void Awake() // ตอนเริ่ม
        {
            if (source == null) source = sourceBehaviour as IAchievementSource; // ใช้คอมโพเนนต์ที่ใส่ไว้เป็นแหล่งข้อมูล
            if (closeButton != null) closeButton.onClick.AddListener(Close); // กดปุ่มปิดแล้วปิดสมุด
        }

        private void OnDestroy() { if (closeButton != null) closeButton.onClick.RemoveListener(Close); } // เลิกผูกปุ่มปิด

        /// <summary>ใส่ข้อมูลความสำเร็จ (story 005) ถ้า null ทุกอย่างจะล็อก</summary>
        public void SetSource(IAchievementSource achievementSource) // เปลี่ยนแหล่งข้อมูล
        {
            source = achievementSource; // เก็บแหล่งข้อมูลใหม่
            if (IsOpen) Refresh(); // ถ้าเปิดอยู่ให้วาดใหม่ทันที
        }

        /// <summary>เปิดสมุด</summary>
        public void Open() // เปิดสมุด
        {
            Refresh(); // อัปเดตข้อมูลก่อนแสดง
            if (root != null && !root.activeSelf) WeatherForSale.Audio.GameAudio.PlayBook(true); // เสียงเปิดสมุด
            if (root != null) root.SetActive(true); // แสดงหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>ปิดสมุด</summary>
        public void Close() // ปิดสมุด
        {
            if (root != null && root.activeSelf) WeatherForSale.Audio.GameAudio.PlayBook(false); // เสียงปิดสมุด
            if (root != null) root.SetActive(false); // ซ่อนหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        private static void ClearUiSelection() // กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ)
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ยกเลิกการเลือกปุ่ม
        }

        private void Refresh() // วาดรายการความสำเร็จใหม่
        {
            if (titleText != null && strings != null) titleText.text = strings.achievementsTitle; // ตั้งหัวข้อ
            for (int i = 0; i < Order.Length; i++) // ไล่ทุกความสำเร็จ
            {
                bool unlocked = source != null && source.IsUnlocked(Order[i]); // ปลดล็อกแล้วหรือยัง
                if (i < rowLabels.Length && rowLabels[i] != null) // มีป้ายของแถวนี้
                {
                    if (strings != null) rowLabels[i].text = strings.AchievementLabel(Order[i]); // ใส่ชื่อความสำเร็จ
                    rowLabels[i].color = unlocked ? unlockedColor : lockedColor; // สีตามสถานะล็อก
                }
                if (i < rowLocks.Length && rowLocks[i] != null) rowLocks[i].SetActive(!unlocked); // แสดงแม่กุญแจเมื่อยังล็อก
            }
        }
    }
}
