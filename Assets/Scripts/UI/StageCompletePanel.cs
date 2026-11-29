using System; // ใช้ Action และ Array
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text, Image, Button
using WeatherForSale.Suction; // ใช้ SuctionStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>ตัวเลขที่โชว์ในหน้า Complete</summary>
    public readonly struct StageResult // ผลของด่าน
    {
        /// <summary>ดาวที่ได้ 0-3</summary>
        public readonly int Stars; // จำนวนดาว
        /// <summary>เวลารวมเป็นวินาที</summary>
        public readonly float TotalSeconds; // เวลารวม
        /// <summary>true เมื่อเก็บ Shard ของรอบนี้ได้</summary>
        public readonly bool ShardCollected; // เก็บ Shard ได้ไหม

        /// <summary>สร้างผล ดาวถูกจำกัดไว้ 0-3</summary>
        public StageResult(int stars, float totalSeconds, bool shardCollected) // สร้างผลด่าน
        {
            Stars = Mathf.Clamp(stars, 0, 3); // จำกัดดาว 0-3
            TotalSeconds = Mathf.Max(0f, totalSeconds); // เวลาไม่ติดลบ
            ShardCollected = shardCollected; // เก็บสถานะ Shard
        }
    }

    /// <summary>
    /// หน้า Complete หลัง Weather Collected: ดาว 0-3 เวลารวม (mm:ss) Shard 0/1 และปุ่ม Next
    /// แสดงผลอย่างเดียว เรียก <see cref="NextRequested"/> แล้วลูปกลับไปร้าน (story-003 ข้อ 7)
    /// </summary>
    public sealed class StageCompletePanel : MonoBehaviour // แผงผ่านด่าน
    {
        [SerializeField, Tooltip("Screen root; shown and hidden.")] private GameObject root; // ตัวหน้าจอ
        [SerializeField] private Text titleText; // หัวข้อ
        [SerializeField, Tooltip("Three star images, left to right.")] private Image[] starImages = Array.Empty<Image>(); // รูปดาวสามดวง
        [SerializeField] private Color starEarnedColor = Color.white; // สีดาวที่ได้
        [SerializeField] private Color starMissingColor = new Color(0.25f, 0.2f, 0.18f, 0.35f); // สีดาวที่ไม่ได้
        [SerializeField] private Text timeLabelText; // ป้ายเวลา
        [SerializeField] private Text timeValueText; // ค่าเวลา
        [SerializeField] private Text keyItemLabelText; // ป้าย Shard
        [SerializeField] private Text keyItemValueText; // ค่า Shard
        [SerializeField, Tooltip("Shard icon; dimmed when the Shard was not collected.")] private Image keyItemIcon; // ไอคอน Shard
        [SerializeField] private Button nextButton; // ปุ่ม Next
        [SerializeField] private Text nextLabel; // ข้อความปุ่ม Next

        private Coroutine unlockRoutine; // coroutine ปลดล็อกปุ่ม

        /// <summary>เรียกเมื่อผู้เล่นกด Next</summary>
        public event Action NextRequested; // อีเวนต์กด Next

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้านี้โชว์อยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (nextButton != null) nextButton.onClick.AddListener(OnNext); // ผูกปุ่ม Next
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (nextButton != null) nextButton.onClick.RemoveListener(OnNext); // ถอดปุ่ม Next
        }

        /// <summary>โชว์ <paramref name="result"/> ปุ่ม Next รับการกดหลัง <paramref name="inputDelaySeconds"/> วินาที (เวลาจริง)</summary>
        public void Show(SuctionStrings strings, StageResult result, float inputDelaySeconds) // โชว์หน้าผล
        {
            if (strings != null) // มีชุดข้อความ
            {
                if (titleText != null) titleText.text = strings.stageCompleteTitle; // ใส่หัวข้อ
                if (timeLabelText != null) timeLabelText.text = strings.timeLabel; // ใส่ป้ายเวลา
                if (timeValueText != null) timeValueText.text = strings.FormatTime(result.TotalSeconds); // ใส่ค่าเวลา
                if (keyItemLabelText != null) keyItemLabelText.text = strings.keyItemLabel; // ใส่ป้าย Shard
                if (keyItemValueText != null) keyItemValueText.text = string.Format(strings.keyItemValueFormat, result.ShardCollected ? 1 : 0); // ใส่ค่า Shard 0/1
                if (nextLabel != null) nextLabel.text = strings.nextLabel; // ใส่ข้อความปุ่ม
            }
            for (int i = 0; i < starImages.Length; i++) // ไล่ดาว
                if (starImages[i] != null) starImages[i].color = i < result.Stars ? starEarnedColor : starMissingColor; // สีดาวตามที่ได้
            if (keyItemIcon != null) keyItemIcon.color = result.ShardCollected ? starEarnedColor : starMissingColor; // สีไอคอน Shard
            if (root != null && !root.activeSelf) WeatherForSale.Audio.GameAudio.PlayVictory();
            if (root != null) root.SetActive(true); // โชว์หน้า

            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอเก่า
            unlockRoutine = StartCoroutine(UnlockAfter(inputDelaySeconds)); // เริ่มรอปลดล็อกปุ่ม
        }

        /// <summary>ซ่อนหน้านี้</summary>
        public void Hide() // ซ่อนหน้า
        {
            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอ
            unlockRoutine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้า
        }

        private IEnumerator UnlockAfter(float seconds) // รอแล้วปลดล็อกปุ่ม Next
        {
            if (nextButton == null) yield break; // ไม่มีปุ่มก็จบ
            nextButton.interactable = false; // ล็อกปุ่มไว้ก่อน
            float waited = 0f; // เวลาที่รอแล้ว
            while (waited < seconds) // ยังไม่ครบเวลา
            {
                waited += Time.unscaledDeltaTime; // นับเวลาจริง
                yield return null; // รอเฟรมถัดไป
            }
            nextButton.interactable = true; // ปลดล็อกปุ่ม
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(nextButton.gameObject); // เลือกปุ่มให้กดด้วยคีย์บอร์ดได้
            unlockRoutine = null; // ลืม coroutine
        }

        private void OnNext() // เมื่อกด Next
        {
            if (!IsShowing) return; // หน้าไม่โชว์ก็ข้าม
            NextRequested?.Invoke(); // แจ้งว่าขอไปต่อ
        }
    }
}
