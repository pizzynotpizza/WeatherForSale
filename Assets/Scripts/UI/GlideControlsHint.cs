using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.InputSystem; // ใช้ Touchscreen
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Obby; // ใช้ PlayerController และ GlideMode

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// คำใบ้ปุ่มเล็กๆ ล่างจอ โชว์เฉพาะตอนร่อน: สองแถวของปุ่มกลมกับคำอธิบาย ("W  Ascend", "S  Descend")
    /// บนจอสัมผัสจะเปลี่ยนเป็นปุ่มมือถือ (ใช้เงื่อนไขเดียวกับ <see cref="TouchControls"/>)
    /// ข้อความตั้งใน Inspector ได้ แสดงผลอย่างเดียว (story-004, Valley 1)
    /// </summary>
    public sealed class GlideControlsHint : MonoBehaviour // คำใบ้ปุ่มตอนร่อน
    {
        [SerializeField] private PlayerController player; // ตัวผู้เล่น
        [SerializeField, Tooltip("Shown while gliding, hidden otherwise.")] private GameObject root; // กลุ่มคำใบ้
        [SerializeField] private Text ascendKey; // ปุ่มบินขึ้น
        [SerializeField] private Text ascendLabel; // คำอธิบายบินขึ้น
        [SerializeField] private Text descendKey; // ปุ่มบินลง
        [SerializeField] private Text descendLabel; // คำอธิบายบินลง

        [Header("Keyboard")] // หัวข้อ: คีย์บอร์ด
        [SerializeField] private string keyboardAscendKey = "W"; // ปุ่มบินขึ้นบนคีย์บอร์ด
        [SerializeField] private string keyboardAscendLabel = "Ascend"; // คำอธิบายบินขึ้นบนคีย์บอร์ด
        [SerializeField] private string keyboardDescendKey = "S"; // ปุ่มบินลงบนคีย์บอร์ด
        [SerializeField] private string keyboardDescendLabel = "Descend"; // คำอธิบายบินลงบนคีย์บอร์ด

        [Header("Touch")] // หัวข้อ: จอสัมผัส
        [SerializeField] private string touchAscendKey = "STICK"; // ปุ่มบินขึ้นบนมือถือ
        [SerializeField] private string touchAscendLabel = "Push Up to Ascend"; // คำอธิบายบินขึ้นบนมือถือ
        [SerializeField] private string touchDescendKey = "STICK"; // ปุ่มบินลงบนมือถือ
        [SerializeField] private string touchDescendLabel = "Pull Back to Descend"; // คำอธิบายบินลงบนมือถือ

        private GlideMode glide; // ระบบร่อนของผู้เล่น
        private int shownMode = -1; // โหมดที่โชว์อยู่: 0 คีย์บอร์ด, 1 สัมผัส

        private void Awake() // ตอนสร้าง
        {
            if (root != null) root.SetActive(false); // ซ่อนคำใบ้ไว้ก่อน
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (player == null || root == null) return; // ไม่มีผู้เล่นหรือคำใบ้ก็ข้าม
            if (glide == null) player.TryGetComponent(out glide); // หา GlideMode (เพิ่มตอนร่อนครั้งแรก)
            bool show = glide != null && glide.IsGliding; // กำลังร่อนอยู่ไหม
            if (root.activeSelf != show) root.SetActive(show); // โชว์เมื่อร่อน ซ่อนเมื่อไม่ร่อน
            if (!show) return; // ไม่ได้ร่อนก็จบ

            int mode = DeviceKind.IsTouchDevice ? 1 : 0; // มือถือ/iPad ใช้คำแนะนำแบบแตะ PC ใช้ปุ่มคีย์บอร์ด
            if (mode == shownMode) return; // โหมดเดิมไม่ต้องเปลี่ยน
            shownMode = mode; // จำโหมดใหม่
            bool touch = mode == 1; // เป็นโหมดสัมผัสไหม
            Set(ascendKey, touch ? touchAscendKey : keyboardAscendKey); // ใส่ปุ่มบินขึ้น
            Set(ascendLabel, touch ? touchAscendLabel : keyboardAscendLabel); // ใส่คำอธิบายบินขึ้น
            Set(descendKey, touch ? touchDescendKey : keyboardDescendKey); // ใส่ปุ่มบินลง
            Set(descendLabel, touch ? touchDescendLabel : keyboardDescendLabel); // ใส่คำอธิบายบินลง
        }

        private static void Set(Text text, string value) // ใส่ข้อความ
        {
            if (text == null) return; // ไม่มีช่องก็ข้าม
            text.text = value; // ใส่ข้อความ
            text.resizeTextForBestFit = true; // คำยาวให้ตัวเล็กลงพอดีวงกลม
        }
    }
}
