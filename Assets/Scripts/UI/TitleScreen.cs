using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Button, Slider, Text, Image
using WeatherForSale.Progress; // ใช้ ProgressService
using WeatherForSale.Shop; // ใช้ ShopSession, ShopAudioSettings, AchievementBookPanel
using WeatherForSale.Story; // ใช้ GameModeState, FrontEndStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้า Title: ปกเกมพร้อม Start ปุ่ม Settings (ซ้ายล่าง) และสมุด Achievement (ขวาล่าง)
    /// Start เปิดหน้าเลือกโหมด: Story Mode (คัตซีนเปิดเรื่องแล้วไปร้าน) หรือ Stage (หน้าเลือกด่าน) ซึ่งล็อกจนผ่าน Story ครั้งแรก
    /// Settings เปิด Options: เสียง All / Music / SFX (0-100), Back และ Quit (เว็บ: ปิดเสียงแล้วขึ้นหน้า Thanks for playing) (story-006 ข้อ 1, 2; story-007 ข้อ 1)
    /// </summary>
    public sealed class TitleScreen : MonoBehaviour // หน้าแรกของเกม
    {
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ShopSession session; // ข้อมูลรอบร้าน
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField] private ShopAudioSettings audioSettings; // ค่าเสียง
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม

        [Header("Title")] // หัวข้อ: หน้าแรก
        [SerializeField] private Button startButton; // ปุ่มเริ่ม
        [SerializeField, Tooltip("Quit under Start (in a web build it stops the game and shows a thank-you page, since a tab cannot close itself).")] // คำอธิบายใน Inspector
        private Button titleQuitButton; // ปุ่มออกใต้ Start
        [SerializeField] private Button settingsButton; // ปุ่มตั้งค่า
        [SerializeField] private Button achievementButton; // ปุ่มสมุด achievement
        [SerializeField] private AchievementBookPanel achievementBook; // แผงสมุด achievement

        [Header("Mode Select")] // หัวข้อ: เลือกโหมด
        [SerializeField] private GameObject modeRoot; // แผงเลือกโหมด
        [SerializeField] private Text modeTitle; // หัวข้อเลือกโหมด
        [SerializeField] private Button storyButton; // ปุ่มโหมด Story
        [SerializeField] private Text storyLabel; // ข้อความปุ่ม Story
        [SerializeField] private Button stageButton; // ปุ่มโหมด Stage
        [SerializeField] private Text stageLabel; // ข้อความปุ่ม Stage
        [SerializeField] private CanvasGroup stageGroup; // กลุ่มปุ่ม Stage (ใช้ทำจาง)
        [SerializeField, Tooltip("The Stage card picture; darkened (still solid) while Stage is locked.")] private Image stageCardImage; // รูปการ์ด Stage
        [SerializeField, Tooltip("Lock icon on the Stage card; shown only while Stage is locked.")] private GameObject stageLockIcon; // ไอคอนแม่กุญแจ
        [SerializeField, Tooltip("Tint on the locked Stage card: solid, not see-through.")] private Color lockedTint = new Color(0.38f, 0.38f, 0.42f, 1f); // สีการ์ดตอนล็อก
        [SerializeField] private Text stageLockedText; // ข้อความตอนล็อก
        [SerializeField] private Button modeCloseButton; // ปุ่มปิดแผงเลือกโหมด

        [Header("Loading before the opening cutscene")] // หัวข้อ: หน้าโหลดก่อนคัตซีนเปิดเรื่อง
        [SerializeField, Tooltip("Same Loading screen as the map warp (Sam running), shown between Start (Story) and the opening cutscene.")] private LoadingScreen loadingScreen; // หน้าโหลด
        [SerializeField, Tooltip("Text under Sam.")] private string storyLoadingLabel = "Loading..."; // ข้อความหน้าโหลด
        [SerializeField, Min(0f), Tooltip("Seconds the loading page stays at least.")] private float storyLoadingSeconds = 5f; // เวลาโหลดขั้นต่ำ

        [Header("Reset all data (Options)")] // หัวข้อ: ปุ่มล้างข้อมูลในหน้าตั้งค่า
        [SerializeField, Tooltip("Reset Data button next to Back in Options.")] private Button resetButton; // ปุ่มล้างข้อมูล
        [SerializeField] private Text resetLabel; // ข้อความปุ่มล้างข้อมูล
        [SerializeField, Tooltip("Confirm popup shown before the save is erased.")] private GameObject resetConfirmRoot; // Popup ยืนยัน
        [SerializeField] private Text resetConfirmTitle; // หัวข้อ Popup
        [SerializeField] private Text resetConfirmBody; // ข้อความเตือนใน Popup
        [SerializeField] private Button resetYesButton; // ปุ่มยืนยันล้าง
        [SerializeField] private Text resetYesLabel; // ข้อความปุ่มยืนยัน
        [SerializeField] private Button resetNoButton; // ปุ่มยกเลิก
        [SerializeField] private Text resetNoLabel; // ข้อความปุ่มยกเลิก

        [Header("Options")] // หัวข้อ: ตั้งค่า
        [SerializeField] private GameObject optionRoot; // แผงตั้งค่า
        [SerializeField] private Text optionTitle; // หัวข้อแผงตั้งค่า
        [SerializeField] private Slider allSlider; // สไลเดอร์เสียงรวม
        [SerializeField] private Slider musicSlider; // สไลเดอร์เสียงเพลง
        [SerializeField] private Slider sfxSlider; // สไลเดอร์เสียงเอฟเฟกต์
        [SerializeField] private Text allLabel; // ป้ายเสียงรวม
        [SerializeField] private Text musicLabel; // ป้ายเสียงเพลง
        [SerializeField] private Text sfxLabel; // ป้ายเสียงเอฟเฟกต์
        [SerializeField] private Button optionBackButton; // ปุ่มย้อนกลับ
        [SerializeField] private Text optionBackLabel; // ข้อความปุ่มย้อนกลับ
        [SerializeField] private Button quitButton; // ปุ่มออกเกม
        [SerializeField] private Text quitLabel; // ข้อความปุ่มออกเกม

        [SerializeField, Range(0f, 1f), Tooltip("Opacity of the locked Stage button.")] private float lockedAlpha = 0.5f; // ความจางปุ่ม Stage ตอนล็อก

        private bool loading; // กำลังโหลดฉากอยู่ไหม

        /// <summary>true เมื่อผ่าน Story แล้ว (ฉากจบไหนก็ได้) ซึ่งปลดล็อก Stage</summary>
        public bool StageUnlocked => progress != null && (progress.Data.normalEndingSeen || progress.Data.trueEndingSeen); // ปลดล็อกโหมด Stage แล้วไหม

        private void Start() // ตอนเริ่มฉาก
        {
            if (modeRoot != null) modeRoot.SetActive(false); // ซ่อนแผงเลือกโหมด
            if (optionRoot != null) optionRoot.SetActive(false); // ซ่อนแผงตั้งค่า
            if (achievementBook != null && progress != null) achievementBook.SetSource(progress); // ให้สมุดอ่านข้อมูลเซฟ

            Hook(startButton, OpenModeSelect); // Start เปิดเลือกโหมด
            Hook(settingsButton, OpenOptions); // Settings เปิดตั้งค่า
            Hook(achievementButton, () => { if (achievementBook != null) achievementBook.Open(); }); // เปิดสมุด achievement
            Hook(storyButton, StartStory); // เริ่มโหมด Story
            Hook(stageButton, StartStage); // เริ่มโหมด Stage
            Hook(modeCloseButton, () => modeRoot.SetActive(false)); // ปิดแผงเลือกโหมด
            Hook(optionBackButton, () => optionRoot.SetActive(false)); // ปิดแผงตั้งค่า
            Hook(resetButton, () => { if (resetConfirmRoot != null) resetConfirmRoot.SetActive(true); }); // กด Reset Data เปิด Popup ยืนยันก่อน
            Hook(resetNoButton, () => resetConfirmRoot.SetActive(false)); // ยกเลิก ปิด Popup ไม่ลบอะไร
            Hook(resetYesButton, ResetAllData); // ยืนยัน ล้างข้อมูลทั้งหมด
            if (resetConfirmRoot != null) resetConfirmRoot.SetActive(false); // ซ่อน Popup ตอนเริ่ม
            Hook(quitButton, QuitGame); // ออกเกม
            Hook(titleQuitButton, QuitGame); // ออกเกม (ปุ่มใต้ Start)
            SetupSlider(allSlider, v => { if (audioSettings != null) { audioSettings.masterVolume = v; audioSettings.ApplyMaster(); } }); // สไลเดอร์เสียงรวม
            SetupSlider(musicSlider, v => { if (audioSettings != null) audioSettings.musicVolume = v; WeatherForSale.Audio.GameAudio.SetMusicVolume(v / 100f); }); // สไลเดอร์เสียงเพลง
            SetupSlider(sfxSlider, v => { if (audioSettings != null) audioSettings.sfxVolume = v; WeatherForSale.Audio.GameAudio.SetSfxVolume(v / 100f); }); // สไลเดอร์เสียงเอฟเฟกต์
            if (audioSettings != null) audioSettings.ApplyMaster(); // ใช้ค่าเสียงรวม
            ApplyStrings(); // ใส่ข้อความ
        }

        private static void Hook(Button button, UnityEngine.Events.UnityAction action) // ผูกปุ่มกับคำสั่ง
        {
            if (button != null) button.onClick.AddListener(action); // มีปุ่มก็ผูก
        }

        private static void SetupSlider(Slider slider, UnityEngine.Events.UnityAction<float> onChange) // ตั้งค่าสไลเดอร์
        {
            if (slider == null) return; // ไม่มีสไลเดอร์ก็ข้าม
            slider.minValue = 0f; // ต่ำสุด 0
            slider.maxValue = 100f; // สูงสุด 100
            slider.wholeNumbers = true; // ใช้เลขจำนวนเต็ม
            slider.onValueChanged.AddListener(onChange); // ผูกตัวรับค่า
        }

        private void ApplyStrings() // ใส่ข้อความทั้งหมด
        {
            if (strings == null) return; // ไม่มีชุดข้อความก็ข้าม
            Set(modeTitle, strings.modeTitle); // หัวข้อเลือกโหมด
            Set(storyLabel, strings.storyModeLabel); // ปุ่ม Story
            Set(stageLabel, strings.stageModeLabel); // ปุ่ม Stage
            Set(stageLockedText, strings.stageLockedText); // ข้อความตอนล็อก
            Set(optionTitle, strings.optionTitle); // หัวข้อตั้งค่า
            Set(allLabel, strings.volumeAllLabel); // ป้ายเสียงรวม
            Set(musicLabel, strings.volumeMusicLabel); // ป้ายเสียงเพลง
            Set(sfxLabel, strings.volumeSfxLabel); // ป้ายเสียงเอฟเฟกต์
            Set(optionBackLabel, strings.backLabel); // ปุ่มย้อนกลับ
            Set(resetLabel, strings.resetLabel); // ปุ่มล้างข้อมูล
            Set(resetConfirmTitle, strings.resetConfirmTitle); // หัวข้อ Popup
            Set(resetConfirmBody, strings.resetConfirmBody); // ข้อความเตือน
            Set(resetYesLabel, strings.resetYesLabel); // ปุ่มยืนยัน
            Set(resetNoLabel, strings.resetNoLabel); // ปุ่มยกเลิก
            Set(quitLabel, strings.quitLabel); // ปุ่มออก
        }

        private static void Set(Text text, string value) // ใส่ข้อความถ้ามีช่อง
        {
            if (text != null) text.text = value; // ใส่ข้อความ
        }

        private void OpenModeSelect() // เปิดแผงเลือกโหมด
        {
            if (modeRoot == null) return; // ไม่มีแผงก็ข้าม
            bool unlocked = StageUnlocked; // Stage ปลดล็อกไหม
            if (stageCardImage != null) stageCardImage.color = unlocked ? Color.white : lockedTint; // การ์ดมืดทึบตอนล็อก
            else if (stageGroup != null) stageGroup.alpha = unlocked ? 1f : lockedAlpha; // ไม่มีรูปการ์ดก็ทำปุ่มจาง
            if (stageLockedText != null) stageLockedText.gameObject.SetActive(!unlocked); // โชว์ข้อความตอนล็อก
            if (stageLockIcon != null) stageLockIcon.SetActive(!unlocked); // โชว์แม่กุญแจตอนล็อก
            modeRoot.SetActive(true); // โชว์แผง
        }

        private void OpenOptions() // เปิดแผงตั้งค่า
        {
            if (optionRoot == null) return; // ไม่มีแผงก็ข้าม
            if (audioSettings != null) // มีค่าเสียง
            {
                if (allSlider != null) allSlider.SetValueWithoutNotify(audioSettings.masterVolume); // ตั้งสไลเดอร์เสียงรวม
                if (musicSlider != null) musicSlider.SetValueWithoutNotify(audioSettings.musicVolume); // ตั้งสไลเดอร์เสียงเพลง
                if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(audioSettings.sfxVolume); // ตั้งสไลเดอร์เสียงเอฟเฟกต์
            }
            optionRoot.SetActive(true); // โชว์แผง
        }

        private void StartStory() // เริ่มโหมด Story
        {
            if (state == null) return; // ไม่มีสถานะก็ข้าม
            state.BeginStory(); // ตั้งเป็นโหมด Story
            if (session != null) session.ResetSession(); // ล้างรอบร้าน
            LoadWithScreen(state.cutsceneScene); // หน้าโหลด 5 วินาที แล้วไปฉากคัตซีน
        }

        private void ResetAllData() // ล้างเซฟทั้งหมด แล้วกลับเป็นผู้เล่นใหม่ (Stage ล็อก บอสลับล็อก)
        {
            if (progress != null) progress.ResetAll(); // ล้างดาว Shard ฉากจบ achievement
            if (session != null) session.ResetSession(); // ล้างรอบร้านที่ค้าง
            if (resetConfirmRoot != null) resetConfirmRoot.SetActive(false); // ปิด Popup
            if (optionRoot != null) optionRoot.SetActive(false); // ปิดหน้าตั้งค่า กลับหน้าปก
        }

        private static void QuitGame() // ออกเกม: PC ปิดโปรแกรม, เว็บปิดเสียงแล้วขึ้นหน้าขอบคุณ (แท็บปิดตัวเองไม่ได้)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            AudioListener.pause = true; // หยุดเสียงทั้งหมด
            Screen.fullScreen = false; // ออกจากโหมดเต็มจอ
            WFS_QuitPage(); // แทนเกมด้วยหน้า Thanks for playing
