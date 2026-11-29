using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.InputSystem; // ใช้ Keyboard และ Pointer ของ Input System
using UnityEngine.SceneManagement; // ใช้โหลดฉาก
using UnityEngine.UI; // ใช้ Image, Text, Button
using WeatherForSale.Progress; // ใช้ ProgressService และ EndingKind

namespace WeatherForSale.Story // กลุ่มโค้ดโหมดเนื้อเรื่อง
{
    /// <summary>
    /// เล่นคัตซีนที่ <see cref="GameModeState.PendingCutscene"/> ระบุ: ทีละภาพ แสดงชื่อและข้อความเต็มทันที
    /// คลิก แตะ Space หรือ Enter เพื่อไปสไลด์ถัดไป ปุ่ม Skip ข้ามไปท้าย ตอนจบจะเซฟฉากจบ
    /// (และธงบอสลับหลังฉากจบจริง) แล้วโหลดฉากถัดไปหรือโชว์หน้า Story Complete (story-006 ข้อ 3, 6-10)
    /// </summary>
    public sealed class CutscenePlayer : MonoBehaviour // ตัวเล่นคัตซีน
    {
        [SerializeField] private GameModeState state; // สถานะโหมดเกม
        [SerializeField] private ProgressService progress; // ข้อมูลเซฟ
        [SerializeField, Tooltip("Every cutscene; the one whose id matches the pending cutscene plays.")] // คำอธิบายใน Inspector
        private CutsceneData[] cutscenes; // คัตซีนทั้งหมด
        [SerializeField] private FrontEndStrings strings; // ข้อความในเกม

        [Header("Slide")] // หัวข้อ: ส่วนประกอบสไลด์
        [SerializeField] private Image background; // รูปพื้นหลัง
        [SerializeField] private RectTransform backgroundRect; // ตำแหน่งพื้นหลัง (ใช้ตอนสั่น)
        [SerializeField] private Image portraitLeft; // รูปตัวละครฝั่งซ้าย
        [SerializeField] private Image portraitRight; // รูปตัวละครฝั่งขวา
        [SerializeField] private GameObject textBox; // กล่องข้อความ
        [SerializeField] private Text speakerText; // ชื่อคนพูด
        [SerializeField] private Text bodyText; // ข้อความในกล่อง
        [SerializeField] private Text bigText; // ตัวหนังสือใหญ่กลางจอ
        [SerializeField] private Text continueHint; // คำใบ้แตะเพื่อไปต่อ
        [SerializeField] private Image flash; // ภาพแฟลชฟ้าแลบ
        [SerializeField] private Button skipButton; // ปุ่มข้าม
        [SerializeField] private Text skipLabel; // ข้อความปุ่มข้าม

        [Header("Story Complete")] // หัวข้อ: หน้าจบเนื้อเรื่อง
        [SerializeField] private GameObject completeRoot; // แผงหน้าจบเนื้อเรื่อง
        [SerializeField] private Text completeTitle; // หัวข้อหน้าจบ
        [SerializeField] private Text starsText; // ข้อความดาว
        [SerializeField] private Text timeText; // ข้อความเวลา
        [SerializeField, Tooltip("Secret stars from the Tempest fight, out of 3.")] private Text secretStarsText; // ข้อความดาวลับ
        [SerializeField] private Button menuButton; // ปุ่มกลับเมนู
        [SerializeField] private Text menuLabel; // ข้อความปุ่มเมนู

        [Header("Feel")] // หัวข้อ: ความรู้สึกตอนเล่น
        [SerializeField, Min(0.05f), Tooltip("Seconds the lightning flash takes to fade.")] private float flashSeconds = 0.5f; // แฟลชจางกี่วินาที
        [SerializeField, Min(0f), Tooltip("Picture shake strength on stormy slides, canvas units.")] private float shakeAmount = 10f; // แรงสั่นของภาพ

        private CutsceneData data; // คัตซีนที่กำลังเล่น
        private int index = -1; // สไลด์ปัจจุบัน
        private float flashLeft; // เวลาแฟลชที่เหลือ
        private bool finished; // จบคัตซีนแล้วหรือยัง
        private bool loading; // กำลังโหลดฉากอยู่ไหม

