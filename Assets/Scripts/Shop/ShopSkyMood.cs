using UnityEngine; // ใช้ MonoBehaviour, Camera, Light, RenderSettings

namespace WeatherForSale.Shop // กลุ่มโค้ดของร้านค้า
{
    /// <summary>
    /// ท้องฟ้าของร้านตามเวลาของวันในโหมดเนื้อเรื่อง: เช้า กลางวัน บ่าย เย็น (ผ่านด่านหนึ่งครั้ง เวลาเดินหนึ่งช่วง) แล้วเป็นสีเทาเมื่อจบวันและลุงจอห์นกลับมา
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
            new Color(0.98f, 0.80f, 0.66f), // เช้า ฟ้าสีพีช
            new Color(0.36f, 0.70f, 1.00f), // กลางวัน ฟ้าใส
            new Color(0.98f, 0.78f, 0.47f), // บ่าย ฟ้าสีทอง
            new Color(0.95f, 0.53f, 0.43f), // เย็น ฟ้าส้มชมพู
            new Color(0.45f, 0.46f, 0.49f), // ลุงจอห์นกลับมา ฟ้าครึ้ม
        };
        [SerializeField] private float[] sunIntensities = { 0.95f, 1.25f, 1.1f, 0.8f, 0.6f };
        [SerializeField] private Color[] sunColours = // สีแดดแต่ละช่วง (เช้าอุ่น กลางวันขาว บ่ายทอง เย็นส้ม)
        {
            new Color(1.00f, 0.88f, 0.76f), // เช้า
            Color.white, // กลางวัน
            new Color(1.00f, 0.88f, 0.64f), // บ่าย
            new Color(1.00f, 0.66f, 0.48f), // เย็น
            new Color(0.80f, 0.82f, 0.88f), // จบวัน ฟ้าครึ้ม
        }; // ความสว่างดวงอาทิตย์แต่ละช่วง
        [SerializeField] private Color[] ambientColours = // สีแสงรอบตัวแต่ละช่วง
        {
            new Color(0.70f, 0.63f, 0.58f), // เช้า แสงอุ่นอ่อน
            new Color(0.68f, 0.66f, 0.62f), // กลางวัน แสงอุ่น
            new Color(0.70f, 0.62f, 0.50f), // บ่าย แสงทอง
            new Color(0.62f, 0.49f, 0.45f), // เย็น แสงส้ม
            new Color(0.43f, 0.43f, 0.43f), // แสงเทาตอนจบวัน
        };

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
        }
    }
}
