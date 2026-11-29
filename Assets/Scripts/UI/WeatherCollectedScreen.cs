using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour
using UnityEngine.EventSystems; // ใช้ EventSystem
using UnityEngine.UI; // ใช้ Text, Image, Button
using WeatherForSale.Shop; // ใช้ MapEntry, MapCatalog
using WeatherForSale.Suction; // ใช้ SuctionStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้า "Weather Collected!" เมื่อเกจดูดเต็ม: ขวดของแมพ (จาก <see cref="MapCatalog"/> ส่ายไปมาอยู่กับที่)
    /// ชื่อแมพ และปุ่ม Continue แสดงผลอย่างเดียว เรียก <see cref="ContinueRequested"/> แล้วมินิเกมตัดสินว่าจะทำอะไรต่อ (story-003 ข้อ 5)
    /// </summary>
    public sealed class WeatherCollectedScreen : MonoBehaviour // หน้าเก็บสภาพอากาศสำเร็จ
    {
        [SerializeField, Tooltip("Screen root; shown and hidden.")] private GameObject root; // ตัวหน้าจอ
        [SerializeField] private Text titleText; // หัวข้อ
        [SerializeField] private Image bottleImage; // รูปขวด
        [SerializeField] private Text mapNameText; // ชื่อแมพ
        [SerializeField] private Button continueButton; // ปุ่ม Continue
        [SerializeField] private Text continueLabel; // ข้อความปุ่ม Continue

        [Header("Bottle shake")] // หัวข้อ: การส่ายขวด
        [SerializeField, Tooltip("How far the bottle tips each way, degrees. 0 = still.")] private float shakeDegrees = 12f; // มุมเอียงสูงสุด
        [SerializeField, Tooltip("Shakes per second.")] private float shakeHz = 2.2f; // ส่ายกี่ครั้งต่อวินาที
        [SerializeField, Tooltip("Side-to-side slide that goes with the tip, canvas units.")] private float shakeSlide = 10f; // เลื่อนซ้ายขวาเท่าไร

        private Vector2 bottleHome; // ตำแหน่งเดิมของขวด
        private bool bottleHomeKnown; // จำตำแหน่งเดิมแล้วหรือยัง
        private float shakeTime; // เวลาส่ายสะสม

        private Coroutine unlockRoutine; // coroutine ปลดล็อกปุ่ม
        private Coroutine bottlePopRoutine; // รอให้เอฟเฟกต์ขวดขึ้นก่อนเล่นเสียงจุก

        /// <summary>เรียกเมื่อผู้เล่นกด Continue</summary>
        public event Action ContinueRequested; // อีเวนต์กด Continue

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้านี้โชว์อยู่ไหม

        private void Awake() // ตอนสร้าง
        {
            if (continueButton != null) continueButton.onClick.AddListener(OnContinue); // ผูกปุ่ม Continue
        }

        private void OnDestroy() // ตอนถูกทำลาย
        {
            if (continueButton != null) continueButton.onClick.RemoveListener(OnContinue); // ถอดปุ่ม Continue
        }

        /// <summary>โชว์หน้าของ <paramref name="map"/> (null = ไม่มีรูปขวด) ปุ่ม Continue รับการกดหลัง <paramref name="inputDelaySeconds"/> วินาที (เวลาจริง)</summary>
        public void Show(SuctionStrings strings, MapEntry map, float inputDelaySeconds) // โชว์หน้า
        {
            if (strings != null) // มีชุดข้อความ
            {
                if (titleText != null) titleText.text = strings.weatherCollectedTitle; // ใส่หัวข้อ
                if (continueLabel != null) continueLabel.text = strings.continueLabel; // ใส่ข้อความปุ่ม
            }
            if (bottleImage != null) // มีรูปขวด
            {
                bottleImage.sprite = map != null ? map.bottleSprite : null; // ใส่รูปขวดของแมพ
                bottleImage.enabled = bottleImage.sprite != null; // ไม่มีรูปก็ซ่อน
                bottleImage.preserveAspect = true; // รักษาสัดส่วนรูป
            }
            if (mapNameText != null) mapNameText.text = map != null ? map.displayName : ""; // ใส่ชื่อแมพ
            if (root != null) root.SetActive(true); // โชว์หน้า
            shakeTime = 0f; // เริ่มส่ายใหม่
            if (bottlePopRoutine != null) StopCoroutine(bottlePopRoutine);
            bottlePopRoutine = StartCoroutine(PlayBottlePopAfterReveal()); // รอเอฟเฟกต์ขวดก่อนเสียงจุก

            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอเก่า
            unlockRoutine = StartCoroutine(UnlockAfter(inputDelaySeconds)); // เริ่มรอปลดล็อกปุ่ม
        }

        private void Update() // เรียกทุกเฟรม
        {
            if (!IsShowing || bottleImage == null) return; // ไม่โชว์หรือไม่มีขวดก็ข้าม
            RectTransform rt = bottleImage.rectTransform; // ตำแหน่งขวด
            if (!bottleHomeKnown) // ยังไม่จำตำแหน่งเดิม
            {
                bottleHome = rt.anchoredPosition; // จำตำแหน่งเดิม
                bottleHomeKnown = true; // จดว่าจำแล้ว
            }
            shakeTime += Time.unscaledDeltaTime; // นับเวลาจริง
            float wave = Mathf.Sin(shakeTime * shakeHz * 2f * Mathf.PI); // คลื่นส่าย -1 ถึง 1
            rt.localRotation = Quaternion.Euler(0f, 0f, wave * shakeDegrees); // เอียงขวด
            rt.anchoredPosition = bottleHome + new Vector2(-wave * shakeSlide, 0f); // เลื่อนซ้ายขวาตามการเอียง
        }

        /// <summary>ซ่อนหน้านี้</summary>
        public void Hide() // ซ่อนหน้า
        {
            if (unlockRoutine != null) StopCoroutine(unlockRoutine); // หยุดการรอ
            unlockRoutine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้า
        }

        private IEnumerator UnlockAfter(float seconds) // รอแล้วปลดล็อกปุ่ม Continue
        {
            if (continueButton == null) yield break; // ไม่มีปุ่มก็จบ
            continueButton.interactable = false; // ล็อกปุ่มไว้ก่อน
            float waited = 0f; // เวลาที่รอแล้ว
            while (waited < seconds) // ยังไม่ครบเวลา
            {
                waited += Time.unscaledDeltaTime; // นับเวลาจริง
                yield return null; // รอเฟรมถัดไป
            }
            continueButton.interactable = true; // ปลดล็อกปุ่ม
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(continueButton.gameObject); // เลือกปุ่มให้คีย์บอร์ด/จอยกดได้
            unlockRoutine = null; // ลืม coroutine
        }

        private IEnumerator PlayBottlePopAfterReveal()
        {
            yield return new WaitForSecondsRealtime(0.22f);
            WeatherForSale.Audio.GameAudio.PlaySuckDone();
            bottlePopRoutine = null;
        }

        private void OnContinue() // เมื่อกด Continue
        {
            if (!IsShowing) return; // หน้าไม่โชว์ก็ข้าม
            ContinueRequested?.Invoke(); // แจ้งว่าขอไปต่อ
        }
    }
}