        private void Start() // ตอนเริ่มฉาก
        {
            data = Find(state != null ? state.PendingCutscene : CutsceneId.Opening); // หาคัตซีนที่ต้องเล่น
            if (completeRoot != null) completeRoot.SetActive(false); // ซ่อนหน้าจบไว้ก่อน
            if (flash != null) flash.color = new Color(1f, 1f, 1f, 0f); // แฟลชเริ่มแบบใส
            if (skipButton != null)
            {
                bool ending = data != null && data.recordsEnding;
                skipButton.gameObject.SetActive(!ending); // ฉากจบไม่ให้ข้าม โดยเฉพาะการ์ดข้อความบนจอดำ
                if (!ending) skipButton.onClick.AddListener(Finish); // ฉากทั่วไปยังข้ามได้
            }
            if (menuButton != null) menuButton.onClick.AddListener(GoToTitle); // ปุ่มเมนูกลับหน้าแรก
            if (strings != null) // มีชุดข้อความ
            {
                if (skipLabel != null) skipLabel.text = strings.skipLabel; // ใส่ข้อความปุ่มข้าม
                if (continueHint != null) continueHint.text = strings.continueHint; // ใส่คำใบ้ไปต่อ
                if (menuLabel != null) menuLabel.text = strings.menuLabel; // ใส่ข้อความปุ่มเมนู
                if (completeTitle != null) completeTitle.text = strings.storyCompleteTitle; // ใส่หัวข้อหน้าจบ
            }
            if (data == null || data.slides == null || data.slides.Length == 0) // ไม่มีคัตซีนให้เล่น
            {
                Debug.LogWarning("[CutscenePlayer] No cutscene for " + (state != null ? state.PendingCutscene.ToString() : "?") + "; skipping."); // เตือนว่าไม่มีคัตซีน
                Finish(); // ข้ามไปจบเลย
                return; // จบ
            }
            Show(0); // เริ่มสไลด์แรก
        }

        private CutsceneData Find(CutsceneId id) // หาคัตซีนตามรหัส
        {
            if (cutscenes == null) return null; // ไม่มีรายการก็ไม่เจอ
            foreach (CutsceneData c in cutscenes) if (c != null && c.id == id) return c; // เจออันที่รหัสตรง
            return null; // ไม่เจอ
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (finished || data == null) return; // จบแล้วหรือไม่มีข้อมูลก็ไม่ทำอะไร
            CutsceneSlide slide = data.slides[index]; // สไลด์ปัจจุบัน
            string full = slide.text ?? ""; // ข้อความเต็มของสไลด์

            if (continueHint != null) continueHint.enabled = true; // ข้อความแสดงครบแล้ว จึงไปต่อได้ทันที

            if (flash != null && flashLeft > 0f) // แฟลชยังไม่จางหมด
            {
                flashLeft -= Time.deltaTime; // ลดเวลาแฟลช
                flash.color = new Color(1f, 1f, 1f, Mathf.Clamp01(flashLeft / flashSeconds) * 0.9f); // ค่อยๆ จางลง
            }
            if (backgroundRect != null) // มีพื้นหลังให้สั่น
            {
                backgroundRect.anchoredPosition = slide.shake && slide.background == null // สั่นเฉพาะสไลด์สีล้วน ภาพ CGI นิ่ง
                    ? new Vector2(Mathf.Sin(Time.time * 41f), Mathf.Cos(Time.time * 37f)) * shakeAmount // ตำแหน่งสั่นไปมา
                    : Vector2.zero; // ไม่สั่นก็อยู่กลาง
            }

            if (AdvancePressed()) // ผู้เล่นกดไปต่อ
            {
                if (index + 1 < data.slides.Length) Show(index + 1); // ไปสไลด์ถัดไป
                else Finish(); // สไลด์สุดท้ายแล้วก็จบ
            }
        }

        private bool AdvancePressed() // เช็กว่ากดไปต่อไหม
        {
            Keyboard k = Keyboard.current; // คีย์บอร์ด
            if (k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame)) return true; // กด Space หรือ Enter
            Pointer p = Pointer.current; // เมาส์หรือนิ้ว
            if (p == null || !p.press.wasPressedThisFrame) return false; // ไม่ได้คลิกหรือแตะ
            var skipRect = skipButton != null ? skipButton.transform as RectTransform : null; // พื้นที่ปุ่มข้าม
            return skipRect == null || !skipButton.gameObject.activeInHierarchy // ไม่มีปุ่มข้าม หรือปุ่มซ่อนอยู่
                   || !RectTransformUtility.RectangleContainsScreenPoint(skipRect, p.position.ReadValue(), null); // หรือไม่ได้กดโดนปุ่มข้าม
        }