#else
            Application.Quit(); // ปิดโปรแกรม (ใน Editor ไม่มีผล)
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] private static extern void WFS_QuitPage(); // ฟังก์ชันใน LocalStorage.jslib
#endif

        private void StartStage() // เริ่มโหมด Stage
        {
            if (state == null || !StageUnlocked) return; // ยังล็อกก็ข้าม
            state.BeginFreeplay(); // ตั้งเป็นโหมดอิสระ
            if (session != null) session.ResetSession(); // ล้างรอบร้าน
            Load(state.levelSelectScene); // ไปหน้าเลือกด่าน
        }

        private void LoadWithScreen(string scene) // โชว์หน้าโหลดแบบตอนเข้าแมพ (แซมวิ่ง + Loading) แล้วเปิดฉากเมื่อครบเวลา
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (loadingScreen == null) { Load(scene); return; } // ไม่มีหน้าโหลดก็โหลดตรงๆ
            if (!Application.CanStreamedLevelBeLoaded(scene)) { Debug.LogWarning("[TitleScreen] Scene '" + scene + "' is not in Build Settings."); return; } // ฉากไม่อยู่ใน Build
            loading = true; // จดว่ากำลังโหลด
            if (modeRoot != null) modeRoot.SetActive(false); // ปิดแผงเลือกโหมด
            loadingScreen.BeginScene(scene, storyLoadingLabel, storyLoadingSeconds); // หน้าโหลดพร้อมแซมวิ่ง
        }

        private void Load(string scene) // โหลดฉาก
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (!Application.CanStreamedLevelBeLoaded(scene)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[TitleScreen] Scene '" + scene + "' is not in Build Settings."); // เตือน
                return; // ไม่โหลด
            }
            loading = true; // จดว่ากำลังโหลด
            SceneManager.LoadScene(scene); // โหลดฉาก
        }
    }
}
