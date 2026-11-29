using UnityEngine; // ใช้ MonoBehaviour, Camera, Light, RenderSettings

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ท้องฟ้าของร้านตามเวลาของวันในโหมดเนื้อเรื่อง: เช้า กลางวัน บ่าย เย็น (ผ่านด่านหนึ่งครั้ง เวลาเดินหนึ่งช่วง) แล้วเป็นตะวันตกดินน้ำเงิน-ส้ม (แบบ CGI ฉากจบ) เมื่อจบวันและลุงจอห์นกลับมา
    /// ตั้งสีท้องฟ้าของกล้อง หมอก แสงรอบตัว และดวงอาทิตย์ตามลำดับลูกค้าใน <see cref="ShopSession"/> (story-006)
    /// </summary>
    public sealed class ShopSkyMood : MonoBehaviour // ตัวคุมบรรยากาศท้องฟ้าในร้าน
    {
        [SerializeField] private ShopSession session; // ข้อมูลรอบเล่นเพื่อรู้ลำดับลูกค้า
        [SerializeField] private ShopFlowController flow; // ตัวคุมร้านเพื่อฟังเหตุการณ์จบวัน
        [SerializeField] private Camera viewCamera; // กล้องที่จะเปลี่ยนสีพื้นหลัง
        [SerializeField] private Light sun; // แสงดวงอาทิตย์

        [Header("Morning, noon, afternoon, evening (customers served 0-3) and a last one for the end of the day")] // หัวข้อใน Inspector
        [SerializeField] private Color[] skyColours = // สีท้องฟ้าตามเวลาของวัน (อิง CGI)
        {
            new Color(0.80f, 0.90f, 0.99f), // เช้า (ลูกค้าคนแรก) ฟ้าอมขาว
            new Color(0.36f, 0.70f, 1.00f), // กลางวัน ฟ้าใส
            new Color(0.98f, 0.78f, 0.47f), // บ่าย ฟ้าสีทอง
            new Color(0.95f, 0.53f, 0.43f), // เย็น ฟ้าส้มชมพู
            new Color(0.36f, 0.30f, 0.58f), // ลุงจอห์นกลับมา ฟ้าตะวันตกดิน (ฉากหลังไล่สีทับอีกชั้น)
        };
        [SerializeField] private float[] sunIntensities = { 0.95f, 1.25f, 1.1f, 0.8f, 0.75f }; // ความสว่างดวงอาทิตย์แต่ละช่วง
        [SerializeField] private Color[] sunColours = // สีแดดแต่ละช่วง (เช้าอุ่น กลางวันขาว บ่ายทอง เย็นส้ม)
        {
            new Color(1.00f, 0.96f, 0.90f), // เช้า แดดขาวอุ่นนิดๆ
            Color.white, // กลางวัน
            new Color(1.00f, 0.88f, 0.64f), // บ่าย
            new Color(1.00f, 0.66f, 0.48f), // เย็น
            new Color(1.00f, 0.62f, 0.42f), // จบวัน แดดส้มตะวันตกดิน
        }; // จบรายการสีแดด
        [SerializeField] private Color[] ambientColours = // สีแสงรอบตัวแต่ละช่วง
        {
            new Color(0.68f, 0.68f, 0.68f), // เช้า แสงขาวนวล
            new Color(0.68f, 0.66f, 0.62f), // กลางวัน แสงอุ่น
            new Color(0.70f, 0.62f, 0.50f), // บ่าย แสงทอง
            new Color(0.62f, 0.49f, 0.45f), // เย็น แสงส้ม
            new Color(0.50f, 0.42f, 0.55f), // แสงรอบตัวม่วงอมส้มตอนตะวันตกดิน
        };

        [Header("Sunset backdrop at the end of the day (top to horizon)")] // หัวข้อ: ฉากหลังไล่สีตอนจบวัน
        [SerializeField] private Color sunsetTop = new Color(1.00f, 0.66f, 0.42f); // ฟ้าด้านบน ส้มพีช (ไม่มีน้ำเงิน)
        [SerializeField] private Color sunsetMiddle = new Color(1.00f, 0.78f, 0.36f); // กลางฟ้า ส้มทอง
        [SerializeField] private Color sunsetHorizon = new Color(1.00f, 0.90f, 0.46f); // ขอบฟ้า เหลืองเด่นแบบตะวันตกดิน

        private GameObject sunsetBackdrop; // ฉากหลังไล่สี (สร้างตอนจบวัน)

        private void OnEnable() { if (flow != null) flow.DayEnded += OnDayEnded; } // เริ่มฟังเหตุการณ์จบวัน

        private void OnDisable() { if (flow != null) flow.DayEnded -= OnDayEnded; } // เลิกฟังเหตุการณ์จบวัน

        private void Start() => Apply(session != null ? session.CustomerIndex : 0); // ตั้งท้องฟ้าตามลูกค้าปัจจุบันตอนเริ่ม

        private void OnDayEnded() => Apply(int.MaxValue); // จบวันแล้ว ใช้ท้องฟ้าช่วงสุดท้าย

        /// <summary>แสดงท้องฟ้าตาม <paramref name="customersServed"/> (ไม่เกินช่วงสุดท้าย)</summary>
        public void Apply(int customersServed) // เปลี่ยนบรรยากาศ
        {
            int i = Mathf.Clamp(customersServed, 0, skyColours.Length - 1); // ตำแหน่งช่วงที่ใช้
            Color sky = skyColours[i]; // สีท้องฟ้าของช่วงนี้
            if (viewCamera != null) viewCamera.backgroundColor = sky; // ตั้งสีพื้นหลังกล้อง
            RenderSettings.fogColor = sky; // หมอกเป็นสีเดียวกับฟ้า
            if (i < ambientColours.Length) RenderSettings.ambientLight = ambientColours[i]; // ตั้งแสงรอบตัว
            if (sun != null && sunColours != null && i < sunColours.Length) sun.color = sunColours[i]; // ย้อมสีแดด
            if (sun != null && i < sunIntensities.Length) sun.intensity = sunIntensities[i]; // ตั้งความสว่างดวงอาทิตย์
            bool sunset = i == skyColours.Length - 1; // ช่วงสุดท้ายคือตอนจบวัน
            if (sunset && sunsetBackdrop == null) BuildSunsetBackdrop(); // สร้างฉากหลังครั้งแรก
            if (sunsetBackdrop != null) sunsetBackdrop.SetActive(sunset); // โชว์เฉพาะตอนจบวัน
        }

        private void BuildSunsetBackdrop() // ฉากหลังไล่สีน้ำเงิน-ม่วง-ส้ม ด้านหลังเมือง (UI ไม่โดนหมอก อาคารบังได้)
        {
            if (viewCamera == null) return; // ไม่มีกล้อง
            var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; // เท็กซ์เจอร์แนวตั้ง 64 พิกเซล
            for (int y = 0; y < 64; y++) // ไล่ทีละแถว ล่าง (0) ขึ้นบน
            {
                float t = y / 63f; // 0 = ล่างจอ, 1 = บนจอ (ฟ้าที่เห็นอยู่ช่วง 0.55-0.9 เหนือหลังคา)
                Color c = t < 0.70f ? sunsetHorizon : t < 0.85f ? Color.Lerp(sunsetHorizon, sunsetMiddle, (t - 0.70f) / 0.15f) : Color.Lerp(sunsetMiddle, sunsetTop, (t - 0.85f) / 0.15f); // เหลืองเป็นหลัก > ส้มทอง > ส้มพีชด้านบนสุด
                tex.SetPixel(0, y, c); // ใส่สีแถวนี้
            }
            tex.Apply(); // ส่งขึ้นการ์ดจอ
            sunsetBackdrop = new GameObject("SunsetBackdrop"); // วัตถุฉากหลัง
            Canvas canvas = sunsetBackdrop.AddComponent<Canvas>(); // Canvas ผูกกับกล้อง
            canvas.renderMode = RenderMode.ScreenSpaceCamera; // วาดที่ระยะห่างจากกล้อง
            canvas.worldCamera = viewCamera; // กล้องของร้าน
            canvas.planeDistance = viewCamera.farClipPlane * 0.95f; // ไกลสุด อยู่หลังเมือง
            canvas.sortingOrder = -100; // วาดก่อนสิ่งอื่น
            var img = new GameObject("Gradient").AddComponent<UnityEngine.UI.RawImage>(); // ภาพไล่สี
            img.transform.SetParent(sunsetBackdrop.transform, false); // ใส่ใน Canvas
            img.texture = tex; // ใช้เท็กซ์เจอร์ไล่สี
            img.raycastTarget = false; // ไม่รับคลิก
            RectTransform rt = img.rectTransform; // ตำแหน่งภาพ
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; // ยืดเต็มจอ
            rt.offsetMin = rt.offsetMax = Vector2.zero; // ไม่มีขอบ
        }
    }
}