        private void Show(int i) // แสดงสไลด์ที่ i
        {
            index = i; // จำสไลด์ปัจจุบัน
            CutsceneSlide slide = data.slides[i]; // ข้อมูลสไลด์
            if (data.id == CutsceneId.NormalEnding && i == 2)
                WeatherForSale.Audio.GameAudio.SwitchCutsceneMusic("GameOverTheme"); // เมฆครึ้มแล้วสลับเป็นเพลงลึกลับก่อนการ์ดจบสีดำ
            if (background != null) // มีพื้นหลัง
            {
                background.sprite = slide.background; // ใส่รูปพื้นหลัง
                background.color = slide.background != null ? Color.white : slide.backgroundColor; // มีรูปใช้สีขาว ไม่มีใช้สีพื้น
                background.preserveAspect = false; // ยืดเต็มจอ
            }
            Sprite portrait = slide.background == null || slide.portraitOverPicture ? slide.portrait : null; // รูปตัวละครโชว์เมื่อไม่มี CGI หรือสั่งให้ทับ
            SetPortrait(portraitLeft, !slide.portraitRight ? portrait : null); // ใส่รูปฝั่งซ้าย
            SetPortrait(portraitRight, slide.portraitRight ? portrait : null); // ใส่รูปฝั่งขวา
            if (textBox != null) textBox.SetActive(!slide.bigCentredText); // โชว์กล่องข้อความถ้าไม่ใช่ตัวใหญ่
            if (bigText != null) bigText.gameObject.SetActive(slide.bigCentredText); // โชว์ตัวใหญ่ถ้าสไลด์สั่ง
            if (speakerText != null) // มีช่องชื่อคนพูด
            {
                speakerText.text = slide.speaker ?? ""; // ใส่ชื่อคนพูด
                if (!string.IsNullOrEmpty(slide.speaker) && data.id != CutsceneId.Opening) WeatherForSale.Audio.GameAudio.PlayVoice(slide.speaker); // Opening ไม่มีเสียงแทรกตอนกดบทไปต่อ
                speakerText.gameObject.SetActive(!string.IsNullOrEmpty(slide.speaker)); // ไม่มีชื่อก็ซ่อน
            }
            SetBody(slide, slide.text ?? ""); // แสดงข้อความเต็มทันที ไม่ล้างชื่อหรือเนื้อหา
            if (continueHint != null) continueHint.enabled = true; // แสดงตัวช่วยไปต่อพร้อมข้อความ
            if (slide.flash && flash != null) flashLeft = flashSeconds; // เริ่มแฟลชถ้าสไลด์สั่ง
        }

        private void SetBody(CutsceneSlide slide, string text) // ใส่ข้อความของสไลด์
        {
            if (slide.bigCentredText) { if (bigText != null) bigText.text = text; } // ใส่ในตัวหนังสือใหญ่
            else if (bodyText != null) bodyText.text = text; // ใส่ในกล่องข้อความ
        }

        private static void SetPortrait(Image image, Sprite sprite) // ตั้งรูปตัวละคร
        {
            if (image == null) return; // ไม่มีช่องรูปก็ข้าม
            image.sprite = sprite; // ใส่รูป
            image.preserveAspect = true; // รักษาสัดส่วนรูป
            image.gameObject.SetActive(sprite != null); // ไม่มีรูปก็ซ่อน
        }

