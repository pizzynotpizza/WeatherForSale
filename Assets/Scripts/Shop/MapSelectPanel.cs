using System; // ใช้ Action และ Array.Empty
using UnityEngine; // ใช้ MonoBehaviour และ GameObject
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Button, Image, Text

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// แผนที่ที่เด้งขึ้นจากเคาน์เตอร์: ปุ่มรูปใหญ่หนึ่งปุ่มต่อแผนที่ใน <see cref="MapCatalog"/> และปุ่มปิด
    /// ไม่มีกล่องยืนยัน กดแล้วแจ้งทันที ตัวคุมร้านเป็นคนตัดสินว่าถูกหรือผิด (story-002 ข้อ 3-5)
    /// </summary>
    public sealed class MapSelectPanel : MonoBehaviour // หน้าต่างเลือกแผนที่
    {
        [SerializeField] private MapCatalog catalog; // รายการแผนที่
        [SerializeField] private ShopStrings strings; // ข้อความของร้าน
        [SerializeField, Tooltip("Panel root (full-screen dim + card); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวแม่ของหน้าต่าง
        [SerializeField] private Text titleText; // ข้อความหัวข้อ
        [SerializeField, Tooltip("One button per catalog entry, same order as the catalog.")] // คำอธิบายใน Inspector
        private Button[] mapButtons = Array.Empty<Button>(); // ปุ่มของแต่ละแผนที่
        [SerializeField, Tooltip("Picture on each button, same order as the catalog.")] // คำอธิบายใน Inspector
        private Image[] mapImages = Array.Empty<Image>(); // รูปบนแต่ละปุ่ม
        [SerializeField, Tooltip("Name label under each button, same order as the catalog.")] // คำอธิบายใน Inspector
        private Text[] mapLabels = Array.Empty<Text>(); // ชื่อใต้แต่ละปุ่ม
        [SerializeField] private Button closeButton; // ปุ่มปิด

        /// <summary>ยิงเมื่อผู้เล่นกดแผนที่ หน้าต่างยังเปิดอยู่ ตัวคุมร้านเป็นคนปิด</summary>
        public event Action<MapEntry> MapChosen; // เหตุการณ์เลือกแผนที่

        /// <summary>ยิงเมื่อผู้เล่นกดปุ่มปิด</summary>
        public event Action CloseRequested; // เหตุการณ์ขอปิดหน้าต่าง

        /// <summary>true ตอนหน้าต่างแสดงอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // หน้าต่างเปิดอยู่ไหม

        private void Awake() // ตอนเริ่ม
        {
            for (int i = 0; i < mapButtons.Length; i++) // ผูกทุกปุ่มแผนที่
            {
                if (mapButtons[i] == null) continue; // ข้ามช่องว่าง
                int index = i; // จำลำดับปุ่มไว้ครั้งเดียว ไม่สร้างใหม่ทุกคลิก
                mapButtons[i].onClick.AddListener(() => OnMapPressed(index)); // กดแล้วแจ้งแผนที่ลำดับนี้
            }
            if (closeButton != null) closeButton.onClick.AddListener(OnClosePressed); // ผูกปุ่มปิด
            Refresh(); // ใส่รูปและชื่อแผนที่
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            foreach (Button button in mapButtons) // ไล่ทุกปุ่ม
            {
                if (button != null) button.onClick.RemoveAllListeners(); // เลิกผูกปุ่มแผนที่
            }
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClosePressed); // เลิกผูกปุ่มปิด
        }

        /// <summary>แสดงหน้าต่าง</summary>
        public void Open() // เปิดหน้าต่าง
        {
            Refresh(); // อัปเดตปุ่มก่อนแสดง
            if (root != null && root.activeSelf != true) WeatherForSale.Audio.GameAudio.PlayMap(true);
            if (root != null) root.SetActive(true); // แสดงหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>ซ่อนหน้าต่าง</summary>
        public void Close() // ปิดหน้าต่าง
        {
            if (root != null && root.activeSelf != false) WeatherForSale.Audio.GameAudio.PlayMap(false);
            if (root != null) root.SetActive(false); // ซ่อนหน้าต่าง
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
        }

        /// <summary>เหมือนกดแผนที่ที่มี <paramref name="mapId"/> (ใช้กับเทสและเครื่องมือ)</summary>
        public void Choose(string mapId) // เลือกแผนที่จาก id
        {
            MapEntry entry = catalog != null ? catalog.Find(mapId) : null; // หาแผนที่
            if (entry != null) MapChosen?.Invoke(entry); // เจอแล้วแจ้งว่าเลือก
        }

        private void Refresh() // วาดปุ่มแผนที่ใหม่
        {
            if (titleText != null && strings != null) titleText.text = strings.mapPanelTitle; // ตั้งหัวข้อ
            if (catalog == null) return; // ไม่มีรายการแผนที่
            for (int i = 0; i < mapButtons.Length; i++) // ไล่ทุกปุ่ม
            {
                MapEntry entry = i < catalog.Count ? catalog.maps[i] : null; // แผนที่ของปุ่มนี้
                if (mapButtons[i] != null) mapButtons[i].gameObject.SetActive(entry != null); // ซ่อนปุ่มที่ไม่มีแผนที่
                if (entry == null) continue; // ไม่มีแผนที่ ข้าม
                if (i < mapImages.Length && mapImages[i] != null && entry.thumbnail != null) mapImages[i].sprite = entry.thumbnail; // ใส่รูปแผนที่
                if (i < mapLabels.Length && mapLabels[i] != null) mapLabels[i].text = entry.displayName; // ใส่ชื่อแผนที่
            }
        }

        private void OnMapPressed(int index) // ผู้เล่นกดปุ่มแผนที่
        {
            if (!IsOpen || catalog == null || index >= catalog.Count) return; // ปิดอยู่หรือปุ่มเกินรายการ
            MapChosen?.Invoke(catalog.maps[index]); // แจ้งแผนที่ที่เลือก
        }

        private static void ClearUiSelection() // กันไม่ให้ Space/Enter กดปุ่มที่ค้างซ้ำ (ชนกับ Space ของกล่องข้อความ)
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ยกเลิกการเลือกปุ่ม
        }

        private void OnClosePressed() => CloseRequested?.Invoke(); // แจ้งว่าผู้เล่นกดปิด
    }
}
