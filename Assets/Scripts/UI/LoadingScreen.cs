using System; // ใช้ Action
using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // ใช้ MonoBehaviour, Animator
using UnityEngine.SceneManagement; // ใช้โหลดฉากแบบ async
using UnityEngine.UI; // ใช้ Text
using WeatherForSale.Shop; // ใช้ MapEntry, ShopUiConfig, ShopAudioSettings, ShopStrings

namespace WeatherForSale.UI // กลุ่มโค้ด UI
{
    /// <summary>
    /// หน้าโหลดเต็มจอหลังเลือกแมพถูก: แซมวิ่งอยู่กับที่ มองจากด้านข้างหันซ้าย เหนือชื่อแมพและ "Loading..."
    /// แซมเป็นโมเดล 3D บนเวทีนอกจอที่กล้องเรนเดอร์ลง RenderTexture ให้ RawImage โชว์ เวทีเปิดเฉพาะตอนหน้านี้โชว์
    /// ฉากถัดไปโหลดด้วย <see cref="SceneManager.LoadSceneAsync(string, LoadSceneMode)"/> และเปิดหลังครบเวลาขั้นต่ำ
    /// ถ้าฉากไม่อยู่ใน Build จะเตือน ซ่อนหน้า และเรียก <see cref="LoadFailed"/> แทนการ throw (story-002 ข้อ 5)
    /// </summary>
    public sealed class LoadingScreen : MonoBehaviour // หน้าโหลด
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed"); // รหัสพารามิเตอร์ Speed ของ Animator
        private static readonly int GroundedId = Animator.StringToHash("Grounded"); // รหัสพารามิเตอร์ Grounded ของ Animator

        [SerializeField] private ShopUiConfig config; // ค่าตั้ง UI
        [SerializeField] private ShopAudioSettings settings; // ค่าตั้งเสียงและการลดการเคลื่อนไหว
        [SerializeField] private ShopStrings strings; // ข้อความในเกม
        [SerializeField, Tooltip("Screen root; shown and hidden.")] // คำอธิบายใน Inspector
        private GameObject root; // ตัวหน้าจอ
        [SerializeField, Tooltip("Off-screen stage holding Sam and the camera that renders him; switched on with the screen.")] // คำอธิบายใน Inspector
        private GameObject samStage; // เวทีนอกจอของแซม
        [SerializeField, Tooltip("Animator on Sam (Sam.controller: Speed 1 = run).")] // คำอธิบายใน Inspector
        private Animator samAnimator; // Animator ของแซม
        [SerializeField] private Text mapNameText; // ชื่อแมพ
        [SerializeField] private Text loadingText; // ข้อความ Loading

        private Coroutine routine; // coroutine การโหลด

        /// <summary>เรียกเมื่อโหลดฉากเป้าหมายไม่ได้ (ไม่อยู่ใน Build)</summary>
        public event Action<MapEntry> LoadFailed; // อีเวนต์โหลดไม่สำเร็จ

        /// <summary>true ขณะหน้านี้โชว์อยู่</summary>
        public bool IsShowing => root != null && root.activeSelf; // หน้าโหลดโชว์อยู่ไหม

        /// <summary>โชว์หน้าของ <paramref name="map"/> และโหลดฉาก โดยค้างหน้าไว้อย่างน้อย <paramref name="minSeconds"/> วินาที</summary>
        public void Begin(MapEntry map, float minSeconds) // เริ่มโหลดแมพ
        {
            if (map == null) return; // ไม่มีแมพก็ข้าม
            if (routine != null) StopCoroutine(routine); // หยุดการโหลดเก่า
            Show(map); // โชว์หน้าโหลด
            routine = StartCoroutine(LoadRoutine(map, map.sceneName, Mathf.Max(0f, minSeconds))); // เริ่มโหลด
        }

        /// <summary>หน้าเดียวกัน (แซมวิ่ง) แต่ไม่มีชื่อแมพ มีแค่ <paramref name="label"/> แล้วโหลด <paramref name="sceneName"/> (เช่นก่อนคัตซีน หรือกลับร้าน)</summary>
        public void BeginScene(string sceneName, string label, float minSeconds) // เริ่มโหลดฉากพร้อมข้อความ
        {
            if (routine != null) StopCoroutine(routine); // หยุดการโหลดเก่า
            ShowLabel(label); // โชว์หน้าโหลด
            routine = StartCoroutine(LoadRoutine(null, sceneName, Mathf.Max(0f, minSeconds))); // เริ่มโหลด
        }