        /// <summary>จบคัตซีน (สไลด์สุดท้ายหรือ Skip): เซฟฉากจบ แล้วไปต่อ</summary>
        public void Finish() // จบคัตซีน
        {
            if (finished) return; // จบไปแล้วไม่ทำซ้ำ
            finished = true; // จดว่าจบแล้ว
            if (skipButton != null) skipButton.gameObject.SetActive(false); // ซ่อนปุ่มข้าม
            if (data != null && data.recordsEnding && progress != null) // คัตซีนนี้ต้องบันทึกฉากจบ
            {
                progress.RecordEnding(data.ending); // บันทึกฉากจบ
                WeatherForSale.Audio.GameAudio.PlayEnding(); // เสียงฉากจบ
                if (data.ending == EndingKind.True) progress.SetSecretBossUnlocked(true); // ฉากจบจริงปลดล็อกบอสลับ
            }

            CutsceneNext next = data != null ? data.next : CutsceneNext.Shop; // ไปไหนต่อ
            switch (next) // แยกตามปลายทาง
            {
                case CutsceneNext.Shop: Load(state != null ? state.shopScene : "Shop"); break; // ไปร้าน
                case CutsceneNext.Boss: Load(state != null ? state.bossScene : "Boss_Tempest"); break; // ไปฉากบอส
                case CutsceneNext.Title: Load(state != null ? state.titleScene : "Title"); break; // กลับหน้าแรก
                case CutsceneNext.CompleteScreen: ShowComplete(); break; // โชว์หน้าจบเนื้อเรื่อง
            }
        }

        private void ShowComplete() // แสดงหน้า Story Complete
        {
            if (textBox != null) textBox.SetActive(false); // ซ่อนกล่องข้อความ
            if (bigText != null) bigText.gameObject.SetActive(false); // ซ่อนตัวหนังสือใหญ่
            SetPortrait(portraitLeft, null); // ซ่อนรูปซ้าย
            SetPortrait(portraitRight, null); // ซ่อนรูปขวา
            if (completeRoot == null) { GoToTitle(); return; } // ไม่มีหน้าจบก็กลับหน้าแรก
            completeRoot.SetActive(true); // โชว์หน้าจบ
            int stars = state != null ? state.DayStars : 0; // ดาวรวมของวัน
            float seconds = state != null ? state.DaySeconds : 0f; // เวลารวมของวัน
            if (starsText != null) starsText.text = stars + " / 12"; // โชว์ดาวจาก 12
            bool showSecretStars = data != null && data.id == CutsceneId.TrueEnding; // ดาวบอสมีเฉพาะฉากจบจริง
            if (secretStarsText != null)
            {
                Transform card = secretStarsText.transform.parent;
                if (card != null)
                {
                    Transform secretIcon = card.Find("Icon_Secret Stars");
                    Transform secretLabel = card.Find("Label_Secret Stars");
                    if (secretIcon != null) secretIcon.gameObject.SetActive(showSecretStars);
                    if (secretLabel != null) secretLabel.gameObject.SetActive(showSecretStars);
                    SetSummaryRowY(card, "Stars", showSecretStars ? 120f : 65f);
                    SetSummaryRowY(card, "Secret Stars", 10f);
                    SetSummaryRowY(card, "Time", showSecretStars ? -100f : -45f);
                }
                secretStarsText.gameObject.SetActive(showSecretStars); // ซ่อนเฉพาะแถวดาวบอสลับ ไม่ซ่อนการ์ดสรุป
            }
            if (secretStarsText != null) secretStarsText.text = (state != null ? state.SecretStars : 0) + " / 3"; // โชว์ดาวลับจาก 3
            if (timeText != null) timeText.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(seconds / 60f), Mathf.FloorToInt(seconds % 60f)); // โชว์เวลาแบบ นาที:วินาที
            if (menuButton != null && menuButton.transform is RectTransform menuRect)
            {
                Vector2 position = menuRect.anchoredPosition;
                position.y = showSecretStars ? -245f : -190f;
                menuRect.anchoredPosition = position;
            }
        }

        private static void SetSummaryRowY(Transform card, string name, float y)
        {
            foreach (string prefix in new[] { "Icon_", "Label_", "Value_" })
            {
                if (card.Find(prefix + name) is RectTransform rect)
                {
                    Vector2 position = rect.anchoredPosition;
                    position.y = y;
                    rect.anchoredPosition = position;
                }
            }
        }

        private void GoToTitle() => Load(state != null ? state.titleScene : "Title"); // กลับหน้าแรก

        private void Load(string scene) // โหลดฉาก
        {
            if (loading) return; // กำลังโหลดอยู่ไม่ซ้ำ
            if (!Application.CanStreamedLevelBeLoaded(scene)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[CutscenePlayer] Scene '" + scene + "' is not in Build Settings."); // เตือน
                return; // ไม่โหลด
            }
            loading = true; // จดว่ากำลังโหลด
            SceneManager.LoadScene(scene); // โหลดฉาก
        }
    }
}
