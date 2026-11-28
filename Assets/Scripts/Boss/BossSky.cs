using System.Collections; // ใช้ IEnumerator สำหรับ coroutine
using UnityEngine; // API หลักของ Unity

namespace WeatherForSale.Boss // กลุ่มโค้ดของบอส
{
    /// <summary>
    /// ท้องฟ้าสนามบอส: ทรงกลมพายุหมุนที่สงบลงเมื่อผนึกบอสได้, แฟลชฟ้าผ่า และรุ้งของ True Ending.
    /// การหมุนเป็น shader WeatherForSale/BossSkySwirl.
    /// </summary>
    public sealed class BossSky : MonoBehaviour // ควบคุมท้องฟ้าฉากบอส
    {
        private static readonly int CalmId = Shader.PropertyToID("_Calm"); // id ของค่าความสงบใน shader

        [SerializeField, Tooltip("Renderer of the inside-out sky sphere.")] private Renderer skyRenderer; // renderer ของทรงกลมฟ้า
        [SerializeField] private Light sun; // แสงอาทิตย์ของฉาก
        [SerializeField, Min(0.1f)] private float calmSeconds = 3f; // เวลาที่ฟ้าค่อยๆ สงบ
        [SerializeField] private Color stormSun = new Color(0.82f, 0.84f, 0.92f); // สีแสงตอนพายุ
        [SerializeField] private Color calmSun = new Color(1f, 0.95f, 0.8f); // สีแสงตอนสงบ
        [SerializeField, Min(1f), Tooltip("How far in front of Sam the rainbow stands, metres.")] private float rainbowDistance = 46f; // ระยะรุ้งข้างหน้า Sam
        [SerializeField, Min(1f)] private float rainbowRadius = 34f; // รัศมีโค้งรุ้ง

        private Material skyMaterial; // material ฟ้า (สำเนา)
        private float sunIntensity = 1f; // ความสว่างปกติของแสง
        private GameObject rainbow; // object รุ้งที่สร้างแล้ว

        private void Awake() // เตรียมฟ้าและแสงตอนเริ่ม
        {
            if (skyRenderer != null) // มี renderer ฟ้า
            {
                skyMaterial = skyRenderer.material; // ได้สำเนา material ไม่แก้ asset จริง
                skyMaterial.SetFloat(CalmId, 0f); // เริ่มเป็นพายุเต็มที่
            }
            if (sun != null) // มีแสงอาทิตย์
            {
                sunIntensity = sun.intensity; // จำความสว่างเดิม
                sun.color = stormSun; // ตั้งสีแสงพายุ
            }
        }

        /// <summary>แฟลชแสงอาทิตย์สั้นๆ แบบฟ้าผ่า.</summary>
        public void Flash() // สั่งแฟลชฟ้าผ่า
        {
            if (sun != null) StartCoroutine(FlashRoutine()); // แฟลชเฉพาะเมื่อมีแสง
        }

        /// <summary>อากาศหยุดคลั่ง: ฟ้าค่อยๆ ใส และแสงอุ่นขึ้น.</summary>
        public void Calm() => StartCoroutine(CalmRoutine()); // เริ่มทำให้ฟ้าสงบ

        /// <summary>วาดโค้งรุ้งบนฟ้า (ลุค True Ending).</summary>
        public void ShowRainbow(Vector3 origin, Vector3 forward) // สร้างรุ้งหน้าผู้เล่น
        {
            if (rainbow != null) return; // มีรุ้งแล้ว ไม่สร้างซ้ำ
            forward.y = 0f; // ใช้ทิศแนวราบเท่านั้น
            forward = forward.sqrMagnitude > 0.01f ? forward.normalized : Vector3.forward; // กันทิศศูนย์
            Vector3 right = Vector3.Cross(Vector3.up, forward); // ทิศขวาของรุ้ง
            Vector3 rainbowCentre = origin + forward * rainbowDistance + Vector3.down * 6f; // จุดศูนย์กลางโค้งรุ้ง
            rainbow = new GameObject("Rainbow"); // object แม่ของรุ้ง
            rainbow.transform.SetParent(transform, false); // ผูกกับท้องฟ้า
            Color[] bands = // สีของแต่ละแถบรุ้ง
            {
                new Color(1f, 0.25f, 0.25f), new Color(1f, 0.6f, 0.15f), new Color(1f, 0.95f, 0.3f), // แดง ส้ม เหลือง
                new Color(0.4f, 0.9f, 0.4f), new Color(0.3f, 0.7f, 1f), new Color(0.35f, 0.4f, 1f), new Color(0.7f, 0.4f, 1f), // เขียว ฟ้า คราม ม่วง
            };
            Material mat = new Material(Shader.Find("Sprites/Default")); // material เส้นรุ้งร่วมกัน
            for (int b = 0; b < bands.Length; b++) // สร้างทีละแถบ
            {
                var go = new GameObject("Band" + b); // object ของแถบนี้
                go.transform.SetParent(rainbow.transform, false); // ใส่ใต้รุ้ง
                var line = go.AddComponent<LineRenderer>(); // เส้นสำหรับวาดโค้ง
                line.sharedMaterial = mat; // ใช้ material ร่วม
                line.useWorldSpace = true; // ตำแหน่งเป็นพิกัดโลก
                line.startColor = line.endColor = bands[b]; // ใส่สีแถบ
                line.startWidth = line.endWidth = 1.5f; // ความกว้างแถบ
                line.numCapVertices = 6; // ปลายเส้นมน
                const int points = 40; // จำนวนจุดบนโค้ง
                line.positionCount = points; // ตั้งจำนวนจุด
                float r = rainbowRadius - b * 1.45f; // แถบในเล็กลงทีละนิด
                for (int i = 0; i < points; i++) // วางทุกจุดบนโค้ง
                {
                    float a = Mathf.Lerp(Mathf.PI * 0.08f, Mathf.PI * 0.92f, i / (points - 1f)); // มุมของจุดนี้
                    line.SetPosition(i, rainbowCentre + right * (Mathf.Cos(a) * r) + Vector3.up * (Mathf.Sin(a) * r)); // ตำแหน่งจุดบนครึ่งวงกลม
                }
            }
        }

        private IEnumerator FlashRoutine() // ลำดับแฟลชแสง
        {
            sun.intensity = sunIntensity * 1.8f; // สว่างขึ้นทันที
            yield return new WaitForSeconds(0.09f); // ค้างไว้แป๊บเดียว
            sun.intensity = sunIntensity; // กลับความสว่างเดิม
        }

        private IEnumerator CalmRoutine() // ลำดับทำให้ฟ้าสงบ
        {
            for (float t = 0f; t < calmSeconds; t += Time.deltaTime) // วนจนครบเวลา
            {
                float k = Mathf.SmoothStep(0f, 1f, t / calmSeconds); // ระดับความสงบตามเวลา
                SetCalm(k, Color.Lerp(stormSun, calmSun, k)); // ค่อยๆ เพิ่มความสงบและผสมสีแสง
                yield return null; // รอเฟรมถัดไป
            }
            SetCalm(1f, calmSun); // จบที่สงบเต็มที่
        }

        private void SetCalm(float k, Color sunColour) // ตั้งระดับความสงบของฟ้าและสีแสง
        {
            if (skyMaterial != null) skyMaterial.SetFloat(CalmId, k); // ส่งค่าให้ shader ฟ้า
            if (sun != null) sun.color = sunColour; // ตั้งสีแสงอาทิตย์
        }
    }
}