        /// <summary>โชว์หน้าโดยไม่มีชื่อแมพ ข้อความเป็น <paramref name="label"/> สีขาว</summary>
        public void ShowLabel(string label) // โชว์หน้าโหลดแบบมีแต่ข้อความ
        {
            if (mapNameText != null) mapNameText.gameObject.SetActive(false); // ซ่อนชื่อแมพ
            if (loadingText != null) { loadingText.text = label; loadingText.color = Color.white; } // ข้อความสีขาว
            if (root != null) root.SetActive(true); // โชว์หน้าจอ
            if (samStage != null) samStage.SetActive(true); // เปิดเวทีแซม
            StartRunning(); // ให้แซมวิ่ง
        }

        /// <summary>โชว์หน้าของ <paramref name="map"/> โดยไม่โหลดอะไร (พรีวิว/ถ่ายภาพ)</summary>
        public void Show(MapEntry map) // โชว์หน้าโหลด
        {
            if (mapNameText != null) mapNameText.gameObject.SetActive(true); // แสดงชื่อแมพ
            if (mapNameText != null && map != null) mapNameText.text = map.displayName; // ใส่ชื่อแมพ
            if (loadingText != null && strings != null) loadingText.text = strings.loadingLabel; // ใส่ข้อความ Loading
            if (map != null) // มีแมพ: ใช้สีของสภาพอากาศที่จะไป
            {
                if (mapNameText != null) mapNameText.color = map.themeColour; // สีชื่อแมพ
                if (loadingText != null) loadingText.color = map.themeColour; // สีข้อความ Loading
            }
            if (root != null) root.SetActive(true); // โชว์หน้าจอ
            if (samStage != null) samStage.SetActive(true); // เปิดเวทีแซม
            StartRunning(); // ให้แซมวิ่ง
        }

        /// <summary>ซ่อนหน้าและหยุดการรอโหลดที่ค้างอยู่</summary>
        public void Hide() // ซ่อนหน้าโหลด
        {
            if (routine != null) StopCoroutine(routine); // หยุดการโหลด
            routine = null; // ลืม coroutine
            if (root != null) root.SetActive(false); // ซ่อนหน้าจอ
            if (samStage != null) samStage.SetActive(false); // ปิดเวทีแซม
        }

        private void StartRunning() // ให้แซมวิ่งอยู่กับที่
        {
            if (samAnimator == null) return; // ไม่มี Animator ก็ข้าม
            samAnimator.updateMode = AnimatorUpdateMode.UnscaledTime; // เล่นแม้เกมหยุด
            samAnimator.SetBool(GroundedId, true); // อยู่บนพื้น
            samAnimator.SetFloat(SpeedId, 1f); // ความเร็ววิ่ง
            bool still = settings != null && settings.reduceMotion; // ผู้เล่นขอลดการเคลื่อนไหวไหม
            samAnimator.speed = still ? 0f : (config != null ? config.loadingRunSpeed : 1f); // ลดการเคลื่อนไหวก็ค้างท่า
            samAnimator.Update(0f); // อัปเดตท่าทันที
        }

        private void Fail(MapEntry map) // โหลดไม่สำเร็จ: ซ่อนหน้าและแจ้ง
        {
            routine = null; // ลืม coroutine
            Hide(); // ซ่อนหน้าโหลด
            LoadFailed?.Invoke(map); // แจ้งว่าโหลดไม่ได้
        }

        private IEnumerator LoadRoutine(MapEntry map, string sceneName, float minSeconds) // ลำดับการโหลด
        {
            float started = Time.unscaledTime; // เวลาที่เริ่ม

            if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName)) // ฉากไม่อยู่ใน Build
            {
                Debug.LogWarning("[LoadingScreen] Scene '" + sceneName + "' for map '" + (map != null ? map.id : "-") // เตือนว่าไม่มีฉาก
                                 + "' is not in Build Settings (File > Build Profiles > Scene List). Staying in the shop."); // ข้อความเตือนต่อ
                while (Time.unscaledTime - started < minSeconds) yield return null; // ค้างหน้าให้ครบเวลาขั้นต่ำ
                Fail(map); // ซ่อนและแจ้งล้มเหลว
                yield break; // จบ
            }

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single); // เริ่มโหลดฉากเบื้องหลัง
            if (op == null) // โหลดไม่ได้
            {
                Debug.LogWarning("[LoadingScreen] LoadSceneAsync returned null for '" + sceneName + "'. Staying in the shop."); // เตือน
                Fail(map); // ซ่อนและแจ้งล้มเหลว
                yield break; // จบ
            }
            op.allowSceneActivation = false; // ยังไม่เปิดฉากใหม่

            while (op.progress < 0.9f || Time.unscaledTime - started < minSeconds) yield return null; // รอโหลดเสร็จ (หยุดที่ 0.9) และครบเวลาขั้นต่ำ
            op.allowSceneActivation = true; // เปิดฉากใหม่
        }
    }
}
