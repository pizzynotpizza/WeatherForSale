using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.UI; // ใช้ Text, Button
using WeatherForSale.Obby; // ใช้ ObbyLevelManager และ Checkpoint

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าจอของด่าน obby: เวลาที่เหลือ (โชว์ตลอด) ตัวนับการตก แผง "Level complete" และแผง Game Over พร้อมปุ่มเริ่มใหม่
    /// ฟังอีเวนต์ของ <see cref="ObbyLevelManager"/> อย่างเดียว ตรรกะเกมไม่อ้าง UI (story-001 ข้อ 4 และ 5)
    /// </summary>
    public sealed class ObbyHud : MonoBehaviour // HUD ด่าน obby
    {
        [SerializeField] private ObbyLevelManager level; // ตัวคุมด่าน
        [SerializeField] private ObbyLevelConfig config; // ค่าตั้งด่าน

        [Header("Always-on HUD")] // หัวข้อ: HUD ที่โชว์ตลอด
        [SerializeField] private Text timerText; // ข้อความเวลา
        [SerializeField] private Text fallsText; // ข้อความจำนวนตก
        [SerializeField] private Color timerNormalColor = Color.white; // สีเวลาปกติ

        [Header("Game Over")] // หัวข้อ: แผงแพ้
        [SerializeField] private GameObject gameOverPanel; // แผง Game Over
        [SerializeField] private Button gameOverRestartButton; // ปุ่มเริ่มใหม่ในแผงแพ้

        [Header("Level complete")] // หัวข้อ: แผงผ่านด่าน
        [SerializeField] private GameObject completePanel; // แผงผ่านด่าน
        [SerializeField] private Text completeSummaryText; // สรุปผลตอนผ่านด่าน
        [SerializeField] private Button completeRestartButton; // ปุ่มเริ่มใหม่ในแผงผ่านด่าน

        [Header("Checkpoint popup")] // หัวข้อ: ป้ายเช็กพอยต์
        [SerializeField, Tooltip("Text under the timer that pops up when a checkpoint is reached.")] // คำอธิบายใน Inspector
        private Text checkpointPopupText; // ป้ายเด้งตอนถึงเช็กพอยต์
        [SerializeField] private string checkpointPopupMessage = "Checkpoint!"; // ข้อความป้ายเช็กพอยต์
        [SerializeField, Min(0.1f), Tooltip("Seconds the popup stays (it fades out over the last third).")] // คำอธิบายใน Inspector
        private float checkpointPopupSeconds = 1.6f; // ป้ายค้างกี่วินาที

        private float popupTimeLeft; // เวลาป้ายที่เหลือ
        private int shownSeconds = -1; // วินาทีที่โชว์อยู่
        private bool shownWarning; // กำลังโชว์สีเตือนไหม
        private bool? hasSuction; // แมพนี้มีฉากดูดต่อท้ายไหม (ตรวจครั้งเดียว)

        private void Start() // ตอนเริ่มฉาก
        {
            Canvas canvas = GetComponentInParent<Canvas>(); // Canvas ของ HUD
            Transform oldRetry = canvas != null ? canvas.transform.Find("GameplayRetryButton") : null; // ปุ่ม Retry มุมขวาบนในฉากเก่า
            if (oldRetry != null) Destroy(oldRetry.gameObject); // ลบออก (Retry อยู่ในหน้า Paused แล้ว)
            level.StateChanged += OnStateChanged; // ฟังสถานะด่าน
            level.DeathCountChanged += OnDeathCountChanged; // ฟังจำนวนตก
            level.CheckpointActivatedFirstTime += OnCheckpointReached; // ฟังการเปิดใช้ checkpoint ครั้งแรก
            if (checkpointPopupText != null) checkpointPopupText.gameObject.SetActive(false); // ซ่อนป้ายไว้ก่อน

            if (gameOverRestartButton != null) gameOverRestartButton.onClick.AddListener(level.RestartLevel); // ปุ่มเริ่มใหม่ตอนแพ้
            if (completeRestartButton != null) completeRestartButton.onClick.AddListener(level.RestartLevel); // ปุ่มเริ่มใหม่ตอนผ่าน

            OnDeathCountChanged(level.DeathCount); // วาดจำนวนตกเริ่มต้น
            OnStateChanged(level.State); // วาดสถานะเริ่มต้น
            RefreshTimer(true); // วาดเวลาเริ่มต้น
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (level == null) return; // ไม่มีด่านก็ข้าม
            level.StateChanged -= OnStateChanged; // เลิกฟังสถานะ
            level.DeathCountChanged -= OnDeathCountChanged; // เลิกฟังจำนวนตก
            level.CheckpointActivatedFirstTime -= OnCheckpointReached; // เลิกฟัง checkpoint ครั้งแรก
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.RemoveListener(level.RestartLevel); // ถอดปุ่มแพ้
            if (completeRestartButton != null) completeRestartButton.onClick.RemoveListener(level.RestartLevel); // ถอดปุ่มผ่าน
        }

        private void Update() // เรียกทุกเฟรม
        {
            RefreshTimer(false); // อัปเดตเวลาถ้าเปลี่ยน
            UpdatePopup(); // อัปเดตป้ายเช็กพอยต์
        }

        private void RefreshTimer(bool force) // วาดเวลาใหม่
        {
            int seconds = Mathf.CeilToInt(level.RemainingSeconds); // ปัดขึ้น จะเป็น 0:00 เมื่อหมดจริงเท่านั้น
            bool warning = level.RemainingSeconds <= config.lowTimeWarningSeconds; // ใกล้หมดเวลาไหม

            if (seconds != shownSeconds || force) // วินาทีเปลี่ยนหรือบังคับวาด
            {
                shownSeconds = seconds; // จำวินาที
                timerText.text = FormatTime(seconds); // ใส่ข้อความเวลา
            }
            if (warning != shownWarning || force) // สถานะเตือนเปลี่ยนหรือบังคับวาด
            {
                shownWarning = warning; // จำสถานะเตือน
                timerText.color = warning ? new Color(1f, 0.86f, 0.1f) : timerNormalColor; // ใกล้หมดเวลาเป็นสีเหลือง อ่านง่ายกว่าแดง
            }
        }

        private void OnCheckpointReached(Checkpoint checkpoint) // เมื่อถึงเช็กพอยต์
        {
            if (checkpointPopupText == null) return; // ไม่มีป้ายก็ข้าม
            checkpointPopupText.text = checkpointPopupMessage; // ใส่ข้อความ
            checkpointPopupText.gameObject.SetActive(true); // โชว์ป้าย
            popupTimeLeft = checkpointPopupSeconds; // ตั้งเวลาป้าย
        }

        /// <summary>นับถอยหลังป้าย: ตอนแรกเด้งขยายนิดหน่อย แล้วจางในช่วงหนึ่งในสามสุดท้าย</summary>
        private void UpdatePopup() // อัปเดตป้ายเช็กพอยต์
        {
            if (checkpointPopupText == null || popupTimeLeft <= 0f) return; // ไม่มีป้ายหรือหมดเวลาแล้วก็ข้าม
            popupTimeLeft -= Time.deltaTime; // นับถอยหลัง
            float t = 1f - popupTimeLeft / checkpointPopupSeconds; // ความคืบหน้า 0-1
            float scale = t < 0.15f ? Mathf.Lerp(1.4f, 1f, t / 0.15f) : 1f; // ช่วงแรกหดจาก 1.4 เหลือ 1
            checkpointPopupText.rectTransform.localScale = Vector3.one * scale; // ตั้งขนาดป้าย
            Color col = checkpointPopupText.color; // สีปัจจุบัน
            col.a = Mathf.Clamp01(popupTimeLeft / (checkpointPopupSeconds / 3f)); // จางในหนึ่งในสามสุดท้าย
            checkpointPopupText.color = col; // ใส่สี
            if (popupTimeLeft <= 0f) checkpointPopupText.gameObject.SetActive(false); // หมดเวลาซ่อนป้าย
        }

        private void OnDeathCountChanged(int count) // เมื่อจำนวนตกเปลี่ยน
        {
            if (fallsText != null) fallsText.text = "Falls: " + count; // ใส่ข้อความจำนวนตก
        }

        private void OnStateChanged(ObbyLevelState state) // เมื่อสถานะด่านเปลี่ยน
        {
            if (gameOverPanel != null) gameOverPanel.SetActive(state == ObbyLevelState.GameOver); // โชว์แผงแพ้เมื่อ Game Over
            hasSuction ??= FindAnyObjectByType<WeatherForSale.Suction.SuctionStage>() != null; // ตรวจว่ามีฉากดูดต่อไหม
            if (completePanel != null) completePanel.SetActive(state == ObbyLevelState.Completed && !hasSuction.Value); // มีฉากดูดก็ไม่โชว์แผงผ่านด่าน

            if (state == ObbyLevelState.Completed && completeSummaryText != null) // ผ่านด่านแล้ว
            {
                completeSummaryText.text = "Time left: " + FormatTime(Mathf.CeilToInt(level.RemainingSeconds)) // เวลาที่เหลือ
                                           + "\nFalls: " + level.DeathCount; // จำนวนตก
            }
            RefreshTimer(true); // วาดเวลาใหม่
        }

        private static string FormatTime(int totalSeconds) => (totalSeconds / 60) + ":" + (totalSeconds % 60 < 10 ? "0" : "") + (totalSeconds % 60); // แปลงวินาทีเป็น m:ss
    }
}
