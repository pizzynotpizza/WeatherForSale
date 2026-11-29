using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.SceneManagement; // ใช้โหลดหน้าปกเกม
using UnityEngine.UI; // ใช้ Image, Text, Button
using WeatherForSale.Boss; // ใช้ระบบบอส

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าจอระหว่างสู้บอส: ชื่อและหลอดเลือดบอส นาฬิกา (บนกลาง) แบนเนอร์เตือน ("Tempest is tired!")
    /// แฟลชแดงเมื่อแซมโดนเหวี่ยง แฟลชขาวตอนฟ้าผ่า และแผง Game Over / Boss Sealed
    /// ฟังการต่อสู้อย่างเดียว ไม่เปลี่ยนอะไร ยกเว้นผ่านปุ่มในแผง (story-008 ข้อ 3-6)
    /// </summary>
    public sealed class BossHud : MonoBehaviour // HUD ฉากบอส
    {
        [SerializeField] private BossFightController fight; // ตัวคุมการสู้บอส
        [SerializeField] private TempestBoss boss; // บอส Tempest

        [Header("Boss bar")] // หัวข้อ: หลอดเลือดบอส
        [SerializeField, Tooltip("Boss bar fill (Image type Filled, horizontal).")] private Image bossFill; // ส่วนเติมของหลอดเลือด
        [SerializeField, Tooltip("Pale trail behind the fill that catches up after a hit (Image type Filled, horizontal).")] private Image bossTrail; // แถบจางที่ไล่ตามหลังโดนตี
        [SerializeField, Min(0f), Tooltip("Seconds after a hit before the trail starts to follow.")] private float trailDelay = 0.5f; // รอกี่วินาทีก่อนแถบจางไล่ตาม
        [SerializeField, Min(0.01f), Tooltip("How fast the trail catches up, bar widths per second.")] private float trailSpeed = 0.4f; // ความเร็วที่แถบจางไล่ตาม
        [SerializeField] private Text bossNameText; // ชื่อบอส

        [Header("Clock and banner")] // หัวข้อ: นาฬิกาและแบนเนอร์
        [SerializeField] private Text timerText; // ข้อความเวลา
        [SerializeField] private Text bannerText; // ข้อความแบนเนอร์
        [SerializeField] private Image hurtFlash; // แฟลชแดงตอนโดน
        [SerializeField] private Image whiteFlash; // แฟลชขาวตอนฟ้าผ่า

        [Header("Result panel")] // หัวข้อ: แผงผลลัพธ์
        [SerializeField] private GameObject resultPanel; // แผงผลลัพธ์
        [SerializeField] private Text resultTitle; // หัวข้อผลลัพธ์
        [SerializeField] private Button resultButton; // ปุ่มในแผงผลลัพธ์
        [SerializeField] private Text resultButtonLabel; // ข้อความปุ่ม
        [Header("Game Over (lose): full-screen picture with Try Again and Quit")] // หัวข้อ: หน้าแพ้บอส
        [SerializeField, Tooltip("Full-screen Game Over picture (Sam reaching for the bottle) with its two buttons.")] private GameObject gameOverScreen; // หน้าแพ้แบบภาพเต็มจอ
        [SerializeField, Tooltip("Try Again: restarts the boss fight.")] private Button gameOverRetryButton; // ปุ่มลองใหม่
        [SerializeField, Tooltip("Quit: plays the Bad Ending, then goes back to the title screen.")] private Button gameOverQuitButton; // ปุ่มยอมแพ้
        [Header("Bad Ending (after Quit)")] // หัวข้อ: ฉากจบแย่
        [SerializeField, Tooltip("Root of the Bad Ending: the ruined-town picture, then a black screen with the words.")] private GameObject badEndingScreen; // ฉาก Bad Ending
        [SerializeField, Tooltip("The ruined-town picture shown first.")] private GameObject badEndingPicture; // ภาพเมืองพัง
        [SerializeField, Tooltip("Black screen with the words 'Bad Ending', shown after the picture.")] private GameObject badEndingBlack; // จอดำข้อความ Bad Ending
        [SerializeField, Min(0.5f), Tooltip("Seconds the ruined-town picture stays.")] private float badEndingPictureSeconds = 4f; // เวลาโชว์ภาพเมืองพัง
        [SerializeField, Min(0.5f), Tooltip("Seconds the black 'Bad Ending' screen stays before the title.")] private float badEndingTextSeconds = 2.5f; // เวลาโชว์จอดำ
        [SerializeField, Tooltip("Scene loaded after the Bad Ending.")] private string titleScene = "Title"; // ฉากหน้าปกเกม
        [SerializeField, Tooltip("The three secret stars on the Victory panel, left to right; lit by the fight's time, shown only on a win.")] private Image[] secretStars; // ดาวลับสามดวง
        [SerializeField] private Sprite secretStarFull; // รูปดาวลับเต็ม
        [SerializeField] private Sprite secretStarEmpty; // รูปดาวลับว่าง
        [SerializeField, Tooltip("Row holding the three stars (hidden unless won).")] private RectTransform specialStar; // แถวดาว (โชว์เมื่อชนะ)
        [SerializeField, Tooltip("Saves the best secret stars when the boss is sealed.")] private WeatherForSale.Progress.ProgressService progress; // ข้อมูลเซฟ
        [SerializeField, Min(0.05f), Tooltip("Seconds the special star takes to pop in.")] private float starPopSeconds = 0.45f; // เวลาเด้งของดาว

        private float starPop = -1f; // ความคืบหน้าการเด้งดาว (-1 = ไม่เด้ง)
        private Vector2? titleHome; // ตำแหน่งเดิมของหัวข้อ
        [SerializeField, Tooltip("Title position when no stars show (Game Over / Time Up): the middle of the space above the button.")] // คำอธิบายใน Inspector
        private Vector2 titleWithoutStars = new Vector2(0f, 40f); // ตำแหน่งหัวข้อตอนไม่มีดาว

        private BossResult? shownResult; // ผลที่โชว์อยู่
        private float trailFollowAt; // เวลาที่แถบจางเริ่มไล่
        private Coroutine bannerRoutine; // coroutine ของแบนเนอร์

        private void OnEnable() // ตอนเปิดใช้: ผูกอีเวนต์
        {
            fight.PlayerHit += OnPlayerHit; // แซมโดนตี
            boss.HpChanged += OnBossHp; // เลือดบอสเปลี่ยน
            boss.StateChanged += OnBossState; // สถานะบอสเปลี่ยน
            boss.PatternStarted += OnPattern; // บอสเริ่มท่าโจมตี
            boss.PhaseChanged += OnPhaseChanged; // บอสเปลี่ยนเฟส
            fight.CrystalCollected += OnCrystalCollected; // เก็บคริสตัล
            boss.SuctionFailed += OnSuctionFailed; // ดูดบอสพลาด
            fight.Flashed += OnLightning; // ฟ้าผ่า
            fight.Finished += OnFinished; // จบการต่อสู้
            if (resultButton != null) resultButton.onClick.AddListener(OnResultButton); // ปุ่มผลลัพธ์
            if (gameOverRetryButton != null) gameOverRetryButton.onClick.AddListener(OnRetry); // ปุ่มลองใหม่
            if (gameOverQuitButton != null) gameOverQuitButton.onClick.AddListener(OnQuit); // ปุ่มยอมแพ้
        }

        private void OnDisable() // ตอนปิด: ถอดอีเวนต์
        {
            fight.PlayerHit -= OnPlayerHit; // ถอดแซมโดนตี
            boss.HpChanged -= OnBossHp; // ถอดเลือดบอส
            boss.StateChanged -= OnBossState; // ถอดสถานะบอส
            boss.PatternStarted -= OnPattern; // ถอดท่าโจมตี
            boss.PhaseChanged -= OnPhaseChanged; // ถอดเปลี่ยนเฟส
            fight.CrystalCollected -= OnCrystalCollected; // ถอดเก็บคริสตัล
            boss.SuctionFailed -= OnSuctionFailed; // ถอดดูดพลาด
            fight.Flashed -= OnLightning; // ถอดฟ้าผ่า
            fight.Finished -= OnFinished; // ถอดจบการต่อสู้
            if (resultButton != null) resultButton.onClick.RemoveListener(OnResultButton); // ถอดปุ่มผลลัพธ์
            if (gameOverRetryButton != null) gameOverRetryButton.onClick.RemoveListener(OnRetry); // ถอดปุ่มลองใหม่
            if (gameOverQuitButton != null) gameOverQuitButton.onClick.RemoveListener(OnQuit); // ถอดปุ่มยอมแพ้
        }

        private void Start() // ตอนเริ่มฉาก
        {
            if (resultPanel != null) resultPanel.SetActive(false); // ซ่อนแผงผลลัพธ์
            if (bossNameText != null) bossNameText.text = fight.Config.bossName; // ใส่ชื่อบอส
            if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
            if (hurtFlash != null) hurtFlash.color = Color.clear; // แฟลชแดงใส
            if (whiteFlash != null) whiteFlash.color = Color.clear; // แฟลชขาวใส
            OnBossHp(boss.Hp, boss.MaxHp); // วาดหลอดเลือดเริ่มต้น
            ShowBanner(fight.Config.introBanner, fight.Config.introSeconds); // โชว์แบนเนอร์เปิดฉาก
        }

        private int shownSeconds = -1; // วินาทีที่โชว์บนนาฬิกาอยู่ (-1 = ยังไม่โชว์)

        private void Update() // เรียกทุกเฟรม
        {
            if (timerText == null) return; // ไม่มีนาฬิกาก็ข้าม
            int seconds = Mathf.CeilToInt(fight.TimeRemaining); // เวลาที่เหลือปัดขึ้น
            if (seconds != shownSeconds) // วินาทีเปลี่ยน ค่อยสร้างข้อความใหม่ (ไม่สร้างทุกเฟรม)
            {
                shownSeconds = seconds; // จำวินาทีที่โชว์
                timerText.text = (seconds / 60) + ":" + (seconds % 60).ToString("00"); // โชว์ m:ss
                timerText.color = seconds <= 30 ? new Color(1f, 0.86f, 0.1f) : Color.white; // เหลือไม่เกิน 30 วิเป็นสีเหลือง
            }

            if (bossTrail != null && bossFill != null && Time.time >= trailFollowAt && bossTrail.fillAmount > bossFill.fillAmount) // ถึงเวลาแถบจางไล่ตาม
                bossTrail.fillAmount = Mathf.MoveTowards(bossTrail.fillAmount, bossFill.fillAmount, trailSpeed * Time.deltaTime); // เลื่อนแถบจางลงหาหลอดจริง

            FadeFlash(hurtFlash, 1.6f); // ค่อยๆ จางแฟลชแดง
            FadeFlash(whiteFlash, 6f); // ค่อยๆ จางแฟลชขาว
        }

        private static void FadeFlash(Image flash, float speed) // ลดความทึบของแฟลช
        {
            if (flash == null || flash.color.a <= 0f) return; // ไม่มีหรือใสแล้วก็ข้าม
            Color c = flash.color; // สีปัจจุบัน
            c.a = Mathf.Max(0f, c.a - Time.deltaTime * speed); // ลดความทึบ
            flash.color = c; // ใส่สีกลับ
        }

        private void OnBossHp(int current, int max) // เมื่อเลือดบอสเปลี่ยน
        {
            float fill = max > 0 ? (float)current / max : 0f; // สัดส่วนเลือด
            if (bossFill != null) bossFill.fillAmount = fill; // ตั้งหลอดจริง
            if (bossTrail != null && bossTrail.fillAmount < fill) bossTrail.fillAmount = fill; // เลือดเพิ่มก็ให้แถบจางขึ้นตาม
            trailFollowAt = Time.time + trailDelay; // ตั้งเวลาให้แถบจางเริ่มไล่
        }

        private void OnPlayerHit() // เมื่อแซมโดนตี
        {
            if (hurtFlash != null) hurtFlash.color = new Color(1f, 0.1f, 0.1f, 0.35f); // แฟลชแดง
        }

        private void OnLightning() // เมื่อฟ้าผ่า
        {
            if (whiteFlash != null) whiteFlash.color = new Color(1f, 1f, 1f, 0.55f); // แฟลชขาว
        }

        private void OnBossState(BossState state) // เมื่อสถานะบอสเปลี่ยน
        {
            if (state == BossState.Tired) ShowBanner(fight.Config.tiredBanner, fight.Config.tiredWarnSeconds + 1.5f); // บอสเหนื่อยโชว์คำเตือน
            else if (state == BossState.Suction) HideBanner(); // ตอนดูดซ่อนแบนเนอร์ (HUD ดูดมีหัวข้อเอง)
        }

        private void OnPattern(string patternName) => ShowBanner(patternName + "!", 1.6f); // โชว์ชื่อท่าโจมตี

        private void OnPhaseChanged(int phase) => ShowBanner(phase >= 3 ? fight.Config.phase3Banner : fight.Config.phase2Banner, 2.4f); // โชว์แบนเนอร์เฟสใหม่

        private void OnCrystalCollected() => ShowBanner(fight.Config.itemBanner, 2.4f); // โชว์แบนเนอร์เก็บคริสตัล

        private void OnSuctionFailed() => ShowBanner(fight.Config.recoveredBanner, 1.4f); // โชว์แบนเนอร์บอสฟื้น

        private void OnFinished(BossResult result) // เมื่อจบการต่อสู้
        {
            shownResult = result; // จำผลไว้
            if (result != BossResult.Won && gameOverScreen != null) // แพ้หรือหมดเวลา: หน้าภาพเต็มจอ
            {
                if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
                gameOverScreen.SetActive(true); // โชว์ภาพแซมเอื้อมหยิบขวด พร้อม Try Again / Quit
                gameOverScreen.transform.SetAsLastSibling(); // วาดทับปุ่มเมนูและ HUD
                return; // ไม่ใช้การ์ดผลลัพธ์
            }
            if (resultPanel != null) resultPanel.SetActive(true); // โชว์แผงผลลัพธ์
            BossConfig c = fight.Config; // ค่าตั้งบอส
            bool won = result == BossResult.Won; // ชนะไหม
            if (resultTitle != null) // มีหัวข้อ
            {
                resultTitle.text = won ? c.victoryTitle : result == BossResult.TimeUp ? c.timeUpTitle : c.gameOverTitle; // ข้อความตามผล
                resultTitle.color = won ? new Color(0.55f, 1f, 0.6f) : new Color(1f, 0.4f, 0.35f); // เขียวเมื่อชนะ แดงเมื่อแพ้
            }
            if (resultButtonLabel != null) resultButtonLabel.text = won ? c.victoryButton : c.restartLabel; // ข้อความปุ่มตามผล
            if (bannerText != null) bannerText.text = ""; // ล้างแบนเนอร์
            if (resultTitle != null) // มีหัวข้อ
            {
                titleHome ??= resultTitle.rectTransform.anchoredPosition; // จำตำแหน่งเดิมครั้งแรก
                resultTitle.rectTransform.anchoredPosition = won ? titleHome.Value : titleWithoutStars; // ไม่มีดาวก็ย้ายหัวข้อลง
            }
            if (specialStar != null) // มีแถวดาว
            {
                specialStar.gameObject.SetActive(won); // โชว์ดาวเมื่อชนะ
                specialStar.localScale = Vector3.zero; // เริ่มจากขนาด 0
                starPop = won ? 0f : -1f; // เริ่มเด้งเมื่อชนะ
            }
            int earned = fight.SecretStars; // ดาวลับที่ได้
            for (int i = 0; secretStars != null && i < secretStars.Length; i++) // ไล่ดาวลับ
                if (secretStars[i] != null) secretStars[i].sprite = i < earned ? secretStarFull : secretStarEmpty; // ดาวเต็มหรือว่าง
            if (won && progress != null) progress.RecordSecretStars(earned); // ชนะแล้วเซฟดาวลับ
        }

        private void LateUpdate() // เรียกท้ายเฟรม
        {
            if (starPop < 0f || specialStar == null) return; // ไม่ได้เด้งอยู่ก็ข้าม
            starPop = Mathf.Min(1f, starPop + Time.unscaledDeltaTime / starPopSeconds); // เดินความคืบหน้าการเด้ง
            float s = starPop < 0.7f ? Mathf.Lerp(0f, 1.25f, starPop / 0.7f) : Mathf.Lerp(1.25f, 1f, (starPop - 0.7f) / 0.3f); // ขยายเกินไป 1.25 แล้วหดกลับ 1
            specialStar.localScale = Vector3.one * s; // ตั้งขนาดดาว
            if (starPop >= 1f) starPop = -1f; // เด้งเสร็จแล้ว
        }

        private void OnResultButton() // กดปุ่มในแผงผลลัพธ์
        {
            if (shownResult == BossResult.Won) fight.Continue(); // ชนะไปต่อ
            else fight.Restart(); // แพ้เริ่มใหม่
        }

        private void OnRetry() => fight.Restart(); // ลองใหม่: โหลดฉากบอสใหม่

        private void OnQuit() // ยอมแพ้: เล่นฉาก Bad Ending แล้วกลับหน้าปก
        {
            if (gameOverQuitButton != null) gameOverQuitButton.interactable = false; // กันกดซ้ำ
            if (gameOverRetryButton != null) gameOverRetryButton.interactable = false; // กันกดลองใหม่ระหว่างฉาก
            StartCoroutine(BadEnding()); // เริ่มลำดับฉากจบแย่
        }

        private IEnumerator BadEnding() // ภาพเมืองพัง → จอดำ "Bad Ending" → หน้าปก
        {
            Time.timeScale = 1f; // คืนเวลาปกติเผื่อถูกหยุด
            AudioListener.pause = false; // คืนเสียง
            if (gameOverScreen != null) gameOverScreen.SetActive(false); // ปิดหน้าแพ้
            if (badEndingScreen != null) badEndingScreen.SetActive(true); // เปิดฉากจบแย่
            if (badEndingScreen != null) badEndingScreen.transform.SetAsLastSibling(); // วาดทับทุกอย่าง
            if (badEndingBlack != null) badEndingBlack.SetActive(false); // จอดำยังไม่ขึ้น
            if (badEndingPicture != null) badEndingPicture.SetActive(true); // โชว์ภาพเมืองพัง
            yield return new WaitForSecondsRealtime(badEndingPictureSeconds); // ค้างภาพไว้
            if (badEndingPicture != null) badEndingPicture.SetActive(false); // ปิดภาพ
            if (badEndingBlack != null) badEndingBlack.SetActive(true); // จอดำข้อความ Bad Ending
            yield return new WaitForSecondsRealtime(badEndingTextSeconds); // ค้างข้อความไว้
            if (Application.CanStreamedLevelBeLoaded(titleScene)) SceneManager.LoadScene(titleScene); // กลับหน้าปก
            else Debug.LogWarning("[BossHud] Scene '" + titleScene + "' is not in Build Settings."); // เตือนถ้าไม่มีฉาก
        }

        private void HideBanner() // ซ่อนแบนเนอร์
        {
            if (bannerText == null) return; // ไม่มีแบนเนอร์ก็ข้าม
            if (bannerRoutine != null) StopCoroutine(bannerRoutine); // หยุดแบนเนอร์เก่า
            bannerRoutine = null; // ลืม coroutine
            bannerText.text = ""; // ล้างข้อความ
        }

        private void ShowBanner(string text, float seconds) // โชว์แบนเนอร์
        {
            if (bannerText == null) return; // ไม่มีแบนเนอร์ก็ข้าม
            if (bannerRoutine != null) StopCoroutine(bannerRoutine); // หยุดแบนเนอร์เก่า
            bannerRoutine = StartCoroutine(BannerRoutine(text, seconds)); // เริ่มแบนเนอร์ใหม่
        }

        private IEnumerator BannerRoutine(string text, float seconds) // ลำดับโชว์แล้วจางแบนเนอร์
        {
            bannerText.text = text; // ใส่ข้อความ
            Color c = bannerText.color; // สีปัจจุบัน
            c.a = 1f; // ทึบเต็ม
            bannerText.color = c; // ใส่สี
            yield return new WaitForSeconds(Mathf.Max(0.1f, seconds - 0.4f)); // ค้างไว้ก่อนจาง
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) // จางใน 0.4 วินาที
            {
                c.a = 1f - t / 0.4f; // ลดความทึบ
                bannerText.color = c; // ใส่สี
                yield return null; // รอเฟรมถัดไป
            }
            bannerText.text = ""; // ล้างข้อความ
        }
    }
}
