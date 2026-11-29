using WeatherForSale.Audio; // ใช้ระบบเสียง GameAudio
using System; // ใช้ Action
using UnityEngine; // ใช้ MonoBehaviour, Time, AudioListener
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.InputSystem; // ใช้ Keyboard
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Button, Slider, Text
using WeatherForSale.Shop; // ใช้ ShopAudioSettings, ShopUiConfig, ShopStrings
using WeatherForSale.Obby; // ใช้ ObbyLevelManager

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// ปุ่มเมนูกลมมุมซ้ายบนและแผง Pause: สไลเดอร์เสียง All / Music / SFX (0-100), Back (ปิด) และ Menu (กลับ Title)
    /// All ตั้ง <see cref="AudioListener.volume"/> ส่วน Music กับ SFX เก็บใน <see cref="ShopAudioSettings"/>
    /// Menu เป็นสีจางเมื่อฉาก Title ไม่อยู่ใน Build Esc/P เปิดปิดแผง ระหว่างเปิดเกมหยุดจริง
    /// (Time.timeScale = 0 และหยุดเสียง) (story-002 ข้อ 6)
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour // เมนูหยุดเกม
    {
        [SerializeField] private ShopAudioSettings settings; // ค่าเสียง
        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI (ชื่อฉาก Title)
        [SerializeField] private ShopStrings strings; // ข้อความในเกม
        [SerializeField, Tooltip("Round button at the top-left that opens the panel.")] // คำอธิบายใน Inspector
        private Button menuButton; // ปุ่มเปิดแผง
        [SerializeField, Tooltip("Panel root (full-screen dim + card); shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // แผงหยุดเกม
        [SerializeField] private Text titleText; // หัวข้อแผง
        [SerializeField] private Slider allSlider; // สไลเดอร์เสียงรวม
        [SerializeField] private Slider musicSlider; // สไลเดอร์เสียงเพลง
        [SerializeField] private Slider sfxSlider; // สไลเดอร์เสียงเอฟเฟกต์
        [SerializeField] private Text allLabel; // ป้ายเสียงรวม
        [SerializeField] private Text musicLabel; // ป้ายเสียงเพลง
        [SerializeField] private Text sfxLabel; // ป้ายเสียงเอฟเฟกต์
        [SerializeField] private Button backButton; // ปุ่มปิดแผง
        [SerializeField] private Button retryButton; // เริ่มด่านปัจจุบันใหม่
        [SerializeField, Tooltip("Grey button sprite (tinted blue) so Retry differs from Back (green) and Menu (wood).")] private Sprite retrySprite; // รูปปุ่ม Retry สีฟ้า
        [SerializeField] private Text backLabel; // ข้อความปุ่มปิด
        [SerializeField] private Button titleMenuButton; // ปุ่มกลับหน้าแรก
        [SerializeField] private Text titleMenuLabel; // ข้อความปุ่มกลับหน้าแรก
        [SerializeField, Tooltip("Greys out the Menu button and its label while it is unavailable.")] // คำอธิบายใน Inspector
        private CanvasGroup titleMenuGroup; // กลุ่มที่ใช้ทำปุ่ม Menu ให้จาง
        [SerializeField, Range(0f, 1f)] private float unavailableAlpha = 0.45f; // ความจางตอนใช้ไม่ได้
        [SerializeField, Tooltip("While this is showing, the panel cannot open and Menu does nothing.")] // คำอธิบายใน Inspector
        private LoadingScreen loadingScreen; // หน้าโหลด

        private bool Blocked => loadingScreen != null && loadingScreen.IsShowing; // หน้าโหลดกำลังโชว์อยู่ไหม

        /// <summary>เรียกเมื่อแผงเปิดหรือปิด (true = เปิด)</summary>
        public event Action<bool> OpenChanged; // อีเวนต์เปิด/ปิดแผง

        /// <summary>true ขณะแผง Pause เปิดอยู่</summary>
        public bool IsOpen => root != null && root.activeSelf; // แผงเปิดอยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (retryButton == null && titleMenuButton != null) // Pause ยังไม่มีปุ่ม Retry: สร้างจากปุ่ม Menu
            {
                GameObject retryObject = Instantiate(titleMenuButton.gameObject, titleMenuButton.transform.parent); // คัดลอกปุ่ม Menu
                retryObject.name = "RetryButton"; // ตั้งชื่อปุ่ม
                retryButton = retryObject.GetComponent<Button>(); // จำปุ่มไว้
                RectTransform retryRect = retryObject.GetComponent<RectTransform>(); // กรอบปุ่ม
                retryRect.anchoredPosition = Vector2.zero; // ตำแหน่งจริงตั้งใน LayoutCard
                Text label = retryObject.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
                if (label != null) label.text = "Retry"; // เปลี่ยนเป็น Retry
                if (retryObject.TryGetComponent(out CanvasGroup group)) Destroy(group); // ไม่เอาความจางที่ติดมาจากปุ่ม Menu
            }
            if (menuButton != null) menuButton.onClick.AddListener(Open); // ปุ่มเมนูเปิดแผง
            if (backButton != null) backButton.onClick.AddListener(Close); // ปุ่ม Back ปิดแผง
            if (retryButton != null) retryButton.onClick.AddListener(RetryGameplay); // กด Retry = เล่นฉากนี้ใหม่
            if (titleMenuButton != null) titleMenuButton.onClick.AddListener(GoToTitle); // ปุ่ม Menu กลับหน้าแรก
            SetupSlider(allSlider, OnAllChanged); // ตั้งสไลเดอร์เสียงรวม
            SetupSlider(musicSlider, OnMusicChanged); // ตั้งสไลเดอร์เสียงเพลง
            SetupSlider(sfxSlider, OnSfxChanged); // ตั้งสไลเดอร์เสียงเอฟเฟกต์
        }

        private void Start() // ตอนเริ่มฉาก
        {
            if (retryButton != null) retryButton.gameObject.SetActive(FindFirstObjectByType<ObbyLevelManager>() != null); // โชว์ Retry เฉพาะในด่าน obby
            LayoutCard(retryButton != null && retryButton.gameObject.activeSelf); // จัดของในกรอบใหม่ไม่ให้ชนกัน
            ApplyLabels(); // ใส่ข้อความ
            SyncFromSettings(); // ตั้งสไลเดอร์ตามค่าเสียง
            if (settings != null) settings.ApplyMaster(); // ใช้ค่าเสียงรวม
            if (settings != null) // มีค่าเสียงที่เซฟไว้
            {
                GameAudio.SetMusicVolume(settings.musicVolume / 100f); // ตั้งเสียงเพลงตามค่าเดิม
                GameAudio.SetSfxVolume(settings.sfxVolume / 100f); // ตั้งเสียงเอฟเฟกต์ตามค่าเดิม
            }

            bool titleAvailable = config != null && !string.IsNullOrEmpty(config.titleSceneName) // มีชื่อฉาก Title
                                  && Application.CanStreamedLevelBeLoaded(config.titleSceneName); // และอยู่ใน Build
            if (titleMenuButton != null) titleMenuButton.interactable = titleAvailable; // กดได้เมื่อมีฉาก
            if (titleMenuGroup != null) titleMenuGroup.alpha = titleAvailable ? 1f : unavailableAlpha; // จางเมื่อใช้ไม่ได้
        }

        private void LayoutCard(bool withRetry) // จัดกรอบ Pause: หัวข้อ / สไลเดอร์ 3 แถว / ปุ่มแถวล่าง
        {
            RectTransform card = root != null ? root.transform.Find("Card") as RectTransform : null; // กรอบการ์ด
            if (card == null) return; // ไม่มีการ์ดก็ข้าม
            card.sizeDelta = new Vector2(1120f, 780f); // กรอบใหญ่ขึ้น เว้นขอบลายไม้และหัวกรอบ
            Place(titleText != null ? titleText.transform : card.Find("Title"), 0f, 205f, 700f, 90f); // หัวข้อใต้ลายหัวกรอบ
            Text[] labels = { allLabel, musicLabel, sfxLabel }; // ป้ายเสียง
            Slider[] sliders = { allSlider, musicSlider, sfxSlider }; // สไลเดอร์เสียง
            for (int i = 0; i < 3; i++) // สามแถว ห่างกัน 110
            {
                float y = 100f - i * 100f; // ความสูงของแถว
                if (labels[i] != null) Place(labels[i].transform, -310f, y, 180f, 70f); // ป้ายซ้าย
                if (sliders[i] != null) Place(sliders[i].transform, 90f, y, 500f, 52f); // สไลเดอร์ขวา (เว้นขอบขวา)
            }
            float gap = withRetry ? 275f : 160f; // ระยะห่างปุ่ม (3 ปุ่ม / 2 ปุ่ม) เว้นช่องระหว่างปุ่ม 35
            if (backButton != null) Place(backButton.transform, -gap, -225f, 250f, 92f); // Back ซ้าย
            if (withRetry) { Place(retryButton.transform, 0f, -225f, 250f, 92f); retryButton.interactable = true; PaintRetry(); } // Retry กลาง กดได้เสมอ
            if (titleMenuButton != null) Place(titleMenuButton.transform, gap, -225f, 250f, 92f); // Menu ขวา
        }

        private void PaintRetry() // ทำปุ่ม Retry เป็นสีฟ้า ตัวอักษรขาว ให้ต่างจาก Back และ Menu
        {
            if (retrySprite != null && retryButton.image != null) { retryButton.image.sprite = retrySprite; retryButton.image.color = new Color(0.45f, 0.72f, 1f); } // ปุ่มเทาย้อมสีฟ้า
            Text label = retryButton.GetComponentInChildren<Text>(); // ข้อความบนปุ่ม
            if (label != null) label.color = Color.white; // ตัวอักษรขาวอ่านชัดบนสีฟ้า
        }

        private static void Place(Transform t, float x, float y, float w, float h) // วางของในการ์ด
        {
            if (!(t is RectTransform rect)) return; // ไม่ใช่ UI ก็ข้าม
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f); // ยึดกลางการ์ด
            rect.anchoredPosition = new Vector2(x, y); // ตำแหน่ง
            rect.sizeDelta = new Vector2(w, h); // ขนาด
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (menuButton != null) menuButton.onClick.RemoveListener(Open); // ถอดปุ่มเมนู
            if (backButton != null) backButton.onClick.RemoveListener(Close); // ถอดปุ่ม Back
            if (retryButton != null) retryButton.onClick.RemoveListener(RetryGameplay); // ถอดปุ่ม Retry
            if (titleMenuButton != null) titleMenuButton.onClick.RemoveListener(GoToTitle); // ถอดปุ่ม Menu
            if (allSlider != null) allSlider.onValueChanged.RemoveListener(OnAllChanged); // ถอดสไลเดอร์เสียงรวม
            if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusicChanged); // ถอดสไลเดอร์เสียงเพลง
            if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfxChanged); // ถอดสไลเดอร์เสียงเอฟเฟกต์
        }

        private void Update() // เรียกทุกเฟรม
        {
            Keyboard keyboard = Keyboard.current; // คีย์บอร์ด
            if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame)) Toggle(); // Esc หรือ P (เบราว์เซอร์มักใช้ Esc ออกจากเต็มจอ)
        }

        /// <summary>เปิดแผง Pause</summary>
        public void Open() // เปิดแผง
        {
            if (IsOpen || Blocked) return; // เปิดอยู่แล้วหรือกำลังโหลดก็ข้าม
            SyncFromSettings(); // ตั้งสไลเดอร์ตามค่าเสียงล่าสุด
            if (root != null) root.SetActive(true); // โชว์แผง
            SetPaused(true); // หยุดเกมจริง: เวลาเกมหยุด เสียงหยุด
            GameAudio.PlayPause(); // เสียงเปิดหน้า Paused
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
            OpenChanged?.Invoke(true); // แจ้งว่าเปิดแล้ว
        }

        /// <summary>ปิดแผง Pause</summary>
        public void Close() // ปิดแผง
        {
            if (!IsOpen) return; // ปิดอยู่แล้วก็ข้าม
            if (root != null) root.SetActive(false); // ซ่อนแผง
            SetPaused(false); // เล่นต่อ: เวลาเกมกลับเป็นปกติ
            ClearUiSelection(); // ล้างปุ่มที่ถูกเลือกค้าง
            OpenChanged?.Invoke(false); // แจ้งว่าปิดแล้ว
        }

        /// <summary>หยุด (หรือเล่นต่อ) เวลาเกมและเสียง ปุ่มในแผงยังกดได้ตอนหยุด</summary>
        private static void SetPaused(bool paused) // ตั้งสถานะหยุดเกม
        {
            Time.timeScale = paused ? 0f : 1f; // 0 = ทุกอย่างที่ใช้ deltaTime หยุดนิ่ง
            AudioListener.pause = paused; // หยุดเสียงทั้งหมดตอนพัก
        }

        private void OnDisable() // ตอนปิดใช้หรือออกจากฉาก
        {
            if (IsOpen) SetPaused(false); // ออกจากฉากตอนพักอยู่ จะได้ไม่ค้างเวลาเป็น 0
        }

        private static void ClearUiSelection() // ล้างปุ่มที่ถูกเลือก
        {
            EventSystem eventSystem = EventSystem.current; // ระบบ UI ปัจจุบัน
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null); // ไม่ให้ Space/Enter กดปุ่มค้างซ้ำ (ชนกับกล่องข้อความ)
        }

        /// <summary>เปิดแผงถ้าปิดอยู่ ปิดถ้าเปิดอยู่</summary>
        public void Toggle() // สลับเปิด/ปิด
        {
            if (IsOpen) Close(); // เปิดอยู่ก็ปิด
            else Open(); // ปิดอยู่ก็เปิด
        }

        private void GoToTitle() // กลับหน้าแรก
        {
            if (Blocked) return; // กำลังโหลดก็ข้าม
            if (config == null || !Application.CanStreamedLevelBeLoaded(config.titleSceneName)) // ไม่มีฉาก Title ใน Build
            {
                Debug.LogWarning("[PauseMenu] Title scene '" + (config != null ? config.titleSceneName : "?") + "' is not in Build Settings yet (story 006)."); // เตือน
                return; // ไม่โหลด
            }
            SetPaused(false); // กลับหน้า Title ต้องคืนเวลาเกมก่อน
            SceneManager.LoadScene(config.titleSceneName); // โหลดหน้าแรก
        }

        private void RetryGameplay() // เล่นฉากนี้ใหม่
        {
            if (Blocked) return; // ถูกล็อกอยู่ก็ข้าม
            SetPaused(false); // คืนเวลาและเสียง
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // โหลดฉากเดิมใหม่
        }

        private void ApplyLabels() // ใส่ข้อความทั้งหมด
        {
            if (strings == null) return; // ไม่มีชุดข้อความก็ข้าม
            if (titleText != null) titleText.text = strings.pauseTitle; // หัวข้อแผง
            if (allLabel != null) allLabel.text = strings.volumeAllLabel; // ป้ายเสียงรวม
            if (musicLabel != null) musicLabel.text = strings.volumeMusicLabel; // ป้ายเสียงเพลง
            if (sfxLabel != null) sfxLabel.text = strings.volumeSfxLabel; // ป้ายเสียงเอฟเฟกต์
            if (backLabel != null) backLabel.text = strings.backLabel; // ข้อความปุ่ม Back
            if (titleMenuLabel != null) titleMenuLabel.text = strings.menuLabel; // ข้อความปุ่ม Menu
        }

        private void SyncFromSettings() // ตั้งสไลเดอร์ตามค่าเสียง
        {
            if (settings == null) return; // ไม่มีค่าเสียงก็ข้าม
            if (allSlider != null) allSlider.SetValueWithoutNotify(settings.masterVolume); // เสียงรวม
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(settings.musicVolume); // เสียงเพลง
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(settings.sfxVolume); // เสียงเอฟเฟกต์
        }

        private static void SetupSlider(Slider slider, UnityEngine.Events.UnityAction<float> handler) // ตั้งค่าสไลเดอร์
        {
            if (slider == null) return; // ไม่มีสไลเดอร์ก็ข้าม
            slider.minValue = 0f; // ต่ำสุด 0
            slider.maxValue = 100f; // สูงสุด 100
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.onValueChanged.AddListener(handler); // ผูกตัวรับค่า
        }

        private void OnAllChanged(float value) // เมื่อเลื่อนเสียงรวม
        {
            if (settings == null) return; // ไม่มีค่าเสียงก็ข้าม
            settings.masterVolume = value; // เก็บค่าเสียงรวม
            settings.ApplyMaster(); // ใช้ค่าเสียงรวมทันที
        }

        private void OnMusicChanged(float value) // เมื่อเลื่อนเสียงเพลง
        {
            if (settings != null) settings.musicVolume = value; // เก็บค่าเสียงเพลง
            GameAudio.SetMusicVolume(value / 100f); // ปรับเสียงเพลงทันที
        }

        private void OnSfxChanged(float value) // เมื่อเลื่อนเสียงเอฟเฟกต์
        {
            if (settings != null) settings.sfxVolume = value; // เก็บค่าเสียงเอฟเฟกต์
            GameAudio.SetSfxVolume(value / 100f); // ปรับเสียงเอฟเฟกต์ทันที
        }
    }
}
